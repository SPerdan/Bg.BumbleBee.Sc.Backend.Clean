using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusCategory : AdminPlusStatus
    {
        public AdminPlusCategory()
        {
            Options = new List<AdminPlusOption>();
        }

        public bool Selected { get; set; }
        public string Image { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public int Id { get; set; }
        public List<AdminPlusOption> Options { get; set; }
        public int Status { get; set; }
        public string SelectedOption { get; set; }
    }
}