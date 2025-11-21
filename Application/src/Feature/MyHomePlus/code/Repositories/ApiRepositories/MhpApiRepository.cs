using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using System.Linq;
using System.Web;

namespace BG.Feature.MyHomePlus.Repositories.ApiRepositories
{
    public class MhpApiRepository : BaseSitecoreRepository, IMhpApiRepository
    {
        public string GetBrandNameFromField(Field field)
        {
            ReferenceField fld = field;
            var brandItem = fld.TargetItem;
            if (brandItem == null)
            {
                return string.Empty;
            }

            return brandItem[Templates.DevelopmentBrand.Fields.Name];
        }

        public string ComposeExternalUrl(string relativeUrl)
        {
            if (string.IsNullOrEmpty(relativeUrl))
            {
                return string.Empty;
            }
            var domain = ItemExtensions.GetDomainUrlFromRoot();
            if (!string.IsNullOrEmpty(domain))
            {
                return domain + relativeUrl;
            }
            domain = HttpContext.Current.Request.Url.Host;
            var url = Constants.HttpProtocol.Secured + domain + relativeUrl;
            return url;
        }

        public string ComposeExternalAuthoringUrl(string relativeUrl)
        {
            if (string.IsNullOrEmpty(relativeUrl))
            {
                return string.Empty;
            }
            var domain = HttpContext.Current.Request.Url.Host;
            return Constants.HttpProtocol.Secured + domain + relativeUrl;
        }

        public Item GetDevelopmentByPropertyId(string propertyId)
        {
            var propertyItem = Sitecore.Context.Database.GetItem(new ID(propertyId));
            var developmentItem = propertyItem?.Axes.GetAncestors()
                .FirstOrDefault(x => x.TemplateID.Equals(Templates.Pages.MyHomePlusDevelopmentPage.ID));
            return developmentItem;
        }
    }
}
