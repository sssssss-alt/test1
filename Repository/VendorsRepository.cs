using APBD_TEST_TEMPLATE.DTOs;

using Microsoft.Data.SqlClient;

namespace APBD_TEST_TEMPLATE.Repository;

public class VendorsRepository : IVendorsRepository
{
    private readonly string _connectionString;

    public VendorsRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")
                            ?? throw new InvalidOperationException("Missing 'Default' connection string.");
    }

    public async Task<List<VendorResponseDto>> GetVendorsAsync(string? nameFilter)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var cmd = new SqlCommand(@"
            SELECT  v.Code,
                    v.Name              AS VendorName,
                    p.Id                AS ProductId,
                    p.Name              AS ProductName,
                    p.Description,
                    p.StickerPrice,
                    pt.Id               AS TypeId,
                    pt.Name             AS TypeName,
                    m.Id                AS MakerId,
                    m.Name              AS MakerName,
                    vp.Amount,
                    vp.PricePerUnit
            FROM    Vendors         v
            LEFT JOIN VendorProducts vp ON vp.VendorCode  = v.Code
            LEFT JOIN Products       p  ON p.Id            = vp.ProductId
            LEFT JOIN ProductTypes   pt ON pt.Id           = p.ProductTypeId
            LEFT JOIN Makers         m  ON m.Id            = p.MakerId
            WHERE   @name IS NULL OR v.Name LIKE '%' + @name + '%'
            ORDER BY v.Code, p.Id;", connection);
        cmd.Parameters.AddWithValue("@name",
            nameFilter is null ? DBNull.Value : nameFilter);

        var vendorsByCode = new Dictionary<string, VendorResponseDto>();

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) 
        {
            var code = reader.GetString(0);

            if (!vendorsByCode.TryGetValue(code, out var vendor))
            {
                vendor = new VendorResponseDto
                {
                    Code     = code,
                    Name     = reader.GetString(1),
                    Products = new List<VendorProductDto>()
                };
                vendorsByCode.Add(code, vendor);
            }
            if (reader.IsDBNull(2)) continue;

            vendor.Products.Add(new VendorProductDto
            {
                Id            = reader.GetInt32(2),
                Name          = reader.GetString(3),
                Description   = reader.IsDBNull(4) ? null : reader.GetString(4),
                StrickerPrice = reader.GetDecimal(5),
                ProductType   = new ProductTypeDto
                {
                    Id   = reader.GetInt32(6),
                    Name = reader.GetString(7)
                },
                Maker = new MakerDto
                {
                    Id   = reader.GetInt32(8),
                    Name = reader.GetString(9)
                },
                VendorOffer = new VendorOfferDto
                {
                    Amount       = reader.GetInt32(10),
                    PricePerUnit = reader.GetDecimal(11)
                }
            });
        }

        return vendorsByCode.Values.ToList();
    }
    public async Task CreateVendorAsync(CreateVendorDto dto)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();

        try
        {
            await using (var checkCmd = new SqlCommand(
                "SELECT 1 FROM Vendors WHERE Code = @code;", connection, transaction))
            
            
            foreach (var product in dto.Products)
            {
                await using var productCheck = new SqlCommand(
                    "SELECT 1 FROM Products WHERE Id = @id;", connection, transaction);
                productCheck.Parameters.AddWithValue("@id", product.Id);

                var exists = await productCheck.ExecuteScalarAsync();
                if (exists is null)
                    throw new NotFoundException($"Product with id {product.Id} was not found.");
            }

            
            await using (var insertCmd = new SqlCommand(
                "INSERT INTO Vendors (Code, Name) VALUES (@code, @name);",
                connection, transaction))
            {
                insertCmd.Parameters.AddWithValue("@code", dto.Code);
                insertCmd.Parameters.AddWithValue("@name", dto.Name);
                await insertCmd.ExecuteNonQueryAsync();
            }

            
            foreach (var product in dto.Products)
            {
                await using var vpCmd = new SqlCommand(@"
                    INSERT INTO VendorProducts (ProductId, VendorCode, Amount, PricePerUnit)
                    VALUES (@productId, @vendorCode, @amount, @pricePerUnit);",
                    connection, transaction);

                vpCmd.Parameters.AddWithValue("@productId",   product.Id);
                vpCmd.Parameters.AddWithValue("@vendorCode",  dto.Code);
                vpCmd.Parameters.AddWithValue("@amount",      product.Amount);
                vpCmd.Parameters.AddWithValue("@pricePerUnit", product.PricePerUnit);

                await vpCmd.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw; 
        }
    }
}