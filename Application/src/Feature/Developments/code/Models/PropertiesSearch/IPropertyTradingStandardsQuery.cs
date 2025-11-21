using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.Data;
using System;
using System.Collections.Generic;

namespace BG.Feature.Developments.Models.PropertiesSearch
{
    public interface IPropertyTradingStandardsQuery : IQuery
    {
        ID ItemId { get; set; }
    }
}