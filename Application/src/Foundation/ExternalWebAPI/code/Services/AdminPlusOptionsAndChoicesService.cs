using BG.Foundation.ExternalWebAPI.Extensions;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices.PostModels;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public class AdminPlusOptionsAndChoicesService : IAdminPlusOptionsAndChoicesService
    {
        private readonly IMhpApiHandlerService _mhpApiHandlerService;
        private static readonly string OptionsAndChoicesApiPath = Settings.GetSetting(Constants.AdminPlusSettings.MhpOptionsAndChoicesApi);
        private static readonly string OptionsAndChoicesPreviewApiPath = Settings.GetSetting(Constants.AdminPlusSettings.MhpOptionsAndChoicesPreviewApi);
        private static readonly string OptionApiPath = Settings.GetSetting(Constants.AdminPlusSettings.MhpOptionApi);
        private static readonly string OptionPreviewApiPath = Settings.GetSetting(Constants.AdminPlusSettings.MhpOptionPreviewApi);
        private readonly string _mhpCustomHostName;

        public AdminPlusOptionsAndChoicesService(IMhpApiHandlerService mhpApiHandlerService)
        {
            _mhpApiHandlerService = mhpApiHandlerService;
            _mhpCustomHostName = Settings.GetSetting(Constants.MhpSettings.MhpHostName);
        }

        public AdminPlusOptionsAndChoices GetOptionsAndChoices(string userEmail, OptionsAndChoicesParameters parameters)
        {
            var optionsAndChoices = new AdminPlusOptionsAndChoices();
            var requestParams = new Dictionary<string, string>();

            AddRequestParam(Constants.AdminPlusRequestHeaders.SiteCode, parameters.SiteCode, requestParams);
            AddRequestParam(Constants.AdminPlusRequestHeaders.PlotCode, parameters.PlotCode, requestParams);
            try
            {
                if (parameters.IsAdminPlusPreviewMode)
                {
                    //if we are here, it means that an Admin Plus Preview page was called
                    AddRequestParam(Constants.AdminPlusRequestHeaders.SetId, parameters.SetId.ToString(), requestParams);
                    AddRequestParam(Constants.AdminPlusRequestHeaders.SetTypeCode, parameters.SetType, requestParams);

                    optionsAndChoices = _mhpApiHandlerService.Get<AdminPlusOptionsAndChoices>(OptionsAndChoicesPreviewApiPath, requestParams);
                }
                else
                {
                    AddRequestParam(Constants.AdminPlusRequestHeaders.UserEmail, userEmail, requestParams);
                    AddRequestParam(Constants.AdminPlusRequestHeaders.Language, parameters.Language, requestParams);

                    optionsAndChoices = _mhpApiHandlerService.Get<AdminPlusOptionsAndChoices>(OptionsAndChoicesApiPath, requestParams);
                }

                ReplaceImageHost(optionsAndChoices);
            }
            catch (Exception ex)
            {
                Log.Error($"MHP error property GetAdminPlusOptionsAndChoices {ex.Message}", this);
            }

            return optionsAndChoices;
        }

        public AdminPlusCategory GetOption(string userEmail, OptionsAndChoicesParameters parameters, string schemeId)
        {
            var option = new AdminPlusCategory();
            var requestParams = new Dictionary<string, string>();
            AddRequestParam(Constants.AdminPlusRequestHeaders.SiteCode, parameters.SiteCode, requestParams);
            AddRequestParam(Constants.AdminPlusRequestHeaders.PlotCode, parameters.PlotCode, requestParams);
            AddRequestParam(Constants.AdminPlusRequestHeaders.SchemeId, schemeId, requestParams);

            try
            {
                if (parameters.IsAdminPlusPreviewMode)
                {
                    //if we are here, it means that an Admin Plus Preview page was called
                    AddRequestParam(Constants.AdminPlusRequestHeaders.SetId, parameters.SetId.ToString(), requestParams);
                    AddRequestParam(Constants.AdminPlusRequestHeaders.SetTypeCode, parameters.SetType, requestParams);

                    option = _mhpApiHandlerService.Get<AdminPlusCategory>(OptionPreviewApiPath, requestParams);
                }
                else
                {
                    AddRequestParam(Constants.AdminPlusRequestHeaders.Language, parameters.Language, requestParams);
                    AddRequestParam(Constants.AdminPlusRequestHeaders.UserEmail, userEmail, requestParams);

                    option = _mhpApiHandlerService.Get<AdminPlusCategory>(OptionApiPath, requestParams);
                }

                if (_mhpCustomHostName != null && option != null && AdminPlusExtensions.IsProxyEnabled())
                {
                    option.Image = option.Image?.SwitchHost(_mhpCustomHostName);
                    foreach (var opt in option.Options)
                    {
                        opt.Image = opt.Image?.SwitchHost(_mhpCustomHostName);
                        foreach (var feature in opt.Features)
                        {
                            feature.Image = feature.Image?.SwitchHost(_mhpCustomHostName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"MHP error property GetAdminPlusOption {ex.Message}", this);
            }

            return option;
        }

        public AdminPlusStatus SetOptionsAndChoicesStyle(AdminPlusSetStyle style, PreviewAdminPlusSetStyle previewStyle, bool isPreviewMode, bool isConfirmedInPreviewMode)
        {
            var status = new AdminPlusStatus();
            try
            {
                if (isConfirmedInPreviewMode)
                {
                    status = _mhpApiHandlerService.PostToAdminPlus<PreviewAdminPlusSetStyle>(OptionsAndChoicesPreviewApiPath, previewStyle);
                }
                else if (isPreviewMode)
                {
                    status = _mhpApiHandlerService.PostToAdminPlus<AdminPlusSetStyle>(OptionsAndChoicesPreviewApiPath, style);
                }
                else
                {
                    status = _mhpApiHandlerService.PostToAdminPlus<AdminPlusSetStyle>(OptionsAndChoicesApiPath, style);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"MHP error property PutOptionsAndChoices {ex.Message}", this);
            }

            return status;
        }

        public AdminPlusStatus SetOptionsAndChoicesScheme(AdminPlusSetScheme scheme, PreviewAdminPlusSetScheme previewScheme, bool isPreviewMode, bool isConfirmedInPreviewMode)
        {
            var status = new AdminPlusStatus();
            try
            {
                if (isConfirmedInPreviewMode)
                {
                    status = _mhpApiHandlerService.PostToAdminPlus<PreviewAdminPlusSetScheme>(OptionsAndChoicesPreviewApiPath, previewScheme);
                }
                else if (isPreviewMode)
                {
                    status = _mhpApiHandlerService.PostToAdminPlus<AdminPlusSetScheme>(OptionsAndChoicesPreviewApiPath, scheme);
                }
                else
                {
                    status = _mhpApiHandlerService.PostToAdminPlus<AdminPlusSetScheme>(OptionsAndChoicesApiPath, scheme);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"MHP error property PutOptionsAndChoices {ex.Message}", this);
            }

            return status;
        }

        private static void AddRequestParam(string key, string value, IDictionary<string, string> requestParams)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                requestParams.Add(key, value);
            }
        }

        private void ReplaceImageHost(AdminPlusOptionsAndChoices optionsAndChoices)
        {
            if (_mhpCustomHostName == null || optionsAndChoices == null || !AdminPlusExtensions.IsProxyEnabled())
            {
                return;
            }

            if (optionsAndChoices.Styles.Any())
            {
                foreach (var category in optionsAndChoices.Styles.SelectMany(style => style.Categories))
                {
                    category.Image = category.Image?.SwitchHost(_mhpCustomHostName);
                }
            }

            if (optionsAndChoices.Categories.Any())
            {
                foreach (var category in optionsAndChoices.Categories)
                {
                    category.Image = category.Image?.SwitchHost(_mhpCustomHostName);
                }
            }
        }
    }
}