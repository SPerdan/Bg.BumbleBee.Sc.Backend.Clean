using BG.Feature.PageContent.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.PageContent.Services
{
    public class SimpleContentCardsService : ISimpleContentCardsService
    {
        public IEnumerable<SimpleContentCardModel> GetSimpleContentCards()
        {
            var CardsList = new List<SimpleContentCardModel>();

            try
            {
                var ContentCardsContainer = ItemExtensions.GetMultilistItems(RenderingContext.CurrentOrNull.Rendering.Item, Templates.SimpleContentCardList.Fields.SimpleContentCards);

                ContentCardsContainer?.ToList().ForEach(item => CardsList.Add(new SimpleContentCardModel()
                {
                    Item = item,
                    Alignment = RenderingParametersHelper.GetValue(Foundation.BaseTemplates.Templates.Alignment.Fields.Alignment_FieldName),
                    Text = item[Templates.SimpleContentCard.Fields.Text],
                    Title = item[Templates.SimpleContentCard.Fields.Title]
                }));

                return CardsList;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return CardsList;
        }

        public SimpleContentCardModel GetSimpleContentCard()
        {
            try
            {               
                var dataSourceItem = ItemExtensions.GetRenderingDataSourceItem();

                if (dataSourceItem == null)
                {
                    return null;
                }

                SimpleContentCardModel simpleContentCard = new SimpleContentCardModel();
                simpleContentCard.Item = dataSourceItem;
                simpleContentCard.Alignment = RenderingParametersHelper.GetValue(BG.Foundation.BaseTemplates.Templates.Alignment.Fields.Alignment_FieldName);
                simpleContentCard.Title = simpleContentCard.Item[Templates.SimpleContentCard.Fields.Title];
                simpleContentCard.Text = simpleContentCard.Item[Templates.SimpleContentCard.Fields.Text];

                return simpleContentCard;

            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }
    }
}