using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.CollectionMapsSearch
{
    [ExcludeFromCodeCoverage]
    public class CollectionMapItem
    {
        public string CollectionPropertyMapID { get; set; }
        public string CollectionId { get; set; }
        public string PropertyId { get; set; }
    }
}