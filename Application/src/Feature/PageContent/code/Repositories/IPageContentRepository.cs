using BG.Feature.PageContent.Models;
using Sitecore.Data;
using Sitecore.Data.Fields;
using System.Collections.Generic;
using Sitecore.Data.Items;

namespace BG.Feature.PageContent.Repositories
{
    public interface IPageContentRepository
    {
        ImageField GetImageField(ID fieldId);
        IEnumerable<Item> GetGenericNewsArticleItems();
        IEnumerable<GenericNewsArticle> GetGenericNewsArticleItemsDate(IEnumerable<Item> newsArticles, string filterTag);
        IEnumerable<string> GetGenericNewsTags(IEnumerable<Item> newsArticles);
        IEnumerable<TravelTimelineCard> GetTravelTimelineCards(IEnumerable<Item> selectedCardItems);
        IEnumerable<TravelTypeTimePeriod> GetTravelTimelineCardSubItems(IEnumerable<Item> selectedCardSubItems);
    }
}
