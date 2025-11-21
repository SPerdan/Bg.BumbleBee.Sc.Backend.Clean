using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Navigation.Models
{
    [ExcludeFromCodeCoverage]
    public class PhaseSubMenuNavigationModel
    {
        public IEnumerable<ID> DevelopmentMenuItemList { get; set; }
        public IEnumerable<ID> MenuItemList { get; set; }
        public Item SubmenuDataSource { get; set; }
        public string PhoneNumber { get; set; }
        public IEnumerable<Item> MobileMenuItemList { get; set; }
        public Item LogoItem { get; set; }
    }
}