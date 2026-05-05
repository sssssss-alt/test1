namespace APBD_TEST_TEMPLATE.DTOs;

public class VendorResponseDto
{
    public string code { get; set; } = String.Empty;
    public string name { get; set; } = String.Empty;
    public List<ProductsDTO> Products { get; set; } = new List<ProductsDTO>();
}