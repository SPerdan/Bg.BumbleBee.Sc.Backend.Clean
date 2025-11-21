using BG.Foundation.BumbleBeeScSettings.Models;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentItem
    {
        public string Name { get; set; }

        public string Address { get; set; }

        public string Status { get; set; }

        public Image HomeIcon { get; set; }

        public string PropertyTypes { get; set; }

        public Image CurrencyIcon { get; set; }

        public string PriceRange { get; set; }

        public string ShortDescription { get; set; }

        public CallTracking CallTracking { get; set; }

        public string ViewPropertiesButtonLabel { get; set; }

        public Button ViewDevelopmentButton { get; set; }

        public Button ContactUsButton { get; set; }

        public Image PreviewImage { get; set; }

        public DevelopmentBrand Brand { get; set; }
    }
}