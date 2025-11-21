using BG.Foundation.AzureSearch.Models.ApiModels;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Configuration;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using Sitecore.ContentSearch.Linq.Utilities;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Globalization;
using Sitecore.SecurityModel;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Foundation.AzureSearch.Services.Mhp
{
    public class MhpPropertiesSearchService : IMhpPropertiesSearchService
    {
        private SearchService<PropertySearchResultItem> SearchService { get; }
        private SearchIndexResolver SearchIndexResolver { get; }

        public MhpPropertiesSearchService()
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<PropertySearchResultItem>(GetSettings());
        }

        public IEnumerable<PropertyApiItem> GetProperties(IPropertiesQuery query, out int hits)
        {
            hits = 0;
            if (query == null)
            {
                return new List<PropertyApiItem>();
            }

            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterPropertiesBySiteCode(queryable, query);
                queryable = ExcludeFallbackVersionItems(queryable, query);

                // Setting query to retrieve only specified set of fields to improve performance
                queryable = queryable.Select(x =>
                    new PropertySearchResultItem()
                    {
                        PageTitle = x.PageTitle,
                        PlotCode = x.PlotCode,
                        Url = x.DomainUrl,
                        ItemId = x.ItemId
                    });

                using (new SecurityDisabler())
                {
                    var results = queryable.GetResults();
                    if (results == null || !results.Hits.Any())
                    {
                        return new List<PropertyApiItem>();
                    }

                    hits = results.TotalSearchResults;
                    return results.Hits
                        .Select(i => new PropertyApiItem
                        {
                            Title = i.Document.PageTitle,
                            PlotCode = i.Document.PlotCode,
                            SiteCode = i.Document.SiteCode,
                            Url = i.Document.Url,
                            ItemId = i.Document.ItemId
                        });
                }
            }
        }

        public ExtendedPropertyApiModel GetProperty(IPropertiesQuery query)
        {
            var result = GetBaseProperty(query);

            if (result?.Document == null || result.Document.PropertyId == ID.Null)
            {
                return null;
            }

            using (new SecurityDisabler())
            {
                var propItem = ItemExtensions.GetItemById(result.Document.PropertyId);

                var chineseLang = Language.Parse(Settings.GetSetting(Constants.SettingsItems.ChineseLanguageIsoCode));
                var hasChineseVersion = propItem != null && propItem.HasLanguageVersion(chineseLang);

                return new ExtendedPropertyApiModel
                {
                    Title = result.Document.PageTitle,
                    PlotCode = result.Document.PlotCode,
                    SiteCode = result.Document.SiteCode,
                    Url = result.Document.DomainUrl,
                    ItemId = result.Document.ItemId,
                    HasChineseVersion = hasChineseVersion
                };
            }
        }

        public Item GetPropertyItem(IPropertiesQuery query)
        {
            var result = GetBaseProperty(query);

            if (result == null)
            {
                return null;
            }

            using (new SecurityDisabler())
            {
                return ItemExtensions.GetItemById(result.Document.PropertyId);
            }
        }

        public List<PropertySearchResultItem> SearchDevelopmentProperties(IPropertiesQuery query)
        {
            return SearchDevelopmentProperties(query, out _);
        }

        public List<PropertySearchResultItem> SearchDevelopmentProperties(IPropertiesQuery query, out int count)
        {
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);
                queryable = FilterPropertiesByDevelopment(queryable, query);
                queryable = FilterPropertiesBySiteCodePlotCode(queryable, query);

                var results = queryable.GetResults();
                count = results.Hits.Count();

                if (results.Hits.Any())
                {
                    return results.Hits.Select(hit => hit.Document).ToList();
                }
            }

            return new List<PropertySearchResultItem>();
        }

        private SearchHit<PropertySearchResultItem> GetBaseProperty(IPropertiesQuery query)
        {
            if (query == null)
            {
                return null;
            }

            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);
                queryable = FilterPropertiesBySiteCode(queryable, query);
                queryable = FilterPropertiesByPlotCode(queryable, query);
                queryable = ExcludeFallbackVersionItems(queryable, query);
                queryable = queryable.Take(1);

                using (new SecurityDisabler())
                {
                    var results = queryable.GetResults();

                    if (results == null || !results.Hits.Any())
                    {
                        return null;
                    }

                    var result = results.FirstOrDefault();

                    return result;
                }
            }
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private static IQueryable<PropertySearchResultItem> FilterPropertiesBySiteCode(IQueryable<PropertySearchResultItem> queryable, IPropertiesQuery query)
        {
            return string.IsNullOrWhiteSpace(query.SiteCode) ? queryable : queryable.Where(i => i.SiteCode.Equals(query.SiteCode));
        }

        private static IQueryable<PropertySearchResultItem> FilterPropertiesByPlotCode(IQueryable<PropertySearchResultItem> queryable, IPropertiesQuery query)
        {
            return string.IsNullOrWhiteSpace(query.PlotCode) ? queryable : queryable.Where(i => i.PlotCode.Equals(query.PlotCode));
        }

        private static IQueryable<PropertySearchResultItem> FilterPropertiesBySiteCodePlotCode(IQueryable<PropertySearchResultItem> queryable, IPropertiesQuery query)
        {
            if (!query.PropertySiteCodesPlotCodes.Any())
            {
                return queryable;
            }

            var expression = PredicateBuilder.False<PropertySearchResultItem>();

            expression = query.PropertySiteCodesPlotCodes.Aggregate(expression,
                (current, propertySiteCodePlotCode) =>
                    current.Or(i => i.SiteCode.Equals(propertySiteCodePlotCode.Key) &&
                                    i.PlotCode.Equals(propertySiteCodePlotCode.Value)));

            return queryable.Where(expression);
        }

        public static IQueryable<PropertySearchResultItem> FilterPropertiesByDevelopment(IQueryable<PropertySearchResultItem> queryable, IPropertiesQuery query)
        {
            return ID.IsNullOrEmpty(query.DevelopmentId) ? queryable : queryable.Where(i => i.Paths.Contains(ID.Parse(query.DevelopmentId)));
        }

        private IQueryable<PropertySearchResultItem> ExcludeFallbackVersionItems(IQueryable<PropertySearchResultItem> queryable, IPropertiesQuery query)
        {
            return query.UseFallBackItem.Equals(false) ? queryable.Where(i => !i.IsFallback) : queryable;
        }

        private IQueryable<PropertySearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPathWithoutSecurity(Settings.GetSetting(Constants.SettingsItems.MhpDevelopmentsRootPath)),
                Templates = new[] { BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage }
            };
        }
    }
}