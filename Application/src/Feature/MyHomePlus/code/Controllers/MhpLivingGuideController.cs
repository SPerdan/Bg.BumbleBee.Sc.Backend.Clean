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
	public class MhpLivingGuideController : JsonController
	{
		private readonly IMhpGuideService _livingGuideService;
		private readonly IDictionaryExtensions _dictionaryExtensions;
		private const string Endpoint = Foundation.ExternalWebAPI.Constants.AdminPlusSettings.MhpLivingGuideEndpoint;
		private const string RoutePrefix = Constants.ApiRoutes.PropertiesRoutePrefix + Endpoint;
		private readonly string _subSectionEndpoint = $"{RoutePrefix}/{Foundation.ExternalWebAPI.Constants.AdminPlusSettings.SubSection}";
		private readonly string _sectionEndpoint = $"{RoutePrefix}/{Foundation.ExternalWebAPI.Constants.AdminPlusSettings.Section}";
		private readonly string _mhpLivingGuideApi = Settings.GetSetting(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.MhpLivingGuideApi);
		private readonly string _mhpGuideSectionPreviewApi = Settings.GetSetting(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.MhpGuideSectionPreviewApi);

		public MhpLivingGuideController(IMhpGuideService livingGuideService, IDictionaryExtensions dictionaryExtensions)
		{
			_livingGuideService = livingGuideService;
			_dictionaryExtensions = dictionaryExtensions;
		}

		public ActionResult LivingGuide(AdminPlusGuideParameters guideParameters)
		{
			var endPoint = guideParameters.IsAdminPlusPreviewMode
				? Settings.GetSetting(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.MhpGuidePreviewApi)
				: _mhpLivingGuideApi;
			var model = _livingGuideService.GetGuide(endPoint, guideParameters);

			if (model != null)
			{
				model.SectionEndpoint = _sectionEndpoint;
				model.SubSectionEndpoint = _subSectionEndpoint;
				model.DownloadTooltip = _dictionaryExtensions.Dictionary("/MyHomePlus/DownloadMyLivingGuide", "Download My Living Guide");
			}

			return View("~/Views/Feature/MyHomePlus/Guide.cshtml", model);
		}

        [ApiAuthorize]
		[Route(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.Section)]
		public JsonResult LivingGuideSection(AdminPlusGuideParameters guideParameters)
		{
			try
			{
				var endPoint = guideParameters.IsAdminPlusPreviewMode
					? _mhpGuideSectionPreviewApi
					: $"{_mhpLivingGuideApi}/{Foundation.ExternalWebAPI.Constants.AdminPlusSettings.Section}";
				var data = _livingGuideService.GetGuideSection(endPoint, guideParameters);
				return data.Success == false ? JsonFailure(data.Message) : JsonSuccess(data);
			}
			catch (Exception ex)
			{
				Log.Error($"{ex.Message}", ex, typeof(MhpLivingGuideController));
				return JsonFailure();

			}
		}

        [ApiAuthorize]
		[Route(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.SubSection)]
		public JsonResult LivingGuideSubSection(AdminPlusGuideParameters guideParameters)
		{
			try
			{
				var endPoint = guideParameters.IsAdminPlusPreviewMode
					? _mhpGuideSectionPreviewApi
					: $"{_mhpLivingGuideApi}/{Foundation.ExternalWebAPI.Constants.AdminPlusSettings.Section}";
				var data = _livingGuideService.GetGuideSubSection(endPoint, guideParameters);
				return data.Success == false ? JsonFailure(data.Message) : JsonSuccess(data?.Text);
			}
			catch (Exception ex)
			{
				Log.Error($"{ex.Message}", ex, typeof(MhpLivingGuideController));
				return JsonFailure();

			}
		}
	}
}