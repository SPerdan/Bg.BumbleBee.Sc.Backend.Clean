using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Models.MhpPropertiesSearch;
using BG.Feature.Navigation.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.SessionManager.Services;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Data.Managers;
using Sitecore.Diagnostics;
using Sitecore.Links;
using Sitecore.Security.Accounts;
using System;
using System.Collections.Generic;
using System.Linq;
using Sitecore.Express;

namespace BG.Feature.Navigation.Services
{
    public class NavigationService : INavigationService
    {
        private readonly INavigationRepository _navigationRepository;
        private readonly ISessionManagerService _sessionManagerService;
        private readonly IMyHomePlusPropertySearchService _myHomePlusPropertySearchService;

        private static readonly int MenuMaxElementsTakenThirdLevel = Settings.GetIntSetting(Constants.TopNavigation.MenuMaxElementsTakenThirdLevel, Constants.TopNavigation.MenuMaxElementsTakenThirdLevelDefault);
        private static readonly int NoOfItemsInSubmenuColumn = Settings.GetIntSetting(Constants.TopNavigation.NoOfItemsInSubmenuColumn, Constants.TopNavigation.NoOfItemsInSubmenuColumnDefault);

        public NavigationService(INavigationRepository navigationRepository,
            ISessionManagerService sessionManagerService,
            IMyHomePlusPropertySearchService myHomePlusPropertySearchService)
        {
            _navigationRepository = navigationRepository;
            _sessionManagerService = sessionManagerService;
            _myHomePlusPropertySearchService = myHomePlusPropertySearchService;
        }

        public IEnumerable<TopNavigationElementModel> GetPrimaryMenu()
        {
            try
            {
                var navItemsSelected = _navigationRepository.GetItemsFromNavigationSettings();
                return MapFirstLevelMenu(navItemsSelected);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return new List<TopNavigationElementModel>();
        }

        public IEnumerable<BreadcrumbsModel> MapBreadcrumbItems()
        {
            List<Item> items = new List<Item>();
            if (ItemExtensions.IsMyHomePlusItem(Context.Item))
            {
                items = GetMyHomePlusItems().ToList();
            }
            else if (ItemExtensions.IsMyHomePlusExtendedItem(Context.Item))
            {
                items = GetMyHomePlusExtendedItems().ToList();
            }
            else
            {
                items = _navigationRepository.GetBreadcrumbItems(ItemExtensions.GetHomeItemByPath(), Context.Item).ToList();
            }

            var breadcrumbNavigation = new List<BreadcrumbsModel>();

            if (!items.Any())
            {
                return breadcrumbNavigation;
            }

            foreach (var item in items)
            {
                var modelItem = new BreadcrumbsModel();

                var pageTitleFieldValue = item.Fields[Templates.Breadcrumbs.Fields.MenuTitle].Value;

                modelItem.Title = !string.IsNullOrWhiteSpace(pageTitleFieldValue) ? pageTitleFieldValue : item.Name;

                if (item.ID.Equals(Context.Item.ID))
                {
                    modelItem.Active = true;
                }
                else
                {
                    modelItem.Url = item.Url();
                }

                breadcrumbNavigation.Add(modelItem);
            }

            return breadcrumbNavigation;
        }

        public TopNavigationIconModel GetIconItem()
        {
            return GetNavigationIconItem();
        }

        public TopNavigationProfileIconModel GetMyHomeIconItem()
        {
            var sourceItem = ItemExtensions.GetRenderingDataSourceItem();
            var model = new TopNavigationProfileIconModel();

            var iconValue = string.Empty;

            if (sourceItem == null)
            {
                return model;
            }

            var iconItemId = sourceItem.Fields[Templates.TopNavigationProfileIcon.Fields.Icon].Value;

            if (!string.IsNullOrWhiteSpace(iconItemId))
            {
                var iconItem = ItemExtensions.GetItemById(new ID(iconItemId));

                if (iconItem != null)
                {
                    model.IconName = iconItem.Fields[Templates.TopNavigationProfileIcon.Fields.Text].Value;
                    model.IconId = iconItem.Fields[Templates.TopNavigationProfileIcon.Fields.IconId].Value;
                }

                iconValue = ItemExtensions.GetItemById(new ID(iconItemId))
                    .Fields[Templates.TopNavigationProfileIcon.Fields.Text].Value;
            }

            model.IconName = iconValue;

            var titleFieldValue = sourceItem.Fields[Templates.TopNavigationProfileIcon.Fields.Title].Value;

            if (titleFieldValue != null)
            {
                model.Title = titleFieldValue;
            }

            var defaultUrl = sourceItem.LinkFieldUrl(Templates.TopNavigationProfileIcon.Fields.DefaultLink);
            model.DefaultUrl = string.IsNullOrEmpty(defaultUrl) ? "javascript:void(0);" : defaultUrl;

            var isMhpUser = Context.User.IsInRole(Role.FromName(Settings.GetSetting(Foundation.Utilities.Constants.SettingsItems.MhpUserRole)));

            var mhpSecondaryLink = sourceItem.LinkFieldUrl(Templates.TopNavigationProfileIcon.Fields.MhpSecondaryLink);
            var secondaryLink = sourceItem.LinkFieldUrl(Templates.TopNavigationProfileIcon.Fields.SecondaryLink);

            var secondaryUrl = isMhpUser ? mhpSecondaryLink
                : secondaryLink;

            model.SecondaryUrl = string.IsNullOrEmpty(secondaryUrl) ? defaultUrl : secondaryUrl;

            model.ProfileLabel = sourceItem.Fields[Templates.TopNavigationProfileIcon.Fields.Label]?.Value;

            var contactInformation = _sessionManagerService.GetSessionValue<ContactInformation>(Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

            if (contactInformation == null)
            {
                return model;
            }

            model.UserProfileExist = true;
            model.UserFirstName = contactInformation.FirstName;

            return model;
        }

        private IEnumerable<Item> GetMyHomePlusItems()
        {
            var items = new List<Item>();

            if (Context.Item.TemplateID == Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyDetailsPage ||
                Context.Item.TemplateID == Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusOptionsAndChoicesPage ||
                Context.Item.TemplateID == Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusUpgradesPage)
            {
                var siteCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.SiteCode.Description()).RemoveSpecialCharacters(true);
                var plotCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PlotCode.Description()).RemoveSpecialCharacters(true);

                if (string.IsNullOrWhiteSpace(siteCode) || string.IsNullOrWhiteSpace(plotCode))
                {
                    return items;
                }

                var query = new MhpPropertySearchQuery
                {
                    PlotCode = plotCode,
                    SiteCode = siteCode
                };

                var propertyItem = _myHomePlusPropertySearchService.SearchProperty(query);
                if (propertyItem == null)
                {
                    return items;
                }

                var mhpRootItem = _navigationRepository.GetMyHomePlusRootItem(propertyItem);
                items = _navigationRepository.GetBreadcrumbItems(mhpRootItem, propertyItem, true).ToList();
            }
            else
            {
                var mhpRootItem = _navigationRepository.GetMyHomePlusRootItem(Context.Item);
                items = _navigationRepository.GetBreadcrumbItems(mhpRootItem, Context.Item).ToList();
            }

            return items;
        }

        private IEnumerable<Item> GetMyHomePlusExtendedItems()
        {
            var mhpRootItem = ItemExtensions.GetReferencedItem(
                Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MhpRedirectAfterSignIn,
                Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);

            var items = _navigationRepository.GetBreadcrumbItems(mhpRootItem, mhpRootItem, true).ToList();

            return items;
        }

        #region TopNavigation methods

        private TopNavigationIconModel GetNavigationIconItem()
        {
            var sourceItem = ItemExtensions.GetRenderingDataSourceItem();
            var model = new TopNavigationIconModel();
            var iconValue = string.Empty;

            if (sourceItem == null)
            {
                return model;
            }

            var iconItemId = sourceItem.Fields[Templates.TopNavigationIcon.Fields.Icon].Value;

            if (!string.IsNullOrWhiteSpace(iconItemId))
            {
                var iconItem = ItemExtensions.GetItemById(new ID(iconItemId));

                if (iconItem != null)
                {
                    model.IconName = iconItem.Fields[Templates.TopNavigationIcon.Fields.Text].Value;
                    model.IconId = iconItem.Fields[Templates.TopNavigationIcon.Fields.IconId].Value;
                }

                iconValue = ItemExtensions.GetItemById(new ID(iconItemId))
                    .Fields[Templates.TopNavigationIcon.Fields.Text].Value;
            }

            model.IconName = iconValue;

            var titleField = sourceItem.Fields[Templates.TopNavigationIcon.Fields.Title].Value;

            if (titleField != null)
            {
                model.Title = titleField;
            }

            var url = sourceItem.LinkFieldUrl(Templates.TopNavigationIcon.Fields.Link);
            if (string.IsNullOrEmpty(url))
            {
                url = "javascript:void(0);";
            }

            model.Url = url;

            return model;
        }

        private static IEnumerable<TopNavigationElementModel> MapFirstLevelMenu(IEnumerable<Item> navigationItems)
        {
            var topNavigation = new List<TopNavigationElementModel>();
            var maxColumns = Settings.GetIntSetting(Constants.TopNavigation.MaxColumns, Constants.TopNavigation.MaxColumnsDefault);
            var maxColumnsDevelopments = Settings.GetIntSetting(Constants.TopNavigation.DevelopmentsMaxColumns, Constants.TopNavigation.DevelopmentsMaxColumnsDefault);

            foreach (var scNavigationItem in navigationItems)
            {
                var modelItem = new TopNavigationElementModel
                {
                    Title = scNavigationItem[Templates.NavigationSettings.Fields.MenuTitle],
                    ToolTip = scNavigationItem[Templates.NavigationSettings.Fields.ToolTip]
                };

                if (scNavigationItem.TemplateID.Equals(Templates.PageTemplatesIds.RedirectPageTemplateID))
                {
                    LinkField linkField = scNavigationItem.Fields[Templates.NavigationSettings.Fields.LinkID];
                    modelItem.Url = linkField.Url;
                    modelItem.Target = linkField.Target;
                }
                else
                {
                    modelItem.Url = LinkManager.GetItemUrl(scNavigationItem);
                }

                modelItem.ID = scNavigationItem.ID;
                modelItem.IsActive = modelItem.ID.Equals(Context.Item.ID) || Context.Item.Axes.IsDescendantOf(scNavigationItem);

                if (scNavigationItem.HasChildren)
                {
                    GetSecondLevelMenuData(modelItem, scNavigationItem, maxColumnsDevelopments, maxColumns);

                    GetMenuCards(modelItem, scNavigationItem, maxColumnsDevelopments, maxColumns);
                }

                topNavigation.Add(modelItem);
            }

            return topNavigation;
        }

        private static void GetMenuCards(TopNavigationElementModel modelItem, Item scNavigationItem, int maxColumnsDevelopments, int maxColumns)
        {
            var cards = new List<SubMenuCard>();
            var cardImage1 = MediaItemHelper.GetImageData(scNavigationItem, Templates.NavigationSettings.Fields.SubmenuCardImage1);
            ImageField cardImageField1 = scNavigationItem.Fields[Templates.NavigationSettings.Fields.SubmenuCardImage1];
            var cardLink1 = scNavigationItem.GetLinkWithProperties(Templates.NavigationSettings.Fields.SubmenuCardLink1);
            if (!string.IsNullOrWhiteSpace(cardImage1.Path) && !string.IsNullOrWhiteSpace(cardLink1.TargetUrl))
            {
                var submenuCardModel = new SubMenuCard
                {
                    CardImage = cardImage1.Path,
                    CardImageAlt = cardImage1.Alt,
                    CardLink = cardLink1.TargetUrl,
                    CardLinkText = cardLink1.Text,
                    CardLinkTarget = cardLink1.Target,
                    CardLinkTooltip = cardLink1.Tooltip,
                    CardImageField = cardImageField1
                };

                cards.Add(submenuCardModel);
            }
            var cardImage2 = MediaItemHelper.GetImageData(scNavigationItem, Templates.NavigationSettings.Fields.SubmenuCardImage2);
            ImageField carImageField2 = scNavigationItem.Fields[Templates.NavigationSettings.Fields.SubmenuCardImage2];
            var cardLink2 = scNavigationItem.GetLinkWithProperties(Templates.NavigationSettings.Fields.SubmenuCardLink2);
            if (!string.IsNullOrWhiteSpace(cardImage2.Path) && !string.IsNullOrWhiteSpace(cardLink2.TargetUrl))
            {
                var submenuCardModel = new SubMenuCard
                {
                    CardImage = cardImage2.Path,
                    CardImageAlt = cardImage2.Alt,
                    CardLink = cardLink2.TargetUrl,
                    CardLinkText = cardLink2.Text,
                    CardLinkTarget = cardLink2.Target,
                    CardLinkTooltip = cardLink2.Tooltip,
                    CardImageField = carImageField2
                };

                cards.Add(submenuCardModel);
            }
            var cardImage3 = MediaItemHelper.GetImageData(scNavigationItem, Templates.NavigationSettings.Fields.SubmenuCardImage3);
            ImageField cardImageField3 = scNavigationItem.Fields[Templates.NavigationSettings.Fields.SubmenuCardImage3];
            var cardLink3 = scNavigationItem.GetLinkWithProperties(Templates.NavigationSettings.Fields.SubmenuCardLink3);
            if (!string.IsNullOrWhiteSpace(cardImage3.Path) && !string.IsNullOrWhiteSpace(cardLink3.TargetUrl))
            {
                var submenuCardModel = new SubMenuCard
                {
                    CardImage = cardImage3.Path,
                    CardImageAlt = cardImage3.Alt,
                    CardLink = cardLink3.TargetUrl,
                    CardLinkText = cardLink3.Text,
                    CardLinkTarget = cardLink3.Target,
                    CardLinkTooltip = cardLink3.Tooltip,
                    CardImageField = cardImageField3
                };

                cards.Add(submenuCardModel);
            }

            int noOfCardsAllowed;
            if (modelItem.IsSpecialTemplate)
            {
                noOfCardsAllowed = maxColumnsDevelopments - modelItem.NoOfColumns;
            }
            else
            {
                noOfCardsAllowed = maxColumns - modelItem.NoOfColumns;
            }

            modelItem.SubMenuCards = cards.Take(noOfCardsAllowed);
        }

        private static void GetSecondLevelMenuData(TopNavigationElementModel modelItem, Item scNavigationItem, int maxColumnsDevelopments, int maxColumns)
        {
            var itemChildrenList = MultilistFieldHelper.MapListOfAllowedItems(scNavigationItem.GetChildren()).ToList();

            if (!itemChildrenList.Any())
            {
                return;
            }

            modelItem.IsSpecialTemplate = itemChildrenList.Any(x => x.TemplateID.Equals(Templates.PageTemplatesIds.DevelopmentsProjects));

            if (modelItem.IsSpecialTemplate)
            {
                var specialPages = itemChildrenList.ExceptWhere(x =>
                                    x.TemplateID.Equals(Templates.PageTemplatesIds.DevelopmentsProjects));
                modelItem.SecondSpecialLevelList = MapSecondLevelMenu(specialPages);

                var theRestOfPages = itemChildrenList
                                .ExceptWhere(x => !x.TemplateID.Equals(Templates.PageTemplatesIds.DevelopmentsProjects)).ToList();
                modelItem.SecondLevelList = MapSecondLevelMenu(theRestOfPages);

                var noOfItemsOnColumn = Sitecore.Configuration.Settings.GetIntSetting(
                    Constants.TopNavigation.NoOfItemsInSubmenuColumn,
                    Constants.TopNavigation.NoOfItemsInSubmenuColumnDefault);
                var theRestOfPagesCount = theRestOfPages.Count + 1;
                var columnsCount = SiteHtmlHelper.GetNoOfItemsPerColumn(theRestOfPagesCount, noOfItemsOnColumn);
                modelItem.NoOfColumns = columnsCount > maxColumns ? maxColumnsDevelopments : columnsCount;
            }
            else
            {
                modelItem.SecondLevelList = MapSecondLevelMenu(itemChildrenList);

                var noOfItemsOnColumn = Sitecore.Configuration.Settings.GetIntSetting(
                    Constants.TopNavigation.NoOfItemsInSubmenuColumn,
                    Constants.TopNavigation.NoOfItemsInSubmenuColumnDefault);
                var listCount = itemChildrenList.Count + 1; //ui counts the parent non-link in the list when dividing columns
                var columnsCount = SiteHtmlHelper.GetNoOfItemsPerColumn(listCount, noOfItemsOnColumn);
                modelItem.NoOfColumns = columnsCount > maxColumns ? maxColumns : columnsCount;
            }
        }

        private static IEnumerable<SecondLevelElementModel> MapSecondLevelMenu(IEnumerable<Item> secondLevelItems)
        {
            var secondLevelNavigation = new List<SecondLevelElementModel>();
            var maxColumns = Settings.GetIntSetting(Constants.TopNavigation.MaxColumns,
                Constants.TopNavigation.MaxColumnsDefault);

            foreach (var scNavigationItem in secondLevelItems)
            {
                var modelItem = new SecondLevelElementModel
                {
                    Title = scNavigationItem[Templates.NavigationSettings.Fields.MenuTitle],
                    ToolTip = scNavigationItem[Templates.NavigationSettings.Fields.ToolTip]
                };

                if (scNavigationItem.TemplateID.Equals(Templates.PageTemplatesIds.RedirectPageTemplateID))
                {
                    LinkField linkField = scNavigationItem.Fields[Templates.NavigationSettings.Fields.LinkID];
                    modelItem.Url = linkField.Url;
                    modelItem.Target = linkField.Target;
                }
                else
                {
                    modelItem.Url = LinkManager.GetItemUrl(scNavigationItem);
                }

                if (scNavigationItem.HasChildren)
                {
                    GetThirdLevelMenuData(scNavigationItem, modelItem, maxColumns);
                }

                secondLevelNavigation.Add(modelItem);
            }

            return secondLevelNavigation;
        }

        private static void GetThirdLevelMenuData(Item scNavigationItem, SecondLevelElementModel modelItem, int maxColumns)
        {
            var grandChildItemList = GetGrandChildItemList(scNavigationItem).ToList();
            var grandChildItemListCount = grandChildItemList.Count;

            if (grandChildItemListCount <= 0)
            {
                return;
            }

            modelItem.SecondLevelHasChildren = true;
            modelItem.ThirdLevelList = MapThirdLevelMenu(grandChildItemList);

            var columnsCount = SiteHtmlHelper.GetNoOfItemsPerColumn(grandChildItemListCount, NoOfItemsInSubmenuColumn);
            modelItem.NoOfColumnsSecondLevel = columnsCount > maxColumns ? maxColumns : columnsCount;
        }

        private static IEnumerable<Item> GetGrandChildItemList(Item scNavigationItem)
        {
            var grandChildItemList = new List<Item>();
            foreach (Item item in scNavigationItem.GetChildren())
            {
                if (item.TemplateID == Foundation.BaseTemplates.Templates.Folders.Folder || item.TemplateID == Foundation.BaseTemplates.Templates.Folders.NewsYearFolder)
                {
                    GetThirdLevelItemsUnderFolder(grandChildItemList, item, MenuMaxElementsTakenThirdLevel);
                }
                else
                {
                    if (item.TemplateID == Foundation.BaseTemplates.Templates.BgWebsite.Page.ID
                        || item.TemplateID == Templates.PageTemplatesIds.RedirectPageTemplateID
                        || TemplateManager.GetTemplate(item).GetBaseTemplates()
                            .Select(t => t.ID).Contains(Templates.PageTemplatesIds.BasePageTemplateID))
                    {
                        var isAllowedItem = MultilistFieldHelper.IsItemAllowed(item);

                        if (grandChildItemList.Count < MenuMaxElementsTakenThirdLevel && isAllowedItem)
                            grandChildItemList.Add(item);
                    }
                }
            }
            return grandChildItemList;
        }

        private static void GetThirdLevelItemsUnderFolder(ICollection<Item> grandChildItemList, Item item, int maxElementsTaken)
        {
            var allowedItems = MultilistFieldHelper.MapListOfAllowedItems(item.GetChildren()).ToList();
            if (!allowedItems.Any())
            {
                return;
            }

            foreach (var allowedItem in allowedItems)
            {
                if (grandChildItemList.Count == maxElementsTaken)
                {
                    return;
                }

                grandChildItemList.Add(allowedItem);
            }
        }

        private static IEnumerable<ThirdLevelElementModel> MapThirdLevelMenu(IEnumerable<Item> thirdLevelItems)
        {
            var thirdLevelNavigation = new List<ThirdLevelElementModel>();

            foreach (var scNavigationItem in thirdLevelItems)
            {
                var modelItem = new ThirdLevelElementModel
                {
                    Title = scNavigationItem[Templates.NavigationSettings.Fields.MenuTitle],
                    ToolTip = scNavigationItem[Templates.NavigationSettings.Fields.ToolTip]
                };

                if (scNavigationItem.TemplateID.Equals(Templates.PageTemplatesIds.RedirectPageTemplateID))
                {
                    LinkField linkField = scNavigationItem.Fields[Templates.NavigationSettings.Fields.LinkID];
                    modelItem.Url = linkField.Url;
                    modelItem.Target = linkField.Target;
                }
                else
                {
                    modelItem.Url = LinkManager.GetItemUrl(scNavigationItem);
                }

                thirdLevelNavigation.Add(modelItem);
            }

            return thirdLevelNavigation;
        }
        #endregion
    }
}