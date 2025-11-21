using Sitecore.Data;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Metadata.Models.PropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class PropertiesQuery : IPropertiesQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public int Page { get; set; }
        public ID ItemId { get; set; }
        public IEnumerable<string> PropertiesIds { get; set; }

        public PropertiesQuery()
        {
            ItemId = ID.Null;
            PropertiesIds = new List<string>();
        }
    }
}