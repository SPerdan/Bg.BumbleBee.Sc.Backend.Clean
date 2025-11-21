using BG.Feature.MyHomePlus.Models.ConstructionProgress;
using BG.Feature.MyHomePlus.Models.Developments;
using BG.Feature.MyHomePlus.Models.Guide;
using BG.Feature.MyHomePlus.Models.Properties;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.BumbleBeeScSettings.Models.Development;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.SessionManager.Services;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Links;
using Sitecore.SecurityModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Convert = System.Convert;

namespace BG.Feature.MyHomePlus.Repositories
{
    public class MhpRepository : BaseSitecoreRepository, IMhpRepository
    {
        private readonly IMediaItemExtensions _mediaItemExtensions;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly IAdminPlusPropertyService _adminPlusPropertyService;
        private readonly ISessionManagerService _sessionManagerService;


        public MhpRepository(IMediaItemExtensions mediaItemExtensions, IDictionaryExtensions dictionaryExtensions,
            IAdminPlusPropertyService adminPlusPropertyService, ISessionManagerService sessionManagerService)
        {
            _mediaItemExtensions = mediaItemExtensions;
            _dictionaryExtensions = dictionaryExtensions;
            _adminPlusPropertyService = adminPlusPropertyService;
            _sessionManagerService = sessionManagerService;

        }

        #region Developments

        public DevelopmentItem PopulateDevelopmentItem(Item developmentPageItem)
        {
            var brandItem = Context.Database.GetItem(developmentPageItem
                 .Fields[Templates.Pages.MyHomePlusDevelopmentPage.Fields.Brand]?.Value);

            var viewDevelopmentButton = new Button
            {
                Name = _dictionaryExtensions.Dictionary("/ViewDevelopment", "View development"),
                Url = LinkManager.GetItemUrl(developmentPageItem)
            };

            var meetTheTeamButton = new Button
            {
                Name = _dictionaryExtensions.Dictionary("/MeetTheTeam", "Meet the team"),
                Url = developmentPageItem.LinkFieldUrl(Templates.Pages.MyHomePlusDevelopmentPage.Fields.MeetTheTeam)
            };

            var constructionProgressButton = new Button
            {
                Name = _dictionaryExtensions.Dictionary("/ConstructionProgress", "Construction progress"),
                Url = developmentPageItem.LinkFieldUrl(Templates.Pages.MyHomePlusDevelopmentPage.Fields.ConstructionProgress)
            };

            var aboutMyDevelopmentsButton = new Button
            {
                Name = _dictionaryExtensions.Dictionary("/AboutMyDevelopment", "About my development"),
                Url = developmentPageItem.LinkFieldUrl(Templates.Pages.MyHomePlusDevelopmentPage.Fields.AboutMyDevelopment)
            };

            return new DevelopmentItem
            {
                Name = developmentPageItem.Fields[Templates.Pages.MyHomePlusDevelopmentPage.Fields.PageTitle]?.Value,
                Address = developmentPageItem.Fields[Templates.Pages.MyHomePlusDevelopmentPage.Fields.Address]?.Value,
                ShortDescription = developmentPageItem.Fields[Foundation.BaseTemplates.Templates.Base.ShortDescription]?.Value,
                PreviewImage = MediaItemHelper.GetImageData(developmentPageItem, Templates.Pages.MyHomePlusDevelopmentPage.Fields.PreviewImage),
                Brand = brandItem != null ? GetBrandData(brandItem) : null,
                ViewDevelopmentButton = viewDevelopmentButton,
                MeetTheTeamButton = meetTheTeamButton,
                ConstructionProgressButton = constructionProgressButton,
                AboutMyDevelopmentButton = aboutMyDevelopmentsButton
            };
        }

        private static DevelopmentBrand GetBrandData(Item item)
        {
            return new DevelopmentBrand
            {
                BrandImage = MediaItemHelper.GetImageData(item, Templates.DevelopmentBrand.Fields.Logo),
                Url = item.LinkFieldUrl(Templates.DevelopmentBrand.Fields.Link)
            };
        }

        public DevelopmentTheme GetDevelopmentTheme(Item developmentPage)
        {
            var developmentTheme = new DevelopmentTheme()
            {
                PrimaryColor = developmentPage?.Fields[Foundation.BaseTemplates.Templates.BaseTheme.Fields.Primary]?.Value.Trim(),
                SecondaryColor = developmentPage?.Fields[Foundation.BaseTemplates.Templates.BaseTheme.Fields.Secondary]?.Value.Trim(),
                TertiaryColor = developmentPage?.Fields[Foundation.BaseTemplates.Templates.BaseTheme.Fields.Tertiary]?.Value.Trim()
            };

            var groupWebSite = Context.Database.GetItem(Foundation.BaseTemplates.Templates.GroupWebSiteItem.ID);

            developmentTheme.PropertyTableLinkColor = groupWebSite?.Fields[Foundation.BaseTemplates.Templates.GroupWebSiteItem.Fields.PropertyTableLinkColor]?.Value.Trim();

            return developmentTheme;
        }

        public DevelopmentLogo GetLogo(Item page, ID imageFieldId)
        {
            var imageField = page?.Fields[imageFieldId];
            return new DevelopmentLogo
            {
                Image = imageField != null ? imageField.Value : string.Empty,
                CurrentItem = page,
                IsVisible = !string.IsNullOrWhiteSpace(imageField?.Value)
            };
        }

        #endregion

        #region Properties

        public IEnumerable<PropertyData> GetPropertiesData(ID developmentId, IDictionary<string, string> headings, IEnumerable<UserProperty> userProperties, IEnumerable<PropertySearchResultItem> searchProperties)
        {
            var dev = GetItem(developmentId);

            if (dev == null || !dev.HasChildren)
            {
                return new List<PropertyData>();
            }
            var propertiesResults = searchProperties.ToList();
            var userPropertiesResults = userProperties.ToList();

            var developmentName = dev.Fields[Templates.Pages.MyHomePlusDevelopmentPage.Fields.PageTitle]?.Value;

            var propertiesData = new Dictionary<(string, string), PropertyData>();
            foreach (var propertyResult in propertiesResults)
            {
                var dictionaryParams = new object[] { String.IsNullOrEmpty(propertyResult.MarketingNumber) ? propertyResult.PlotCode : propertyResult.MarketingNumber, developmentName };
                var userProperty = userPropertiesResults.FirstOrDefault(u => u.FinancePlotNumber == propertyResult.PlotCode &&
                                                                             u.SiteCode == propertyResult.SiteCode);

                var propItem = SetPropertyItem(dictionaryParams, propertyResult, userProperty);
                var propertyData = new PropertyData();

                foreach (var key in headings.Keys)
                {
                    var propertyFieldValue = propItem.GetPropertyByName(key).GetValue(propItem, null) ?? string.Empty;

                    propertyData.Fields.Add(key, propertyFieldValue);
                }

                if (propertyData.Fields.All(pair => pair.Value == null))
                {
                    continue;
                }

                propertyData.Button = GetPropertyButton(dictionaryParams, propertyResult.Url);
                var propertiesDataKey = (propItem.PropertyNumber.Name, propertyResult.MarketingNumber);
                if (!propertiesData.ContainsKey(propertiesDataKey))
                {
                    propertiesData.Add(propertiesDataKey, propertyData);
                }
            }

            return propertiesData.OrderBy(x => x.Key).Select(y=>y.Value);
        }

        public IDictionary<string, string> GetHeadings(string path)
        {
            var headings = new Dictionary<string, string>();
            var tableColumnsName = _dictionaryExtensions.DictionaryItems(path);
            foreach (var tableColumnName in tableColumnsName)
            {
                headings.Add(tableColumnName.Key.ReplaceAll("_", "").ToLower(), tableColumnName.Value);
            }

            return headings;
        }

        private Dictionary<string, string> GetPropertyStatuses()
        {
            var purchaseStatusesFolder =
                GetItem(Settings.GetSetting(Constants.SettingsItems.PropertyPurchaseStatusesPath));

            if (purchaseStatusesFolder == null || !purchaseStatusesFolder.HasChildren)
            {
                return new Dictionary<string, string>();
            }

            var statuses = purchaseStatusesFolder.GetChildren().ToList();
            return statuses.Any() ?
                statuses.ToDictionary(status => status[Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingValue.ToString()],
                    status => status[Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingText.ToString()])
                : new Dictionary<string, string>();
        }

        private PropertyItem SetPropertyItem(object[] dictionaryParams, PropertySearchResultItem propertyResult, UserProperty userProperty)
        {
            var propertyStatuses = GetPropertyStatuses();
            int.TryParse(userProperty.NoOfBedrooms, out var noOfBedrooms);
            return new PropertyItem
            {
                PropertyNumber = new ViewButton()
                {
                    Name = userProperty.MarketingPlotNumber,
                    Url = ItemExtensions.GetItemRelativePathFromUrlLink(propertyResult.Url),
                    Tooltip = _dictionaryExtensions.Dictionary(dictionaryParams, "/MyHomePlusPropertiesList/ViewProperty", "View property")
                },
                PropertyBedrooms = noOfBedrooms,
                PropertyPrice = ShowPrice(userProperty) ? SiteExtensions.FormatPrice(Convert.ToDecimal(userProperty.ContractSalesPrice)) : "",
                PropertyStatus = propertyStatuses.Any() ? propertyStatuses[userProperty.PurchaseStatus.ToString()] : string.Empty,
                PropertyActionRequired = SetPropertyIconButton("#", dictionaryParams,
                    "/MyHomePlusPropertiesList/ActionRequired",
                    "Action required for property",
                    Constants.PropertyTable.ActionRequiredIcons,
                    userProperty.Action),
                PropertyFilingCabinet = SetPropertyIconButton(ItemExtensions.GetItemRelativePathFromUrlLink(propertyResult.Url) + Constants.PropertyTable.FilingCabinetAnchor,
                                dictionaryParams,
                    "/MyHomePlusPropertiesList/FilingCabinet",
                    "View Filing Cabinet for property",
                    Constants.PropertyTable.FilingCabinetIcons,
                                userProperty.FillingCabinet),
                PropertyBuyingGuide = SetPropertyIconButton($"{GetMhpDynamicPage(Constants.BuyingGuide.BuyingGuideItemPath).Url()}?plotcode={propertyResult.PlotCode}&sitecode={propertyResult.SiteCode}", dictionaryParams,
                    "/MyHomePlusPropertiesList/BuyingGuide",
                    "View Buying Guide for property",
                    Constants.PropertyTable.BuyingGuideIcons,
                    userProperty.BuyingGuide),
                PropertyOptionsAndChoices = SetPropertyIconButton($"{GetMhpDynamicPage(Constants.OptionsAndChoices.OptionsAndChoicesPageItemPath).Url()}?plotcode={propertyResult.PlotCode}&sitecode={propertyResult.SiteCode}",
                                dictionaryParams,
                    "/MyHomePlusPropertiesList/OptionsAndChoices",
                    "View Options & Choices for property",
                    Constants.PropertyTable.OptionsAndChoicesIcons,
                                userProperty.OptionsAndChoices),
                PropertyUpgrades = SetPropertyIconButton($"{GetMhpDynamicPage(Constants.Upgrades.UpgradesItemPath).Url()}?plotcode={propertyResult.PlotCode}&sitecode={propertyResult.SiteCode}", dictionaryParams,
                    "/MyHomePlusPropertiesList/Upgrades",
                    "View Upgrades for property",
                    Constants.PropertyTable.UpgradesIcons,
                    userProperty.Upgrades),
                PropertyLivingGuide = SetPropertyIconButton($"{GetMhpDynamicPage(Constants.LivingGuide.LivingGuideItemPath).Url()}?plotcode={propertyResult.PlotCode}&sitecode={propertyResult.SiteCode}", dictionaryParams,
                    "/MyHomePlusPropertiesList/LivingGuide",
                    "View Living Guide for property",
                    Constants.PropertyTable.LivingGuideIcons,
                    userProperty.LivingGuide)
            };
        }

        private bool ShowPrice(UserProperty userProp)
        {
            if (userProp.IsPurchaser && !string.IsNullOrEmpty(userProp.ContractSalesPrice))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsPropertyUserRoleAPurchaser(string siteCode, string plotCode)
        {
            bool returnFlag = false;
            var userProfile = _sessionManagerService.GetSessionValue<ContactInformation>(Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

            foreach (var item in userProfile.UserProperties)
            {
                if(item.SiteCode.Equals(siteCode, StringComparison.OrdinalIgnoreCase) 
                    && item.FinancePlotNumber.Equals(plotCode, StringComparison.OrdinalIgnoreCase))
                {
                    returnFlag = item.IsPurchaser;
                    break;
                }
            }
            return returnFlag;
        }

        private ViewButton GetPropertyButton(object[] dictionaryParams, string propertyPath)
        {
            return new ViewButton()
            {
                Name = _dictionaryExtensions.Dictionary("/View", "View"),
                Url = ItemExtensions.GetItemRelativePathFromUrlLink(propertyPath),
                Tooltip = _dictionaryExtensions.Dictionary(dictionaryParams, "/MyHomePlusPropertiesList/ViewProperty", "View property"),
            };
        }

        private PropertyIconButton SetPropertyIconButton(string url, object[] dictionaryParams, string dictionaryPath, string dictionaryDefault, string iconSetting, bool isActive)
        {
            var iconItem = GetItem(Settings.GetSetting(iconSetting));

            return new PropertyIconButton
            {
                Url = url,
                Tooltip = _dictionaryExtensions.Dictionary(dictionaryParams, dictionaryPath, dictionaryDefault),
                ActiveIconPath =
                    _mediaItemExtensions.GetImageUrl(iconItem, Templates.PropertyTableIcons.Fields.ActiveIcon),
                DisabledIconPath =
                    _mediaItemExtensions.GetImageUrl(iconItem, Templates.PropertyTableIcons.Fields.DisabledIcon),
                HoverIconPath =
                    _mediaItemExtensions.GetImageUrl(iconItem, Templates.PropertyTableIcons.Fields.HoverIcon),
                State = isActive ? Constants.PropertyTable.ActiveState : Constants.PropertyTable.DisabledState
            };
        }

        public string GetPropertySiteCode(Item propertyPage)
        {
            return propertyPage[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode];
        }

        public string GetPropertyPlotCode(Item propertyPage)
        {
            return propertyPage[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode];
        }

        public string GetPropertyMarketingNumber(Item propertyPage)
        {
            return propertyPage[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.MarketingNumber];
        }
        #endregion Properties

        #region ConstructionProgress

        public ConstructionProgressFilters GetFiltersValues()
        {
            if (Context.Item?.TemplateID != Templates.ConstructionProgressPage.ID)
            {
                return new ConstructionProgressFilters();
            }

            ReferenceField filterArticlesBy = Context.Item?.Fields[Templates.ConstructionProgressPage.Fields.FilterArticlesBy];
            int filterType;
            if (filterArticlesBy?.TargetItem == null)
            {
                filterType = 0;
            }
            else
            {
                var filterTypeValue = filterArticlesBy.TargetItem
                    .Fields[Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingValue]?.Value;
                int.TryParse(filterTypeValue, out filterType);
            }

            var filters = new List<Filter>
            {
                new Filter
                {
                    Text = _dictionaryExtensions.Dictionary("/MyHomePlus/AllFilter", "All"),
                    Value = _dictionaryExtensions.Dictionary("/MyHomePlus/AllFilter", "All")
                }
            };

            switch (filterType)
            {
                case Constants.ConstructionProgressFilterTypes.ByPhase:
                    filters.AddRange(GetPhaseFilters(GetAllArticles()));
                    break;
                case Constants.ConstructionProgressFilterTypes.ByMonth:
                    filters.AddRange(GetMonthFilters(GetAllArticles()));
                    break;
                case Constants.ConstructionProgressFilterTypes.ByQuarter:
                    filters.AddRange(GetQuarterFilters(GetAllArticles()));
                    break;
                case Constants.ConstructionProgressFilterTypes.ByYear:
                    filters.AddRange(GetYearFilters());
                    break;
            }

            return new ConstructionProgressFilters
            {
                FilterValues = filters,
                FilterType = filterType,
                PageId = Context.Item?.ID.ToShortID().ToString()
            };

        }

        public IEnumerable<ConstructionProgressArticle> GetArticles(int filterType, string filterValue, string cpId)
        {
            if (Context.Item == null)
            {
                Context.Item = GetItem(new ID(cpId));
            }

            if (Context.Item == null || Context.Item.TemplateID != Templates.ConstructionProgressPage.ID)
            {
                return new List<ConstructionProgressArticle>();
            }

            var items = new Item[] { };

            if (string.IsNullOrWhiteSpace(filterValue) || string.Equals(filterValue, Constants.SettingsItems.All))
            {
                items = GetAllArticles();
            }
            else
            {
                switch (filterType)
                {
                    case Constants.ConstructionProgressFilterTypes.ByPhase:
                        items = FilterArticlesByPhase(filterValue);
                        break;
                    case Constants.ConstructionProgressFilterTypes.ByMonth:
                        items = FilterArticlesByMonth(filterValue);
                        break;
                    case Constants.ConstructionProgressFilterTypes.ByQuarter:
                        items = FilterArticlesByQuarter(filterValue);
                        break;
                    case Constants.ConstructionProgressFilterTypes.ByYear:
                        items = FilterArticlesByYear(filterValue);
                        break;
                }
            }

            return items == null || !items.Any() ? new List<ConstructionProgressArticle>() : PopulateArticles(items);
        }

        private IEnumerable<Filter> GetPhaseFilters(Item[] articles)
        {
            if (articles == null || !articles.Any())
            {
                return new List<Filter>();
            }

            var selectedPhases = articles.Select(article => article[Templates.ConstructionProgressArticle.Fields.ArticlePhase.ToString()]).Distinct().ToList();

            var phaseFilters = (from phaseId
                in selectedPhases.Where(p => !string.IsNullOrWhiteSpace(p))
                                select GetItem(phaseId)
                into phase
                                where phase != null
                                select new Filter
                                {
                                    Text = phase.Fields[Foundation.BaseTemplates.Templates.Base.SingleText.ToString()].Value,
                                    Value = phase.ID.ToString()
                                }).ToList();

            return phaseFilters.OrderBy(p => p.Text);
        }

        private static IEnumerable<Filter> GetMonthFilters(Item[] articles)
        {
            if (articles == null || !articles.Any())
            {
                return new List<Filter>();
            }

            var splitChar = Convert.ToChar(Foundation.BumbleBeeScSettings.Constants.Separators.Dash);

            var monthFilters = articles
                .Select(article
                => article.GetItemMonthYearDate(Templates.ConstructionProgressArticle.Fields.ArticleDate))
                .Select(articleMonthYearDate => new Filter
                {
                    Text = articleMonthYearDate.Replace(Foundation.BumbleBeeScSettings.Constants.Separators.Dash,
                        Foundation.BumbleBeeScSettings.Constants.Separators.Space),
                    Value = articleMonthYearDate
                }).OrderBy(m => DateTime.ParseExact(m.Value.Split(splitChar)[0], "MMMM", CultureInfo.InvariantCulture)).ToList();

            return monthFilters.GroupBy(f => f.Value).Select(group => group.First());
        }

        private IEnumerable<Filter> GetQuarterFilters(Item[] articles)
        {
            if (articles == null || !articles.Any())
            {
                return new List<Filter>();
            }

            var quartersFilters = new List<Filter>();

            foreach (var article in articles)
            {
                var filter = new Filter();
                var quarter = article.GetQuarter(Templates.ConstructionProgressArticle.Fields.ArticleDate);
                if (quarter == 0)
                {
                    continue;
                }
                var articleYear = article.GetItemYear(Templates.ConstructionProgressArticle.Fields.ArticleDate);

                switch (quarter)
                {
                    case 1:
                        filter.Text = _dictionaryExtensions.Dictionary("/MyHomePlus/Quarters/Quarter1",
                                          "Quarter 1") + Foundation.BumbleBeeScSettings.Constants.Separators.Dash + articleYear;
                        filter.Value = quarter + Foundation.BumbleBeeScSettings.Constants.Separators.Dash + articleYear;
                        break;
                    case 2:
                        filter.Text = _dictionaryExtensions.Dictionary("/MyHomePlus/Quarters/Quarter2",
                                          "Quarter 2") + Foundation.BumbleBeeScSettings.Constants.Separators.Dash + articleYear;
                        filter.Value = quarter + Foundation.BumbleBeeScSettings.Constants.Separators.Dash + articleYear;
                        break;
                    case 3:
                        filter.Text = _dictionaryExtensions.Dictionary("/MyHomePlus/Quarters/Quarter3",
                                          "Quarter 3") + Foundation.BumbleBeeScSettings.Constants.Separators.Dash + articleYear;
                        filter.Value = quarter + Foundation.BumbleBeeScSettings.Constants.Separators.Dash + articleYear;
                        break;
                    case 4:
                        filter.Text = _dictionaryExtensions.Dictionary("/MyHomePlus/Quarters/Quarter4",
                                          "Quarter 4") + Foundation.BumbleBeeScSettings.Constants.Separators.Dash + articleYear;
                        filter.Value = quarter + Foundation.BumbleBeeScSettings.Constants.Separators.Dash + articleYear;
                        break;
                    default:
                        continue;
                }

                quartersFilters.Add(filter);
            }

            return quartersFilters.GroupBy(f => f.Value).Select(group => group.First()).OrderBy(q => q.Value);
        }

        private static IEnumerable<Filter> GetYearFilters()
        {
            var years = Context.Item.GetChildren().Where(c => c.TemplateID == Foundation.BaseTemplates.Templates.Folders.ConstructionProgressArticleYearFolder).ToArray();
            if (!years.Any())
            {
                return new List<Filter>();
            }

            var yearsFilters = new List<Filter>();
            yearsFilters.AddRange(years.Select(year =>
                new Filter
                {
                    Text = year.Name,
                    Value = year.Name
                }));

            return yearsFilters.OrderByDescending(y => y.Value);
        }

        private static Item[] FilterArticlesByPhase(string filterValue)
        {
            var results = Context.Item.Axes.SelectItems(
                "./*[@@templateid ='" + Foundation.BaseTemplates.Templates.Folders.ConstructionProgressArticleYearFolder
                                     + "']/*[@@templateid ='" + Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage
                                     + "' and @Article Phase='" + filterValue + "']");

            return results?.OrderByDescending(i => i.Fields[Templates.ConstructionProgressArticle.Fields.ArticleDate]?.Value).ToArray();
        }

        private static Item[] FilterArticlesByYear(string filterValue)
        {
            var results = Context.Item.Axes.SelectItems(
                "./*[@@name ='" + filterValue + "']/*[@@templateid ='" + Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage + "']");

            return results?.OrderByDescending(i => i.Fields[Templates.ConstructionProgressArticle.Fields.ArticleDate]?.Value).ToArray();
        }

        private static Item[] FilterArticlesByMonth(string filterValue)
        {
            var yearValue = filterValue.Split('-')[1];
            var allItemsWithinYear = Context.Item.Axes.SelectItems(
                "./*[@@name ='" + yearValue + "']/*[@@templateid ='" + Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage + "']");

            return allItemsWithinYear?.Where(item => item.GetItemMonthYearDate(Templates.ConstructionProgressArticle.Fields.ArticleDate).Equals(filterValue))
                .OrderByDescending(i => i.Fields[Templates.ConstructionProgressArticle.Fields.ArticleDate]?.Value).ToArray();
        }

        private static Item[] FilterArticlesByQuarter(string filterValue)
        {
            var filterValues = filterValue.Split('-');
            int.TryParse(filterValues[0], out var quarterValue);
            int.TryParse(filterValues[1], out var yearValue);

            if (quarterValue == 0 || yearValue == 0)
            {
                return new Item[] { };
            }

            var articlesWithinYear = Context.Item.Axes.SelectItems(
                "./*[@@name ='" + filterValues[1] + "']/*[@@templateid ='" + Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage + "']");

            return articlesWithinYear?.Where(item => item.GetQuarter(Templates.ConstructionProgressArticle.Fields.ArticleDate) == quarterValue)
                .OrderByDescending(i => i.Fields[Templates.ConstructionProgressArticle.Fields.ArticleDate]?.Value).ToArray();
        }

        private List<ConstructionProgressArticle> PopulateArticles(IEnumerable<Item> items)
        {
            var articles = new List<ConstructionProgressArticle>();

            articles.AddRange(items.Select(item => new ConstructionProgressArticle
            {
                Title = item.Fields[Templates.ConstructionProgressArticle.Fields.PageTitle.ToString()].Value,
                Description = item.Fields[Templates.ConstructionProgressArticle.Fields.Description.ToString()].Value,
                Image = MediaItemHelper.GetImageData(item, Templates.ConstructionProgressArticle.Fields.Image),
                ViewButton = new ViewButton
                {
                    Name = _dictionaryExtensions.Dictionary("/MyHomePlus/ViewProgress", "View Progress"),
                    Url = LinkManager.GetItemUrl(item),
                    Tooltip = _dictionaryExtensions.Dictionary("/MyHomePlus/ViewProgress", "View Progress")
                }
            }));

            return articles;
        }

        private static Item[] GetAllArticles()
        {
           var results = Context.Item.Axes.SelectItems(
                "./*[@@templateid ='" + Foundation.BaseTemplates.Templates.Folders
                                          .ConstructionProgressArticleYearFolder
                                      + "']/*[@@templateid ='" + Foundation.BaseTemplates.Templates.MyHomePlusPages
                                          .MyHomePlusConstructionProgressArticlePage + "']");
            return results?.OrderByDescending(i => i.Fields[Templates.ConstructionProgressArticle.Fields.ArticleDate]?.Value).ToArray();
        }

        #endregion ConstructionProgress

        #region FilingCabinet
        public void GetIconPath(AdminPlusDocument data)
        {
            var iconsFolderPath = Settings.GetSetting(Constants.FilingCabinet.FilingCabinetIconsPath);
            var iconItem = ItemExtensions.GetItemByPath(iconsFolderPath, false).GetChildren()
                .FirstOrDefault(q => q.Name.Equals(data.Type.ToLower()));

            var emptyIconPath = Settings.GetSetting(Constants.FilingCabinet.FilingCabinetEmptyIcon);
            var emptyIcon = ItemExtensions.GetItemByPath(emptyIconPath, false);

            data.Type = iconItem != null
                ? MediaItemHelper.GetImageData(iconItem, Templates.FilingCabinetIcons.Fields.Icon).Path
                : MediaItemHelper.GetImageData(emptyIcon, Templates.FilingCabinetIcons.Fields.Icon).Path;
        }

        public string GetFilingCabinetCategory(string type = "")
        {
            var categoryValue = "";
            var itemsFolderPath = Settings.GetSetting(Constants.FilingCabinet.FilingCabinetItemsPath);

            if (!string.IsNullOrWhiteSpace(type))
            {
                var item = ItemExtensions.GetItemByPath(itemsFolderPath, false).GetChildren()
                    .FirstOrDefault(q => q.Fields[Templates.FilingCabinetItems.Fields.DataId].Value.ToLower().Equals(type.ToLower()));

                if (item != null)
                {
                    categoryValue = item[Templates.FilingCabinetItems.Fields.CategoryType];
                }
            }

            return categoryValue;
        }

        public AdminPlusProperty GetFilingCabinetItems(string siteCode, string plotCode, string categoryType = "")
        {
            categoryType = GetFilingCabinetCategory(categoryType);
            var email = GetUserEmail();

            return _adminPlusPropertyService.GetAdminPlusProperty(email, siteCode, plotCode, categoryType);
        }

        public List<Item> GetAllTabItems()
        {
            var dataSource = ItemExtensions.GetRenderingDataSourceItem();
            var tabItems = new List<Item>();

            return dataSource == null ? tabItems : ((MultilistField)dataSource.Fields[Templates.FilingCabinet.Fields.SourceItems]).GetItems().ToList();
        }

        public string GetComponentTitle()
        {
            var dataSource = ItemExtensions.GetRenderingDataSourceItem();
            return dataSource == null ? string.Empty : dataSource.Fields[Templates.FilingCabinet.Fields.Title]?.Value;
        }
        #endregion

        #region UserInfo
        public string GetUserEmail()
        {
            var userProfile = _sessionManagerService.GetSessionValue<ContactInformation>(Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);
            return userProfile?.Email;
        }

        #endregion

        #region Guide
        public GuideModel GetGuide()
        {
            var dataSourceId = ItemExtensions.GetRenderingDatasourceField();

            if (string.IsNullOrEmpty(dataSourceId))
            {
                return default;
            }

            var dataSource = Context.Database.GetItem(dataSourceId);

            if (dataSource == null)
            {
                return default;
            }

            var guide = new GuideModel
            {
                Item = dataSource,
                Title = dataSource.Fields[Templates.Guide.Fields.Title]?.Value,
                Image = MediaItemHelper.GetImageData(dataSource, Templates.Guide.Fields.Image),
                SubSectionsHeadingLabel = dataSource.Fields[Templates.Guide.Fields.SubSectionsHeadingLabel]?.Value,
                DownloadSectionHeadingLabel = dataSource.Fields[Templates.Guide.Fields.DownloadSectionHeadingLabel]?.Value
            };

            return guide;
        }
        #endregion

        #region OptionAndChoices

        public AdminPlusProperty GetOptionAndChoicesForProperty(string userEmail, string siteCode, string plotCode, string marketingNumber= "")
        {
            //This is a mock for Sitecore Experience Editor
            if (Context.PageMode.IsExperienceEditor || Context.PageMode.IsPreview)
            {
                return new AdminPlusProperty()
                {
                    Action = true,
                    BuyingGuide = true,
                    FillingCabinet = new List<AdminPlusFilingCabinet>() {
                        new AdminPlusFilingCabinet() {
                            Id = "id1",
                            Title = "Title1",
                            Documents = new List<AdminPlusDocument>() {
                                new AdminPlusDocument() {
                                    Title = "Document1",
                                    Id = 102,
                                    Date = "2021-05-05T07:14:49.178Z",
                                    DownloadUrl = "Document1 Url",
                                    FileSize = "275",
                                    Type ="jpeg"
                                }
                            },
                        }
                    },
                    LanguageCode = "en",
                    LivingGuide = true,
                    OptionsAndChoices = true,
                    OptionsAndChoicesDeadline = DateTime.Parse("2021-06-30T23:59:59+01:00"),
                    OptionsAndChoicesStatus = 0,
                    PlotCode = plotCode,
                    SiteCode = siteCode,
                    MarketingNumber = marketingNumber,
                    UpgradeDeadline = DateTime.Parse("2021-05-05T07:14:49.178Z"),
                    UpgradeStatus = 1,
                    Upgrades = true
                };
            }
            var userPropertyData = _adminPlusPropertyService.GetAdminPlusProperty(userEmail, siteCode, plotCode, string.Empty, marketingNumber);
            return userPropertyData;

        }
        #endregion

        public Item GetMhpDynamicPage(string settingName)
        {
            var path = Settings.GetSetting(settingName);
            return string.IsNullOrWhiteSpace(path) ? null : ItemExtensions.GetItemByPath(path, false);
        }

        #region RTE replacements
        public string GetFinalHtmlText(string text, IDictionary<string, string> replacements)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            var finalString = new StringBuilder(text);
            foreach (var replacement in replacements)
            {
                finalString.Replace(replacement.Key, replacement.Value);
            }

            return finalString.ToString();
        }

        public string GetContactTeamUrl(Item developmentItem)
        {
            using (new SecurityDisabler())
            {
                return developmentItem != null
                    ? developmentItem.LinkFieldUrl(Templates.Pages.MyHomePlusDevelopmentPage.Fields.MeetTheTeam)
                    : string.Empty;
            }
        }        
        #endregion
    }
}
