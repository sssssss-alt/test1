using APBD_TEST_TEMPLATE.DTOs;

namespace APBD_TEST_TEMPLATE.Repository;

public interface IVendorsRepository
{
    Task<List<VendorResponseDto>> GetVendorsAsync(string? nameFilter);
    Task CreateVendorAsync(CreateVendorDto dto);
}