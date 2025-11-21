using BG.Feature.MyHomePlus.Models.Guide;
using BG.Feature.MyHomePlus.Repositories;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.Utilities.Extensions;
using System.Linq;

namespace BG.Feature.MyHomePlus.Services
{
	public class MhpGuideService : IMhpGuideService
	{
		private readonly IMhpRepository _mhpRepository;
		private readonly IAdminPlusGuideService _adminPlusGuideService;
		private readonly IDictionaryExtensions _dictionaryExtensions;

		public MhpGuideService(IMhpRepository mhpRepository, IAdminPlusGuideService adminPlusBuyingGuideService, IDictionaryExtensions dictionaryExtensions)
		{
			_mhpRepository = mhpRepository;
			_adminPlusGuideService = adminPlusBuyingGuideService;
			_dictionaryExtensions = dictionaryExtensions;
		}

		public GuideModel GetGuide(string endPoint, AdminPlusGuideParameters guideParameters)
		{
			if (!guideParameters.IsAdminPlusPreviewMode && Sitecore.Context.PageMode.IsNormal && (string.IsNullOrEmpty(guideParameters.SiteCode) || string.IsNullOrEmpty(guideParameters.PlotCode)))
			{
				return default;
			}

			var guideModel = _mhpRepository.GetGuide();

			if (guideModel == null)
			{
				return default;
			}

			guideModel.SiteCode = guideParameters.SiteCode;
			guideModel.PlotCode = guideParameters.PlotCode;

			if (!Sitecore.Context.PageMode.IsNormal)
			{
				guideModel.SubSectionNavigationCss = string.Empty;
				return guideModel;
			}

			guideModel.SubSectionNavigationCss = Constants.Guide.HiddenCssClass;

			var adminPlusGuide = _adminPlusGuideService.GetGuide(endPoint, guideParameters, Sitecore.Context.Language.ToString());

			if (adminPlusGuide == null || adminPlusGuide.Success.Equals(false))
			{
				guideModel.Success = false;
				guideModel.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
					"Data could not be loaded. Please refresh your page or try again later.");

				return guideModel;
			}

			guideModel.DownloadImage = adminPlusGuide.DownloadImage;
			guideModel.DownloadLink = adminPlusGuide.DownloadLink;
			guideModel.DownloadSize = SiteHtmlHelper.ConvertBytesToReadableSize(adminPlusGuide.DownloadSize);

			if (adminPlusGuide.Sections == null || !adminPlusGuide.Sections.Any())
			{
				return guideModel;
			}

			guideModel.GuideSections = adminPlusGuide.Sections;

			if (string.IsNullOrEmpty(guideParameters.SectionId.ToString()))
			{
				guideModel.GuideSections.First().IsActive = true;
			}
			else
			{
				var activeSection = guideModel.GuideSections.FirstOrDefault(x => x.Id == guideParameters.SectionId.ToString());

				if (activeSection != null)
				{
					activeSection.IsActive = true;
				}
				else
				{
					guideModel.GuideSections.First().IsActive = true;
				}
			}

			return guideModel;
		}

		public AdminPlusGuideSection GetGuideSection(string endPoint, AdminPlusGuideParameters guideParameters)
		{
			var guideSection = new AdminPlusGuideSection();

			if (!Sitecore.Context.PageMode.IsNormal)
			{
				guideSection.Success = true;
				return guideSection;
			}

			guideSection = _adminPlusGuideService.GetGuideSection(endPoint, guideParameters, Sitecore.Context.Language.ToString()) ??
						   new AdminPlusGuideSection()
						   {
							   Success = false,
							   Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
								   "Data could not be loaded. Please refresh your page or try again later.")
						   };

			if (!guideSection.Success.Equals(false))
			{
				return guideSection;
			}

			guideSection.Success = false;
			guideSection.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
				"Data could not be loaded. Please refresh your page or try again later.");

			return guideSection;
		}

		public AdminPlusGuideSubSection GetGuideSubSection(string endPoint, AdminPlusGuideParameters guideParameters)
		{
			var guideSubSection = new AdminPlusGuideSubSection();

			if (!Sitecore.Context.PageMode.IsNormal)
			{
				guideSubSection.Success = true;
				return guideSubSection;
			}

			guideSubSection = _adminPlusGuideService.GetGuideSubSection(endPoint, guideParameters, Sitecore.Context.Language.ToString()) ??
								 new AdminPlusGuideSubSection()
								 {
									 Success = false,
									 Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
										 "Data could not be loaded. Please refresh your page or try again later.")
								 };

			if (!guideSubSection.Success.Equals(false))
			{
				return guideSubSection;
			}

			guideSubSection.Success = false;
			guideSubSection.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
				"Data could not be loaded. Please refresh your page or try again later.");

			return guideSubSection;
		}
	}
}
