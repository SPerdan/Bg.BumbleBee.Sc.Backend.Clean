using BG.Feature.MyHomePlus.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using System.Collections.Generic;
using System.Linq;
using Sitecore;

namespace BG.Feature.MyHomePlus.Services
{
    public class MhpDevelopmentAndPropertyDescriptionService : IMhpDevelopmentAndPropertyDescriptionService
    {
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public MhpDevelopmentAndPropertyDescriptionService(IDictionaryExtensions dictionaryExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;
        }

        public DevelopmentAndPropertyDescription GetDevelopmentAndPropertyDescriptionFields()
        {
            var descriptionModel = new DevelopmentAndPropertyDescription()
            {
                CurrentItem = Context.Item,
                Address = Context.Item[Templates.Pages.MyHomePlusDevelopmentPage.Fields.Address.ToString()],
                Description = Context.Item[Foundation.BaseTemplates.Templates.Base.RichText.ToString()],
                Title = Context.Item[Foundation.BaseTemplates.Templates.Base.PageTitle.ToString()],
            };

            var isPropertyPage = ItemExtensions.IsOfTemplate(Context.Item, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage);

            if (isPropertyPage)
            {
                descriptionModel.AncestorItem = ItemExtensions.GetAncestorItem(Context.Item, Templates.Pages.MyHomePlusDevelopmentPage.ID);
                descriptionModel.Address = descriptionModel.AncestorItem.Fields[Templates.Pages.MyHomePlusDevelopmentPage.Fields.Address.ToString()].Value;
                descriptionModel.Title = $"{_dictionaryExtensions.Dictionary("/Property", "Property")} {Context.Item[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.MarketingNumber.ToString()]}, {descriptionModel.AncestorItem.Fields[Foundation.BaseTemplates.Templates.Base.PageTitle.ToString()].Value}";
            }

            return descriptionModel;
        }
    }
}