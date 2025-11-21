using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.SessionManager.Services;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public class AdminPlusNotificationsService : IAdminPlusNotificationsService
    {
        private readonly IMhpApiHandlerService _mhpApiHandlerService;
        private readonly ISessionManagerService _sessionManagerService;
        private string _contactInformationSessionKey => Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey;
        private static readonly string ArchiveNotificationEndpoint = Settings.GetSetting(Constants.AdminPlusSettings.ArchiveNotificationEndpoint);
        

        public AdminPlusNotificationsService(IMhpApiHandlerService mhpApiHandlerService, ISessionManagerService sessionManagerService)
        {
            _mhpApiHandlerService = mhpApiHandlerService;
            _sessionManagerService = sessionManagerService;
        }

        public AdminPlusNotificationsModel GetNotifications(string endpoint, string language)
        {
            var adminPlusNotifications = new AdminPlusNotificationsModel();
            try
            {
                var requestParams = new Dictionary<string, string>
                {
                    { Constants.AdminPlusRequestHeaders.UserEmail, _sessionManagerService.GetSessionValue<ContactInformation>(_contactInformationSessionKey)?.Email },
                    { Constants.AdminPlusRequestHeaders.Language, language}
                };

                 adminPlusNotifications.AdminPlusItems = _mhpApiHandlerService.Get<List<AdminPlusNotificationsItem>>(endpoint, requestParams);
            }
            catch (Exception ex)
            {
                Log.Error($"Error GetAdminPlusNotifications {ex.Message}", this);
            }

            return adminPlusNotifications;
        }

        public AdminPlusStatus SetArchiveNotification(string idNotification)
        {
            var status = new AdminPlusStatus();
            try
            {
                var requestParams = new Dictionary<string, string>
                {
                    { Constants.AdminPlusRequestHeaders.UserEmail, _sessionManagerService.GetSessionValue<ContactInformation>(_contactInformationSessionKey)?.Email },
                    { Constants.AdminPlusRequestHeaders.NotificationId, idNotification}
                };

                status = _mhpApiHandlerService.PostToAdminPlus<string>(ArchiveNotificationEndpoint, null, requestParams:requestParams, hasParams: true);
            }
            catch (Exception ex)
            {
                Log.Error($"MHP error SetArchiveNotification {ex.Message}", this);
            }

            return status;
        }
    }
}