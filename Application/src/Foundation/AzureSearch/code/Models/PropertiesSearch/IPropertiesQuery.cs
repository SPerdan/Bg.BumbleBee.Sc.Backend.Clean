using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.Data;
using Sitecore.Globalization;
using System.Collections.Generic;

namespace BG.Foundation.AzureSearch.Models.PropertiesSearch
{
    public interface IPropertiesQuery : IQuery
    {
        ID ItemId { get; set; }
        string SiteCode { get; set; }
        string PlotCode { get; set; }
        ID DevelopmentId { get; set; }
        Language Language { get; set; }
        bool UseFallBackItem { get; set; }
        List<KeyValuePair<string, string>> PropertySiteCodesPlotCodes { get; set; }
    }
}