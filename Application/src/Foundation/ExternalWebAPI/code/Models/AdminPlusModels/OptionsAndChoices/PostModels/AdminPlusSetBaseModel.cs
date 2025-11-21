using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices.PostModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusSetBaseModel 
    {
        public string UserEmail { get; set; }
        public string Language { get; set; }
        public string SiteCode { get; set; }
        public string PlotCode { get; set; }
        public string SetTypeCode { get; set; }
        public int IsConfirmed { get; set; }
        public int SubmittedByCustomer { get; set; }
        public int CategoryId { get; set; }
        public int OptionId { get; set; }
    }
}