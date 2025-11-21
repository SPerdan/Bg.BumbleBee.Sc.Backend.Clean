using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class TravelTypeTimePeriod
    {
        public string IconUrl { get; set; }
        public string IconAlt { get; set; }
        public string Time { get; set; }
        public string Period { get; set; }
    }
}