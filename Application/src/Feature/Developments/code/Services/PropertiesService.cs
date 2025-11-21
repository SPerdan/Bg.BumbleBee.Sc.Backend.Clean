using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DynamicsPhasesSearch;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Utils;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Helpers;
using BG.Foundation.Common.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace BG.Feature.Developments.Services
{
    public class PropertiesService : IPropertiesService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;

        private readonly IDictionaryExtensions _dictionaryExtensions;

        private readonly IDynamicsPhasesSearchService _dynamicsPhasesSearchService;

        private readonly IPropertiesSearchService _propertiesSearchService;
        private readonly IPropertiesCommonService _propertiesCommonService;

        public PropertiesService(IDevelopmentsRepository developmentsRepository, IDictionaryExtensions dictionaryExtensions,
            IDynamicsPhasesSearchService dynamicsPhasesSearchService, IPropertiesSearchService propertiesSearchService,
            IPropertiesCommonService propertiesCommonService)
        {
            _developmentsRepository = developmentsRepository;
            _dynamicsPhasesSearchService = dynamicsPhasesSearchService;
            _dictionaryExtensions = dictionaryExtensions;
            _propertiesSearchService = propertiesSearchService;
            _propertiesCommonService = propertiesCommonService;
        }

        public ITableData<PropertyData> PropertiesTableData(IEnumerable<PropertyItem> propertyItems, string dataSourcePageId, int noOfItemsPerPage)
        {
            try
            {
                var dataSourcePage = _developmentsRepository.GetItem(new ID(dataSourcePageId));
                var properties = GetProperties(propertyItems, dataSourcePage).ToList();

                return new TableData<PropertyData>
                {
                    Headings = _developmentsRepository.GetHeadings("/TableColumnsName/Properties"),
                    Items = properties,
                    Configuration = GetConfiguration(noOfItemsPerPage, properties.Any())
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

        public List<Item> GetPortalFeedPropertyHeader(ID propertyId)
        {
            var propertyPage = _developmentsRepository.GetItem(propertyId);
            if (propertyPage == null)
            {
                return new List<Item>();
            }
            return _propertiesCommonService.GetPortalFeedPropertyHeader(propertyPage);
        }

        public PropertyImageCarousel GetImageCarouselData(ID developmentId, ID propertyId)
        {
            var propertyPage = _developmentsRepository.GetItem(propertyId);
            if (propertyPage == null || propertyPage.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return new PropertyImageCarousel();
            }

            var developmentPage = _developmentsRepository.GetItem(developmentId);
            if (developmentPage == null || developmentPage.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return new PropertyImageCarousel();
            }

            var propertyImageCarousel = new PropertyImageCarousel();

            var dynamicsPhaseId = _developmentsRepository.GetFieldValue(propertyPage, Templates.DynamicsData.Property.Fields.PhaseID);
            var phasePage = GetRelatedPhasePage(dynamicsPhaseId);

            var propertyHeaderItems = GetCarouselImageSlides(developmentPage, phasePage, propertyPage, ref propertyImageCarousel);

            if (propertyHeaderItems != null)
            {
                if (propertyHeaderItems.Count == 1 && propertyHeaderItems[0].TemplateID == Templates.Video.ID)
                {
                    propertyImageCarousel.HeroVideo = propertyHeaderItems[0];
                }
                else
                {
                    propertyImageCarousel.ImageSlides = propertyHeaderItems;
                }
            }

            var propertyStrapLine = GetStraplineByPropertyPage(propertyPage);
            if (!string.IsNullOrWhiteSpace(propertyStrapLine))
            {
                propertyImageCarousel.Strapline = propertyStrapLine;
            }

            if (string.IsNullOrEmpty(propertyImageCarousel.Strapline))
            {
                propertyImageCarousel.Strapline = _developmentsRepository.GetFieldValue(developmentPage, Foundation.BaseTemplates.Templates.Strapline.Fields.Title);
            }

            var developmentLogoRendering = _developmentsRepository.GetItemRendering(developmentPage, SitecoreItems.Renderings.DevelopmentLogoID);

            if (developmentLogoRendering != null)
            {
                propertyImageCarousel.DevelopmentLogo = _developmentsRepository.GetDevelopmentLogo(developmentPage);
            }

            if (string.IsNullOrWhiteSpace(dynamicsPhaseId))
            {
                return propertyImageCarousel;
            }

            if (phasePage == null)
            {
                return propertyImageCarousel;
            }
            else
            {
                if (!string.IsNullOrEmpty(phasePage.Fields[Templates.DevelopmentLogo.Fields.DevelopmentLogo].Value))
                {
                    propertyImageCarousel.DevelopmentLogo = _developmentsRepository.GetDevelopmentLogo(phasePage);
                }

                if (string.IsNullOrWhiteSpace(propertyStrapLine))
                {
                    var straplineTextOnPhasePage = _developmentsRepository.GetFieldValue(phasePage, Foundation.BaseTemplates.Templates.Strapline.Fields.Title);

                    if (!string.IsNullOrWhiteSpace(straplineTextOnPhasePage))
                    {
                        propertyImageCarousel.Strapline = straplineTextOnPhasePage;
                    }
                }
                return propertyImageCarousel;
            }
        }

        private string GetStraplineByPropertyPage(Item propertyPage)
        {
            var siteCode = propertyPage[Templates.Pages.PropertyPage.Fields.SiteCode];
            var plotCode = propertyPage[Templates.Pages.PropertyPage.Fields.PlotCode];

            var value = string.Empty;
            var path = new StringBuilder(Settings.GetSetting(Constants.SettingsItems.StrapLinePath));
            if (path.Length > 0)
            {
                if (!string.IsNullOrWhiteSpace(siteCode))
                {
                    path.Append($"/{siteCode}");
                }
                if (!string.IsNullOrWhiteSpace(plotCode))
                {
                    path.Append($"/{plotCode}");
                }
                var item = ItemExtensions.GetItemByPath(path.ToString(), false);
                if (item != null && item.HasChildren && item.Children.Any(a => a.TemplateID == Foundation.BaseTemplates.Templates.Strapline.ID))
                {
                    value = item.Children.First(s => s.TemplateID == Foundation.BaseTemplates.Templates.Strapline.ID)[Foundation.BaseTemplates.Templates.Strapline.Fields.Title];
                }
            }
            return value;
        }

        private List<Item> GetCarouselImageSlides(Item developmentPage, Item phasePage, Item propertyPage, ref PropertyImageCarousel propertyImageCarousel)
        {
            var propertyHeaderItem = _propertiesCommonService.GetPropertyHeader(propertyPage, true);

            if (propertyHeaderItem != null && propertyHeaderItem.Any())
            {
                return propertyHeaderItem;
            }

            if (phasePage != null)
            {
                propertyHeaderItem = GetPropertyHeader(phasePage, propertyPage, ref propertyImageCarousel);
                SetGalleryAndInterval(propertyHeaderItem, phasePage, ref propertyImageCarousel);
            }

            if (!propertyHeaderItem.Any())
            {
                propertyHeaderItem = GetPropertyHeader(developmentPage, propertyPage, ref propertyImageCarousel);
                SetGalleryAndInterval(propertyHeaderItem, developmentPage, ref propertyImageCarousel);
            }

            return propertyHeaderItem ?? new List<Item>();
        }

        private void SetGalleryAndInterval(List<Item> itemsList, Item page, ref PropertyImageCarousel propertyImageCarousel)
        {
            if (itemsList != null && itemsList.Any() && itemsList[0].TemplateID != Templates.Video.ID)
            {
                var developmentImageCarouselRendering = _developmentsRepository.GetItemRendering(page, SitecoreItems.Renderings.ImageCarouselID);
                if (developmentImageCarouselRendering != null)
                {
                    var renderingParams = HttpUtility.ParseQueryString(developmentImageCarouselRendering.Settings.Parameters);
                    propertyImageCarousel.UseGalleryMode = renderingParams[Foundation.BaseTemplates.Templates.ImageCarouselSettings.Fields.HideImageCarouselControlsFieldName] == "1";
                    if (int.TryParse(renderingParams[Foundation.BaseTemplates.Templates.ImageCarouselSettings.Fields.ImageCarouselScrollingIntervalFieldName], out var imageCarouselScrollingInterval))
                    {
                        propertyImageCarousel.TransitionInterval = imageCarouselScrollingInterval;
                    }
                }
            }
        }

        private List<Item> GetPropertyHeader(Item page, Item propertyPage, ref PropertyImageCarousel propertyImageCarousel)
        {
            var videoItem = GetHeaderVideoRendering(page, propertyPage);
            if (videoItem != null)
            {
                if (page.TemplateID == Templates.Pages.DevelopmentPage.ID)
                {
                    ImageField thumbnail = videoItem.Fields[Templates.Video.Fields.Thumbnail];
                    if (thumbnail != null && thumbnail.MediaItem != null)
                    {
                        propertyImageCarousel.UseDevelopmentThumbnail = true;
                        propertyImageCarousel.DevelopmentThumbnail = thumbnail;                 
                    }
                    return new List<Item>();
                }
                return new List<Item>() { videoItem };
            }

            var personalizedHeaderCarouselSlides = _propertiesCommonService.GetPersonalizedCarouselImageSlides(page);

            if (personalizedHeaderCarouselSlides != null && personalizedHeaderCarouselSlides.Any())
            {
                DeveloperLogHelper.Debug($"Property personalized image carousel header match for {page.TemplateName} {page.ID} property {propertyPage.ID} {propertyPage.Name}");
                return personalizedHeaderCarouselSlides;
            }

            var imageCarouselRendering = _developmentsRepository.GetItemRendering(page, SitecoreItems.Renderings.ImageCarouselID);
            List<Item> imageCarouselRenderingSlides = null;

            if (imageCarouselRendering != null)
            {
                DeveloperLogHelper.Debug($"Property image carousel header match for {page.TemplateName} {page.ID} property {propertyPage.ID} {propertyPage.Name}");
                imageCarouselRenderingSlides = _developmentsRepository.GetImageCarouselRenderingSlides(imageCarouselRendering)?.ToList();
            }
            return imageCarouselRenderingSlides ?? new List<Item>();
        }

        private Item GetHeaderVideoRendering(Item page, Item propertyPage)
        {
            var personalizedItem = _propertiesCommonService.GetPersonalizedVideo(page);
            if (personalizedItem != null)
            {
                DeveloperLogHelper.Debug($"Property personalized video header match for {page.TemplateName} {page.ID} property {propertyPage.ID} {propertyPage.Name}");
                return personalizedItem;
            }

            var videoHeaderRendering = _developmentsRepository.GetItemRendering(page, SitecoreItems.Renderings.VideoHeroComponentID);

            if (videoHeaderRendering != null && ID.TryParse(videoHeaderRendering.Settings.DataSource, out var videoHeaderRenderingId))
            {
                var pageVideoHeaderItem = ItemExtensions.GetItemById(videoHeaderRenderingId);
                if (pageVideoHeaderItem != null)
                {
                    DeveloperLogHelper.Debug($"Property video header match for {page.TemplateName} {page.ID} property {propertyPage.ID} {propertyPage.Name}");
                    return pageVideoHeaderItem;
                }
            }
            return null;
        }

        public PropertyTradingStandardsInformation GetTradingStandardsInformation(ID propertyId, Item currentItem)
        {
            var propertyTradingStandardsInformation = _propertiesSearchService.GetPropertyTradingStandardsInformation(new PropertyTradingStandardsQuery
            {
                ItemId = propertyId
            }).SingleOrDefault();

            if (propertyTradingStandardsInformation == null)
            {
                return propertyTradingStandardsInformation;
            }

            propertyTradingStandardsInformation.TSPropertyEERPresentation = _developmentsRepository.GetPropertyEnergyEfficiencyRatingData(
                                                                    propertyTradingStandardsInformation.TSPropertyECT.ToString(), currentItem);

            propertyTradingStandardsInformation = FormatPropertyTradingStandardsData(propertyTradingStandardsInformation);

            return propertyTradingStandardsInformation;
        }

        public Item GetRelatedPhasePage(string dynamicsPhaseId)
        {
            if (string.IsNullOrWhiteSpace(dynamicsPhaseId))
            {
                return null;
            }

            var dynamicsPhase = GetDynamicsPhaseItem(dynamicsPhaseId);

            return dynamicsPhase != null ? Helper.GetRelatedPageForItem(_developmentsRepository.GetItem(dynamicsPhase.Id), Templates.Pages.PhasePage.ID) : null;
        }

        public DynamicsPhaseItem GetDynamicsPhaseItem(string dynamicsPhaseId)
        {
            var dynamicsPhaseQuery = Helper.BuildDynamicsPhasesQuery(dynamicsPhaseId);
            return _dynamicsPhasesSearchService.SearchDynamicsPhase(dynamicsPhaseQuery);
        }

        private IEnumerable<PropertyData> GetProperties(IEnumerable<PropertyItem> propertyItems, Item dataSourcePage)
        {
            var propertyItemsList = propertyItems.ToList();
            if (!propertyItemsList.Any())
            {
                return new List<PropertyData>();
            }

            IDynamicsPhasesQuery query = new DynamicsPhasesQuery
            {
                PhaseIds = propertyItemsList.Where(x => !string.IsNullOrWhiteSpace(x.PhaseId)).Select(x => x.PhaseId).Distinct()
            };
            var dynamicsPhase = _dynamicsPhasesSearchService.SearchDynamicsPhases(query).ToList();

            var headings = _developmentsRepository.GetHeadings("/TableColumnsName/Properties");

            var properties = new List<PropertyData>();

            foreach (var propertyItem in propertyItemsList)
            {
                bool.TryParse(propertyItem.PropertyShowPrice, out var showPrice);

                string phaseName = string.Empty;
                if (!string.IsNullOrWhiteSpace(propertyItem.PhaseId))
                {
                    phaseName = dynamicsPhase.FirstOrDefault(x => x.PhaseId.Equals(propertyItem.PhaseId))?.PhaseMarketingName;
                }

                var property = new PropertyData();
                foreach (var key in headings.Keys)
                {
                    var propertyFieldValue = PropertyFieldValue(propertyItem, key, showPrice, phaseName);

                    property.Fields.Add(key, propertyFieldValue ?? string.Empty);
                }

                if (property.Fields.All(pair => pair.Value == null))
                {
                    continue;
                }

                property.Button = _developmentsRepository.GetPropertyButton(propertyItem, dataSourcePage);
                properties.Add(property);
            }

            return properties;
        }

        private static string PropertyFieldValue(PropertyItem propertyItem, string key, bool showPrice, string phaseName)
        {
            var propertyField = propertyItem.GetPropertyByName(key).Name;
            var propertyFieldValue = propertyItem.GetPropertyByName(key).GetValue(propertyItem, null) == null ? string.Empty : propertyItem.GetPropertyByName(key).GetValue(propertyItem, null).ToString();

            if (string.Equals(propertyField, Constants.Property.PropertyPrice, StringComparison.CurrentCultureIgnoreCase)
                && !string.IsNullOrWhiteSpace(propertyFieldValue))
            {
                if (!string.IsNullOrWhiteSpace(propertyItem.PropertyStatus) &&
                    (string.Equals(propertyItem.PropertyStatus, Constants.Property.ReservedStatus, StringComparison.CurrentCultureIgnoreCase) || !showPrice))
                {
                    propertyFieldValue = string.Empty;
                }
                else
                {
                    decimal.TryParse(propertyFieldValue, out var price);
                    propertyFieldValue = SiteExtensions.FormatPrice(price);
                }
            }
            else if (string.Equals(propertyField, Constants.Property.PhaseId, StringComparison.CurrentCultureIgnoreCase))
            {
                propertyFieldValue = phaseName;
            }
            else if (string.Equals(propertyField, Constants.Property.PropertySquareFootage, StringComparison.CurrentCultureIgnoreCase)
                     && !string.IsNullOrWhiteSpace(propertyFieldValue))
            {
                decimal.TryParse(propertyFieldValue, out var squareFootage);
                propertyFieldValue = SiteExtensions.FormatNumber(squareFootage);
            }
            else if (string.Equals(propertyField, Constants.Property.PropertyEstimatedCompletion, StringComparison.CurrentCultureIgnoreCase))
            {
                var propertyEstimatedCompletionFrom = propertyItem.GetPropertyByName(Constants.Property.PropertyEstimatedCompletionFrom).GetValue(propertyItem, null) == null ? string.Empty : propertyItem.GetPropertyByName(Constants.Property.PropertyEstimatedCompletionFrom).GetValue(propertyItem, null).ToString();

                propertyFieldValue = GetEstimatedCompletionValue(propertyFieldValue, propertyEstimatedCompletionFrom);
            }

            return propertyFieldValue;
        }

        private ITableConfig GetConfiguration(int noOfItemsPerPage, bool hasItems)
        {
            return new TableConfig
            {
                ItemsPerPage = noOfItemsPerPage,
                HeaderTemplateMessage = hasItems ?
                    _dictionaryExtensions.Dictionary("/PropertiesMessage",
                    "Showing {start} to {end} of {rows} properties") :
                    _dictionaryExtensions.Dictionary("/NoPropertiesMessage",
                        "No properties available")
            };
        }

        public string GetPropertiesPriceRange(IEnumerable<PropertyItem> propertiesItems, bool excludeReservedForPrice = false)
        {
            return Helper.ComputePropertiesPriceRange(propertiesItems, excludeReservedForPrice) ?? _dictionaryExtensions.Dictionary("/PricesNotReleased", "Prices not released");
        }

        public string GetPropertyPrice(PropertyItem propertiesItems)
        {
            var returnPrice = string.Empty;
            if (string.Compare(propertiesItems.PropertyShowPrice, bool.TrueString, StringComparison.CurrentCultureIgnoreCase) == 0 && string.Compare(propertiesItems.PropertyStatus, Constants.Property.ReservedStatus, StringComparison.CurrentCultureIgnoreCase) != 0)
            {
                returnPrice = Helper.ComputePropertiesPriceRange(new List<PropertyItem> { propertiesItems });
            }

            return string.IsNullOrEmpty(returnPrice) ? _dictionaryExtensions.Dictionary("/PricesNotReleased", "Prices not released") : returnPrice;
        }

        public PropertyDescription GetPropertyDescription(ID propertyId, ID developmentPageId)
        {
            var propertyPage = _developmentsRepository.GetItem(propertyId);
            if (propertyPage == null || propertyPage.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return new PropertyDescription();
            }

            var developmentPage = _developmentsRepository.GetItem(developmentPageId);
            if (developmentPage == null || developmentPage.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return new PropertyDescription();
            }

            var propertyItem = _propertiesSearchService.SearchProperties(new PropertiesQuery
            {
                ItemId = propertyId
            }).SingleOrDefault();

            if (propertyItem == null)
            {
                return new PropertyDescription();
            }

            var configuration = _developmentsRepository.GetPropertyDescriptionConfiguration(propertyItem.PropertyPlotCode, propertyItem.PropertySiteCode);

            Item phasePage = GetRelatedPhasePage(propertyItem.PhaseId);

            var propertyDescription = GetPropertyDescription(phasePage == null || phasePage.ID.IsNull ? developmentPageId : phasePage.ID, propertyItem, configuration);

            if (!configuration.ShowDynamicsBasedDescription)
            {
                return propertyDescription;
            }

            var patternLabels = _developmentsRepository.GetItem(Settings.GetSetting(Constants.Property.DescriptionLabels))?.Children;

            if (patternLabels == null)
            {
                return propertyDescription;
            }

            var dynamicsPhaseItem = string.IsNullOrWhiteSpace(propertyItem.PhaseId) ? null : GetDynamicsPhaseItem(propertyItem.PhaseId);
            propertyDescription.DynamicsInformationLabels = GetPropertyDynamicsLabels(propertyPage, patternLabels, dynamicsPhaseItem);

            return propertyDescription;
        }

        public PropertyFeatureArticle GetPropertyFeatureArticle(ID developmentPageId, ID propertyId)
        {
            var developmentPage = _developmentsRepository.GetItem(developmentPageId);
            if (developmentPage == null || developmentPage.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return new PropertyFeatureArticle();
            }

            var propertyPage = _developmentsRepository.GetItem(propertyId);
            if (propertyPage == null || propertyPage.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return new PropertyFeatureArticle();
            }

            var propertyItem = _propertiesSearchService.SearchProperties(new PropertiesQuery
            {
                ItemId = propertyId
            }).SingleOrDefault();

            if (propertyItem == null)
            {
                return new PropertyFeatureArticle();
            }

            return _developmentsRepository.GetPropertyFeatureArticle(propertyItem.PropertySiteCode, propertyItem.PropertyPlotCode);
        }

        private PropertyDescription GetPropertyDescription(ID pageId, PropertyItem propertyItem, PropertyDescriptionConfiguration configuration)
        {
            var propertyDescription = _developmentsRepository.GetPropertyDescription(pageId);
            propertyDescription.Title = string.Format(Constants.Property.TitleFormat, propertyItem.PropertyNumber,
                propertyDescription.Title);

            bool.TryParse(propertyItem.PropertyShowPrice, out var showPrice);
            propertyDescription.Price = propertyItem.PropertyPrice.HasValue && showPrice
                ? SiteExtensions.FormatPrice((decimal)propertyItem.PropertyPrice.Value)
                : _dictionaryExtensions.Dictionary("/PricesNotReleased", "Prices not released");

            if (configuration.ShowLeftSideDescription)
            {
                if (!string.IsNullOrWhiteSpace(configuration.CustomDescription))
                {
                    propertyDescription.LeftDescription = configuration.CustomDescription;
                }
            }
            else
            {
                propertyDescription.LeftDescription = string.Empty;
            }

            return propertyDescription;
        }

        private IEnumerable<string> GetPropertyDynamicsLabels(Item propertyPage, IEnumerable patternLabels, DynamicsPhaseItem phaseItem)
        {
            var labels = new List<string>();
            foreach (Item item in patternLabels)
            {
                var type = string.Empty;
                var label = string.Empty;

                // Handle Completion Date Explicity
                if (item.Name == Constants.Property.EstimatedCompletionFieldName)
                {
                    label = GetPropertyDescriptionCompletionLabel(propertyPage, item);
                }
                else
                {
                    label = _developmentsRepository.GetPropertyDescriptionLabel(propertyPage, item, ref type);
                }

                if (string.IsNullOrWhiteSpace(type) && string.IsNullOrWhiteSpace(label))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(type) && type == Constants.Property.PhaseNameLabel)
                {
                    if (phaseItem == null || string.IsNullOrWhiteSpace(phaseItem.PhaseMarketingName))
                    {
                        continue;
                    }

                    label = label.Replace(Constants.Property.PatternLabelToken, phaseItem.PhaseMarketingName);
                }

                labels.Add(label);
            }

            return labels;
        }

        private static string GetEstimatedCompletionValue(string estimatedCompletionTo, string estimatedCompletionFrom)
        {
            if (string.Equals(estimatedCompletionTo, Constants.Property.EstimatedCompletionStatus) ||
               string.Equals(estimatedCompletionFrom, Constants.Property.EstimatedCompletionStatus))
            {
                return Constants.Property.EstimatedCompletionStatus;
            }

            if (!string.IsNullOrWhiteSpace(estimatedCompletionTo) && !string.IsNullOrWhiteSpace(estimatedCompletionFrom))
            {
                return estimatedCompletionFrom +
                       Foundation.BumbleBeeScSettings.Constants.Separators.Space +
                       Foundation.BumbleBeeScSettings.Constants.Separators.Dash +
                       Foundation.BumbleBeeScSettings.Constants.Separators.Space +
                       estimatedCompletionTo;
            }

            if (string.IsNullOrWhiteSpace(estimatedCompletionTo) && !string.IsNullOrWhiteSpace(estimatedCompletionFrom))
            {
                return estimatedCompletionFrom;
            }

            return !string.IsNullOrWhiteSpace(estimatedCompletionTo) ? estimatedCompletionTo : string.Empty;
        }

        private static string GetPropertyDescriptionCompletionLabel(Item propertyPage, Item labelItem)
        {
            var returnValue = string.Empty;

            if (propertyPage == null || labelItem == null
                || propertyPage.TemplateID != Templates.DynamicsData.Property.ID
                || labelItem.TemplateID != Templates.DescriptionPatternLabel.ID)
            {
                return returnValue;
            }

            var value = GetEstimatedCompletionValue(
                propertyPage.Fields[Templates.DynamicsData.Property.Fields.EstimatedCompletion].Value,
                propertyPage.Fields[Templates.DynamicsData.Property.Fields.EstimatedCompletionFrom].Value
            );

            if (!string.IsNullOrWhiteSpace(value))
            {
                var label = labelItem.Fields[Templates.DescriptionPatternLabel.Fields.LabelSingular]?.Value;
                if (!string.IsNullOrWhiteSpace(label))
                {
                    returnValue = label.Replace(Constants.Property.PatternLabelToken, value);
                }
            }

            return returnValue;
        }

        private PropertyTradingStandardsInformation FormatPropertyTradingStandardsData(PropertyTradingStandardsInformation propertyTradingStandardsInformation)
        {
            var propertyTradingStandardsDataSections = new PropertyTradingStandardsDataSections();

            if (!string.IsNullOrWhiteSpace(propertyTradingStandardsInformation.TSTenure))
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.Tenure
                );

                switch (propertyTradingStandardsInformation.TSTenure)
                {
                    case Constants.TradingStandards.Leasehold:

                        CompileTradingStandardsTenureLeaseholdSection(
                            ref propertyTradingStandardsInformation,
                            ref propertyTradingStandardsDataSections
                        );

                        break;

                    case Constants.TradingStandards.SharedOwnership:

                        CompileTradingStandardsTenureLeaseholdSection(
                            ref propertyTradingStandardsInformation,
                            ref propertyTradingStandardsDataSections
                        );

                        CompileTradingStandardsTenureSharedOwnershipSection(
                            ref propertyTradingStandardsInformation,
                            ref propertyTradingStandardsDataSections
                        );

                        break;

                    case Constants.TradingStandards.Commonhold:

                        CompileTradingStandardsTenureLeaseholdSection(
                            ref propertyTradingStandardsInformation,
                            ref propertyTradingStandardsDataSections
                        );

                        CompileTradingStandardsTenureCommonholdSection(
                            ref propertyTradingStandardsInformation,
                            ref propertyTradingStandardsDataSections
                        );

                        break;
                }
            }

            CompileTradingStandardsCouncilSection(ref propertyTradingStandardsInformation, ref propertyTradingStandardsDataSections);

            CompileTradingStandardsServiceChargeSection(ref propertyTradingStandardsInformation, ref propertyTradingStandardsDataSections);

            propertyTradingStandardsInformation.TSPresentationSections = propertyTradingStandardsDataSections;

            return propertyTradingStandardsInformation;
        }

        #region Trading Standards Collation

        public void CompileTradingStandardsTenureLeaseholdSection(
            ref PropertyTradingStandardsInformation propertyTradingStandardsInformation,
            ref PropertyTradingStandardsDataSections propertyTradingStandardsDataSections)
        {
            if (propertyTradingStandardsInformation.TSLeaseLength != null)
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.LeaseLength
                );
            }

            if (!string.IsNullOrWhiteSpace(propertyTradingStandardsInformation.TSPeppercorn))
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.Peppercorn
                );

                if (propertyTradingStandardsInformation.TSPeppercorn != Constants.TradingStandards.InPeppercornState)
                {
                    if (!string.IsNullOrWhiteSpace(propertyTradingStandardsInformation.TSGroundRentPaidFrequency))
                    {
                        PopulateTSDisplayRow(
                            ref propertyTradingStandardsInformation,
                            ref propertyTradingStandardsDataSections,
                            Constants.TradingStandards.GroundRentPaidFrequency
                        );
                    }

                    if (!string.IsNullOrWhiteSpace(propertyTradingStandardsInformation.TSGroundRentReviewPeriod))
                    {
                        PopulateTSDisplayRow(
                            ref propertyTradingStandardsInformation,
                            ref propertyTradingStandardsDataSections,
                            Constants.TradingStandards.GroundRentReviewPeriod
                        );
                    }
                }
            }
        }

        public void CompileTradingStandardsTenureSharedOwnershipSection(
            ref PropertyTradingStandardsInformation propertyTradingStandardsInformation,
            ref PropertyTradingStandardsDataSections propertyTradingStandardsDataSections)
        {
            if (propertyTradingStandardsInformation.TSShareBeingSold != null)
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.ShareBeingSold
                );
            }

            if (!string.IsNullOrWhiteSpace(propertyTradingStandardsInformation.TSAdditionalLiabilities))
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.AdditionalLiabilities
                );
            }
        }

        public void CompileTradingStandardsTenureCommonholdSection(
            ref PropertyTradingStandardsInformation propertyTradingStandardsInformation,
            ref PropertyTradingStandardsDataSections propertyTradingStandardsDataSections)
        {
            if (!string.IsNullOrWhiteSpace(propertyTradingStandardsInformation.TSBetweenUnitHolders))
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.BetweenUnitHolders
                );
            }

            if (!string.IsNullOrWhiteSpace(propertyTradingStandardsInformation.TSBetweenUnitHoldersCommonholdAssociation))
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.BetweenUnitHoldersCommonAssociation
                );
            }
        }

        public void CompileTradingStandardsCouncilSection(
            ref PropertyTradingStandardsInformation propertyTradingStandardsInformation,
            ref PropertyTradingStandardsDataSections propertyTradingStandardsDataSections)
        {
            if (!string.IsNullOrWhiteSpace(propertyTradingStandardsInformation.TSCouncilTaxBand))
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.CouncilTaxBand
                );
            }

            if (!string.IsNullOrWhiteSpace(propertyTradingStandardsInformation.TSCouncil))
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.Council
                );
            }
        }

        public void CompileTradingStandardsServiceChargeSection(
            ref PropertyTradingStandardsInformation propertyTradingStandardsInformation,
            ref PropertyTradingStandardsDataSections propertyTradingStandardsDataSections)
        {
            if (propertyTradingStandardsInformation.TSServiceChargeRate != null)
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.ServiceChargeRate
                );
            }

            if (propertyTradingStandardsInformation.TSServiceChargeTotalAmount != null)
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.ServiceChargeRateTotal
                );
            }

            if (!string.IsNullOrWhiteSpace(propertyTradingStandardsInformation.TSServiceChargePaidFrequency))
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.ServiceChargeFrequency
                );
            }

            if (!string.IsNullOrWhiteSpace(propertyTradingStandardsInformation.TSServiceChargeReviewPeriod))
            {
                PopulateTSDisplayRow(
                    ref propertyTradingStandardsInformation,
                    ref propertyTradingStandardsDataSections,
                    Constants.TradingStandards.ServiceChargeReviewPeriod
                );
            }
        }

        public void PopulateTSDisplayRow(
            ref PropertyTradingStandardsInformation propertyTradingStandardsInformation,
            ref PropertyTradingStandardsDataSections propertyTradingStandardsDataSections,
            string rowValuePair)
        {
            switch (rowValuePair)
            {
                // Tenure
                case Constants.TradingStandards.Tenure:
                    propertyTradingStandardsDataSections.TenureData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/Tenure", Constants.TradingStandards.Tenure),
                        propertyTradingStandardsInformation.TSTenure
                    });
                    break;

                case Constants.TradingStandards.LeaseLength:
                    propertyTradingStandardsDataSections.TenureData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/LeaseLength", Constants.TradingStandards.LeaseLength),
                        propertyTradingStandardsInformation.TSLeaseLength.ToString()
                    });
                    break;

                case Constants.TradingStandards.Peppercorn:
                    if (propertyTradingStandardsInformation.TSPeppercorn == Constants.TradingStandards.InPeppercornState)
                    {
                        propertyTradingStandardsDataSections.TenureData.Add(new string[] {
                            DictionaryHelper.Dictionary("/TradingStandardsFields/GroundRent", Constants.TradingStandards.GroundRent),
                            DictionaryHelper.Dictionary("/TradingStandardsFields/Peppercorn", "Peppercorn")
                        });
                    }
                    else
                    {
                        propertyTradingStandardsDataSections.TenureData.Add(new string[] {
                            DictionaryHelper.Dictionary("/TradingStandardsFields/GroundRent", Constants.TradingStandards.GroundRent),
                            SiteExtensions.FormatPrice(Convert.ToDecimal(propertyTradingStandardsInformation.TSGroundRent), false)
                        });
                    }
                    break;

                case Constants.TradingStandards.GroundRentPaidFrequency:
                    propertyTradingStandardsDataSections.TenureData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/GroundRentPaidFrequency", Constants.TradingStandards.GroundRentPaidFrequency),
                        propertyTradingStandardsInformation.TSGroundRentPaidFrequency
                    });
                    break;

                case Constants.TradingStandards.GroundRentReviewPeriod:
                    propertyTradingStandardsDataSections.TenureData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/GroundRentReviewPeriod", Constants.TradingStandards.GroundRentReviewPeriod),
                        propertyTradingStandardsInformation.TSGroundRentReviewPeriod
                    });
                    break;

                case Constants.TradingStandards.ShareBeingSold:
                    propertyTradingStandardsDataSections.TenureData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/ShareBeingSold", Constants.TradingStandards.ShareBeingSold),
                        SiteExtensions.FormatPercentage(Convert.ToDecimal(propertyTradingStandardsInformation.TSShareBeingSold))
                    });
                    break;

                case Constants.TradingStandards.AdditionalLiabilities:
                    propertyTradingStandardsDataSections.TenureData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/AdditionalLiabilities", Constants.TradingStandards.AdditionalLiabilities),
                        propertyTradingStandardsInformation.TSAdditionalLiabilities
                    });
                    break;

                case Constants.TradingStandards.BetweenUnitHolders:
                    propertyTradingStandardsDataSections.TenureData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/BetweenUnitHolders", Constants.TradingStandards.BetweenUnitHolders),
                        propertyTradingStandardsInformation.TSBetweenUnitHolders
                    });
                    break;

                case Constants.TradingStandards.BetweenUnitHoldersCommonAssociation:
                    propertyTradingStandardsDataSections.TenureData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/BetweenUnitHoldersCommonAssociation", Constants.TradingStandards.BetweenUnitHoldersCommonAssociation),
                        propertyTradingStandardsInformation.TSBetweenUnitHoldersCommonholdAssociation
                    });
                    break;

                // Council
                case Constants.TradingStandards.CouncilTaxBand:
                    propertyTradingStandardsDataSections.CouncilData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/CouncilTaxBand", Constants.TradingStandards.CouncilTaxBand),
                        propertyTradingStandardsInformation.TSCouncilTaxBand
                    });
                    break;

                case Constants.TradingStandards.Council:
                    propertyTradingStandardsDataSections.CouncilData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/Council", Constants.TradingStandards.Council),
                        propertyTradingStandardsInformation.TSCouncil
                    });
                    break;

                // Service Charge
                case Constants.TradingStandards.ServiceChargeRate:
                    propertyTradingStandardsDataSections.ServiceChargeData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/ServiceChargeRate", Constants.TradingStandards.ServiceChargeRate),
                        SiteExtensions.FormatPrice(Convert.ToDecimal(propertyTradingStandardsInformation.TSServiceChargeRate), false)
                    });
                    break;

                case Constants.TradingStandards.ServiceChargeRateTotal:
                    propertyTradingStandardsDataSections.ServiceChargeData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/ServiceChargeTotalAmount", Constants.TradingStandards.ServiceChargeRateTotal),
                        SiteExtensions.FormatPrice(Convert.ToDecimal(propertyTradingStandardsInformation.TSServiceChargeTotalAmount), false)
                    });
                    break;

                case Constants.TradingStandards.ServiceChargeFrequency:
                    propertyTradingStandardsDataSections.ServiceChargeData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/ServiceChargeFrequency", Constants.TradingStandards.ServiceChargeFrequency),
                        propertyTradingStandardsInformation.TSServiceChargePaidFrequency
                    });
                    break;

                case Constants.TradingStandards.ServiceChargeReviewPeriod:
                    propertyTradingStandardsDataSections.ServiceChargeData.Add(new string[] {
                        DictionaryHelper.Dictionary("/TradingStandardsFields/ServiceChargeReviewPeriod", Constants.TradingStandards.ServiceChargeReviewPeriod),
                        propertyTradingStandardsInformation.TSServiceChargeReviewPeriod
                    });
                    break;
            }
        }

        #endregion Trading Standards Collation
    }
}