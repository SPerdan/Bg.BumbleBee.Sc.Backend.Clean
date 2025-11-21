using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.AvailableUnits;
using BG.Feature.Developments.Models.DevelopmentsSearchPage;
using BG.Feature.Developments.Models.LocalArea;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Foundation.AzureSearch.Models.GeoLocation;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.BumbleBeeScSettings.Models.Development;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Layouts;
using Sitecore.Links;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace BG.Feature.Developments.Repositories
{
    public class DevelopmentsRepository : BaseSitecoreRepository, IDevelopmentsRepository
    {
        private readonly IMediaItemExtensions _mediaItemExtensions;

        private readonly IDictionaryExtensions _dictionaryExtensions;

        private readonly ICookiesService _cookiesService;

        private readonly IDevelopmentsSearchService _developmentsSearchService;

        public DevelopmentsRepository(IMediaItemExtensions mediaItemExtensions,
            IDictionaryExtensions dictionaryExtensions,
            ICookiesService cookiesService,
            IDevelopmentsSearchService developmentsSearchService)
        {
            _mediaItemExtensions = mediaItemExtensions;
            _dictionaryExtensions = dictionaryExtensions;
            _cookiesService = cookiesService;
            _developmentsSearchService = developmentsSearchService;
        }

        #region Local Areas

        public LocalAreaItem GetLocalAreaItems(string componentDataSourceId, Item developmentPage, string propertyLatitude = null, string propertyLongitude = null)
        {
            var categoriesList = new List<Category>();

            try
            {
                var componentDataSource = Context.Database.GetItem(componentDataSourceId);

                if (componentDataSource == null)
                {
                    return new LocalAreaItem();
                }

                IEnumerable<Item> localAreaItems;

                int maxPins = Constants.LocalArea.MaxPins;

                var groupWebsite = ItemExtensions.GetItemByPath(Context.Site.ContentStartPath, false);

                if (groupWebsite != null && int.TryParse(groupWebsite[Templates.LayoutTheme.Fields.LocalArea.MaxPins], out var value))
                {
                    maxPins = value;
                }

                localAreaItems = ItemExtensions.GetMultilistItems(componentDataSource, Templates.LocalAreas.Fields.List).Take(maxPins);

                foreach (var item in localAreaItems)
                {
                    if (GetCategoryItem(item, out var category) && category.Subcategories?.FirstOrDefault() != null)
                    {
                        categoriesList.Add(category);
                    }
                }

                var localAreas = new LocalAreaItem()
                {
                    Development = GetDevelopmentPageLocalAreaDetails(developmentPage, propertyLatitude, propertyLongitude),
                    Categories = categoriesList.GroupBy(gc => gc.Title)
                        .Select(rec => new Category()
                        {
                            Title = rec.Key,
                            Subcategories = rec.GroupBy(gsc => gsc.Subcategories.FirstOrDefault()?.Title)
                                .Select(rescue => new SubCategory()
                                {
                                    Title = rescue.Select(i => i.Subcategories.FirstOrDefault()?.Title).FirstOrDefault(),
                                    Icon = rescue.Select(i => i.Subcategories.FirstOrDefault()?.Icon).FirstOrDefault(),
                                    Places = rescue.SelectMany(p => p.Subcategories.FirstOrDefault()?.Places)
                                }).OrderBy(sc => sc.Title)
                        }).OrderBy(gc => gc.Title).ToList(),
                    Configuration = GetLocalAreaConfiguration(componentDataSource)
                };

                return localAreas;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

        private LocalAreaConfig GetLocalAreaConfiguration(BaseItem currentItem)
        {
            int.TryParse(currentItem.Fields[Templates.LocalAreas.Fields.ZoomLevel]?.Value,
                out var zoomLevel);

            return new LocalAreaConfig
            {
                ApplyButtonAriaLabel = _dictionaryExtensions.Dictionary(
                    Settings.GetSetting(Constants.LocalArea.ApplyButtonAriaLabelDictionaryPath), Constants.LocalArea.ApplyButtonAriaLabel),
                ApplyButtonLabel = _dictionaryExtensions.Dictionary(
                    Settings.GetSetting(Constants.LocalArea.ApplyButtonLabelDictionaryPath), Constants.LocalArea.ApplyButtonAriaLabel),
                ButtonOnMobile = _dictionaryExtensions.Dictionary(
                    Settings.GetSetting(Constants.LocalArea.ButtonOnMobileDictionaryPath), Constants.LocalArea.ButtonOnMobile),
                ButtonOnMobileAriaLabel = _dictionaryExtensions.Dictionary(
                    Settings.GetSetting(Constants.LocalArea.ButtonOnMobileAriaLabelDictionaryPath), Constants.LocalArea.ButtonOnMobileAriaLabel),
                CancelButtonAriaLabel = _dictionaryExtensions.Dictionary(
                    Settings.GetSetting(Constants.LocalArea.CancelButtonAriaLabelDictionaryPath), Constants.LocalArea.CancelButtonAriaLabel),
                CancelButtonLabel = _dictionaryExtensions.Dictionary(
                    Settings.GetSetting(Constants.LocalArea.CancelButtonLabelDictionaryPath), Constants.LocalArea.CancelButtonLabel),
                ClearAllLabel = _dictionaryExtensions.Dictionary(
                    Settings.GetSetting(Constants.LocalArea.ClearAllLabelDictionaryPath), Constants.LocalArea.ClearAllLabel),
                SelectAllLabel = _dictionaryExtensions.Dictionary(
                    Settings.GetSetting(Constants.LocalArea.SelectAllLabelDictionaryPath), Constants.LocalArea.SelectAllLabel),
                ZoomLevel = zoomLevel
            };
        }

        private bool GetCategoryItem(Item currentItem, out Category category)
        {
            category = new Category();
            var categoryItem = currentItem.Fields[Templates.LocalAreaItem.Fields.Category]?.Value;
            if (!string.IsNullOrEmpty(categoryItem))
            {
                category.Title = Context.Database.GetItem(categoryItem)?.Fields[Templates.Category.Fields.Text].Value;
                var subCat = GetSubCategoryItem(currentItem);
                if (subCat != null)
                {
                    category.Subcategories = new List<SubCategory>() { subCat };
                }

                return true;
            }

            return false;
        }

        private SubCategory GetSubCategoryItem(Item currentItem)
        {
            var subCategory = new SubCategory();
            var subCategoryItemId = currentItem.Fields[Templates.LocalAreaItem.Fields.SubCategory]?.Value;
            if (!string.IsNullOrEmpty(subCategoryItemId))
            {
                var subCategoryItem = Context.Database.GetItem(subCategoryItemId);
                if (subCategoryItem != null)
                {
                    subCategory = new SubCategory
                    {
                        Title = subCategoryItem.Fields[Templates.SubCategory.Fields.Text]?.Value,
                        Icon = _mediaItemExtensions.GetImageUrl(subCategoryItem, Templates.SubCategory.Fields.Image),
                        Places = new List<Place>() { GetPlaceItem(currentItem) }
                    };
                }
                else
                {
                    return null;
                }
            }
            return subCategory;
        }

        private Place GetPlaceItem(Item currentItem)
        {
            return new Place
            {
                Title = currentItem.Fields[Templates.LocalAreaItem.Fields.Name]?.Value,
                Address = currentItem.Fields[Templates.LocalAreaItem.Fields.Address]?.Value,
                Latitude = double.Parse(currentItem.Fields[Templates.LocalAreaItem.Fields.Latitude]?.Value ??
                                        string.Empty),
                Longitude = double.Parse(currentItem.Fields[Templates.LocalAreaItem.Fields.Longitude]?.Value ??
                                         string.Empty),
                PostCode = currentItem.Fields[Templates.LocalAreaItem.Fields.PostCode]?.Value,
            };
        }

        private DevelopmentLocalArea GetDevelopmentPageLocalAreaDetails(Item developmentPage, string latitude = null, string longitude = null)
        {
            var developmentLocalAreaDetails = new DevelopmentLocalArea();

            if (developmentPage.TemplateID == Templates.Pages.DevelopmentPage.ID)
            {
                developmentLocalAreaDetails.Name = developmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.PageTitle]?.Value;

                if (!string.IsNullOrWhiteSpace(latitude) && double.TryParse(latitude, out var propertyLatitude))
                {
                    developmentLocalAreaDetails.Latitude = propertyLatitude;
                }
                else if (double.TryParse(developmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.Latitude]?.Value,
                    out var developmentLatitude))
                {
                    developmentLocalAreaDetails.Latitude = developmentLatitude;
                }

                if (!string.IsNullOrWhiteSpace(longitude) && double.TryParse(longitude, out var propertyLongitude))
                {
                    developmentLocalAreaDetails.Longitude = propertyLongitude;
                }
                else if (double.TryParse(developmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.Longitude]?.Value, out var developmentLongitude))
                {
                    developmentLocalAreaDetails.Longitude = developmentLongitude;
                }

                developmentLocalAreaDetails.Icon = _mediaItemExtensions.GetImageUrl(
                    Context.Database.GetItem(developmentPage.ID), Templates.Pages.DevelopmentPage.Fields.Icon);

                if (double.TryParse(developmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.MarketingLatitude]?.Value, out var marketingLatitude))
                {
                    developmentLocalAreaDetails.MarketingLatitude = marketingLatitude;
                }

                if (double.TryParse(developmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.MarketingLongitude]?.Value, out var marketingLongitude))
                {
                    developmentLocalAreaDetails.MarketingLongitude = marketingLongitude;
                }

                developmentLocalAreaDetails.MarketingIcon = _mediaItemExtensions.GetImageUrl(Context.Database.GetItem(developmentPage.ID), Templates.Pages.DevelopmentPage.Fields.MarketingIcon);
            }

            return developmentLocalAreaDetails;
        }

        #endregion Local Areas

        #region Available Units

        public AvailableUnitsKey GetKeyItem(Item currentItem)
        {
            return new AvailableUnitsKey()
            {
                Type = currentItem.Fields[Templates.AvailableUnitsKeyItem.Fields.Text]?.Value ?? string.Empty,
                Color = currentItem.Fields[Templates.AvailableUnitsKeyItem.Fields.Color]?.Value ?? string.Empty,
            };
        }

        public AvailableUnitsItem GetUnitItem(Item currentItem)
        {
            decimal.TryParse(currentItem.Fields[Templates.AvailableUnitsItem.Fields.Sq_ft]?.Value, out var squareFootage);

            return new AvailableUnitsItem()
            {
                UnitBlock = currentItem?.Fields[Templates.AvailableUnitsItem.Fields.Block]?.Value ?? string.Empty,
                UnitName = currentItem?.Fields[Templates.AvailableUnitsItem.Fields.Unit]?.Value ?? string.Empty,
                UnitStatus = GetUnitStatusItem(currentItem),
                UnitTypes = GetUnitTypesItems(currentItem),
                UnitSquareFootage = SiteExtensions.FormatNumber(squareFootage),
                UnitOccupiersButton = GetUnitOccupiersButton(currentItem)
            };
        }

        private Button GetUnitOccupiersButton(BaseItem currentItem)
        {
            ReferenceField occupiersReferenceField = currentItem?.Fields[Templates.AvailableUnitsItem.Fields.Occupiers];
            var valueOccupiers = _dictionaryExtensions.Dictionary(Settings.GetSetting(Constants.AvailableUnits.ValueOccupiersPath), Constants.AvailableUnits.DefaultValueOccupiers);

            return new Button()
            {
                Name = occupiersReferenceField?.TargetItem
                           ?.Fields[Templates.AvailableUnitsOccupiersItem.Fields.Text]?.Value ?? valueOccupiers,
                Url = occupiersReferenceField?.TargetItem?.LinkFieldUrl(Templates.AvailableUnitsOccupiersItem.Fields.Link) ?? string.Empty,
            };
        }

        private static string GetUnitStatusItem(BaseItem currentItem)
        {
            ReferenceField statusReferenceField = currentItem?.Fields[Templates.AvailableUnitsItem.Fields.Status];
            return statusReferenceField?.TargetItem?.Fields[Templates.AvailableUnitsStatusItem.Fields.Text]?.Value ??
                   string.Empty;
        }

        private IEnumerable<AvailableUnitsType> GetUnitTypesItems(Item currentItem)
        {
            var typesItems = ItemExtensions.GetMultilistItems(currentItem, Templates.AvailableUnitsItem.Fields.Type);

            var typesList = new List<AvailableUnitsType>();

            var typeItems = typesItems.ToList();

            if (!typeItems.Any())
            {
                return typesList;
            }

            foreach (var typeItem in typeItems)
            {
                var keyField = typeItem.Fields[Templates.AvailableUnitsTypeItem.Fields.Key];
                ReferenceField typeReferenceField = typeItem.Fields[keyField.ID];
                typesList.Add(new AvailableUnitsType()
                {
                    Name = typeItem.Fields[Templates.AvailableUnitsTypeItem.Fields.Text]?.Value ?? string.Empty,
                    Type = typeReferenceField?.TargetItem?.Fields[Templates.AvailableUnitsKeyItem.Fields.Text]
                        ?.Value ?? string.Empty,
                    Color = typeReferenceField?.TargetItem?.Fields[Templates.AvailableUnitsKeyItem.Fields.Color]
                        ?.Value ?? string.Empty
                });
            }

            return typesList;
        }

        private string GetAvailableUnitsMainTypes(BaseItem commercialUnitPageItem)
        {
            var availableUnitsContainerField = commercialUnitPageItem.Fields[Templates.Pages.CommercialUnitPage.Fields.AvailableUnits];
            if (availableUnitsContainerField == null || string.IsNullOrWhiteSpace(availableUnitsContainerField.Value))
            {
                return string.Empty;
            }

            var availableUnitsContainer = GetItem(new ID(availableUnitsContainerField.Value));
            if (availableUnitsContainer == null)
            {
                return string.Empty;
            }

            var availableUnitsTypes = new List<Item>();
            var availableUnitsItems = availableUnitsContainer.Children.ToList();
            foreach (var availableUnitItem in availableUnitsItems)
            {
                availableUnitsTypes.AddRange(ItemExtensions.GetMultilistItems(availableUnitItem, Templates.AvailableUnitsItem.Fields.Type));
            }

            var mainTypes = GetItem(SitecoreItems.AvailableUnitsSettings.Key).Children.ToList();
            var commercialUnitsTypes = new List<string>();

            foreach (var type in mainTypes)
            {
                if (availableUnitsTypes.Any(a => a.Fields[Templates.AvailableUnitsTypeItem.Fields.Key].Value == type.ID.ToString()))
                {
                    commercialUnitsTypes.Add(type.Fields[Templates.AvailableUnitsKeyItem.Fields.Text].Value);
                }
            }

            return string.Join(" / ", commercialUnitsTypes);
        }

        #endregion Available Units

        public Item GetSource(string componentDataSourceId)
        {
            try
            {
                return Context.Database.GetItem(componentDataSourceId);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

        #region Phases

        public Phase GetPhase(Item item)
        {
            if (item == null)
            {
                return null;
            }

            return new Phase
            {
                Title = item.Fields[Templates.Pages.PhasePage.Fields.Title]?.Value,
                Description = item.Fields[Templates.Pages.PhasePage.Fields.ShortDescription]?.Value,
                Image = item.Fields[Templates.Pages.PhasePage.Fields.Image],
                PageUrl = LinkManager.GetItemUrl(item),
                Available = item.Fields[Templates.Pages.PhasePage.Fields.Available]?.Value
            };
        }

        public IEnumerable<Item> GetSiblingPhases(Item item)
        {
            try
            {
                if (item.TemplateID == Templates.Pages.DevelopmentPage.ID)
                {
                    return item.GetChildren()
                        .Where(x => x.TemplateID == Templates.Pages.PhasePage.ID);
                }

                if (item.TemplateID == Templates.Pages.PhasePage.ID)
                {
                    return item.Parent.GetChildren()
                        .Where(x => x.TemplateID == Templates.Pages.PhasePage.ID && x.ID != item.ID);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return new List<Item>();
        }

        #endregion Phases

        #region Properties

        public ViewButton GetPropertyButton(PropertyItem propertyItem, Item dataSource)
        {
            if (string.Equals(propertyItem.PropertyStatus, Constants.Property.ReservedStatus, StringComparison.CurrentCultureIgnoreCase))
            {
                return new ViewButton()
                {
                    Name = _dictionaryExtensions.Dictionary(Settings.GetSetting(Constants.Property.DisplayReservedStatusPath), Constants.Property.ReservedStatus),
                    Url = string.Empty
                };
            }

            var propertyPageUrl = LinkManager.GetItemUrl(GetItem(SitecoreItems.PropertyItem.ID));
            var developmentPage = dataSource.TemplateID == Templates.Pages.DevelopmentPage.ID ? dataSource : dataSource.Parent;

            propertyPageUrl = AppendQueryStringToUrl(propertyPageUrl, propertyItem, developmentPage);

            return new ViewButton
            {
                Name = _dictionaryExtensions.Dictionary("/ViewProperty", "View property"),
                Url = propertyPageUrl,
                Tooltip = string.Format(_dictionaryExtensions.Dictionary("/ViewPropertyAtDevelopment", "View {0} at {1}"), propertyItem.PropertyNumber, developmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.PageTitle].Value)
            };
        }

        public string GetPropertyUrl(PropertyItem propertyItem, Models.DevelopmentsSearch.DevelopmentItem developmentItem)
        {
            var propertyPageUrl = LinkManager.GetItemUrl(GetItem(SitecoreItems.PropertyItem.ID));
            propertyPageUrl = AppendQueryStringToUrl(propertyPageUrl, propertyItem, developmentItem);
            propertyPageUrl = propertyPageUrl.Replace(" ", "-");
            return propertyPageUrl;
        }

        public string GetPropertyUrl(PropertyItem propertyItem, Item developmentItem)
        {
            var propertyPageUrl = LinkManager.GetItemUrl(GetItem(SitecoreItems.PropertyItem.ID));
            propertyPageUrl = AppendQueryStringToUrl(propertyPageUrl, propertyItem, developmentItem);

            return propertyPageUrl;
        }

        public IEnumerable<Item> GetImageCarouselRenderingSlides(RenderingReference rendering)
        {
            return GetMultiListFieldItemsFromRendering(rendering, Templates.ImageCarousel.Fields.ImageItems);
        }

        public PropertyEnergyEfficiencyRating GetPropertyEnergyEfficiencyRatingData(string currentPropertyEnergyEfficiencyRating, Item currentPage)
        {
            var propertyEnergyEfficiencyRating = new PropertyEnergyEfficiencyRating();

            if (string.IsNullOrWhiteSpace(currentPropertyEnergyEfficiencyRating))
            {
                return propertyEnergyEfficiencyRating;
            }

            propertyEnergyEfficiencyRating.Description = currentPage.Fields[Templates.Pages.PropertyPage.Fields.EnergyEfficiencyRatingDescription]?.Value;

            propertyEnergyEfficiencyRating.CurrentEnergyEfficiencyRate = currentPropertyEnergyEfficiencyRating;
            var energyEfficiencyBandsFolder = GetItem(SitecoreItems.PropertyEnergyEfficiencyBandsFolder.ID);

            if (energyEfficiencyBandsFolder == null)
            {
                return propertyEnergyEfficiencyRating;
            }

            var energyEfficiencyBands = energyEfficiencyBandsFolder.GetChildren().ToList();
            var currentBand = GetCurrentEnergyEfficiencyBand(energyEfficiencyBands, currentPropertyEnergyEfficiencyRating);

            if (currentBand == null)
            {
                return propertyEnergyEfficiencyRating;
            }

            propertyEnergyEfficiencyRating.BandName =
                currentBand.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.Band]?.Value;
            propertyEnergyEfficiencyRating.BandColor =
                currentBand.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.Color]?.Value;
            propertyEnergyEfficiencyRating.BandRange = !string.IsNullOrWhiteSpace(currentBand.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.SuperiorLimit]?.Value)
                ? $"({currentBand.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.InferiorLimit]?.Value}-{currentBand.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.SuperiorLimit]?.Value})"
                : $"({currentBand.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.InferiorLimit]?.Value}+)";

            return propertyEnergyEfficiencyRating;
        }

        public PropertyDescriptionConfiguration GetPropertyDescriptionConfiguration(string propertyCode, string siteCode)
        {
            if (string.IsNullOrWhiteSpace(propertyCode) || string.IsNullOrWhiteSpace(siteCode))
            {
                return new PropertyDescriptionConfiguration();
            }

            var configurationsPath = GetItem(Settings.GetSetting(Constants.Property.DescriptionConfiguration));
            var siteCodeItem = configurationsPath?.Children.SingleOrDefault(t => t.Name == siteCode);
            var configuration = siteCodeItem?.Children.SingleOrDefault(t =>
                t.Fields[Templates.PropertyDescriptionConfiguration.Fields.PropertyCode]?.Value == propertyCode);

            if (configuration == null)
            {
                return new PropertyDescriptionConfiguration();
            }

            return new PropertyDescriptionConfiguration
            {
                PropertyCode = configuration.Fields[Templates.PropertyDescriptionConfiguration.Fields.PropertyCode]?.Value,
                CustomDescription = configuration.Fields[Templates.PropertyDescriptionConfiguration.Fields.CustomDescription]?.Value,
                ShowDynamicsBasedDescription = ((CheckboxField)configuration.Fields[Templates.PropertyDescriptionConfiguration.Fields.ShowDynamicsBasedDescription]).Checked,
                ShowLeftSideDescription = ((CheckboxField)configuration.Fields[Templates.PropertyDescriptionConfiguration.Fields.ShowLeftSideDescription]).Checked
            };
        }

        public PropertyDescription GetPropertyDescription(ID pageId)
        {
            var page = GetItem(pageId);
            if (page == null)
            {
                return new PropertyDescription();
            }

            var link = page.GetLinkWithProperties(Templates.DevelopmentDescriptionItem.Fields
                .DevelopmentDescritionAncor);

            var result = new PropertyDescription
            {
                Address = page.Fields[Templates.Pages.DevelopmentPage.Fields.Address]?.Value,
                Title = page.Fields[Templates.Pages.DevelopmentPage.Fields.PageTitle]?.Value,
                LeftDescription = page.Fields[Templates.DevelopmentDescriptionItem.Fields.DevelopmentDescriptionLeftSideContent]?.Value,
                RightDescription = page.Fields[Templates.DevelopmentDescriptionItem.Fields.DevelopmentDescriptionRightSideContent]?.Value,
                Anchor = new Button
                {
                    Url = link?.TargetUrl,
                    Name = link?.Text
                }
            };

            if (page.TemplateID == Templates.Pages.PhasePage.ID)
            {
                result.DevelopmentTitle = page.Parent?.Fields[Templates.Pages.DevelopmentPage.Fields.PageTitle]?.Value;
            }

            return result;
        }

        public string GetPropertyDescriptionLabel(Item propertyItem, Item patternLabel, ref string type)
        {
            if (propertyItem == null || patternLabel == null
                || propertyItem.TemplateID != Templates.DynamicsData.Property.ID
                || patternLabel.TemplateID != Templates.DescriptionPatternLabel.ID)
            {
                return null;
            }

            var label = patternLabel.Fields[Templates.DescriptionPatternLabel.Fields.LabelSingular]?.Value;
            var propertyField = propertyItem.Fields[patternLabel.Fields[Templates.DescriptionPatternLabel.Fields.FieldName]?.Value];
            if (propertyField == null)
            {
                type = patternLabel.Fields[Templates.DescriptionPatternLabel.Fields.FieldName]?.Value;
            }

            var value = propertyField?.Value;

            if (string.IsNullOrWhiteSpace(value))
            {
                return string.IsNullOrWhiteSpace(type) ? null : label;
            }

            if (!decimal.TryParse(value, out var numericalValue))
            {
                return !string.IsNullOrWhiteSpace(label)
                    ? label.Replace(Constants.Property.PatternLabelToken, value)
                    : label;
            }

            CheckboxField ordinalIndicator = patternLabel.Fields[Templates.DescriptionPatternLabel.Fields.HasOrdinalIndicator];
            var floorDescriptionLabel = Settings.GetSetting(Constants.Property.DescriptionLabelFloor);

            value = GetPropertyDescriptionNumberValue(numericalValue, ordinalIndicator,
                floorDescriptionLabel == patternLabel.Name);

            var result = numericalValue > 1
                ? patternLabel.Fields[Templates.DescriptionPatternLabel.Fields.LabelPlural]?.Value
                : patternLabel.Fields[Templates.DescriptionPatternLabel.Fields.LabelSingular]?.Value;

            if (string.IsNullOrWhiteSpace(result))
            {
                return null;
            }

            result = result.Replace(Constants.Property.PatternLabelToken, value);

            return result;
        }

        public PropertyFeatureArticle GetPropertyFeatureArticle(string siteCode, string propertyCode)
        {
            if (string.IsNullOrWhiteSpace(siteCode) || string.IsNullOrWhiteSpace(propertyCode))
            {
                return new PropertyFeatureArticle();
            }

            var featureArticlesPath = GetItem(Settings.GetSetting(Constants.Property.FeatureArticle));
            var siteCodeItem = featureArticlesPath?.Children.FirstOrDefault(item => item.Name == siteCode);
            var featureArticle = siteCodeItem?.Children.FirstOrDefault(item => item.Fields[Templates.PlotcodeFeatureArticle.Fields.PropertyCode]?.Value == propertyCode);

            if (featureArticle == null)
            {
                return new PropertyFeatureArticle();
            }

            return new PropertyFeatureArticle
            {
                FeatureArticle = featureArticle
            };
        }

        private IEnumerable<Item> GetMultiListFieldItemsFromRendering(RenderingReference rendering, ID multiListFieldId)
        {
            if (string.IsNullOrEmpty(rendering.Settings.DataSource) || string.IsNullOrWhiteSpace(rendering.Settings.DataSource))
            {
                return new List<Item>();
            }
            var dataSourceItem = GetItem(new ID(rendering.Settings.DataSource));

            if (dataSourceItem == null)
            {
                return new List<Item>();
            }

            return ItemExtensions.GetMultilistItems(dataSourceItem, multiListFieldId);
        }

        private IList<KeyValuePair<WebsiteQueryStrings, string>> AppendBaseQueryStringToUrl(PropertyItem propertyItem)
        {
            if (propertyItem == null)
            {
                return new List<KeyValuePair<WebsiteQueryStrings, string>>();
            }

            var queryStrings = new List<KeyValuePair<WebsiteQueryStrings, string>>
            {
                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.PropertyId, propertyItem.PropertyId.ToShortID().ToString()),
                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SiteCode, propertyItem.PropertySiteCode),
                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.PlotCode, propertyItem.PropertyPlotCode),
                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.PlotNumber, propertyItem.PropertyNumber)
            };

            return queryStrings;
        }

        private string AppendQueryStringToUrl(string url, PropertyItem propertyItem, Item developmentPage)
        {
            var queryStrings = AppendBaseQueryStringToUrl(propertyItem);
            if (developmentPage != null)
            {
                queryStrings.Add(new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.DevelopmentId, developmentPage.ID.ToShortID().ToString()));
                queryStrings.Add(new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.DevelopmentName, developmentPage.Name));
            }

            return QueryStringsHelper.AppendQueryStrings(url, queryStrings);
        }

        private string AppendQueryStringToUrl(string url, PropertyItem propertyItem, Models.DevelopmentsSearch.DevelopmentItem developmentItem)
        {
            var queryStrings = AppendBaseQueryStringToUrl(propertyItem);
            if (developmentItem != null)
            {
                queryStrings.Add(new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.DevelopmentId, developmentItem.DevelopmentId.ToShortID().ToString()));
                queryStrings.Add(new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.DevelopmentName, developmentItem.DevelopmentName));
            }

            return QueryStringsHelper.AppendQueryStrings(url, queryStrings);
        }

        private Item GetCurrentEnergyEfficiencyBand(IEnumerable<Item> energyEfficiencyBands, string currentEnergyEfficiencyRating)
        {
            foreach (var band in energyEfficiencyBands)
            {
                int.TryParse(currentEnergyEfficiencyRating, out int intCurrentEnergyEfficiencyRating);
                int.TryParse(band.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.InferiorLimit].Value, out var inferiorLimit);
                int.TryParse(band.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.SuperiorLimit].Value, out var superiorLimit);

                if (!string.IsNullOrWhiteSpace(band.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.InferiorLimit].Value)
                    && intCurrentEnergyEfficiencyRating >= inferiorLimit
                    && string.IsNullOrWhiteSpace(band.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.SuperiorLimit].Value)
                    || !string.IsNullOrWhiteSpace(band.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.SuperiorLimit].Value)
                    && intCurrentEnergyEfficiencyRating <= superiorLimit
                    && string.IsNullOrWhiteSpace(band.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.InferiorLimit].Value)
                    || !string.IsNullOrWhiteSpace(band.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.InferiorLimit].Value)
                    && !string.IsNullOrWhiteSpace(band.Fields[Templates.PropertyEnergyEfficiencyBand.Fields.SuperiorLimit].Value)
                    && intCurrentEnergyEfficiencyRating >= inferiorLimit && intCurrentEnergyEfficiencyRating <= superiorLimit)
                {
                    return band;
                }
            }

            return null;
        }

        #endregion Properties

        #region Developments

        public string GetDevelopmentBrandName(Item development)
        {
            if (development == null)
            {
                return string.Empty;
            }

            var brandItem = Context.Database.GetItem(development.Fields[Templates.Pages.DevelopmentPage.Fields.Brand]?.Value);

            return brandItem == null ? string.Empty : brandItem.Fields[Foundation.BaseTemplates.Templates.Brand.Fields.Name]?.Value;
        }

        public DevelopmentItemForFeed GetDevelopmentForFeed(Item developmentItem)
        {
            if (developmentItem == null)
            {
                return null;
            }

            var developmentItemForFeed = new DevelopmentItemForFeed()
            {
                BrandName = GetDevelopmentBrandName(developmentItem),
                ShortDescription = developmentItem[Templates.Pages.DevelopmentPage.Fields.ShortDescription],
                LeftSideDescription = developmentItem[Templates.DevelopmentDescriptionItem.Fields.DevelopmentDescriptionLeftSideContent],
                MarketingEmail = developmentItem[Templates.Pages.DevelopmentPage.Fields.DevelopmentMarketingEmail],
                CallDescription = developmentItem[Templates.Pages.DevelopmentPage.Fields.CallDescription]
            };

            return developmentItemForFeed;
        }

        public DevelopmentItem PopulateDevelopmentItemStep1(Item developmentPageItem, bool returnBrandData = true)
        {
            Item brandItem = null;

            if (returnBrandData)
            {
                brandItem = Context.Database.GetItem(developmentPageItem
                     .Fields[Templates.Pages.DevelopmentPage.Fields.Brand]?.Value);
            }

            var viewDevelopmentButton = new Button()
            {
                Name = _dictionaryExtensions.Dictionary("/ViewDevelopment", "View development"),
                Url = LinkManager.GetItemUrl(developmentPageItem)
            };

            return new DevelopmentItem()
            {
                Name = developmentPageItem.Fields[Templates.Pages.DevelopmentPage.Fields.PageTitle]?.Value,
                Address = developmentPageItem.Fields[Templates.Pages.DevelopmentPage.Fields.Address]?.Value,
                ShortDescription = developmentPageItem.Fields[Templates.Pages.DevelopmentPage.Fields.ShortDescription]?.Value,
                PreviewImage = MediaItemHelper.GetImageData(developmentPageItem, Templates.Pages.DevelopmentPage.Fields.PreviewImage),
                Brand = brandItem != null ? GetBrandData(brandItem) : null,
                ViewDevelopmentButton = viewDevelopmentButton
            };
        }

        public DevelopmentItem PopulateDevelopmentItemStep2(DevelopmentItem developmentItem, Item developmentPageItem)
        {
            var homeIcon = ItemExtensions.GetItemById(Foundation.BumbleBeeScSettings.SitecoreItems.MediaSettingsItems.HomeIconId);
            var currencyIcon = ItemExtensions.GetItemById(Foundation.BumbleBeeScSettings.SitecoreItems.MediaSettingsItems.CurrencyIconId);
            var callTracking = new CallTracking()
            {
                PhoneNumber = developmentPageItem.Fields[Templates.CallTracking.Fields.PhoneNumber]?.Value
            };

            developmentItem.HomeIcon = homeIcon != null ? MediaItemHelper.GetImageData(homeIcon,
                Foundation.BumbleBeeScSettings.Templates.MediaIconItem.Fields.Icon) : null;
            developmentItem.CurrencyIcon = currencyIcon != null ? MediaItemHelper.GetImageData(currencyIcon,
                Foundation.BumbleBeeScSettings.Templates.MediaIconItem.Fields.Icon) : null;
            developmentItem.CallTracking = callTracking;

            return developmentItem;
        }

        public CommercialUnitItem PopulateCommercialUnitItemDetails(Item commercialUnitPageItem)
        {
            var brandItem = Context.Database.GetItem(commercialUnitPageItem
                .Fields[Templates.Pages.CommercialUnitPage.Fields.Brand]?.Value);

            var viewCommercialUnitsButton = new Button()
            {
                Name = _dictionaryExtensions.Dictionary("/ViewCommercialUnits", "View units"),
                Url = LinkManager.GetItemUrl(commercialUnitPageItem)
            };

            var homeIcon = ItemExtensions.GetItemById(Foundation.BumbleBeeScSettings.SitecoreItems.MediaSettingsItems.HomeIconId);

            var commercialUnitTypes = GetAvailableUnitsMainTypes(commercialUnitPageItem);

            return new CommercialUnitItem()
            {
                Name = commercialUnitPageItem.Fields[Templates.Pages.CommercialUnitPage.Fields.PageTitle]?.Value,
                Address = commercialUnitPageItem.Fields[Templates.Pages.CommercialUnitPage.Fields.Address]?.Value,
                ShortDescription = commercialUnitPageItem.Fields[Templates.Pages.CommercialUnitPage.Fields.ShortDescription]?.Value,
                PreviewImage = MediaItemHelper.GetImageData(commercialUnitPageItem, Templates.Pages.CommercialUnitPage.Fields.PreviewImage),
                Brand = brandItem != null ? GetBrandData(brandItem) : null,
                ViewCommercialUnitsButton = viewCommercialUnitsButton,
                CommercialUnitsTypes = commercialUnitTypes,
                HomeIcon = homeIcon != null && !string.IsNullOrWhiteSpace(commercialUnitTypes) ? MediaItemHelper.GetImageData(homeIcon,
                     Foundation.BumbleBeeScSettings.Templates.MediaIconItem.Fields.Icon) : null
            };
        }

        public string GetDevelopmentUrl(ID developmentId)
        {
            var developmentItem = ItemExtensions.GetItemById(developmentId);

            return developmentItem != null ? LinkManager.GetItemUrl(developmentItem) : string.Empty;
        }

        public DevelopmentLogo GetDevelopmentLogo(Item developmentPage)
        {
            return new DevelopmentLogo()
            {
                CurrentItem = developmentPage,
                IsEditable = false,
                Image = developmentPage.Fields[Templates.DevelopmentLogo.Fields.DevelopmentLogo].Value,
                LinkTitle = developmentPage.Fields[Templates.DevelopmentLogo.Fields.PageTitle].Value,
                Link = developmentPage.Url()
            };
        }

        public string GetFieldValue(Item currentPage, ID field)
        {
            return currentPage.Fields[field]?.Value;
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

        public DevelopmentTheme GetPropertyTheme(Item developmentPage, Item phasePage)
        {
            var phaseTheming = phasePage != null &&
                               (!string.IsNullOrWhiteSpace(phasePage.Fields[Foundation.BaseTemplates.Templates.BaseTheme.Fields.Primary]?.Value.Trim()) ||
                                !string.IsNullOrWhiteSpace(phasePage.Fields[Foundation.BaseTemplates.Templates.BaseTheme.Fields.Secondary]?.Value.Trim()) ||
                                !string.IsNullOrWhiteSpace(phasePage.Fields[Foundation.BaseTemplates.Templates.BaseTheme.Fields.Tertiary]?.Value.Trim()));

            var themeItem = phaseTheming ? phasePage : developmentPage;

            return GetDevelopmentTheme(themeItem);
        }

        #endregion Developments

        public Item GetRenderingDataSourceItem(string fallbackPath = "")
        {
            try
            {
                return ItemExtensions.GetRenderingItemWithFallback(RenderingContext.CurrentOrNull.Rendering,
                    fallbackPath);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                return null;
            }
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

        public IEnumerable<Item> GetSearchBarFilters(string filterFolderPath)
        {
            try
            {
                var filterFolder = Context.Database.GetItem(filterFolderPath);

                return filterFolder.Children.ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                return new List<Item>();
            }
        }

        public DevelopmentsConfiguration GetMapPinIcons(string itemPath)
        {
            try
            {
                var searchResultsPinsItem = Context.Database.GetItem(itemPath);

                if (searchResultsPinsItem == null)
                {
                    return new DevelopmentsConfiguration();
                }

                return new DevelopmentsConfiguration
                {
                    NormalIconPin = _mediaItemExtensions.GetImageUrl(searchResultsPinsItem, Templates.SearchResultsPin.Fields.NormalPinImage),
                    HoverIconPin = _mediaItemExtensions.GetImageUrl(searchResultsPinsItem, Templates.SearchResultsPin.Fields.HoverPinImage)
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                return new DevelopmentsConfiguration();
            }
        }

        private DevelopmentBrand GetBrandData(Item item)
        {
            return new DevelopmentBrand()
            {
                BrandImage = MediaItemHelper.GetImageData(item, Foundation.BaseTemplates.Templates.Brand.Fields.Logo),
                Url = item.LinkFieldUrl(Foundation.BaseTemplates.Templates.Brand.Fields.Link)
            };
        }

        public LocationCoordinates GetDevelopmentCoordinates()
        {
            if (Context.Item == null || Context.Item.TemplateID != Templates.Pages.DevelopmentPage.ID && Context.Item.TemplateID != Templates.Pages.PhasePage.ID)
            {
                return null;
            }

            try
            {
                double latitude;
                double longitude;

                var isDevelopment = Context.Item.TemplateID == Templates.Pages.DevelopmentPage.ID;

                if (isDevelopment)
                {
                    double.TryParse(Context.Item.Fields[Templates.Pages.DevelopmentPage.Fields.Latitude].Value, out latitude);
                    double.TryParse(Context.Item.Fields[Templates.Pages.DevelopmentPage.Fields.Longitude].Value, out longitude);
                }
                else
                {
                    var developmentItem = Context.Item.Parent;
                    double.TryParse(developmentItem.Fields[Templates.Pages.DevelopmentPage.Fields.Latitude].Value, out latitude);
                    double.TryParse(developmentItem.Fields[Templates.Pages.DevelopmentPage.Fields.Longitude].Value, out longitude);
                }

                return new LocationCoordinates(latitude, longitude);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                return null;
            }
        }

        public DevelopmentBaseData GetDevelopmentBaseData(Item developmentPage)
        {
            try
            {
                if (developmentPage != null)
                {
                    return new DevelopmentBaseData
                    {
                        DevelopmentName = developmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.PageTitle]?.Value,
                        DevelopmentAddress = developmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.Address]?.Value,
                        ImageUrl = _mediaItemExtensions.GetImageUrl(developmentPage, Templates.Pages.DevelopmentPage.Fields.SmallImage),
                        DevelopmentUrl = LinkManager.GetItemUrl(developmentPage).Replace(" ", "-")
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                return null;
            }
        }

        public DevelopmentBaseData GetRecentlyViewedDevelopment(Item developmentPage)
        {
            if (developmentPage == null ||
                !developmentPage.TemplateID.Equals(Templates.Pages.DevelopmentPage.ID))
            {
                return null;
            }

            CheckboxField fldCompleted = developmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.Completed];
            var isDevelopmentComplete = fldCompleted?.Checked ?? false;

            if (isDevelopmentComplete)
            {
                return null;
            }

            var recentlyViewedDevelopment = GetDevelopmentBaseData(developmentPage);

            return recentlyViewedDevelopment;
        }

        public IEnumerable<ID> GetRecentlyViewedDevelopmentListFromCookie(string currentDevelopmentId)
        {
            var valueFromCookie = _cookiesService.GetCookieValue(Constants.Cookies.RecentlyViewedDevelopments).Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
            IEnumerable<ID> developmentsListFromCookie = new List<ID>();

            if (string.IsNullOrWhiteSpace(currentDevelopmentId))
            {
                return new List<ID>();
            }

            var currentDevelopment = GetItem(currentDevelopmentId);
            if (currentDevelopment != null && currentDevelopment.TemplateID.Equals(Templates.Pages.DevelopmentPage.ID))
            {
                developmentsListFromCookie = valueFromCookie.Where(t => !t.Equals(currentDevelopmentId)).Select(t => new ID(t));
            }
            if (developmentsListFromCookie.Count() > Constants.Cookies.MaxNbOfDevelopmentsDisplayedFromCookie)
            {
                return developmentsListFromCookie.Take(Constants.Cookies.MaxNbOfDevelopmentsDisplayedFromCookie);
            }

            return developmentsListFromCookie;
        }

        #region FindCallShare

        public FindCallShare GetFindCallShare(string developmentId)
        {
            if (Context.Item == null ||
                Context.Item != null
                && Context.Item.TemplateID != Templates.Pages.DevelopmentPage.ID
                && Context.Item.TemplateID != Templates.Pages.PhasePage.ID
                && Context.Item.TemplateID != Templates.Pages.PropertyPage.ID)
            {
                return new FindCallShare();
            }

            try
            {
                if (Context.Item.TemplateID == Templates.Pages.DevelopmentPage.ID)
                {
                    return FindCallShare(Context.Item);
                }
                else if (Context.Item.TemplateID == Templates.Pages.PhasePage.ID)
                {
                    return FindCallShare(Context.Item.Parent);
                }
                else if (Context.Item.TemplateID == Templates.Pages.PropertyPage.ID && ShortID.TryParse(developmentId, out var developmentPageShortId))
                {
                    return FindCallShare(GetItem(new ID(developmentPageShortId.ToString())));
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                return null;
            }

            return new FindCallShare();
        }

        private static FindCallShare FindCallShare(BaseItem developmentItem)
        {
            return new FindCallShare()
            {
                CallTracking = new CallTracking()
                {
                    PhoneNumber = developmentItem.Fields[Templates.CallTracking.Fields.PhoneNumber]?.Value
                },
                CallDescription = developmentItem.Fields[Templates.Pages.DevelopmentPage.Fields.CallDescription]?.Value,
                FindAddress = developmentItem.Fields[Templates.Pages.DevelopmentPage.Fields.FindAddress]?.Value
            };
        }

        #endregion FindCallShare

        #region PropertyFloorPlan

        public Item GetPropertyFloorPlanMediaFolder(ID propertyId)
        {
            var currentItem = GetItem(propertyId);

            if (currentItem == null)
            {
                return null;
            }

            var propertiesFloorPlanFolder = GetItem(Settings.GetSetting(Constants.PropertyFloorPlan.Folder));

            if (propertiesFloorPlanFolder == null)
            {
                return null;
            }

            var siteCodeValue = GetSiteCodeValue(currentItem);
            var plotCodeValue = GetPlotCodeValue(currentItem);
            if (!string.IsNullOrEmpty(siteCodeValue) && !string.IsNullOrEmpty(plotCodeValue))
            {
                return GetItem($"{propertiesFloorPlanFolder.Paths.FullPath}/{siteCodeValue}/{plotCodeValue}");
            }

            return null;
        }

        private string GetPlotCodeValue(Item item)
        {
            if (item.TemplateID.Equals(Foundation.BaseTemplates.Templates.MyHomePlusPages
                .MyHomePlusPropertyPage))
            {
                return item.Fields[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode]?.Value;
            }

            return item.Fields[Templates.DynamicsData.Property.Fields.PlotCode]?.Value;
        }

        private string GetSiteCodeValue(Item item)
        {
            if (item.TemplateID.Equals(BG.Foundation.BaseTemplates.Templates.MyHomePlusPages
                .MyHomePlusPropertyPage))
            {
                return item.Fields[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode]?.Value;
            }

            return item.Fields[Templates.DynamicsData.Property.Fields.SiteCode]?.Value;
        }

        #endregion PropertyFloorPlan

        #region SavedFavoritesProperties

        public TableActionsData GetTableActionsData(string url = "", string id = "", bool displayViewButton = true, string type = "")
        {
            var viewButton = new TableActionData
            {
                Name = displayViewButton ? _dictionaryExtensions.Dictionary("/SavedFavoriteProperties/View", "View") : string.Empty,
                Url = displayViewButton ? url : string.Empty
            };
            var deleteButton = new TableActionData()
            {
                Name = _dictionaryExtensions.Dictionary("/SavedFavoriteProperties/Delete", "Delete"),
                Url = string.Format(Settings.GetSetting(Constants.SavedFavoritesList.DeleteApiPath), id, type)
            };

            return new TableActionsData
            {
                View = viewButton,
                Delete = deleteButton
            };
        }

        public Item GetMarketingTrackingItem(ID marketingTrackingId)
        {
            return Context.Database.GetItem(marketingTrackingId);
        }

        public string GetMarketingTrackingValues(Item marketingTrackingItem)
        {
            if (marketingTrackingItem != null)
            {
                var MarketingTrackingUrl = marketingTrackingItem.Fields[Templates.MarketingSiteSettings.SettingItemEmailTracking.Fields.Value].ToString().Trim();
                if (!string.IsNullOrEmpty(MarketingTrackingUrl))
                {
                    return MarketingTrackingUrl;
                }
            }

            return string.Empty;
        }

        #endregion SavedFavoritesProperties

        private string GetPropertyDescriptionNumberValue(decimal numericalValue, CheckboxField ordinalIndicator, bool isFloorLabelDescription)
        {
            switch (isFloorLabelDescription)
            {
                case true when numericalValue == 0:
                    return _dictionaryExtensions.Dictionary("/PropertyDescription/Ground", "Ground");

                case true when numericalValue < 0:
                    return _dictionaryExtensions.Dictionary("/PropertyDescription/LowerGround", "Lower ground");

                default:
                    return ordinalIndicator.Checked
                        ? $"{(int)numericalValue}{NumericalHelper.GetOrdinalIndicator((int)numericalValue)}"
                        : $"{(int)numericalValue}";
            }
        }

        public string SearchDevelopmentStatusById(string developmentId)
        {
            var query = new Models.DevelopmentsSearch.DevelopmentsQuery()
            {
                DevelopmentId = new ID(developmentId)
            };

            var item = _developmentsSearchService.SearchDevelopment(query);

            return item?.DevelopmentStatus;
        }

        public List<Item> GetDevelopmentTownAndCounty(Item development)
        {
            List<Item> townAndCounty = development.Axes.GetAncestors()
                .SkipWhile(item => item.ID != ItemExtensions.GetHomeItemByPath().ID)
                .Where(item => item.TemplateID == Templates.Pages.DevelopmentCityPage.ID
                                || item.TemplateID == Templates.Pages.DevelopmentCountyPage.ID)
                .ToList();

            return townAndCounty;
        }

        public string GetDevelopmentPostCode(string address)
        {
            if (address == null)
            {
                return string.Empty;
            }
            else
            {
                var postCodeMatch = Regex.Match(address.TrimEnd(), @"([a-z]{1,2}\d[a-z\d]?\s*\d[a-z]{2})$", RegexOptions.IgnoreCase);
                return postCodeMatch != null ? postCodeMatch.Groups[1].Value : string.Empty;
            }
        }

        public string GetCitySectionTitleHref(IEnumerable<string> developmentIds)
        {
            if (developmentIds.Any())
            {
                var developmentId = developmentIds.First();
                if (ID.TryParse(developmentId, out var id))
                {
                    return GetTitleHref(id);
                }
            }

            return string.Empty;
        }

        public string GetCountySectionTitleHref(ID countyPageId)
        {
            return GetTitleHref(countyPageId);
        }

        private string GetTitleHref(ID id)
        {
            var devItem = ItemExtensions.GetItemById(id);
            if (devItem != null)
            {
                return LinkManager.GetItemUrl(devItem.Parent);
            }
            return string.Empty;
        }
    }
}