using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome.Models.SavedSearchesAndSearchHistory
{
    [ExcludeFromCodeCoverage]
    public class BingData
    {
        public BingData(decimal latitude, decimal longitude, string boundaryEntityType)
        {
            Latitude = latitude;
            Longitude = longitude;
            BoundaryEntityType = boundaryEntityType;
        }

        public decimal Latitude { get; }

        public decimal Longitude { get; }

        public string BoundaryEntityType { get; }
    }
}