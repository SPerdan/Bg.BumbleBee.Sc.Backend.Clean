using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Data.Fields;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class DevelopmentsController : Controller
    {
        private readonly IDevelopmentsService _developmentsService;
        private readonly IDevelopmentsRepository _developmentsRepository;

        public DevelopmentsController(IDevelopmentsService developmentsService, IDevelopmentsRepository developmentsRepository)
        {
            _developmentsService = developmentsService;
            _developmentsRepository = developmentsRepository;
        }

        // GET: DevelopmentDescription
        public ActionResult GetDevelopmentDescription()
        {
            var model = _developmentsService.GetDevelopmentDescription();

            return View("~/Views/Feature/Developments/DevelopmentDescription.cshtml", model);
        }

        public ActionResult GetDevelopmentTheme()
        {
            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);

            var developmentTheme = _developmentsService.GetDevelopmentTheme(Context.Item, developmentId, propertyId);

            return View("~/Views/Feature/Developments/DevelopmentTheme.cshtml", developmentTheme);
        }

        public ActionResult DevelopmentJSONIDSchema()
        {
            var contextItem = Context.Item;

            var relatedDynamicsItem = _developmentsService.GetRelatedDynamicsItem(contextItem);
            var priceRange = _developmentsService.IsDevelopmentCompleted() ? string.Empty : _developmentsService.GetDevelopmentPriceRange("", relatedDynamicsItem, out var propertyCount, false, true);

            var dynamicSchemaType = contextItem.Fields[BG.Foundation.BaseTemplates.Templates.SearchEngineOptimizationData.Fields.DyanamicSchemaType] != null ? contextItem.Fields[BG.Foundation.BaseTemplates.Templates.SearchEngineOptimizationData.Fields.DyanamicSchemaType].Value : String.Empty;
            var schemaPacket = Context.Database.GetItem(dynamicSchemaType);
            var boilerPlate = schemaPacket.Fields[BG.Foundation.BaseTemplates.Templates.SearchEngineOptimizationData.Fields.BoilePlateSchema].Value;

            ImageField image = contextItem.Fields[Templates.Pages.DevelopmentPage.Fields.HeaderImage];

            // Find the development's town and county from the ancestor tree
            var developmentTownCounty = _developmentsRepository.GetDevelopmentTownAndCounty(contextItem);

            var replacements = new Dictionary<string, string>
            {
                {Constants.BusinessSchema.PriceRangeToken, priceRange},
                {Constants.BusinessSchema.TelephoneNumberToken, contextItem.Fields[Templates.CallTracking.Fields.PhoneNumber]?.Value},
                {Constants.BusinessSchema.DescriptionToken, contextItem.Fields[Templates.Pages.DevelopmentPage.Fields.ShortDescription]?.Value.RemoveHtmlTags()},
                {Constants.BusinessSchema.PostCodeToken, _developmentsRepository.GetDevelopmentPostCode(contextItem.Fields[Templates.Pages.DevelopmentPage.Fields.Address]?.Value)},
                {Constants.BusinessSchema.ImageToken, image != null ? MediaItemHelper.GetMediaUrl(image.MediaItem) : null},
                {Constants.BusinessSchema.AddressToken, contextItem.Fields[Templates.Pages.DevelopmentPage.Fields.FindAddress]?.Value.RemoveHtmlTags()},
                {Constants.BusinessSchema.CountyToken, developmentTownCounty.First().Fields[Templates.Pages.DevelopmentCountyPage.Fields.PageTitle].Value},
                {Constants.BusinessSchema.TownToken, developmentTownCounty.Last().Fields[Templates.Pages.DevelopmentCityPage.Fields.PageTitle].Value},
                {Constants.BusinessSchema.NameToken, contextItem.Fields[Templates.Pages.DevelopmentPage.Fields.PageTitle]?.Value}
            };

            boilerPlate = boilerPlate.ReplaceKeywords(replacements);
            boilerPlate = Regex.Replace(boilerPlate, "{{.*}}", string.Empty);

            return View("~/Views/Foundation/Common/JSONIDSchema.cshtml", model: boilerPlate);
        }

    }
}