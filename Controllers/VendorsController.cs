using APBD_TEST_TEMPLATE.DTOs;
using Microsoft.AspNetCore.Mvc;
using APBD_TEST_TEMPLATE.Services;

namespace APBD_TEST_TEMPLATE.Controllers;


[ApiController]
[Route("api/vendors")]
public class VendorsController : ControllerBase
{
    private readonly IVendorService _vendorService;

    public VendorsController(IVendorService vendorService)
    {
        _vendorService = vendorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetVendors([FromQuery] string? name)
    {
        var vendors = await _vendorService.GetVendorsAsync(name);
        return Ok(vendors);
    }

    [HttpPost]
    public async Task<IActionResult> CreateVendor([FromBody] CreateVendorDto dto)
    {
        try
        {
            await _vendorService.CreateVendorAsync(dto);
        }

        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }

        return Created($"api/vendors/{dto.Code}", null);
    }
}