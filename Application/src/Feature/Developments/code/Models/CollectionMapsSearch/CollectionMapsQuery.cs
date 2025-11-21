using System;
using System.Collections.Generic;
using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.CollectionMapsSearch
{
    [ExcludeFromCodeCoverage]
    public class CollectionMapsQuery : ICollectionMapsQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public int Page { get; set; }
        public ID ItemId { get; set; }
        public bool Count { get; set; }
        public string CollectionId { get; set; }

        public CollectionMapsQuery()
        {
            ItemId = ID.Null;
            Count = false;
        }
    }
}