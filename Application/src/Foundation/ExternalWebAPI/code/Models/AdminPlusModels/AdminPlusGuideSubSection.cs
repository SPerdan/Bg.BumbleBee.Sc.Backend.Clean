using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusGuideSubSection : AdminPlusStatus
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
    }
}