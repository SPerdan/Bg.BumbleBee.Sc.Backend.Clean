using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace BG.Feature.NewsAndInsights.Controllers
{
    public class NewsController : JsonController
    {
        private readonly INewsSearchService _newsSearchService;
        private readonly INewsService _newsService;

        public NewsController(INewsSearchService newsSearchService, INewsService newsService)
        {
            _newsSearchService = newsSearchService;
            _newsService = newsService;
        }

        public ActionResult GetNews()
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
                developmentId = _newsSearchService.GetDefaultSelectedNews(request.LocalPath);
            }
            else
            {
                developmentId = Constants.AllFilters.AllBrands;
            }

            return View("~/Views/Feature/NewsAndInsights/News.cshtml", model: developmentId);
        }

        public JsonResult News(int page = 0, int noOfItemsPerPage = 9, string selectedNews = "1", string selectedCategory = "2", string selectedType = "3", string queryString = "")
        {
            try
            {
                var newsQueryString = WebUtility.HtmlDecode(Regex.Replace(queryString, "<[^>]*(>|$)", string.Empty));
                var newsSelectedNews = WebUtility.HtmlDecode(Regex.Replace(selectedNews, "<[^>]*(>|$)", string.Empty));
                var newsSelectedCategory = WebUtility.HtmlDecode(Regex.Replace(selectedCategory, "<[^>]*(>|$)", string.Empty));
                var newsSelectedType = WebUtility.HtmlDecode(Regex.Replace(selectedType, "<[^>]*(>|$)", string.Empty));

                var newsResults = SearchNews(page, noOfItemsPerPage, newsSelectedNews, newsSelectedCategory, newsSelectedType, newsQueryString);

                var results = new NewsItemsModel
                {
                    NewsItems = newsResults?.NewsItems,
                    SelectedPage = page,
                    TotalNoOfItems = newsResults?.TotalNoOfItems ?? 0,
                    CurrentBrand = newsSelectedNews,
                    CurrentCategory = newsSelectedCategory,
                    CurrentType = newsSelectedType,
                    NewsFilters = newsResults?.NewsFilters ?? new Filters(),
                    QueryString = newsQueryString
                };

                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(NewsController));
                return JsonFailure();
            }
        }

        public JsonResult GetNewsAllFilters()
        {
            try
            {
                var allFilters = _newsSearchService.GetAllFilters();

                return JsonSuccess(allFilters);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(NewsController));
                return JsonFailure();
            }
        }

        public ActionResult GetRelatedLatestNews()
        {
            var model = _newsService.GetRelatedLatestNews();

            return View("~/Views/Feature/NewsAndInsights/RelatedLatestNews.cshtml", model);
        }

        private NewsResults SearchNews(int page, int noOfItemsPerPage, string selectedNews, string selectedCategory, string selectedType, string queryString)
        {
            var query = new NewsQuery
            {
                Page = page,
                NoOfResults = noOfItemsPerPage,
                SelectedNews = selectedNews,
                SelectedCategory = selectedCategory,
                SelectedType = selectedType,
                QueryText = queryString
            };

            return _newsSearchService.SearchNews(query);
        }

        public ActionResult NewsJSONIDSchema()
        {
            var contextItem = Context.Item;

            var dynamicSchemaType = contextItem.Fields[BG.Foundation.BaseTemplates.Templates.SearchEngineOptimizationData.Fields.DyanamicSchemaType] != null ? contextItem.Fields[BG.Foundation.BaseTemplates.Templates.SearchEngineOptimizationData.Fields.DyanamicSchemaType].Value : String.Empty;
            var schemaPacket = Context.Database.GetItem(dynamicSchemaType);
            var boilerPlate = schemaPacket.Fields[BG.Foundation.BaseTemplates.Templates.SearchEngineOptimizationData.Fields.BoilePlateSchema].Value;

            var dateTimeStruct = DateUtil.ToServerTime(contextItem.Statistics.Updated);

            ID imageFieldID = Templates.NewsArticle.Fields.ImageRequired;
            if (contextItem.TemplateID == BG.Foundation.BaseTemplates.Templates.DynamicBusinessSchema.Templates.InspirationPage)
            {
                imageFieldID = Templates.InspirationArticle.Fields.ImageRequired;
            }
            ImageField image = contextItem.Fields[imageFieldID];

            var brandLogo = ItemExtensions.GetItemByPath(BG.Feature.Navigation.Constants.TopNavigation.GroupLogoPath);
            ImageField brandImage = brandLogo.Fields[BG.Feature.Navigation.Templates.LogoItem.Fields.Image];

            var replacements = new Dictionary<string, string>
            {
                {Constants.BusinessSchema.TitleToken, contextItem.Fields[Templates.CommonFields.Fields.PageTitle]?.Value},
                {Constants.BusinessSchema.URLToken, ItemExtensions.GetDomainUrlFromRoot() + contextItem.Url().Replace(" ", "-")},
                {Constants.BusinessSchema.ModifiedToken, dateTimeStruct.ToString("yyyy-MM-dd")},
                {Constants.BusinessSchema.PublishedToken, dateTimeStruct.ToString("yyyy-MM-dd")},
                {Constants.BusinessSchema.DecscriptionToken, contextItem.Fields[Templates.NewsArticle.Fields.PreviewTextContent].Value.RemoveHtmlTags()},
                {Constants.BusinessSchema.ImageToken, image != null ? MediaItemHelper.GetMediaUrl(image.MediaItem) : null},
                {Constants.BusinessSchema.ImageHeightToken, image != null ? image.Height : null},
                {Constants.BusinessSchema.ImageWidthToken, image != null ? image.Width : null},
                {Constants.BusinessSchema.BrandLogoToken, brandImage != null ? MediaItemHelper.GetMediaUrl(brandImage.MediaItem) : null},
                {Constants.BusinessSchema.BrandLogoHeightToken, brandImage != null ? brandImage.Height : null},
                {Constants.BusinessSchema.BrandLogoWidthToken, brandImage != null ? brandImage.Width : null}
            };

            boilerPlate = boilerPlate.ReplaceKeywords(replacements);
            boilerPlate = Regex.Replace(boilerPlate, "{{.*}}", string.Empty);

            return View("~/Views/Foundation/Common/JSONIDSchema.cshtml", model: boilerPlate);
        }
    }
}