using BG.Feature.Developments;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Utils;
using BG.Feature.PortalFeed.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Extensions;
using BG.Foundation.Dictionary.Helpers;
using BG.Project.BGWebsite.PortalFeed.Models;
using BG.Project.BGWebsite.PortalFeed.Services;
using Sitecore.Configuration;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using DevelopmentSearchItem = BG.Feature.Developments.Models.DevelopmentsSearch.DevelopmentItem;

namespace BG.Project.BGWebsite.PortalFeed.Builders
{
    public class PortalFeedBuilder : IPortalFeedBuilder
    {
        private readonly IDevelopmentsService _developmentsService;
        private readonly IDevelopmentsSearchService _developmentsSearchService;
        private readonly IPortalFeedMediaService _portalFeedMediaService;
        private readonly IPropertiesSearchService _propertiesSearchService;
        private readonly IPropertiesService _propertiesService;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private string _forthcomingStatus;

        public PortalFeedBuilder(IDevelopmentsService developmentsService, IDevelopmentsSearchService developmentsSearchService, IPortalFeedMediaService portalFeedMediaService, IPropertiesSearchService propertiesSearchService, IPropertiesService propertiesService, IDictionaryExtensions dictionaryExtensions)
        {
            _developmentsService = developmentsService;
            _developmentsSearchService = developmentsSearchService;
            _portalFeedMediaService = portalFeedMediaService;
            _propertiesSearchService = propertiesSearchService;
            _propertiesService = propertiesService;
            _dictionaryExtensions = dictionaryExtensions;
        }

        public string ForthComingStatus
        {
            get
            {
                if (_forthcomingStatus != null)
                {
                    return _forthcomingStatus;
                }

                var forthcomingSetting = Settings.GetSetting(Feature.Developments.Constants.DevelopmentStatus.Forthcoming);

                if (forthcomingSetting == null)
                {
                    return string.Empty;
                }

                _forthcomingStatus = ItemExtensions.GetItemByPath(forthcomingSetting, false)?[Feature.Developments.Templates.Status.Fields.Value];

                return _forthcomingStatus;
            }
        }

        public PortalFeedSource GenerateFeed(PortalFeedBuilderSettings portalFeedBuilderSettings, ref List<PortalFeedMedia> mediaItems)
        {
            try
            {
                var developments = GenerateDevelopments(portalFeedBuilderSettings, true, Feature.Developments.Constants.DevelopmentsListStatus.AvailableForPortalFeed, ref mediaItems);

                var xmlFeed = new PortalFeedSource()
                {
                    Created = DateTime.Now.ToString("s"),
                    Name = portalFeedBuilderSettings.FeedName,
                    Version = portalFeedBuilderSettings.FeedVersion,
                    Developer = developments.GroupBy(x => !string.IsNullOrWhiteSpace(
                        x.Brand) ? x.Brand : string.Empty).Select(
                        grouping => new PortalFeedDeveloper()
                        {
                            Name = grouping.Key,
                            DeveloperRegion = new PortalFeedDeveloperRegion()
                            {
                                Name = "",
                                Development = grouping.ToList()
                            }
                        }).ToList()
                };

                return xmlFeed;
            }
            catch (Exception ex)
            {
                Log.Error($"Portal Feed - Unable to generate feed.", ex, this);
                throw;
            }
        }

        private IEnumerable<PortalFeedDevelopment> GenerateDevelopments(PortalFeedBuilderSettings portalFeedBuilderSettings, bool excludeCompleted, string status, ref List<PortalFeedMedia> mediaItems)
        {
            try
            {
                var query = new DevelopmentsQuery()
                {
                    ExcludeCompleted = excludeCompleted
                };

                var developmentSearchItems = _developmentsSearchService.SearchDevelopments(query, true);

                var portalFeedDevelopments = new List<PortalFeedDevelopment>();

                foreach (var developmentSearchItem in developmentSearchItems)
                {
                    var portalFeedDevelopment = GenerateDevelopment(developmentSearchItem, status, portalFeedBuilderSettings, ref mediaItems);

                    if (portalFeedDevelopment != null)
                    {
                        portalFeedDevelopments.Add(portalFeedDevelopment);
                    }
                }

                return portalFeedDevelopments;
            }
            catch (Exception ex)
            {
                Log.Error($"Portal Feed - Unable to generate developments.", ex, this);
                throw;
            }
        }

        private PortalFeedDevelopment GenerateDevelopment(DevelopmentSearchItem developmentSearchItem, string status, PortalFeedBuilderSettings portalFeedBuilderSettings, ref List<PortalFeedMedia> mediaItems)
        {
            try
            {
                var developmentItem = _developmentsService.GetDevelopmentPageSitecoreItem(developmentSearchItem.DevelopmentId);
                if (developmentItem == null)
                    return null;
                var developmentForFeed = _developmentsService.GetDevelopmentForFeed(developmentSearchItem.DevelopmentId, status);
                MediaItem developmentHeader;

                var portalFeedDevelopment = new PortalFeedDevelopment
                {
                    Brand = developmentForFeed.BrandName,
                    Code = developmentSearchItem.DynamicsDevelopmentId,
                    Name = GetPortalFeedDevelopmentTitle(developmentSearchItem.DevelopmentTitle),
                    Address1 = developmentSearchItem.DevelopmentAddress,
                    Town = developmentSearchItem.DevelopmentCity,
                    Postcode = developmentSearchItem.DevelopmentAddress,
                    Telephone = developmentSearchItem.DevelopmentPhoneNumber,
                    Fax = string.Empty,
                    Email = developmentForFeed.MarketingEmail,
                    PriceMin = developmentSearchItem.DevelopmentStatus != ForthComingStatus ? SiteExtensions.FormatPrice(developmentForFeed.PriceRange?.Minimum, "F0") : _dictionaryExtensions.Dictionary("/PricesNotReleased", "Prices not released"),
                    PriceMax = developmentSearchItem.DevelopmentStatus != ForthComingStatus ? SiteExtensions.FormatPrice(developmentForFeed.PriceRange?.Maximum, "F0") : _dictionaryExtensions.Dictionary("/PricesNotReleased", "Prices not released"),
                    Summary = developmentForFeed.ShortDescription,
                    Description = developmentForFeed.LeftSideDescription,
                    OpeningHours = developmentForFeed.CallDescription,
                    Media = _portalFeedMediaService.GetDevelopmentMediaItems(developmentItem, portalFeedBuilderSettings, ref mediaItems, out developmentHeader).ToList(),
                    Address2 = string.Empty,
                    Address3 = string.Empty,
                    Campaign = string.Empty,
                    Directions = string.Empty,
                    Disclaimer = string.Empty,
                    Education = string.Empty,
                    Health = string.Empty,
                    Leisure = string.Empty,
                    Shopping = string.Empty,
                    Specification = string.Empty,
                    Transport = string.Empty
                };
                portalFeedDevelopment.Plot = GenerateProperties(developmentItem, ref mediaItems, portalFeedDevelopment, developmentHeader).ToList();

                return portalFeedDevelopment;
            }
            catch (Exception ex)
            {
                Log.Error($"Portal Feed - Unable to generate development with id {developmentSearchItem?.DevelopmentId}.", ex, this);
                throw;
            }
        }

        private string GetPortalFeedDevelopmentTitle(string developmentTitle)
        {
            if (developmentTitle.Contains(Constants.PortalFeedData.Apostrophe))
            {
                developmentTitle = developmentTitle.Replace(Constants.PortalFeedData.Apostrophe, Constants.PortalFeedData.Backtick);
            }
            if (developmentTitle.Contains(Constants.PortalFeedData.Ampersand))
            {
                developmentTitle = developmentTitle.Replace(Constants.PortalFeedData.Ampersand, Constants.PortalFeedData.AmpersandAMP);
            }
            if (Regex.IsMatch(developmentTitle, Constants.PortalFeedData.Pattern))
            {
                developmentTitle = Regex.Replace(developmentTitle, Constants.PortalFeedData.Pattern, String.Empty);
            }

            return developmentTitle;
        }

        private IEnumerable<PortalFeedProperty> GenerateProperties(Item developmentItem, ref List<PortalFeedMedia> mediaItems, PortalFeedDevelopment development, MediaItem developmentHeader)
        {
            try
            {
                var relatedDynamicsItem = _developmentsService.GetRelatedDynamicsItem(developmentItem.ID.ToString());
                IEnumerable<PropertyItem> propertySearchItems = null;

                if (relatedDynamicsItem != null)
                {
                    var query = Helper.BuildPropertiesQuery(relatedDynamicsItem);
                    query.ExcludeReserved = true;
                    query.IsReleaseToInternet = true;
                    query.ExcludeNotCompleted = false;

                    propertySearchItems = _propertiesSearchService.SearchProperties(query);
                }

                if (propertySearchItems == null || !propertySearchItems.Any())
                {
                    return Enumerable.Empty<PortalFeedProperty>();
                }

                var propertiesForFeed = new List<PortalFeedProperty>();

                foreach (var property in propertySearchItems)
                {
                    var propertyItem = Sitecore.Context.Database.GetItem(property.PropertyId);
                    if (propertyItem == null)
                    {
                        return propertiesForFeed;
                    }
                    var propertyTradingStandards = _propertiesService.GetTradingStandardsInformation(property.PropertyId, propertyItem);

                    var propertyTrandingStandardsFormated = propertyTradingStandards != null ? GetFormattedTrandingStandardsInformation(propertyTradingStandards) : String.Empty;

                    var propertyForFeed = new PortalFeedProperty()
                    {
                        Status = property.PropertyStatus,
                        Bedrooms = property.PropertyNoOfBedrooms,
                        NameNumber = property.PropertyNumber,
                        Price = property.PropertyPrice,
                        PriceQualifier = Constants.PortalFeedData.PriceQualifierDefaultValue,
                        PropertyType = property.PropertyType,
                        Media = _portalFeedMediaService.GetPropertyMediaItems(developmentItem, property, ref mediaItems, developmentHeader).ToList()
                    };

                    var propertyDescription = _propertiesService.GetPropertyDescription(property.PropertyId, developmentItem.ID);

                    if (String.IsNullOrEmpty(propertyDescription.LeftDescription))
                    {
                        propertyDescription.LeftDescription = developmentItem[Feature.Developments.Templates.DevelopmentDescriptionItem.Fields.DevelopmentDescriptionLeftSideContent];
                    }
                    propertyForFeed.Description =
                        $"<p>{development.Summary}</p>{Environment.NewLine}" +
                        $"{propertyDescription.LeftDescription}{Environment.NewLine}" +
                        $"<ul>{string.Join(Environment.NewLine, propertyDescription.DynamicsInformationLabels.Select(x => $"<li>{x}</li>"))}{Environment.NewLine}</ul>" +
                        $"{Environment.NewLine}{propertyTrandingStandardsFormated}";

                    propertiesForFeed.Add(propertyForFeed);
                }

                return propertiesForFeed;
            }
            catch (Exception ex)
            {
                Log.Error($"Portal Feed - Unable to generate properties for development {developmentItem?.Name} with id {developmentItem?.ID}.", ex, this);
                throw;
            }
        }

        private string GetFormattedTrandingStandardsInformation(PropertyTradingStandardsInformation tradingStandardsInformation)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"<ul>");
            if (tradingStandardsInformation.TSPresentationSections.TenureData.Any())
            {
                foreach (var tenureField in tradingStandardsInformation.TSPresentationSections.TenureData)
                {
                    stringBuilder.Append($"<li>{ReplaceCurrencySymbolWithHtmlEntity(tenureField[0])}");
                    stringBuilder.AppendLine($" {ReplaceCurrencySymbolWithHtmlEntity(tenureField[1])} </li>");
                }
            }

            if (tradingStandardsInformation.TSPresentationSections.ServiceChargeData.Any())
            {
                foreach (var serviceField in tradingStandardsInformation.TSPresentationSections.ServiceChargeData)
                {
                    stringBuilder.Append($"<li>{ReplaceCurrencySymbolWithHtmlEntity(serviceField[0])}");
                    stringBuilder.AppendLine($"  {ReplaceCurrencySymbolWithHtmlEntity(serviceField[1])}</li>");
                }
            }

            if (tradingStandardsInformation.TSPresentationSections.CouncilData.Any())
            {
                foreach (var councilField in tradingStandardsInformation.TSPresentationSections.CouncilData)
                {
                    stringBuilder.Append($"<li>{councilField[0]}");
                    stringBuilder.AppendLine($"  {councilField[1]}</li>");
                }
            }

            if (tradingStandardsInformation.TSPropertyEERPresentation != null && tradingStandardsInformation.TSPropertyEERPresentation.BandRange != null)
            {
                stringBuilder.Append($"<li>Energy Efficiency: {DictionaryHelper.Dictionary("/PropertyEnergyEfficiencyRating_Band", "Band")}");
                stringBuilder.AppendLine($"  {tradingStandardsInformation.TSPropertyEERPresentation.BandName} {tradingStandardsInformation.TSPropertyEERPresentation.BandRange}</li>");

                stringBuilder.Append($"<li>Energy Efficiency: {DictionaryHelper.Dictionary(" /PropertyEnergyEfficiencyRating_Current", "Current")}");
                stringBuilder.AppendLine($"  {tradingStandardsInformation.TSPropertyEERPresentation.CurrentEnergyEfficiencyRate}</li>");
            }

            if (!String.IsNullOrEmpty(tradingStandardsInformation.TSPropertyEERPresentation.Description))
            {
                stringBuilder.AppendLine($"<li>{tradingStandardsInformation.TSPropertyEERPresentation.Description}</li>");
            }
            stringBuilder.Append("</ul>");

            return stringBuilder.ToString();
        }

        private string ReplaceCurrencySymbolWithHtmlEntity(string currencyValue)
        {
            Regex ex = new Regex(Constants.PortalFeedData.CurrencyRegex);
            var currencySymbol = ex.Match(currencyValue).Value;
            var currencyEntity = WebUtilityWrapper.HtmlEncode(currencySymbol);
            if (!String.IsNullOrEmpty(currencySymbol) && !String.IsNullOrEmpty(currencyEntity))
            {
                return currencyValue.Replace(currencySymbol, currencyEntity);
            }
            return currencyValue;
        }
    }
}