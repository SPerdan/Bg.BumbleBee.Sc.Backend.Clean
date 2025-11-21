using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class RelatedDevelopments
    {
        public Item DataSourceItem { get; set; }

        public IEnumerable<DevelopmentBaseData> Developments { get; set; }
    }
}