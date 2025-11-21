using BG.Feature.Inspiration.Models;
using BG.Feature.Inspiration.Repositories;
using BG.Feature.Inspiration.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace BG.Feature.Inspiration.Controllers
{
    public class InspirationController : JsonController
    {
        private readonly IInspirationService _inspirationService;
        private readonly IInspirationRepository _inspirationRepository;

        public InspirationController(IInspirationService inspirationService, IInspirationRepository inspirationRepository)
        {
            _inspirationService = inspirationService;
            _inspirationRepository = inspirationRepository;
        }

        public JsonResult GetAllInspirationFilters()
        {
            try
            {
                var allFilters = _inspirationRepository.GetAllFilters();

                return JsonSuccess(allFilters);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(InspirationController));
                return JsonFailure();
            }
        }

        public ActionResult GetInspirations()
        {
            string developmentId;

            var request = Request.UrlReferrer;
            var queryString = Request.QueryString != null ? Request.QueryString.ToString().Trim().ToLower() : "";

            if (
                request != null
                && !string.IsNullOrWhiteSpace(request.LocalPath)
                && !string.IsNullOrWhiteSpace(queryString)
                && queryString.Contains(Constants.CodeSettings.URLParamNameSource)
            )
            {
                developmentId = _inspirationService.GetDefaultSelectedDevelopment(request.LocalPath);
            }
            else
            {
                developmentId = Constants.AllFilters.AllDevelopments;
            }

            return View("~/Views/Feature/Inspiration/Inspiration.cshtml", model: developmentId);
        }

        public JsonResult Inspiration(int page = 1, int noOfItemsPerPage = 9, string selectedDevelopment = "1", string selectedCategory = "2", string queryString = "")
        {
            try
            {
                var inspirationSelectedDevelopment = ProcessURLValuePassed(selectedDevelopment, Constants.AllFilters.AllDevelopments);
                var inspirationSelectedCategory = ProcessURLValuePassed(selectedCategory, Constants.AllFilters.AllCategories);
                var inspirationQueryString = ProcessURLValuePassed(queryString, string.Empty);

                var inspirationResults = SearchInspiration(page, noOfItemsPerPage, inspirationSelectedDevelopment, inspirationSelectedCategory, inspirationQueryString);

                var results = new InspirationItemsModel
                {
                    InspirationItems = inspirationResults?.InspirationItems,
                    SelectedPage = page,
                    TotalNoOfItems = inspirationResults?.TotalNoOfItems ?? 0,
                    NoOfItemsPerPage = inspirationResults?.NoOfItemsPerPage ?? 0,
                    CurrentDevelopment = inspirationSelectedDevelopment,
                    CurrentCategory = inspirationSelectedCategory,
                    InspirationFilters = inspirationResults?.InspirationFilters ?? new InspirationFilters(),
                    QueryString = inspirationQueryString
                };

                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(InspirationController));
                return JsonFailure();
            }
        }

        public ActionResult InspirationJSONIDSchema()
        {
            var contextItem = Context.Item;
            var returnModel = String.Empty;

            var dynamicSchemaType = contextItem.Fields[BG.Foundation.BaseTemplates.Templates.SearchEngineOptimizationData.Fields.DyanamicSchemaType] != null
                                            ? contextItem.Fields[BG.Foundation.BaseTemplates.Templates.SearchEngineOptimizationData.Fields.DyanamicSchemaType].Value : String.Empty;

            if (!string.IsNullOrEmpty(dynamicSchemaType))
            {
                var schemaPacket = Context.Database.GetItem(dynamicSchemaType);
                var boilerPlate = schemaPacket.Fields[BG.Foundation.BaseTemplates.Templates.SearchEngineOptimizationData.Fields.BoilePlateSchema].Value.Trim();

                if (!string.IsNullOrEmpty(boilerPlate))
                {
                    returnModel = BuildJSONPacket(contextItem, boilerPlate);
                }
            }

            return View("~/Views/Foundation/Common/JSONIDSchema.cshtml", model: returnModel);
        }

        private string BuildJSONPacket(Item contextItem, string boilerPlate)
        {
            var dateTimeStruct = DateUtil.ToServerTime(contextItem.Statistics.Updated);

            ID imageFieldID = BG.Foundation.BaseTemplates.Templates.Base.SingleImage;
            ImageField image = contextItem.Fields[imageFieldID];

            var brandLogo = ItemExtensions.GetItemByPath(Constants.TopNavigation.GroupLogoPath);
            ImageField brandImage = brandLogo.Fields[imageFieldID];

            var replacements = new Dictionary<string, string>
            {
                {Constants.InspirationJSONIDSchema.TitleToken, contextItem.Fields[Templates.CommonFields.Fields.PageTitle]?.Value},
                {Constants.InspirationJSONIDSchema.URLToken, ItemExtensions.GetDomainUrlFromRoot() + contextItem.Url().Replace(" ", "-")},
                {Constants.InspirationJSONIDSchema.ModifiedToken, dateTimeStruct.ToString("yyyy-MM-dd")},
                {Constants.InspirationJSONIDSchema.PublishedToken, dateTimeStruct.ToString("yyyy-MM-dd")},
                {Constants.InspirationJSONIDSchema.DecscriptionToken, contextItem.Fields[Templates.CommonFields.Fields.ShortDescription].Value.RemoveHtmlTags()},
                {Constants.InspirationJSONIDSchema.ImageToken, image != null ? MediaItemHelper.GetMediaUrl(image.MediaItem) : null},
                {Constants.InspirationJSONIDSchema.ImageHeightToken, image != null ? image.Height : null},
                {Constants.InspirationJSONIDSchema.ImageWidthToken, image != null ? image.Width : null},
                {Constants.InspirationJSONIDSchema.BrandLogoToken, brandImage != null ? MediaItemHelper.GetMediaUrl(brandImage.MediaItem) : null},
                {Constants.InspirationJSONIDSchema.BrandLogoHeightToken, brandImage != null ? brandImage.Height : null},
                {Constants.InspirationJSONIDSchema.BrandLogoWidthToken, brandImage != null ? brandImage.Width : null}
            };

            boilerPlate = boilerPlate.ReplaceKeywords(replacements);

            return Regex.Replace(boilerPlate, "{{.*}}", string.Empty);
        }

        private string ProcessURLValuePassed(string urlVariableValue, string defaultValue)
        {
            var returnValue = WebUtility.HtmlDecode(Regex.Replace(urlVariableValue.Trim(), "<[^>]*(>|$)", string.Empty));
            if (string.IsNullOrEmpty(returnValue))
            {
                returnValue = defaultValue;
            }

            return returnValue;
        }

        private InspirationResults SearchInspiration(int page, int noOfItemsPerPage, string selectedDevelopment, string selectedCategory, string queryString)
        {
            var query = new InspirationQuery
            {
                Page = page,
                NoOfResults = noOfItemsPerPage,
                NoOfItemsPerPage = noOfItemsPerPage,
                SelectedDevelopment = selectedDevelopment,
                SelectedCategory = selectedCategory,
                QueryText = queryString
            };

            return _inspirationService.SearchInspiration(query);
        }
    }
}