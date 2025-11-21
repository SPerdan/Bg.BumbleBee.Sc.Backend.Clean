using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusOption : AdminPlusOptionsBase
    {
        public AdminPlusOption()
        {
            Features = new List<AdminPlusFeature>();
        }
        public string Description { get; set; }
        public string Text { get; set; }
        public string Image { get; set; }
        public bool Selected { get; set; }
        public List<AdminPlusFeature> Features { get; set; }
    }
}