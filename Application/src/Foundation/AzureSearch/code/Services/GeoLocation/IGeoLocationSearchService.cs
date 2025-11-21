using BG.Foundation.AzureSearch.Models.GeoLocation;
using Sitecore.Data;
using System.Collections.Generic;

namespace BG.Foundation.AzureSearch.Services.GeoLocation
{
    public interface IGeoLocationSearchService
    {
        IEnumerable<T> GetComputedByCoordinate<T>(LocationCoordinates coordinate, double settingsSearchRadius, ID developmentId, string currentLanguage) where T : GeoLocationSearchResultItem;

        List<GeoLocationSearchResultItem> GetSpatialResultsByDistance(LocationCoordinates coordinate, double searchRadius, ID developmentId, string currentLanguage);
    }
}
