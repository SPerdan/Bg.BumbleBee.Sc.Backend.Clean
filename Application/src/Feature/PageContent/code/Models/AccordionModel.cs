using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class AccordionModel
    {
        public IEnumerable<Item> Tabs { get; set; }
        public bool IsFirstTabActive { get; set; }
    }
}