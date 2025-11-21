using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    public class BoardOfDirectors
    {
        [ExcludeFromCodeCoverage]
        public IEnumerable<Item> BoardOfDirectorsItems { get; set; }
        public string ColumnCount { get; set; }
    }
}