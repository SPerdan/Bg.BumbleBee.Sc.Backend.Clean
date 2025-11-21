using BG.Feature.Inspiration.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.ContentSearch.Linq;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Inspiration.Repositories
{
    public class InspirationRepository : IInspirationRepository
    {
        public InspirationRepository(IDictionaryExtensions dictionaryExtensions, IMediaItemExtensions mediaItemExtensions)
        {
            _dictionaryExtensions = dictionaryExtensions;
            _mediaItemExtensions = mediaItemExtensions;
        }

        private IDictionaryExtensions _dictionaryExtensions { get; }
        private IMediaItemExtensions _mediaItemExtensions { get; }

        public InspirationFilters GetAllFilters()
        {
            var filters = GetInspirationFiltersTopMenuItems();

            var inspirationDevelopments = GetFilters(Constants.SettingsItems.InspirationDevelopmentsFilterFolderPath, Templates.CommonFields.Fields.Text);
            filters.Developments.AddRange(inspirationDevelopments);

            filters.Categories.MenuGroups = GetFullCategoriesFilter();

            return filters;
        }

        public List<InspirationFilter> GetFilters(string settingName, ID fieldId)
        {
            var inspirationFilterFilters = new List<InspirationFilter>();

            var settingItem = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(settingName));
            var filtersList = settingItem != null ? settingItem.GetChildren().ToList() : new List<Item>();

            if (filtersList.Any())
            {
                inspirationFilterFilters.AddRange(filtersList.Select(filter =>
                    new InspirationFilter
                    {
                        FilterId = filter.ID.ToString(),
                        FilterValue = filter[fieldId]
                    }));
            }

            return inspirationFilterFilters;
        }

        public Dictionary<string, List<InspirationFilter>> GetFullCategoriesFilter()
        {
            var categoriesFilters = new Dictionary<string, List<InspirationFilter>>();
            var settingItem = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.InspirationCategoryGroupsFilterFolderPath));
            var filterGroups = settingItem != null ? settingItem.GetChildren().ToList() : new List<Item>();

            foreach (var group in filterGroups)
            {
                var categories = ItemExtensions.GetMultilistItems(group, Templates.InspirationsFilterGroup.Fields.Categories).ToList();

                if (categories.Any())
                {
                    var inspirationFilterFilters = new List<InspirationFilter>();

                    inspirationFilterFilters.AddRange(
                        categories.Select(filter => new InspirationFilter
                        {
                            FilterId = filter.ID.ToString(),
                            FilterValue = filter.Fields[Templates.CommonFields.Fields.Text].Value
                        })
                    );

                    // Add Group name and associated Categories
                    categoriesFilters.Add(group.Fields[Templates.CommonFields.Fields.Text].Value, inspirationFilterFilters);
                }
            }

            return categoriesFilters;
        }

        public InspirationFilter GetInspirationFilter(ID filterId)
        {
            var filter = Context.Database.GetItem(filterId);

            if (filter != null)
            {
                return new InspirationFilter
                {
                    FilterId = filterId.ToString(),
                    FilterValue = filter[Templates.CommonFields.Fields.Text]
                };
            }

            return null;
        }

        public InspirationFilters GetInspirationFiltersTopMenuItems()
        {
            var inspirationFilters = new InspirationFilters();

            var allFiltersParent = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.InspirationAllFiltersFolderPath));

            if (allFiltersParent != null)
            {
                var allFilters = allFiltersParent.GetChildren().ToList();

                if (allFilters.Any())
                {
                    var allDevelopments = allFilters.Find(i => i.Fields[Templates.InspirationFiltersAll.Fields.FilterValue]?.Value == Constants.AllFilters.AllDevelopments);

                    if (allDevelopments != null)
                    {
                        var allDevelopmentsFilter = PopulateInspirationFilter(allDevelopments);

                        inspirationFilters.Developments = new List<InspirationFilter>
                        {
                            allDevelopmentsFilter
                        };
                    }

                    var allCategories = allFilters.Find(i => i.Fields[Templates.InspirationFiltersAll.Fields.FilterValue]?.Value == Constants.AllFilters.AllCategories);

                    if (allCategories != null)
                    {
                        var allCategoriesFilter = PopulateInspirationFilter(allCategories);

                        inspirationFilters.Categories.TopMenuItem = new List<InspirationFilter>
                        {
                            allCategoriesFilter
                        };
                    }
                }
            }

            return inspirationFilters;
        }

        public InspirationItem GetInspirationItem(IInspirationSearchResultItem inspirationResult)
        {
            var currentItem = inspirationResult?.GetItem();

            if (currentItem == null)
            {
                return null;
            }

            var dateTimeStruct = DateUtil.ToServerTime(inspirationResult.UpdatedDate);

            return new InspirationItem
            {
                Id = currentItem.ID,
                Title = currentItem.Fields[Templates.CommonFields.Fields.PageTitle]?.Value,
                Date = dateTimeStruct.ToString(DatetimeHelper.GetLongSuffixedDateFormat(dateTimeStruct)),
                Description = currentItem.Fields[Templates.CommonFields.Fields.ShortDescription].Value,
                ImageUrl = _mediaItemExtensions.GetImageUrl(currentItem, Templates.CommonFields.Fields.SingleImage),
                LinkText = _dictionaryExtensions.Dictionary("/ReadMore", "Read More"),
                LinkHref = currentItem.Url().Replace(" ", "-"),
                LinkTooltip = $"{_dictionaryExtensions.Dictionary("/ReadMoreAbout", "Read more about")}{currentItem.Fields[Templates.CommonFields.Fields.PageTitle]?.Value}"
            };
        }

        public Dictionary<string, List<InspirationFilter>> GetRefinedCategoriesFilter(FacetCategory category)
        {
            var categoriesFilters = new Dictionary<string, List<InspirationFilter>>();
            var settingItem = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.InspirationCategoryGroupsFilterFolderPath));
            var filterGroups = settingItem != null ? settingItem.GetChildren().ToList() : new List<Item>();

            var searchResultCategories = category
                                                                .Values
                                                                .Select(categoryVal => ID.Parse(categoryVal.Name))
                                                                .Select(categoryId => GetInspirationFilter(categoryId))
                                                                .Where(filter => filter != null)
                                                                .OrderBy(x => x.FilterValue)
                                                                .ToList();

            foreach (var group in filterGroups)
            {
                var categories = ItemExtensions.GetMultilistItems(group, Templates.InspirationsFilterGroup.Fields.Categories).ToList();

                if (categories.Any())
                {
                    var inspirationFilterFilters = new List<InspirationFilter>();

                    inspirationFilterFilters.AddRange(
                        categories.Select(filter => new InspirationFilter
                        {
                            FilterId = filter.ID.ToString(),
                            FilterValue = filter.Fields[Templates.CommonFields.Fields.Text].Value
                        })
                    );

                    var intersectResult = inspirationFilterFilters.Select(x => x.FilterId).Intersect(searchResultCategories.Select(y => y.FilterId));
                    var filtersResult = inspirationFilterFilters.Where(x => intersectResult.Contains(x.FilterId)).ToList();

                    if (filtersResult.Any())
                    {
                        // Add Group name and associated Categories
                        categoriesFilters.Add(group.Fields[Templates.CommonFields.Fields.Text].Value, filtersResult);
                    }
                }
            }

            return categoriesFilters;
        }

        public string GetSelectedDevelopment(string path)
        {
            // local path does not contain the Home item, so we are adding it in here.
            var root = ItemExtensions.GetItemByPath(Context.Site.RootPath, false);
            var pageItem = new Sitecore.Data.ItemResolvers.ContentItemPathResolver().ResolveItem(Constants.SettingsItems.HomePath + path, root);

            return GetSelectedDevelopment(pageItem);
        }

        public string GetSelectedDevelopment(Item pageItem)
        {
            // If current page doesn't exist or it is not a Development page
            // then the preselected value will be All Developments
            if (pageItem == null || pageItem.TemplateID != Templates.DevelopmentPage.ID)
            {
                return Constants.AllFilters.AllDevelopments;
            }

            var pageTitle = pageItem.Fields[Templates.CommonFields.Fields.PageTitle]?.Value.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(pageTitle))
            {
                return Constants.AllFilters.AllDevelopments;
            }

            var developments = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.InspirationDevelopmentsFilterFolderPath)).GetChildren();
            var selectedValue = string.Empty;

            foreach (Item dev in developments)
            {
                ReferenceField field = dev.Fields[Templates.DevelopmentsInspirationFilter.Fields.Development];
                if (field.TargetID != pageItem.ID)
                {
                    continue;
                }

                selectedValue = dev.ID.ToString();
                break;
            }

            return string.IsNullOrWhiteSpace(selectedValue) ? Constants.AllFilters.AllDevelopments : selectedValue;
        }

        private static InspirationFilter PopulateInspirationFilter(BaseItem item)
        {
            return new InspirationFilter
            {
                FilterId = item[Templates.InspirationFiltersAll.Fields.FilterValue],
                FilterValue = item[Templates.CommonFields.Fields.Text]
            };
        }
    }
}