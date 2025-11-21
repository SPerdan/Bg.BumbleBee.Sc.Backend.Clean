using BG.Foundation.ExternalWebAPI.Extensions;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.SessionManager.Services;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public class AdminPlusGuideService : IAdminPlusGuideService
    {
        private readonly IMhpApiHandlerService _mhpApiHandlerService;
        private readonly ISessionManagerService _sessionManagerService;
        private readonly string _mhpCustomHostName;
        private string _contactInformationSessionKey => Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey;

        public AdminPlusGuideService(IMhpApiHandlerService mhpApiHandlerService, ISessionManagerService sessionManagerService)
        {
            _mhpApiHandlerService = mhpApiHandlerService;
            _sessionManagerService = sessionManagerService;
            _mhpCustomHostName = Settings.GetSetting("MhpHostName");
        }

        public AdminPlusGuide GetGuide(string endPoint, AdminPlusGuideParameters guideParameters, string language)
        {
            try
            {
                Dictionary<string, string> requestParams;
                if (guideParameters.IsAdminPlusPreviewMode)
                {
                    requestParams = new Dictionary<string, string>
                    {
                        {Constants.AdminPlusRequestHeaders.GuideId, guideParameters.GuideId.ToString()},
                        {Constants.AdminPlusRequestHeaders.SiteCode, guideParameters.SiteCode},
                        {Constants.AdminPlusRequestHeaders.PlotCode, guideParameters.PlotCode},
                        {Constants.AdminPlusRequestHeaders.Language, language}

                    };
                }
                else
                {
                    requestParams = new Dictionary<string, string>
                    {
                        {
                            Constants.AdminPlusRequestHeaders.UserEmail,
                            _sessionManagerService.GetSessionValue<ContactInformation>(_contactInformationSessionKey)
                                ?.Email
                        },
                        {Constants.AdminPlusRequestHeaders.SiteCode, guideParameters.SiteCode},
                        {Constants.AdminPlusRequestHeaders.PlotCode, guideParameters.PlotCode},
                        {Constants.AdminPlusRequestHeaders.Language, language}
                    };
                }

                var adminPlusGuide = _mhpApiHandlerService.Get<AdminPlusGuide>(endPoint, requestParams);

                if (string.IsNullOrEmpty(_mhpCustomHostName) || adminPlusGuide?.Sections == null || !AdminPlusExtensions.IsProxyEnabled())
                {
                    return adminPlusGuide;
                }

                adminPlusGuide.UpdateHostName(_mhpCustomHostName);

                foreach (var adminPlusGuideSection in adminPlusGuide.Sections)
                {
                    adminPlusGuideSection.UpdateHostName(_mhpCustomHostName);
                    adminPlusGuideSection.Text = adminPlusGuideSection.Text?.UpdateImagesWithCustomHostName(_mhpCustomHostName);
                }

                return adminPlusGuide;
            }
            catch (Exception ex)
            {
                Log.Error($"MHP error GetAdminPlusGuide {ex.Message}", this);
                throw;
            }
        }

        public AdminPlusGuideSection GetGuideSection(string endPoint, AdminPlusGuideParameters guideParameters, string language)
        {
            try
            {
                Dictionary<string, string> requestParams;
                if (guideParameters.IsAdminPlusPreviewMode)
                {
                    requestParams = new Dictionary<string, string>
                    {
                        {Constants.AdminPlusRequestHeaders.GuideId, guideParameters.GuideId.ToString()},
                        { Constants.AdminPlusRequestHeaders.SiteCode, guideParameters.SiteCode },
                        { Constants.AdminPlusRequestHeaders.PlotCode, guideParameters.PlotCode },
                        { Constants.AdminPlusRequestHeaders.SectionId, guideParameters.SectionId.ToString() },
                        { Constants.AdminPlusRequestHeaders.SubSectionId, guideParameters.SubSectionId},
                        { Constants.AdminPlusRequestHeaders.Language, language}
                    };
                }
                else
                {
                    requestParams = new Dictionary<string, string>
                    {
                        { Constants.AdminPlusRequestHeaders.UserEmail, _sessionManagerService.GetSessionValue<ContactInformation>(_contactInformationSessionKey)?.Email },
                        { Constants.AdminPlusRequestHeaders.SiteCode, guideParameters.SiteCode },
                        { Constants.AdminPlusRequestHeaders.PlotCode, guideParameters.PlotCode },
                        { Constants.AdminPlusRequestHeaders.SectionId, guideParameters.SectionId.ToString() },
                        { Constants.AdminPlusRequestHeaders.SubSectionId, guideParameters.SubSectionId},
                        { Constants.AdminPlusRequestHeaders.Language, language}
                    };
                }

                var adminPlusGuideSection = _mhpApiHandlerService.Get<AdminPlusGuideSection>($"{endPoint}", requestParams);

                if (string.IsNullOrEmpty(_mhpCustomHostName) || adminPlusGuideSection?.SubSections == null || !AdminPlusExtensions.IsProxyEnabled())
                {
                    return adminPlusGuideSection;
                }

                adminPlusGuideSection.UpdateHostName(_mhpCustomHostName);
                adminPlusGuideSection.Text.UpdateHostName(_mhpCustomHostName);

                foreach (var adminPlusGuideSubSection in adminPlusGuideSection.SubSections)
                {
                    adminPlusGuideSubSection.UpdateHostName(_mhpCustomHostName);
                    adminPlusGuideSection.Text = adminPlusGuideSection.Text?.UpdateImagesWithCustomHostName(_mhpCustomHostName);
                }

                return adminPlusGuideSection;
            }
            catch (Exception ex)
            {
                Log.Error($"MHP error GetAdminPlusGuideSection {ex.Message}", this);
                throw;
            }
        }

        public AdminPlusGuideSubSection GetGuideSubSection(string endPoint, AdminPlusGuideParameters guideParameters, string language)
        {
            try
            {
                Dictionary<string, string> requestParams;
                if (guideParameters.IsAdminPlusPreviewMode)
                {
                    requestParams = new Dictionary<string, string>
                    {
                        {Constants.AdminPlusRequestHeaders.GuideId, guideParameters.GuideId.ToString()},
                        { Constants.AdminPlusRequestHeaders.SiteCode, guideParameters.SiteCode },
                        { Constants.AdminPlusRequestHeaders.PlotCode, guideParameters.PlotCode },
                        { Constants.AdminPlusRequestHeaders.SectionId, guideParameters.SectionId.ToString() },
                        { Constants.AdminPlusRequestHeaders.SubSectionId, guideParameters.SubSectionId},
                        { Constants.AdminPlusRequestHeaders.Language, language}
                    };
                }
                else
                {
                    requestParams = new Dictionary<string, string>
                    {
                        { Constants.AdminPlusRequestHeaders.UserEmail, _sessionManagerService.GetSessionValue<ContactInformation>(_contactInformationSessionKey)?.Email },
                        { Constants.AdminPlusRequestHeaders.SiteCode, guideParameters.SiteCode },
                        { Constants.AdminPlusRequestHeaders.PlotCode, guideParameters.PlotCode },
                        { Constants.AdminPlusRequestHeaders.SectionId, guideParameters.SectionId.ToString() },
                        { Constants.AdminPlusRequestHeaders.SubSectionId, guideParameters.SubSectionId},
                        { Constants.AdminPlusRequestHeaders.Language, language}
                    };
                }

                var adminPlusGuideSubSection = _mhpApiHandlerService.Get<AdminPlusGuideSubSection>($"{endPoint}", requestParams);

                if (string.IsNullOrEmpty(_mhpCustomHostName) || !AdminPlusExtensions.IsProxyEnabled())
                {
                    return adminPlusGuideSubSection;
                }

                adminPlusGuideSubSection.UpdateHostName(_mhpCustomHostName);
                adminPlusGuideSubSection.Text = adminPlusGuideSubSection.Text?.UpdateImagesWithCustomHostName(_mhpCustomHostName);

                return adminPlusGuideSubSection;
            }
            catch (Exception ex)
            {
                Log.Error($"MHP error GetAdminPlusGuideSubSection {ex.Message}", this);
                throw;
            }
        }
    }
}