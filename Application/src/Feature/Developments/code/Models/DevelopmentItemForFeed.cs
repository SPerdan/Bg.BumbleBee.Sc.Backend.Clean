using BG.Feature.Developments.Models.PropertiesSearch;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentItemForFeed
    {
        public string BrandName { get; set; }
        public string ShortDescription { get; set; }
        public string LeftSideDescription { get; set; }
        public string MarketingEmail { get; set; }
        public string CallDescription { get; set; }
        public PriceRange PriceRange { get; set; }
    }
}