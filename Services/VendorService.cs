using APBD_TEST_TEMPLATE.DTOs;
using APBD_TEST_TEMPLATE.Repository;


namespace APBD_TEST_TEMPLATE.Services;

public class VendorService : IVendorService
{
    private readonly IVendorsRepository _vendorRepository;

    public VendorService(IVendorsRepository vendorsRepository)
    {
        _vendorRepository = vendorsRepository;
    }

    public Task<List<VendorResponseDto>> GetVendorsAsync(string? nameFilter)
        => _vendorRepository.GetVendorsAsync(nameFilter);

    public Task CreateVendorAsync(CreateVendorDto dto)
        => _vendorRepository.CreateVendorAsync(dto);
}