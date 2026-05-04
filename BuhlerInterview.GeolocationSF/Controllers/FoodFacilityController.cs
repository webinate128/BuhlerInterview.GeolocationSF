using BuhlerInterview.GeolocationSF.Services;
using Microsoft.AspNetCore.Mvc;

namespace BuhlerInterview.GeolocationSF.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FoodFacilityController : ControllerBase
    {
        private readonly IGeoDataSfService _geoDataSfService;
        private readonly ILogger<FoodFacilityController> _logger;

        public FoodFacilityController(IGeoDataSfService geoDataSfService, ILogger<FoodFacilityController> logger)
        {
            _geoDataSfService = geoDataSfService;
            _logger = logger;
        }

        [HttpGet("food-items", Name = "GetFoodItems")]
        public IActionResult GetFoodItems([FromQuery] string? search = null)
        {
            try
            {
                var items = _geoDataSfService.GetDistinctFoodItems();

                if (!string.IsNullOrWhiteSpace(search))
                    items = items.Where(i => i.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

                return Ok(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving food items with search: {Search}", search);
                return StatusCode(500, "An error occurred while retrieving food items.");
            }
        }

        [HttpGet(Name = "GetClosestFacilities")]
        public IActionResult GetClosestFacilities(
            [FromQuery] double lat,
            [FromQuery] double lon,
            [FromQuery] int amount,
            [FromQuery] string? preferred = null)
        {
            try
            {
                var facilities = _geoDataSfService.GetClosestFacilities(lat, lon, amount, preferred);
                return Ok(facilities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving closest facilities for lat: {Lat}, lon: {Lon}, amount: {Amount}, preferred: {Preferred}", lat, lon, amount, preferred);
                return StatusCode(500, "An error occurred while retrieving closest facilities.");
            }
        }
    }
}
