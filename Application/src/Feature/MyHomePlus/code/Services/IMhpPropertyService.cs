using Sitecore.Data.Items;

namespace BG.Feature.MyHomePlus.Services
{
    public interface IMhpPropertyService
    {
        string GetPropertyBrowserName(Item propertyItem, string defaultBrowserTitle);
    }
}