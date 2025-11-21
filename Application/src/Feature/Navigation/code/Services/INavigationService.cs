using BG.Feature.Navigation.Models;
using System.Collections.Generic;

namespace BG.Feature.Navigation.Services
{
    public interface INavigationService
    {
        IEnumerable<TopNavigationElementModel> GetPrimaryMenu();
        IEnumerable<BreadcrumbsModel> MapBreadcrumbItems();
        TopNavigationIconModel GetIconItem();
        TopNavigationProfileIconModel GetMyHomeIconItem();
    }
}
