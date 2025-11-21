using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class OptionsAndChoicesParameters : AdminPlusBaseParameters
    {
        public string SetType { get; set; }
        public int SetId { get; set; }
    }
}