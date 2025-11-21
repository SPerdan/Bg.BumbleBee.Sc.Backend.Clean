using BG.Feature.Navigation.Models;
using Sitecore.Data;

namespace BG.Feature.Navigation.Services
{
    public interface IPropertySubMenuService
    {
        PropertySubMenuNavigationModel GetPropertyMenuModel(string developmentId, ID propertyId);
    }
}
