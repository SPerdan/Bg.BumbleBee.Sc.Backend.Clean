using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices.PostModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusSetStyle : AdminPlusSetBaseModel
    {
        public int StyleSetId { get; set; }
        public int StyleId { get; set; }
    }
}