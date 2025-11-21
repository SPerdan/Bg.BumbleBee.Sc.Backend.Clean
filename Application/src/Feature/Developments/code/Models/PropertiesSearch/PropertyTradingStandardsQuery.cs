using Sitecore.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.PropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class PropertyTradingStandardsQuery : IPropertyTradingStandardsQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public int Page { get; set; }
        public ID ItemId { get; set; }
    }
}