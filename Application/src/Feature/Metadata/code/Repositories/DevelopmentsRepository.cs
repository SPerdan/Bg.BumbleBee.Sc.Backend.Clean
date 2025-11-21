using BG.Foundation.BumbleBeeScSettings.Repositories;
using Sitecore.Data;

namespace BG.Feature.Metadata.Repositories
{
    public class DevelopmentsRepository : BaseSitecoreRepository, IDevelopmentsRepository
    {
        public string GetPropertyDescription(ID pageId)
        {
            var page = GetItem(pageId);
            if (page == null)
            {
                return string.Empty;
            }
            return page.Fields[Templates.Pages.DevelopmentPage.Fields.PageTitle]?.Value;
        }
    }
}