using BG.Foundation.AzureSearch.Models.ApiModels;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.ApiModels
{
    [ExcludeFromCodeCoverage]
    public class PropertiesApiResultModel
    {
        public IEnumerable<PropertyApiItem> Properties { get; set; }

        public int TotalResults { get; set; }
    }
}