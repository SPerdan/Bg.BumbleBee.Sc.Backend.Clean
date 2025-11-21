using BG.Feature.Navigation.Models;
using Sitecore.Data.Items;

namespace BG.Feature.Navigation.Services
{
    public interface ICommercialUnitsSubmenuService
    {
        CommercialUnitsSubmenuModel GetSubmenu(Item currentPage);
    }
}
