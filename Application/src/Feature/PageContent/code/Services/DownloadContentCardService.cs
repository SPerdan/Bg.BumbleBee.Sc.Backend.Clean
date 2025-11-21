using BG.Feature.PageContent.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using System.Linq;

namespace BG.Feature.PageContent.Services
{
    public class DownloadContentCardService : IDownloadContentCardService
    {
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public DownloadContentCardService(IDictionaryExtensions dictionaryExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;
        }

        public DownloadContentCard GetDownloadCardsData()
        {
            var model = new DownloadContentCard();

            if (ItemExtensions.IsMyHomePlusItem(Context.Item))
            {
                var brochures = Context.Item[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.BrochureArticles];
                if (!string.IsNullOrWhiteSpace(brochures))
                {
                    var selectedCards = brochures.Split('|');
                    if (selectedCards.Any())
                    {
                        model.DownloadCards = selectedCards.Select(id => ItemExtensions.GetItemById(new ID(id))).Where(id => id != null).ToList();
                    }
                }
            }

            var datasourceSelected = ItemExtensions.GetRenderingDatasourceField();
            model.CardItem = ItemExtensions.GetRenderingDataSourceItem();

            if (model.CardItem != null)
            {
                LinkField cardItemData = model.CardItem.Fields[Templates.DownloadContentCard.Fields.MediaLink];
                if (cardItemData != null && cardItemData.LinkType == "internal")
                {
                    model.interactiveItem = ItemExtensions.GetItemById(new ID(cardItemData.TargetID.Guid));
                    model.interactiveTitle = cardItemData.Title;
                }
            }

            if (string.IsNullOrEmpty(datasourceSelected))
            {
                model.EmptyComponentMessage = _dictionaryExtensions.Dictionary("/EmptyComponentWithoutSelection", "Oops! This component seems to be empty.");
            }

            return model;
        }
    }
}