using Microsoft.AspNetCore.Mvc;
using NineArchTourBuilder.Models;
using NineArchTourBuilder.Services;

namespace NineArchTourBuilder.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MasterDataController : ControllerBase
{
    private readonly SeedDataService _seedData;

    public MasterDataController(SeedDataService seedData)
    {
        _seedData = seedData;
    }

    [HttpGet]
    public ActionResult<MasterDataResponse> GetAll()
    {
        return Ok(new MasterDataResponse
        {
            Hotels = _seedData.GetHotels(),
            ItineraryTemplates = _seedData.GetItineraryTemplates(),
            Vehicles = _seedData.GetVehicles(),
            DefaultInclusions = _seedData.GetDefaultInclusions(),
            DefaultExclusions = _seedData.GetDefaultExclusions()
        });
    }
}
