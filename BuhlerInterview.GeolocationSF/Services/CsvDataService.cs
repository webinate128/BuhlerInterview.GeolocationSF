using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using BuhlerInterview.GeolocationSF.Models;

namespace BuhlerInterview.GeolocationSF.Services
{
    public interface ICsvDataService
    {
        List<FoodFacility> ReadAllFoodFacilitys();
        List<FoodFacility> ReadApprovedFoodFacilitys();
        List<string> ReadDistinctFoodItems();
    }

    public class CsvDataService : ICsvDataService
    {
        private readonly List<FoodFacility> _cache;

        public CsvDataService(IConfiguration configuration, IWebHostEnvironment env)
        {
            var relativePath = configuration["CsvSettings:FoodFacilitiesPath"]
                ?? throw new InvalidOperationException("CsvSettings:FoodFacilitiesPath is not configured.");
            var csvPath = Path.Combine(env.ContentRootPath, relativePath);
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HeaderValidated = null,
                MissingFieldFound = null
            };

            using var reader = new StreamReader(csvPath);
            using var csv = new CsvReader(reader, config);
            _cache = csv.GetRecords<FoodFacility>().ToList();
        }

        public List<FoodFacility> ReadAllFoodFacilitys() => _cache;

        public List<FoodFacility> ReadApprovedFoodFacilitys()
        {
            return _cache
                .Where(r => r.Status.Equals("APPROVED", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<string> ReadDistinctFoodItems()
        {
            return _cache
                .Where(f => !string.IsNullOrWhiteSpace(f.FoodItems))
                .Select(f => f.FoodItems.Trim())
                .Distinct()
                .OrderBy(f => f)
                .ToList();
        }
    }
}
