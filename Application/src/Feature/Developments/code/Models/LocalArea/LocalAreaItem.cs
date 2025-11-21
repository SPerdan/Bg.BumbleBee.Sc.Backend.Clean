using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.LocalArea
{
    [ExcludeFromCodeCoverage]
    public class LocalAreaItem
    {
        public DevelopmentLocalArea Development { get; set; }
        public IEnumerable<Category> Categories { get; set; }
        public LocalAreaConfig Configuration { get; set; }
    }
}