using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.BumbleBeeScSettings.Models.SearchHistory
{
    [ExcludeFromCodeCoverage]
    public class SearchHistoryParams
    {
        public int Id { get; set; }
        public string SearchDate { get; set; }
        public string SearchPrice { get; set; }
        public string SearchPropertyType { get; set; }
        public string SearchBedrooms { get; set; }
        public string SearchLocation { get; set; }
        public decimal SearchLongitude { get; set; }
        public decimal SearchLatitude { get; set; }
        public string SearchBoundaryEntityType { get; set; }
    }
}