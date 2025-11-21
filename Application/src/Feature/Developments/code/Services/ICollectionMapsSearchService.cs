using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.CollectionMapsSearch;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface ICollectionMapsSearchService
    {
        IEnumerable<CollectionMapItem> SearchCollectionMapsService(ICollectionMapsQuery query);
        IEnumerable<CollectionMapItem> SearchCollectionMapsService(ICollectionMapsQuery query, out int count);
    }
}