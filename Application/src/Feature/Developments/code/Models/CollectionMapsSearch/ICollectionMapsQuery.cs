using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore.Data;
using System.Collections.Generic;
using System;

namespace BG.Feature.Developments.Models.CollectionMapsSearch
{
    public interface ICollectionMapsQuery : IQuery
    {
        string CollectionId { get; set; }
        ID ItemId { get; set; }
    }
}