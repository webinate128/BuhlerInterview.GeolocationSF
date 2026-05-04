using BuhlerInterview.GeolocationSF.Models;
using BuhlerInterview.GeolocationSF.Services;
using Moq;

namespace BuhlerInterview.GeolocationSF.Tests.Services
{
    public class GeoDataSfServiceTests
    {
        private readonly Mock<ICsvDataService> _csvMock;
        private readonly GeoDataSfService _sut;

        private readonly List<FoodFacility> _approvedFacilities = new()
        {
            new FoodFacility { Name = "Burger Stand",  Status = "APPROVED", FoodItems = "Burgers: fries",   Latitude = 37.7749, Longitude = -122.4194 },
            new FoodFacility { Name = "Taco Truck",    Status = "APPROVED", FoodItems = "Tacos: burritos",  Latitude = 37.7850, Longitude = -122.4100 },
            new FoodFacility { Name = "Sushi Bar",     Status = "APPROVED", FoodItems = "Sushi: sashimi",   Latitude = 37.7600, Longitude = -122.4300 },
            new FoodFacility { Name = "Hot Dog Cart",  Status = "APPROVED", FoodItems = "Hot dogs: soda",   Latitude = 0,       Longitude = 0          },
        };

        public GeoDataSfServiceTests()
        {
            _csvMock = new Mock<ICsvDataService>();
            _csvMock.Setup(c => c.ReadAllFoodFacilitys()).Returns(_approvedFacilities);
            _csvMock.Setup(c => c.ReadApprovedFoodFacilitys()).Returns(_approvedFacilities);
            _csvMock.Setup(c => c.ReadDistinctFoodItems()).Returns(new List<string> { "Burgers: fries", "Hot dogs: soda", "Sushi: sashimi", "Tacos: burritos" });

            _sut = new GeoDataSfService(_csvMock.Object);
        }

        [Fact]
        public void AllFoodFacilities_ReturnsCsvData()
        {
            var result = _sut.AllFoodFacilities();

            Assert.Equal(_approvedFacilities, result);
        }

        [Fact]
        public void ApprovedFoodFacilities_ReturnsCsvData()
        {
            var result = _sut.ApprovedFoodFacilities();

            Assert.Equal(_approvedFacilities, result);
        }

        [Fact]
        public void GetDistinctFoodItems_ReturnsCsvData()
        {
            var result = _sut.GetDistinctFoodItems();

            Assert.Equal(4, result.Count);
        }

        [Fact]
        public void GetClosestFacilities_ReturnsRequestedAmount()
        {
            var result = _sut.GetClosestFacilities(37.7749, -122.4194, 2);

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void GetClosestFacilities_ExcludesFacilitiesWithZeroCoordinates()
        {
            var result = _sut.GetClosestFacilities(37.7749, -122.4194, 10);

            Assert.DoesNotContain(result, r => r.Facility.Latitude == 0 && r.Facility.Longitude == 0);
        }

        [Fact]
        public void GetClosestFacilities_OrdersByDistanceAscending()
        {
            var result = _sut.GetClosestFacilities(37.7749, -122.4194, 10);

            var distances = result.Select(r => r.Distance).ToList();
            Assert.Equal(distances, distances.OrderBy(d => d).ToList());
        }

        [Fact]
        public void GetClosestFacilities_DistanceRoundedToTwoDecimalPlaces()
        {
            var result = _sut.GetClosestFacilities(37.7749, -122.4194, 10);

            Assert.All(result, r => Assert.Equal(r.Distance, Math.Round(r.Distance, 2)));
        }

        [Fact]
        public void GetClosestFacilities_FiltersByPreferredFoodItem()
        {
            var result = _sut.GetClosestFacilities(37.7749, -122.4194, 10, "taco");

            Assert.All(result, r => Assert.Contains("taco", r.Facility.FoodItems, StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public void GetClosestFacilities_WithPreferred_ReturnsEmptyWhenNoMatch()
        {
            var result = _sut.GetClosestFacilities(37.7749, -122.4194, 10, "pizza");

            Assert.Empty(result);
        }

        [Fact]
        public void GetClosestFacilities_WithoutPreferred_ReturnsAllValidFacilities()
        {
            var result = _sut.GetClosestFacilities(37.7749, -122.4194, 10);

            Assert.Equal(3, result.Count);
        }
    }
}
