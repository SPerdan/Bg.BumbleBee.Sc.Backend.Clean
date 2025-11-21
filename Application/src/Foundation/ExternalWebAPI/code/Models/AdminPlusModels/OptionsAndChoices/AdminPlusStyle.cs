using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusStyle : AdminPlusOptionsBase
    {
        public AdminPlusStyle()
        {
            Categories = new List<AdminPlusCategory>();
        }
        public bool Selected { get; set; }
        public List<AdminPlusCategory> Categories { get; set; }
    }
}