using Sitecore.Data;
using Sitecore.Globalization;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Models.PropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class PropertiesQuery : IPropertiesQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public int Page { get; set; }
        public ID ItemId { get; set; }
        public string SiteCode { get; set; }
        public string PlotCode { get; set; }
        public ID DevelopmentId { get; set; }
        public Language Language { get; set; }
        public bool UseFallBackItem { get; set; }
        public List<KeyValuePair<string, string>> PropertySiteCodesPlotCodes { get; set; }
    }
}