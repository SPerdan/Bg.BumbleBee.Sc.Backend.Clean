using BG.Foundation.BumbleBeeScSettings.Repositories;
using Sitecore.Data.Items;

namespace BG.Feature.MyHomePlus.Repositories.ApiRepositories
{
    public interface IMhpApiRepository : IBaseSitecoreRepository
    {
        string GetBrandNameFromField(Sitecore.Data.Fields.Field field);
        string ComposeExternalUrl(string relativeUrl);
        string ComposeExternalAuthoringUrl(string relativeUrl);
        Item GetDevelopmentByPropertyId(string propertyId);
    }
}