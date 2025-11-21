using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Repositories;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CommercialUnitItem = BG.Feature.Developments.Models.CommercialUnitItem;
using DevelopmentItem = BG.Feature.Developments.Models.DevelopmentItem;

namespace BG.Feature.Developments.Services
{
    public class PreloadDevelopmentsService : IPreloadDevelopmentsService
    {
        private readonly IDevelopmentsSearchService _developmentsSearchService;
        private readonly ICommercialUnitsSearchService _commercialUnitsSearchService;
        private readonly IDevelopmentsService _developmentsService;
        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public PreloadDevelopmentsService(IDevelopmentsSearchService developmentsSearchService,
            IDevelopmentsService developmentsService,
            ICommercialUnitsSearchService commercialUnitsSearchService,
            IDevelopmentsRepository developmentsRepository,
            IDictionaryExtensions dictionaryExtensions)
        {
            _developmentsSearchService = developmentsSearchService;
            _developmentsService = developmentsService;
            _commercialUnitsSearchService = commercialUnitsSearchService;
            _developmentsRepository = developmentsRepository;
            _dictionaryExtensions = dictionaryExtensions;
        }

        /// <summary>
        /// County Pages
        /// Default Status
        /// </summary>
        /// <param name="preloadDevelopmentsCount"></param>
        /// <param name="currentPageItemName"></param>
        /// <returns></returns>
        public string GetPreloadCountyDevelopments(int preloadDevelopmentsCount, string currentPageItemName)
        {
            var returnHTML = new StringBuilder();
            var citySectionTitleHTML = string.Empty;

            var devsDefaultData = GetDevelopments(currentPageItemName, string.Empty, Constants.DevelopmentsListStatus.Default);

            if (devsDefaultData != null)
            {
                var devsDefaultIds = devsDefaultData.Items.Take(preloadDevelopmentsCount);

                if (devsDefaultIds.Any())
                {
                    var sectionTitleItem = Context.Database.GetItem(Templates.PreloadDevelopments.PreloadHTMLSections.CitySectionTitleHTML.ID);
                    var sectionTitleHTML = sectionTitleItem.Fields[Templates.PreloadDevelopments.PreloadHTMLSections.CitySectionTitleHTML.Fields.htmlTemplateMarkup]?.Value;

                    if (!string.IsNullOrEmpty(sectionTitleHTML))
                    {
                        citySectionTitleHTML = sectionTitleHTML.Replace(Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.CityName, string.Empty);
                    }

                    var developmentItem = Context.Database.GetItem(Templates.PreloadDevelopments.PreloadHTMLSections.DevelopmentBlockHTML.ID);
                    var developmentHTML = developmentItem.Fields[Templates.PreloadDevelopments.PreloadHTMLSections.DevelopmentBlockHTML.Fields.htmlTemplateMarkup]?.Value;

                    BuildCountyHTMLBlock(returnHTML, sectionTitleHTML, citySectionTitleHTML, developmentHTML, devsDefaultIds);
                }
            }

            return returnHTML.ToString();
        }

        private void BuildCountyHTMLBlock(StringBuilder returnHTML, string sectionTitleHTML, string citySectionTitleHTML, string developmentHTML, IEnumerable<CountyDevelopmentsItem> devsDefaultIds)
        {
            var cityPrefix = _dictionaryExtensions.Dictionary(Constants.DictionaryEntries.CityHeader.Key, 
                Constants.DictionaryEntries.CityHeader.Default);
            if (!string.IsNullOrEmpty(developmentHTML))
            {
                foreach (var cityBlock in devsDefaultIds)
                {
                    returnHTML.Append("<li>");

                    if (!string.IsNullOrEmpty(sectionTitleHTML))
                    {
                        citySectionTitleHTML = sectionTitleHTML
                                                    .Replace(Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.CityName, $"{cityPrefix} {cityBlock.Title}")
                                                    .Replace(Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.CityNameHrefLink, cityBlock.CityUrl);
                    }

                    returnHTML.Append(citySectionTitleHTML);

                    foreach (var devId in cityBlock.DevelopmentIds)
                    {
                        var devData = GetDevelopmentData(devId, Constants.DevelopmentsListStatus.Default);
                        if (devData != null)
                        {
                            returnHTML.Append(FormatDevelopmentHTMLBlock(devId, devData, developmentHTML));
                        }
                    }

                    returnHTML.Append("</li>");
                }
            }
        }

        /// <summary>
        /// City Pages
        /// Default Status
        /// </summary>
        /// <param name="preloadDevelopmentsCount"></param>
        /// <param name="currentPageItemName"></param>
        /// <returns></returns>
        public string GetPreloadCityDevelopments(int preloadDevelopmentsCount, string currentPageItemName)
        {
            var returnHTML = new StringBuilder();
            var devsCityData = GetDevelopments(string.Empty, currentPageItemName, Constants.DevelopmentsListStatus.Default);

            if (devsCityData != null)
            {
                var cityData = devsCityData.Items.First();
                var devsCityIds = cityData.DevelopmentIds.Take(preloadDevelopmentsCount);

                if (devsCityIds.Any())
                {
                    var developmentItem = Context.Database.GetItem(Templates.PreloadDevelopments.PreloadHTMLSections.DevelopmentBlockHTML.ID);
                    var developmentHTML = developmentItem.Fields[Templates.PreloadDevelopments.PreloadHTMLSections.DevelopmentBlockHTML.Fields.htmlTemplateMarkup]?.Value;

                    BuildCityHTMLBlock(returnHTML, developmentHTML, devsCityIds);
                }
            }

            return returnHTML.ToString();
        }

        private void BuildCityHTMLBlock(StringBuilder returnHTML, string developmentHTML, IEnumerable<string> devsCityIds)
        {
            if (!string.IsNullOrEmpty(developmentHTML))
            {
                returnHTML.Append("<li>");

                foreach (var devId in devsCityIds)
                {
                    var devData = GetDevelopmentData(devId, Constants.DevelopmentsListStatus.Default);
                    if (devData != null)
                    {
                        returnHTML.Append(FormatDevelopmentHTMLBlock(devId, devData, developmentHTML));
                    }
                }

                returnHTML.Append("</li>");
            }
        }

        /// <summary>
        /// commercialunits
        /// </summary>
        /// <param name="preloadDevelopmentsCount"></param>
        /// <returns></returns>
        public string GetPreloadCommercialDevelopments(int preloadDevelopmentsCount)
        {
            var returnHTML = new StringBuilder();

            var commercialDevsData = GetCommercialUnits();

            if (commercialDevsData != null)
            {
                var comUnitIds = commercialDevsData.CommercialUnitsIds.Take(preloadDevelopmentsCount);

                if (comUnitIds.Any())
                {
                    var commercialUnitItem = Context.Database.GetItem(Templates.PreloadDevelopments.PreloadHTMLSections.CommercialBlockHTML.ID);
                    var commercialUnitHTML = commercialUnitItem.Fields[Templates.PreloadDevelopments.PreloadHTMLSections.CommercialBlockHTML.Fields.htmlTemplateMarkup]?.Value;

                    if (!string.IsNullOrEmpty(commercialUnitHTML))
                    {
                        foreach (var devId in comUnitIds)
                        {
                            var devData = _developmentsService.GetCommercialUnitById(devId);

                            returnHTML.Append("<li>");
                            returnHTML.Append(FormatCommercialUnitHTMLBlock(devId, devData, commercialUnitHTML));
                            returnHTML.Append("</li>");
                        }
                    }
                }
            }

            return returnHTML.ToString();
        }

        /// <summary>
        /// Page names:
        ///     Completed
        ///     Forthcoming
        ///     ReadyToMove
        /// </summary>
        /// <param name="preloadDevelopmentsCount"></param>
        /// <param name="currentPageItemName"></param>
        /// <returns></returns>
        public string GetPreloadDevelopmentsFiltered(int preloadDevelopmentsCount, string currentPageItemName)
        {
            var returnHTML = new StringBuilder();
            var devsData = GetDevelopments(string.Empty, string.Empty, currentPageItemName);

            if (devsData != null)
            {
                var devContainer = devsData.Items.FirstOrDefault();

                if (devContainer != null)
                {
                    var devsIds = devContainer.DevelopmentIds.Take(preloadDevelopmentsCount);

                    if (devsIds.Any())
                    {
                        Item developmentItem;
                        var developmentHTML = string.Empty;

                        switch (currentPageItemName)
                        {
                            case Constants.DevelopmentsListStatus.Completed:
                                developmentItem = Context.Database.GetItem(Templates.PreloadDevelopments.PreloadHTMLSections.CompletedDevelopmentBlockHTML.ID);
                                developmentHTML = developmentItem.Fields[Templates.PreloadDevelopments.PreloadHTMLSections.CompletedDevelopmentBlockHTML.Fields.htmlTemplateMarkup]?.Value;
                                break;

                            default:
                                developmentItem = Context.Database.GetItem(Templates.PreloadDevelopments.PreloadHTMLSections.DevelopmentBlockHTML.ID);
                                developmentHTML = developmentItem.Fields[Templates.PreloadDevelopments.PreloadHTMLSections.DevelopmentBlockHTML.Fields.htmlTemplateMarkup]?.Value;
                                break;
                        }

                        BuildFilteredDevelopmentsHTMLBlock(returnHTML, developmentHTML, devsIds, currentPageItemName);
                    }
                }
            }

            return returnHTML.ToString();
        }

        private void BuildFilteredDevelopmentsHTMLBlock(StringBuilder returnHTML, string developmentHTML, IEnumerable<string> devsIds, string currentPageItemName)
        {
            if (!string.IsNullOrEmpty(developmentHTML))
            {
                returnHTML.Append("<li>");

                foreach (var devId in devsIds)
                {
                    var devData = GetDevelopmentData(devId, currentPageItemName);
                    if (devData != null)
                    {
                        returnHTML.Append(FormatDevelopmentHTMLBlock(devId, devData, developmentHTML));
                    }
                }

                returnHTML.Append("</li>");
            }
        }

        public DevelopmentItem GetDevelopmentData(string developmentId, string status = "")
        {
            try
            {
                var developmentStatus = _developmentsRepository.SearchDevelopmentStatusById(developmentId);
                var development = _developmentsService.GetDevelopmentById(developmentId, status, developmentStatus);

                if (status == Constants.DevelopmentsListStatus.Completed)
                {
                    return development;
                }

                switch (developmentStatus)
                {
                    case Constants.DevelopmentsListStatus.Available:
                    case Constants.DevelopmentsListStatus.ReadyToMove:
                        developmentStatus = DictionaryHelper.Dictionary("/DevelopmentsStatuses/Available", "Available");
                        break;

                    case Constants.DevelopmentsListStatus.Forthcoming:
                        developmentStatus = DictionaryHelper.Dictionary("/DevelopmentsStatuses/Forthcoming", "Forthcoming");
                        development.PropertyTypes = DictionaryHelper.Dictionary("/NoPropertiesMessageDevelopmentsList", "No properties available");
                        break;
                }
                development.Status = developmentStatus;

                return development;
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(PreloadDevelopmentsService));
                return null;
            }
        }

        public CommercialUnitsResult GetCommercialUnits()
        {
            try
            {
                var query = new CommercialUnitsQuery();

                var result = new CommercialUnitsResult
                {
                    CommercialUnitsIds = _commercialUnitsSearchService.SearchCommercialUnits(query)?.Select(t => t.CommercialUnitId.ToString())
                };

                return result;
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(PreloadDevelopmentsService));
                return null;
            }
        }

        public CountyDevelopmentsResult GetDevelopments(string county, string city, string status)
        {
            try
            {
                var developmentStatuses = Utils.DevelopmentStatuses.GetDevelopmentStatuses(status);

                var query = new DevelopmentsQuery()
                {
                    DevelopmentStatuses = developmentStatuses.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(),
                    DevelopmentCounties = county.Replace("-", string.Empty).ToLower(),
                    DevelopmentCities = city.Replace("-", string.Empty).ToLower()
                };

                var items = new List<CountyDevelopmentsItem>();
                var availabilityFilter = Utils.Helper.IsAvailabilityFilter();
                var priceRangeFilter = Utils.Helper.IsPricingFilter();
                var propertyFilter = availabilityFilter || priceRangeFilter;

                if (!string.IsNullOrWhiteSpace(county))
                {
                    items = (propertyFilter ? _developmentsSearchService.SearchDevelopmentsFiltered(query, _developmentsService, availabilityFilter, priceRangeFilter) : _developmentsSearchService.SearchDevelopments(query))
                        .GroupBy(i => i.DevelopmentCity)
                        .Select(i => new CountyDevelopmentsItem()
                        {
                            Title = StringExtensions.CapitalizeWords(i.Select(t => t.DevelopmentCity).First()),
                            CityUrl = _developmentsRepository.GetCitySectionTitleHref(i.Select(t => t.DevelopmentId.ToString())),
                            DevelopmentIds = i.Select(t => t.DevelopmentId.ToString())
                        }).OrderBy(i => i.Title).ToList();
                }
                else
                {
                    items.Add(new CountyDevelopmentsItem()
                    {
                        Title = string.Empty,
                        DevelopmentIds = _developmentsSearchService.SearchDevelopments(query)?.Select(t => t.DevelopmentId.ToString())
                    });
                }

                return new CountyDevelopmentsResult() { Items = items };
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(PreloadDevelopmentsService));
                return null;
            }
        }

        private string FormatDevelopmentHTMLBlock(string devId, DevelopmentItem devData, string developmentHTML)
        {
            devData = ValidateDataModel(devData);

            var replacements = new Dictionary<string, string>
            {
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.DevelopmentId, devId},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.DevelopmentUrl, devData.ViewDevelopmentButton.Url},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.DevelopmentName, devData.Name},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.DevelopmentAddress, devData.Address},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.DevelopmentStatus, devData.Status},

                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.PreviewImageAlt, devData.PreviewImage.Alt},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.PreviewImagePath, devData.PreviewImage.Path},

                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.HomeIconPath, devData.HomeIcon.Path},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.HomeIconAlt, devData.HomeIcon.Alt},

                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.CurrencyIconPath, devData.CurrencyIcon.Path},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.CurrencyIconAlt, devData.CurrencyIcon.Alt},

                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.PriceRange, devData.PriceRange},

                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.CallTrackingNumber, devData.CallTracking.PhoneNumber},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.CallTrackingNumberHrefTel, devData.CallTracking.PhoneNumber.CollapseSpaces()},

                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.ShortDescription, devData.ShortDescription},

                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.PropertyTypes, devData.PropertyTypes},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.ViewPropertiesLabel, devData.ViewPropertiesButtonLabel},

                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.ViewButtonUrl, devData.ViewDevelopmentButton.Url},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.ViewButtonName, devData.ViewDevelopmentButton.Name}
            };

            // CTA Properties Button, are Properties available?
            var ctaButtonViewPropertiesItem = Context.Database.GetItem(Templates.PreloadDevelopments.PreloadHTMLSections.CTAButtonViewPropertiesHTML.ID);
            var ctaButtonViewPropertiesHTML = ctaButtonViewPropertiesItem.Fields[Templates.PreloadDevelopments.PreloadHTMLSections.CTAButtonViewPropertiesHTML.Fields.htmlTemplateMarkup]?.Value;

            var propertyTableWrapperItem = Context.Database.GetItem(Templates.PreloadDevelopments.PreloadHTMLSections.PropertyTableWrapperHTML.ID);
            var propertyTableWrapperHTML = propertyTableWrapperItem.Fields[Templates.PreloadDevelopments.PreloadHTMLSections.PropertyTableWrapperHTML.Fields.htmlTemplateMarkup]?.Value;

            if (!string.IsNullOrEmpty(ctaButtonViewPropertiesHTML))
            {
                if (string.IsNullOrEmpty(devData.ViewPropertiesButtonLabel))
                {
                    developmentHTML = developmentHTML.Replace(Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.CTAButtonViewProperties, Constants.EmptySpanTag);
                    developmentHTML = developmentHTML.Replace(Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.PropertyTableWrapper, string.Empty);
                }
                else
                {
                    developmentHTML = developmentHTML.Replace(Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.CTAButtonViewProperties, ctaButtonViewPropertiesHTML);
                    developmentHTML = developmentHTML.Replace(Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.PropertyTableWrapper, propertyTableWrapperHTML);
                }
            }

            developmentHTML = developmentHTML.ReplaceKeywords(replacements);
            developmentHTML = Regex.Replace(developmentHTML, "{{.*}}", string.Empty);

            return developmentHTML;
        }

        private string FormatCommercialUnitHTMLBlock(string devId, CommercialUnitItem devData, string commercialUnitHTML)
        {
            devData = ValidateDataModel(devData);

            var replacements = new Dictionary<string, string>
            {
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.DevelopmentId, devId},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.DevelopmentName, devData.Name},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.DevelopmentAddress, devData.Address},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.ViewButtonUrl, devData.ViewCommercialUnitsButton.Url},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.ViewButtonName, devData.ViewCommercialUnitsButton.Name},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.PreviewImageAlt, devData.PreviewImage.Alt},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.PreviewImagePath, devData.PreviewImage.Path},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.UnitIconPath, devData.HomeIcon.Path},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.UnitIconAlt, devData.HomeIcon.Alt},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.UnitTypes, devData.CommercialUnitsTypes},
                {Constants.PreloadDevelopmentsControls.HTMLTemplateTokens.ShortDescription, devData.ShortDescription}
            };

            commercialUnitHTML = commercialUnitHTML.ReplaceKeywords(replacements);
            commercialUnitHTML = Regex.Replace(commercialUnitHTML, "{{.*}}", string.Empty);

            return commercialUnitHTML;
        }

        private DevelopmentItem ValidateDataModel(DevelopmentItem devData)
        {
            if (devData.ViewDevelopmentButton == null)
            {
                devData.ViewDevelopmentButton = new Button();
                devData.ViewDevelopmentButton.Name = string.Empty;
                devData.ViewDevelopmentButton.Url = string.Empty;
            }

            if (devData.PreviewImage == null)
            {
                devData.PreviewImage = new Image();
                devData.PreviewImage.Path = string.Empty;
                devData.PreviewImage.Alt = string.Empty;
            }

            if (devData.Brand == null)
            {
                devData.Brand = new DevelopmentBrand();
                devData.Brand.BrandImage = new Image();
                devData.Brand.BrandImage.Path = string.Empty;
                devData.Brand.BrandImage.Alt = string.Empty;
            }

            if (devData.HomeIcon == null)
            {
                devData.HomeIcon = new Image();
                devData.HomeIcon.Path = string.Empty;
                devData.HomeIcon.Alt = string.Empty;
            }

            if (devData.CurrencyIcon == null)
            {
                devData.CurrencyIcon = new Image();
                devData.CurrencyIcon.Path = string.Empty;
                devData.CurrencyIcon.Alt = string.Empty;
            }

            if (devData.CallTracking == null)
            {
                devData.CallTracking = new CallTracking();
                devData.CallTracking.PhoneNumber = string.Empty;
            }

            if (devData.ViewDevelopmentButton == null)
            {
                devData.ViewDevelopmentButton = new Button();
                devData.ViewDevelopmentButton.Name = string.Empty;
                devData.ViewDevelopmentButton.Url = string.Empty;
            }

            return devData;
        }

        private CommercialUnitItem ValidateDataModel(CommercialUnitItem devData)
        {
            if (devData.ViewCommercialUnitsButton == null)
            {
                devData.ViewCommercialUnitsButton = new Button();
                devData.ViewCommercialUnitsButton.Name = string.Empty;
                devData.ViewCommercialUnitsButton.Url = string.Empty;
            }

            if (devData.PreviewImage == null)
            {
                devData.PreviewImage = new Image();
                devData.PreviewImage.Path = string.Empty;
                devData.PreviewImage.Alt = string.Empty;
            }

            if (devData.Brand == null)
            {
                devData.Brand = new DevelopmentBrand();
                devData.Brand.BrandImage = new Image();
                devData.Brand.BrandImage.Path = string.Empty;
                devData.Brand.BrandImage.Alt = string.Empty;
            }

            if (devData.HomeIcon == null)
            {
                devData.HomeIcon = new Image();
                devData.HomeIcon.Path = string.Empty;
                devData.HomeIcon.Alt = string.Empty;
            }

            return devData;
        }
    }
}