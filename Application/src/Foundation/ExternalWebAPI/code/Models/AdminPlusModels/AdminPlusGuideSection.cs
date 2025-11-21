using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using BG.Foundation.ExternalWebAPI.Models.Attributes;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusGuideSection : AdminPlusStatus
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        [AdminPlusUrl]
        public string Image { get; set; }
        [AdminPlusUrl]
        public string Icon { get; set; }
        public List<AdminPlusGuideSubSection> SubSections { get; set; }
        public bool IsActive { get; set; }
    }
}