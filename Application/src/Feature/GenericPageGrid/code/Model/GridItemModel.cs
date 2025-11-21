using BG.Foundation.Common.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GenericPageGrid.Model
{
    [ExcludeFromCodeCoverage]
    public class GridItemModel : PaginationModel
    {
        [JsonProperty("gridItems")]
        public IEnumerable<GenericPageGridItem> GenericPageGridItems { get; set; }
    }
}