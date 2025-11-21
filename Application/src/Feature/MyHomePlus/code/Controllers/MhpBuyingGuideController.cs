using BG.Feature.MyHomePlus.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using System;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers
{
	[RoutePrefix(RoutePrefix)]
	public class MhpBuyingGuideController : JsonController
	{
		private readonly IMhpGuideService _buyingGuideService;
		private readonly IDictionaryExtensions _dictionaryExtensions;
		private const string Endpoint = Foundation.ExternalWebAPI.Constants.AdminPlusSettings.MhpBuyingGuideEndpoint;
		private const string RoutePrefix = Constants.ApiRoutes.PropertiesRoutePrefix + Endpoint;
		private readonly string _subSectionEndpoint = $"{RoutePrefix}/{Foundation.ExternalWebAPI.Constants.AdminPlusSettings.SubSection}";
		private readonly string _sectionEndpoint = $"{RoutePrefix}/{Foundation.ExternalWebAPI.Constants.AdminPlusSettings.Section}";
		private readonly string _mhpGuideSectionPreviewApi = Settings.GetSetting(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.MhpGuideSectionPreviewApi);
		private readonly string _mhpBuyingGuideApi = Settings.GetSetting(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.MhpBuyingGuideApi);

		public MhpBuyingGuideController(IMhpGuideService buyingGuideService, IDictionaryExtensions dictionaryExtensions)
		{
			_buyingGuideService = buyingGuideService;
			_dictionaryExtensions = dictionaryExtensions;
		}

		public ActionResult BuyingGuide(AdminPlusGuideParameters guideParameters)
		{
			var endPoint = guideParameters.IsAdminPlusPreviewMode ? Settings.GetSetting(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.MhpGuidePreviewApi) : _mhpBuyingGuideApi;
			var model = _buyingGuideService.GetGuide(endPoint, guideParameters);
			if (model != null)
			{
				model.SectionEndpoint = _sectionEndpoint;
				model.SubSectionEndpoint = _subSectionEndpoint;
				model.DownloadTooltip = _dictionaryExtensions.Dictionary("/MyHomePlus/DownloadMyBuyingGuide", "Download My Buying Guide");
			}
			return View("~/Views/Feature/MyHomePlus/Guide.cshtml", model);
		}

        [ApiAuthorize]
		[Route(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.Section)]
		public JsonResult BuyingGuideSection(AdminPlusGuideParameters guideParameters)
		{
			try
			{
				var endPoint = guideParameters.IsAdminPlusPreviewMode
					? _mhpGuideSectionPreviewApi
					: $"{_mhpBuyingGuideApi}/{Foundation.ExternalWebAPI.Constants.AdminPlusSettings.Section}";
				var data = _buyingGuideService.GetGuideSection(endPoint, guideParameters);

				return data.Success == false ? JsonFailure(data.Message) : JsonSuccess(data);
			}
			catch (Exception ex)
			{
				Log.Error($"{ex.Message}", ex, typeof(MhpBuyingGuideController));
				return JsonFailure();

			}
		}

        [ApiAuthorize]
		[Route(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.SubSection)]
		public JsonResult BuyingGuideSubSection(AdminPlusGuideParameters guideParameters)
		{
			try
			{
				var endPoint = guideParameters.IsAdminPlusPreviewMode
					? _mhpGuideSectionPreviewApi
					: $"{_mhpBuyingGuideApi}/{Foundation.ExternalWebAPI.Constants.AdminPlusSettings.Section}";
					
				var data = _buyingGuideService.GetGuideSubSection(endPoint, guideParameters);

				return data.Success == false ? JsonFailure(data.Message) : JsonSuccess(data?.Text);
			}
			catch (Exception ex)
			{
				Log.Error($"{ex.Message}", ex, typeof(MhpBuyingGuideController));
				return JsonFailure();

			}
		}
	}
}