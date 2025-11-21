using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GenericPageGrid.Model
{
    [ExcludeFromCodeCoverage]
    public class GenericPageGridResults
    {
        public List<GenericPageGridItem> GenericGridItems { get; set; }
        public int TotalNumberResults { get; set; }
    }
}