using BG.Foundation.BumbleBeeScSettings.Models;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class CommercialUnitItem
    {
        public string Name { get; set; }

        public string Address { get; set; }

        public Image HomeIcon { get; set; }

        public string CommercialUnitsTypes { get; set; }

        public string ShortDescription { get; set; }

        public Button ViewCommercialUnitsButton { get; set; }

        public Button ContactUsButton { get; set; }

        public Image PreviewImage { get; set; }

        public DevelopmentBrand Brand { get; set; }
    }
}