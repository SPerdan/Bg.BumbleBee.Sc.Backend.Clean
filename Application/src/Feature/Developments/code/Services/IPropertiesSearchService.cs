using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface IPropertiesSearchService
    {
        IEnumerable<PropertyItem> SearchProperties(IPropertiesQuery query);
        IEnumerable<PropertyItem> SearchProperties(IPropertiesQuery query, out int count);
        IEnumerable<PropertyTradingStandardsInformation> GetPropertyTradingStandardsInformation(IPropertyTradingStandardsQuery query);
    }
}
