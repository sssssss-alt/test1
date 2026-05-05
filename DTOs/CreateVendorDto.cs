namespace APBD_TEST_TEMPLATE.DTOs;


public class CreateVendorDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;


    public List<CreateVendorProductDto> Products { get; set; } = new();
}


public class CreateVendorProductDto
{
    public int Id { get; set; }           
    public int Amount { get; set; }
    public decimal PricePerUnit { get; set; }
}