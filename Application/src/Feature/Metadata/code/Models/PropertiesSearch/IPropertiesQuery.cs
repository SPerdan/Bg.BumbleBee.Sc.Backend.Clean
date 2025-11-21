using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.Data;
using System.Collections.Generic;

namespace BG.Feature.Metadata.Models.PropertiesSearch
{
    public interface IPropertiesQuery : IQuery
    {
        ID ItemId { get; set; }
        IEnumerable<string> PropertiesIds { get; set; }
    }
}