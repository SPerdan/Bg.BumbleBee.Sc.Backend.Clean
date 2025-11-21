using BG.Foundation.AzureSearch.Models.ApiModels;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using System.Collections.Generic;

namespace BG.Feature.MyHomePlus.Services.ApiServices
{
    public interface IMhpApiPropertiesService
    {
        IEnumerable<PropertyApiItem> GetProperties(IPropertiesQuery query, out int hits);
        ExtendedPropertyApiModel GetProperty(IPropertiesQuery query);
    }
}
