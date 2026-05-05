namespace APBD_TEST_TEMPLATE.DTOs;

public class ProductsDTO
{
    public int id { get; set; }
    public string name { get; set; } = string.Empty;
    public string description { get; set; } = string.Empty;
    public decimal strickerPrice { get; set; }
    public List<ProductsResponseDto> productType = new List<ProductsResponseDto>();
}