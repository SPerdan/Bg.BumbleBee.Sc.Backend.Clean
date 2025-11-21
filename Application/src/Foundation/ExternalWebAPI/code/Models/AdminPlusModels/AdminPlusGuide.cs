using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using BG.Foundation.ExternalWebAPI.Models.Attributes;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusGuide : AdminPlusStatus
    {
        public string Id { get; set; }
        public string Title { get; set; }
        [AdminPlusUrl]
        public string DownloadLink { get; set; }
        [AdminPlusUrl]
        public string DownloadImage { get; set; }
        public string DownloadSize { get; set; }
        public List<AdminPlusGuideSection> Sections { get; set; }
    }
}