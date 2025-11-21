using BG.Feature.PageContent.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using Sitecore;

namespace BG.Feature.PageContent.Services
{
    public class StraplineService : IStraplineService
    {
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public StraplineService(IDictionaryExtensions dictionaryExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;
        }

        public Strapline GetStraplineData()
        {
            var model = new Strapline();
            var emptyComponentMessage = _dictionaryExtensions.Dictionary("/EmptyComponentWithoutSelection",
                "Oops! This component seems to be empty.");
            if (ItemExtensions.IsMyHomePlusItem(Context.Item))
            {
                var dataSourceItem = ItemExtensions.GetRenderingDataSourceItem();
                if (dataSourceItem == null)
                {
                    return model;
                }

                model.Title = dataSourceItem[Foundation.BaseTemplates.Templates.Strapline.Fields.Title];
                model.Text = dataSourceItem[Foundation.BaseTemplates.Templates.Strapline.Fields.Text];

                if (string.IsNullOrWhiteSpace(model.Title) && string.IsNullOrWhiteSpace(model.Text))
                {
                    model.EmptyComponentMessage = emptyComponentMessage;
                }
            }
            else
            {
                Context.Item.TryGetFieldValue(Foundation.BaseTemplates.Templates.Strapline.Fields.Title, out var strapLineTitle);
                model.Title = strapLineTitle;

                if (string.IsNullOrWhiteSpace(strapLineTitle))
                {
                    var dataSourceItem = ItemExtensions.GetRenderingDataSourceItem();

                    model.Title = dataSourceItem != null ? dataSourceItem[Foundation.BaseTemplates.Templates.Strapline.Fields.Title] : string.Empty;
                }

                if (string.IsNullOrWhiteSpace(model.Title))
                {
                    model.EmptyComponentMessage = emptyComponentMessage;
                }
            }

            return model;
        }
    }
}