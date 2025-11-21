using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.ApiModels
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentApiModel
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string BrandDivision { get; set; }
        public string Logo { get; set; }
        public string Image { get; set; }
        public string ConstructionProgressPageUrl { get; set; }
        public string UpgradesPageUrl { get; set; }
        public string OptionsAndChoicesPageUrl { get; set; }
        public string PrimaryColor { get; set; }
        public string SecondaryColor { get; set; }
        public string TertiaryColor { get; set; }
        public string PropertyTableLinkColor { get; set; }
        public string OptionsAndChoicesPreviewPageUrl { get; set; }
        public string UpgradesPreviewPageUrl { get; set; }
        public string BuyingGuidePreviewPageUrl { get; set; }
        public string LivingGuidePreviewPageUrl { get; set; }
    }
}