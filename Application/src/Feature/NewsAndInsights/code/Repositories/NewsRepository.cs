using BG.Feature.NewsAndInsights.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.NewsAndInsights.Repositories
{
    public class NewsRepository : INewsRepository
    {
        private IDictionaryExtensions _dictionaryExtensions { get; }
        private IMediaItemExtensions _mediaItemExtensions { get; }

        public NewsRepository(IDictionaryExtensions dictionaryExtensions, IMediaItemExtensions mediaItemExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;
            _mediaItemExtensions = mediaItemExtensions;
        }

        public NewsItem GetNewsItem(INewsSearchResultItem newsResult)
        {
            var currentItem = newsResult?.GetItem();

            if (currentItem == null) return null;

            var dateTimeStruct = DateUtil.ToServerTime(newsResult.UpdatedDate);

            return new NewsItem
            {
                Id = currentItem.ID,
                Title = currentItem.Fields[Templates.CommonFields.Fields.PageTitle]?.Value,
                Date = dateTimeStruct.ToString(DatetimeHelper.GetLongSuffixedDateFormat(dateTimeStruct)),
                DateTime = dateTimeStruct,
                Description = currentItem.Fields[Templates.NewsArticle.Fields.PreviewTextContent].Value,
                ImageUrl = _mediaItemExtensions.GetImageUrl(currentItem, Templates.NewsArticle.Fields.ImageRequired),
                ContentType = Context.Database.GetItem(newsResult.ContentTypeId)?.Fields[Templates.NewsFilter.Fields.Text]?.Value,
                LinkText = _dictionaryExtensions.Dictionary("/ReadMore", "Read More"),
                LinkHref = currentItem.Url().Replace(" ", "-"),
                LinkTooltip = $"{_dictionaryExtensions.Dictionary("/ReadMoreAbout", "Read more about")}{currentItem.Fields[Templates.CommonFields.Fields.PageTitle]?.Value}",
                IsPinned = ((CheckboxField)currentItem.Fields[Templates.NewsArticle.Fields.IsPinned]).Checked,
                TemplateId = Templates.NewsArticle.ID
            };
        }

        public NewsFilter GetNewsFilter(ID filterId)
        {
            var filter = Context.Database.GetItem(filterId);

            if (filter != null)
            {
                return new NewsFilter
                {
                    FilterId = filterId.ToString(),
                    FilterValue = filter[filter.TemplateID == Foundation.BaseTemplates.Templates.Brand.ID ? Foundation.BaseTemplates.Templates.Brand.Fields.Name : Templates.NewsFilter.Fields.Text]
                };
            }

            return null;
        }

        public Filters GetAllNewsFilters()
        {
            var filters = new Filters();

            // get special filters: All News, All Brands, All Categories and All Types
            var allFilters = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.NewsAllFiltersFolderPath)).GetChildren().ToList();

            if (allFilters.Any())
            {
                //here we will populate only with AllNews and AllBrands items => these two belong in the same list

                var allNewsFilters =
                    (from filter
                        in allFilters
                     let filterValue = filter.Fields[Templates.AllNewsFilters.Fields.FilterValue]?.Value
                     where filterValue == Constants.AllFilters.AllNews || filterValue == Constants.AllFilters.AllBrands
                     select new NewsFilter
                     {
                         FilterId = filter.Fields[Templates.AllNewsFilters.Fields.FilterValue]?.Value,
                         FilterValue = filter.Fields[Templates.AllNewsFilters.Fields.Text]?.Value
                     }).ToList();

                filters.All = allNewsFilters;

                // now let's add All Categories and All Types in their specific lists
                var allCategories = allFilters.FirstOrDefault(i => i.Fields[Templates.AllNewsFilters.Fields.FilterValue]?.Value == Constants.AllFilters.AllCategories);

                if (allCategories != null)
                {
                    var allCategoriesFilter = PopulateNewsFilter(allCategories);

                    filters.Categories = new List<NewsFilter>
                    {
                        allCategoriesFilter
                    };
                }

                var allTypes = allFilters.FirstOrDefault(i => i.Fields[Templates.AllNewsFilters.Fields.FilterValue]?.Value == Constants.AllFilters.AllTypes);

                if (allTypes != null)
                {
                    var allTypesFilter = PopulateNewsFilter(allTypes);

                    filters.Types = new List<NewsFilter>
                    {
                        allTypesFilter
                    };
                }
            }

            return filters;
        }

        public List<NewsFilter> GetFilters(string settingName, ID fieldId)
        {
            var settingItem = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(settingName));
            var filtersList = settingItem != null ? settingItem.GetChildren().ToList() : new List<Item>();

            var newsFilters = new List<NewsFilter>();

            if (filtersList.Any())
            {
                newsFilters.AddRange(filtersList.Select(filter =>
                    new NewsFilter
                    {
                        FilterId = filter.ID.ToString(),
                        FilterValue = filter[fieldId]
                    }));
            }

            return newsFilters;
        }

        public List<NewsFilter> GetNonCorporateFilter(List<NewsFilter> categoriesList)
        {
            var allFilters = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.NewsAllFiltersFolderPath)).GetChildren().ToList();

            var nonCorporate = allFilters.FirstOrDefault(i => i.Fields[Templates.AllNewsFilters.Fields.FilterValue]?.Value == Constants.AllFilters.NonCorporate);

            if (nonCorporate != null)
            {
                var nonCorporateFilter = PopulateNewsFilter(nonCorporate);

                categoriesList.Add(nonCorporateFilter);
            }

            return categoriesList.OrderBy(x => x.FilterValue).ToList();
        }

        public bool IsBrand(ID selectedItem)
        {
            var brands = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.NewsBrandsFilterFolderPath))?.GetChildren();

            if (brands == null || !brands.Any())
            {
                return false;
            }

            var brandsIDs = brands.Select(i => i.ID);

            return brandsIDs.Contains(selectedItem);
        }

        public string GetSelectedNews(string path)
        {
            //local path does not contain also the Home item, so we are adding it in here.
            var root = ItemExtensions.GetItemByPath(Context.Site.RootPath, false);
            var pageItem = new Sitecore.Data.ItemResolvers.ContentItemPathResolver().ResolveItem(Constants.SettingsItems.HomePath + path, root);

            return GetSelectedNews(pageItem);
        }

        public string GetSelectedNews(Item pageItem)
        {
            // if current page doesn't exist or it is not of Brand or Development page
            // then the preselected value will be All Brands
            if (pageItem == null || pageItem.TemplateID != Templates.BrandPage.ID && pageItem.TemplateID != Templates.DevelopmentPage.ID)
            {
                return Constants.AllFilters.AllBrands;
            }

            var pageTitle = pageItem.Fields[Templates.CommonFields.Fields.PageTitle]?.Value.ToLower();

            if (string.IsNullOrWhiteSpace(pageTitle))
            {
                return Constants.AllFilters.AllBrands;
            }

            var brandItem = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.NewsBrandsFilterFolderPath));
            var brands = brandItem != null ? brandItem.GetChildren().ToList() : new List<Item>();

            var selectedValue = brands.Any() ? brands.FirstOrDefault(i => i[Foundation.BaseTemplates.Templates.Brand.Fields.Name].ToLower() == pageTitle) : null;

            if (selectedValue != null)
            {
                return selectedValue.ID.ToString();
            }

            //if value was not found in brands, try find it under developments
            var developments = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.NewsDevelopmentsFilterFolderPath)).GetChildren();

            foreach (Item dev in developments)
            {
                ReferenceField field = dev.Fields[Templates.DevelopmentsNewsFilter.Fields.Development];
                if (field.TargetID != pageItem.ID)
                {
                    continue;
                }

                selectedValue = dev;
                break;
            }

            return selectedValue != null ? selectedValue.ID.ToString() : Constants.AllFilters.AllBrands;
        }

        public RssNewsFeed GetRssNewsFeed()
        {
            try
            {
                var rssNewsFeed = new RssNewsFeed();

                var settingsItem = RenderingContext.CurrentOrNull.Rendering.Item;

                rssNewsFeed.Source = settingsItem.Fields[Templates.RssNewsFeedPage.Fields.Source].Value;
                rssNewsFeed.Title = settingsItem.Fields[Templates.RssNewsFeedPage.Fields.Title].Value;
                rssNewsFeed.Description = settingsItem.Fields[Templates.RssNewsFeedPage.Fields.Description].Value;
                rssNewsFeed.Link = settingsItem.LinkFieldUrl(Templates.RssNewsFeedPage.Fields.Link).Replace(" ", "-").BuildUrl();
                rssNewsFeed.Language = settingsItem.Language.Name;

                return rssNewsFeed;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

        public RelatedLatestNews GetCurrentNewsItemData()
        {
            var currentItem = Context.Item;

            MultilistField categories = currentItem.Fields[Templates.NewsArticle.Fields.Categories];
            MultilistField developments = currentItem.Fields[Templates.NewsArticle.Fields.Developments];
            MultilistField brands = currentItem.Fields[Templates.NewsArticle.Fields.Brands];

            return new RelatedLatestNews
            {
                SelectedCategories = categories.TargetIDs,
                SelectedDevelopments = developments.TargetIDs,
                SelectedBrands = brands.TargetIDs,
                CurrentNewsId = currentItem.ID
            };
        }

        private static NewsFilter PopulateNewsFilter(BaseItem item)
        {
            return new NewsFilter
            {
                FilterId = item[Templates.AllNewsFilters.Fields.FilterValue],
                FilterValue = item[Templates.AllNewsFilters.Fields.Text]
            };
        }
    }
}