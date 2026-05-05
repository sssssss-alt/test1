using APBD_TEST_TEMPLATE.DTOs;
namespace APBD_TEST_TEMPLATE.Services;

public interface IVendorService
{
    Task<List<VendorResponseDto>> GetVendorsAsync(string? nameFilter);
    Task CreateVendorAsync(CreateVendorDto dto);
}