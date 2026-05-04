using BuhlerInterview.GeolocationSF.Models;

namespace BuhlerInterview.GeolocationSF.Services
{
    public interface IGeoDataSfService
    {
        List<FoodFacility> AllFoodFacilities();
        List<FoodFacility> ApprovedFoodFacilities();
        List<string> GetDistinctFoodItems();
        List<FoodFacilityResult> GetClosestFacilities(double lat, double lon, int amount, string? preferred = null);
    }

    public class GeoDataSfService : IGeoDataSfService
    {
        private readonly ICsvDataService _csvDataService;

        public GeoDataSfService(ICsvDataService csvDataService)
        {
            _csvDataService = csvDataService;
        }

        public List<FoodFacility> AllFoodFacilities()
        {
            return _csvDataService.ReadAllFoodFacilitys();
        }

        public List<FoodFacility> ApprovedFoodFacilities()
        {
            return _csvDataService.ReadApprovedFoodFacilitys();
        }

        public List<string> GetDistinctFoodItems()
        {
            return _csvDataService.ReadDistinctFoodItems();
        }

        public List<FoodFacilityResult> GetClosestFacilities(double lat, double lon, int amount, string? preferred = null)
        {
            var facilities = ApprovedFoodFacilities()
                .Where(f => f.Latitude != 0 && f.Longitude != 0);

            if (!string.IsNullOrWhiteSpace(preferred))
                facilities = facilities.Where(f => f.FoodItems.Contains(preferred, StringComparison.OrdinalIgnoreCase));

            return facilities
                .Select(f => new FoodFacilityResult { Facility = f, Distance = Math.Round(Haversine(lat, lon, f.Latitude, f.Longitude), 2) })
                .OrderBy(r => r.Distance)
                .Take(amount)
                .ToList();
        }

        private static double Haversine(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371;
            var dLat = ToRad(lat2 - lat1);
            var dLon = ToRad(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                  + Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2))
                  * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }

        private static double ToRad(double deg) => deg * Math.PI / 180;
    }
}
