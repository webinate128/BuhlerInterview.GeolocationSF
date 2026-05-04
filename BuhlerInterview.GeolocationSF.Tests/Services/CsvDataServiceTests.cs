using BuhlerInterview.GeolocationSF.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Moq;

namespace BuhlerInterview.GeolocationSF.Tests.Services
{
    public class CsvDataServiceTests
    {
        private readonly CsvDataService _sut;

        public CsvDataServiceTests()
        {
            var testDataPath = Path.Combine(AppContext.BaseDirectory, "Data");

            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(testDataPath);

            var configMock = new Mock<IConfiguration>();
            configMock.Setup(c => c["CsvSettings:FoodFacilitiesPath"]).Returns("Data/Mobile_Food_Facility_Permit.csv");

            // CsvDataService expects Data/Mobile_Food_Facility_Permit.csv under ContentRootPath
            var csvSource = Path.Combine(AppContext.BaseDirectory, "Data", "test_facilities.csv");
            var csvDest = Path.Combine(testDataPath, "Data", "Mobile_Food_Facility_Permit.csv");
            Directory.CreateDirectory(Path.GetDirectoryName(csvDest)!);
            File.Copy(csvSource, csvDest, overwrite: true);

            _sut = new CsvDataService(configMock.Object, envMock.Object);
        }

        [Fact]
        public void ReadAllFoodFacilitys_ReturnsAllRecords()
        {
            var result = _sut.ReadAllFoodFacilitys();

            Assert.Equal(7, result.Count);
        }

        [Fact]
        public void ReadApprovedFoodFacilitys_ReturnsOnlyApproved()
        {
            var result = _sut.ReadApprovedFoodFacilitys();

            Assert.All(result, f => Assert.Equal("APPROVED", f.Status, ignoreCase: true));
        }

        [Fact]
        public void ReadApprovedFoodFacilitys_ExcludesNonApproved()
        {
            var result = _sut.ReadApprovedFoodFacilitys();

            Assert.DoesNotContain(result, f => f.Status.Equals("REQUESTED", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public void ReadDistinctFoodItems_ReturnsNonEmptyItems()
        {
            var result = _sut.ReadDistinctFoodItems();

            Assert.All(result, item => Assert.False(string.IsNullOrWhiteSpace(item)));
        }

        [Fact]
        public void ReadDistinctFoodItems_ReturnsDistinctValues()
        {
            var result = _sut.ReadDistinctFoodItems();

            Assert.Equal(result.Count, result.Distinct().Count());
        }

        [Fact]
        public void ReadDistinctFoodItems_ReturnsSortedAlphabetically()
        {
            var result = _sut.ReadDistinctFoodItems();

            Assert.Equal(result, result.OrderBy(x => x).ToList());
        }
    }
}
