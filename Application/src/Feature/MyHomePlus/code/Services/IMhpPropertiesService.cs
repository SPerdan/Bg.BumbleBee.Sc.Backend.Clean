using BG.Feature.MyHomePlus.Models.Properties;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using Sitecore.Data;
using System.Collections.Generic;

namespace BG.Feature.MyHomePlus.Services
{
    public interface IMhpPropertiesService
    {
        ITableData<PropertyData> GetPropertiesTableData(ID developmentId, int noOfItemsPerPage, IPropertiesQuery query,
            IEnumerable<UserProperty> userProperties);
    }
}
