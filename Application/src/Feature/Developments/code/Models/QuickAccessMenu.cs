using Sitecore.Data.Items;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class QuickAccessMenu
    {
        public Item CurrentRenderingItem { get; set; }

        [DisplayName("developmentId")]
        public string DevelopmentId { get; set; }

        [DisplayName("phaseId")]
        public string PhaseId { get; set; }

        [DisplayName("propertyId")]
        public string PropertyId { get; set; }

        public bool IsEntrySaved { get; set; }

        [DisplayName("savedFavoritesUrl")]
        public string SavedFavoritesUrl { get; set; }

        [DisplayName("signInUrl")]
        public string SignInUrl { get; set; }
    }
}