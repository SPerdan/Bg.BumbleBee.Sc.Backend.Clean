using BG.Feature.PageContent.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using Sitecore;
using Sitecore.Data;
using System.Linq;

namespace BG.Feature.PageContent.Services
{
    public class MarketingMediaCardService : IMarketingMediaCardService
    {
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public MarketingMediaCardService(IDictionaryExtensions dictionaryExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;
        }

        public MarketingMediaCard GetMarketingMediaCardsData()
        {
            var model = new MarketingMediaCard();

            if (ItemExtensions.IsMyHomePlusItem(Context.Item) && Context.Item.TemplateID == Templates.MyHomePlusPages.MyHomePlusPropertyPage)
            {
                var interactiveMedia = Context.Item[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.MarketingMediaCards].Trim();

                if (!string.IsNullOrEmpty(interactiveMedia))
                {
                    model = GetValidMarketingMediaCards(ref model, interactiveMedia);
                }
                else
                {
                    model.EmptyComponentMessage = _dictionaryExtensions.Dictionary("/NoMarketingMediaItemsAssociated", "There are no Marketing Media Items associated with this Property.");
                }
            }
            else
            {
                var datasourceSelected = ItemExtensions.GetRenderingDatasourceField();

                if (string.IsNullOrEmpty(datasourceSelected))
                {
                    model.EmptyComponentMessage = _dictionaryExtensions.Dictionary("/EmptyComponentWithoutSelection", "Oops! This component seems to be empty.");
                }
                else
                {
                    model.MarketingMediaItem = ItemExtensions.GetRenderingDataSourceItem();
                    var linkValue = model.MarketingMediaItem.Fields[Templates.MarketingMediaCard.Fields.Link].Value;

                    if (!Context.PageMode.IsExperienceEditor && string.IsNullOrEmpty(linkValue))
                    {
                        model.MarketingMediaItem = null;
                    }
                }
            }

            return model;
        }

        private MarketingMediaCard GetValidMarketingMediaCards(ref MarketingMediaCard model, string interactiveMedia)
        {
            var results = interactiveMedia
                                                .Split('|')
                                                .Select(id => ItemExtensions.GetItemById(new ID(id)))
                                                .Where(id => id != null)
                                                .ToList();

            model.MarketingMediaItems = results;

            if (!Context.PageMode.IsExperienceEditor)
            {
                var filteredResults = results
                                                    .Where(id => !string.IsNullOrWhiteSpace(id.Fields[Templates.MarketingMediaCard.Fields.Link].Value.Trim()))
                                                    .ToList();

                if (filteredResults.Any())
                {
                    model.MarketingMediaItems = filteredResults;
                }
            }

            return model;
        }
    }
}