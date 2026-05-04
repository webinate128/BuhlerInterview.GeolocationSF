using CsvHelper.Configuration.Attributes;
using System.Text.Json.Serialization;

namespace BuhlerInterview.GeolocationSF.Models
{
    public class FoodFacility
    {
        [Name("locationid")]
        [JsonIgnore]
        public int LocationId { get; set; }

        [Name("Applicant")]
        public string Name { get; set; } = "";

        [Name("FacilityType")]
        public string FacilityType { get; set; } = "";

        [Name("cnn")]
        [JsonIgnore]
        public int Cnn { get; set; }

        [Name("Address")]
        public string Address { get; set; } = "";

        [Name("Status")]
        public string Status { get; set; } = "";

        [Name("FoodItems")]
        public string FoodItems { get; set; } = "";

        [Name("Latitude")]
        [JsonIgnore]
        public double Latitude { get; set; }

        [Name("Longitude")]
        [JsonIgnore]
        public double Longitude { get; set; }
    }
}
