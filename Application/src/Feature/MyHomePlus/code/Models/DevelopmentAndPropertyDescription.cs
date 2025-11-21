using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentAndPropertyDescription
    {
        public Item CurrentItem { get; set; }
        public Item AncestorItem { get; set; }
        public string Address { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}