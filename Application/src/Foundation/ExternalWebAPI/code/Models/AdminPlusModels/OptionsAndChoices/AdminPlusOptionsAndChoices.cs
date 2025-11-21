using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusOptionsAndChoices : AdminPlusStatus
    {
        public AdminPlusOptionsAndChoices()
        {
            Styles = new List<AdminPlusStyle>();
            Categories = new List<AdminPlusCategory>();
        }
        public int Id { get; set; }
        public int Status { get; set; }
        public string SelectedStyleset { get; set; }
        public List<AdminPlusStyle> Styles { get; set; }
        public List<AdminPlusCategory> Categories { get; set; }
    }
}