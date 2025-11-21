using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.LocalArea
{
    [ExcludeFromCodeCoverage]
    public class Category
    {
        public string Title { get; set; }
        public IEnumerable<SubCategory> Subcategories { get; set; }
    }
}