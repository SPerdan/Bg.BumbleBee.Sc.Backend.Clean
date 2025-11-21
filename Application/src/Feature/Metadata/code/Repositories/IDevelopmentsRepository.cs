using BG.Foundation.BumbleBeeScSettings.Repositories;
using Sitecore.Data;

namespace BG.Feature.Metadata.Repositories
{
    public interface IDevelopmentsRepository : IBaseSitecoreRepository
    {
        string GetPropertyDescription(ID pageId);
    }
}
