using APBD_TEST_TEMPLATE.DTOs;


namespace TestApbd.Services;

public interface IVendorService
{
    Task<List<VendorResponseDto>> GetVendorsAsync(string? nameFilter);
    Task CreateVendorAsync(CreateVendorDto dto);
}