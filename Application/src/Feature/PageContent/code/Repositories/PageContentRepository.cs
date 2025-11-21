using BG.Feature.PageContent.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Links;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.PageContent.Repositories
{

    public class PageContentRepository : IPageContentRepository
    {
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public PageContentRepository(IDictionaryExtensions dictionaryExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;
        }

        public ImageField GetImageField(ID fieldId)
        {
            try
            {
                return RenderingContext.CurrentOrNull.Rendering.Item?.Fields[fieldId];
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

        public IEnumerable<Item> GetGenericNewsArticleItems()
        {
            var homePage = ItemExtensions.GetHomeItemByPath();

            var genericNewsPageItems = homePage.GetChildren().Where(item => item.TemplateID == Templates.GenericNews.GenericNewsPage.ID).ToList();

            var genericNewsArticleItems = new List<Item>();
            foreach (var genericNewsPageItem in genericNewsPageItems)
            {
                genericNewsArticleItems.AddRange(genericNewsPageItem.GetChildren().Where(item => item.TemplateID == Templates.GenericNews.GenericNewsArticle.ID
                                                                                       && item[Templates.GenericNews.GenericNewsArticle.Fields.TypeOfCategory] != string.Empty));
            }

            return genericNewsArticleItems;
        }

        public IEnumerable<GenericNewsArticle> GetGenericNewsArticleItemsDate(IEnumerable<Item> newsArticles, string filterTag)
        {
            newsArticles = GetGenericNewsItemsByFilterTag(newsArticles, filterTag);

            if (newsArticles == null)
            {
                return new List<GenericNewsArticle>();
            }

            var genericNewsArticleList = new List<GenericNewsArticle>();

            foreach (var article in newsArticles)
            {
                genericNewsArticleList.Add(GetGenericNewsArticle(article));
            }

            return genericNewsArticleList.OrderByDescending(x => x.DateTime);
        }

        public IEnumerable<string> GetGenericNewsTags(IEnumerable<Item> newsArticles)
        {
            var categories = new List<string>
            {
                 _dictionaryExtensions.Dictionary("/FirstTabGenericNews", "All")
            };

            var categoriesFromSitecore = ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.GenericNews.Filters.CategoryPath))
                .GetChildren().ToList();

            var typeOfCategories = newsArticles.Select(x => x[Templates.GenericNews.GenericNewsArticle.Fields.TypeOfCategory]).Distinct();

            categories.AddRange(categoriesFromSitecore.Where(x => typeOfCategories.Any(y => y == x.ID.ToString()))
                .Select(z => z[Templates.GenericNews.Categories.Fields.Value]));

            return categories;
        }

        private GenericNewsArticle GetGenericNewsArticle(Item article)
        {
            var itemDateTime = article.GetItemDate(Templates.GenericNews.GenericNewsArticle.Fields.Date,
                    Foundation.BumbleBeeScSettings.Templates.SitecoreStatistics.Fields.Updated);
            var title = article[Templates.Page.Fields.PageTitle];

            return new GenericNewsArticle()
            {
                Date = itemDateTime.ToString(DatetimeHelper.GetLongSuffixedDateFormat(itemDateTime)),
                Image = MediaItemHelper.GetImageData(article, Templates.GenericNews.GenericNewsArticle.Fields.Image),
                Title = title,
                ShortDescription = article[Templates.GenericNews.GenericNewsArticle.Fields.ShortDescription],
                Button = new ViewButton()
                {
                    Name = _dictionaryExtensions.Dictionary("/ViewGenericNews", "Read More"),
                    Url = LinkManager.GetItemUrl(article),
                    Tooltip = $"{_dictionaryExtensions.Dictionary("/ReadMoreAbout", "Read more about")} {title}"
                },
                DateTime = itemDateTime
            };
        }

        private IEnumerable<Item> GetGenericNewsItemsByFilterTag(IEnumerable<Item> articles, string filterTag)
        {
            var firstTabValue = _dictionaryExtensions.Dictionary("/FirstTabGenericNews", "All");

            if (string.Equals(filterTag, firstTabValue, StringComparison.CurrentCultureIgnoreCase))
            {
                return articles;
            }

            var genericNews = new List<Item>();

            var category = ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.GenericNews.Filters.CategoryPath))
                .GetChildren().FirstOrDefault(x => x[Templates.GenericNews.Categories.Fields.Value].ToLower()
                    .Equals(filterTag.ToLower()));

            if (category != null)
            {
                genericNews.AddRange(articles.Where(x =>
                    x[Templates.GenericNews.GenericNewsArticle.Fields.TypeOfCategory] == category.ID.ToString()));
            }

            return genericNews;
        }

        public IEnumerable<TravelTimelineCard> GetTravelTimelineCards(IEnumerable<Item> selectedCardItems)
        {
            var TravelTimelineCards = new List<TravelTimelineCard>();

            try
            {
                string measure;
                ID id;
                foreach (var CardItem in selectedCardItems)
                {
                    if (Guid.TryParse(CardItem.Fields[Templates.TravelTimelineCard.Fields.Measure]?.Value.ToString(), out var guid))
                    {
                        id = new ID(guid.ToString());
                    }
                    else
                    {
                        id = GetTravelTimeLineDistanceId(CardItem.Fields[Templates.TravelTimelineCard.Fields.Distance]?.Value);                        
                    }

                    measure = ItemExtensions.GetItemById(id).Fields[Templates.TravelTimelineCard.Fields.Text]?.Value;

                    var TravelTimelineCard = new TravelTimelineCard
                    {
                        LandmarkTitle = CardItem.Fields[Templates.TravelTimelineCard.Fields.LandmarkTitle]?.Value,
                        Distance = CardItem.Fields[Templates.TravelTimelineCard.Fields.Distance]?.Value,
                        Measure = measure,
                        ListTravelMethodsTimes = GetTravelTimelineCardSubItems(
                                                                    ItemExtensions.GetMultilistItems(
                                                                        CardItem,
                                                                        Templates.TravelTimelineCard.Fields.ListTravelTypesMethodsTimes
                                                                    )
                                                                )
                    };

                    TravelTimelineCards.Add(TravelTimelineCard);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return TravelTimelineCards;
        }

        public virtual IEnumerable<TravelTypeTimePeriod> GetTravelTimelineCardSubItems(IEnumerable<Item> selectedCardSubItems)
        {
            var CardSubItems = new List<TravelTypeTimePeriod>();

            try
            {
                foreach (var CardSubItemFields in selectedCardSubItems.Select(CardSubItem => CardSubItem.Fields))
                {
                    if (ID.TryParse(CardSubItemFields[Templates.TravelTypeTimePeriod.Fields.IconType]?.Value, out var iconImageId) &&
                        ID.TryParse(CardSubItemFields[Templates.TravelTypeTimePeriod.Fields.Period]?.Value, out var periodId))
                    {
                        var CardIconData = GetImageData(
                                                ItemExtensions.GetItemById(iconImageId),
                                                Templates.TravelTypeTimePeriod.Fields.IconImage
                                            );

                        var CardTypeTimeSubItem = new TravelTypeTimePeriod
                        {
                            IconUrl = CardIconData.Path,
                            IconAlt = CardIconData.Alt,
                            Time = CardSubItemFields[Templates.TravelTypeTimePeriod.Fields.Time]?.Value,
                            Period = ItemExtensions.GetItemById(periodId).Fields[Templates.TravelTypeTimePeriod.Fields.Text]?.Value
                        };

                        CardSubItems.Add(CardTypeTimeSubItem);
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return CardSubItems;
        }

        public virtual Image GetImageData(Item item, ID fieldId)
        {
            return MediaItemHelper.GetImageData(item, fieldId);
        }

        #region Private Methods

        private ID GetTravelTimeLineDistanceId(string distance)
        {
            return distance == "1" ? Templates.TravelTimelineData.TravelDistances.Fields.Mile : Templates.TravelTimelineData.TravelDistances.Fields.Miles;
        }

        #endregion
    }
}