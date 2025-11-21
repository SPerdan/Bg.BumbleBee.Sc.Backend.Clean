using BG.Foundation.Dictionary.Helpers;
using Sitecore.Data.Items;
using System.Linq;

namespace BG.Feature.MyHomePlus.Services
{
    public class MhpPropertyService : IMhpPropertyService
    {
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public MhpPropertyService(IDictionaryExtensions dictionaryExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;
        }

        public string GetPropertyBrowserName(Item propertyItem, string defaultBrowserTitle)
        {
            if (propertyItem == null || propertyItem.TemplateID !=  Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
            {
                return defaultBrowserTitle;
            }

            var propertyLabel = _dictionaryExtensions.Dictionary("/MyHomePlusProperty/Property", "Property");
            var marketingNumber = propertyItem[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.MarketingNumber];
            var developmentItem = propertyItem.Axes.GetAncestors()
                .FirstOrDefault(x => x.TemplateID == Templates.Pages.MyHomePlusDevelopmentPage.ID);
            var developmentPageTitle = developmentItem?[Templates.Pages.MyHomePlusDevelopmentPage.Fields.PageTitle];
            
            return string.IsNullOrWhiteSpace(developmentPageTitle) ? $"{propertyLabel} {marketingNumber}" : $"{propertyLabel} {marketingNumber}, {developmentPageTitle}";
        }
    }
}