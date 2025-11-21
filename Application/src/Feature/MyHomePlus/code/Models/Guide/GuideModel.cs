using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Guide
{
    [ExcludeFromCodeCoverage]
    public class GuideModel : AdminPlusStatus
    {
        public Item Item { get; set; }
        public string Title { get; set; }
        public Image Image { get; set; }
        public List<AdminPlusGuideSection> GuideSections { get; set; }
        public string SiteCode { get; set; }
        public string PlotCode { get; set; }
        public string DownloadImage { get; set; }
        public string DownloadLink { get; set; }
        public string DownloadSize { get; set; }
        public string DownloadTooltip { get; set; }
        public string SubSectionsHeadingLabel { get; set; }
        public string DownloadSectionHeadingLabel { get; set; }
        public string SectionEndpoint { get; set; }
        public string SubSectionEndpoint { get; set; }
        public bool DownloadAvailable => !string.IsNullOrEmpty(DownloadLink) && !string.IsNullOrEmpty(DownloadSize) && !string.IsNullOrEmpty(DownloadImage);
        public string SubSectionNavigationCss { get; set; }
    }
}