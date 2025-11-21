using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Navigation.Models
{
    [ExcludeFromCodeCoverage]
    public class CommercialUnitsSubmenuModel
    {
        public IEnumerable<ID> MenuItemList { get; set; }
        public Item SubmenuDataSource { get; set; }
    }
}