using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Repositories;
using Newtonsoft.Json;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public class MhpApiHandlerService : IMhpApiHandlerService
    {
        private static readonly string MhpBaseUrl = Sitecore.Configuration.Settings.GetSetting(Constants.MhpSettings.MhpBaseUrl);
        private static readonly string MhpAuthorizationHeader = Sitecore.Configuration.Settings.GetSetting(Constants.MhpSettings.MhpAuthorizationHeader);
        private static readonly string MhpAuthorizationKey = Sitecore.Configuration.Settings.GetSetting(Constants.MhpSettings.MhpAuthorizationKey);

        private readonly IGenericApiRequestHandlerRepository _genericApiRequestHandlerRepository;
        public MhpApiHandlerService()
        {
            var header = new KeyValuePair<string, string>(MhpAuthorizationHeader, MhpAuthorizationKey);
            _genericApiRequestHandlerRepository = new GenericApiRequestHandlerRepository(MhpBaseUrl, header);
        }

        protected MhpApiHandlerService(IGenericApiRequestHandlerRepository genericApiRequestHandlerRepository)
        {
            _genericApiRequestHandlerRepository = genericApiRequestHandlerRepository;
        }

        public T Get<T>(string path, Dictionary<string, string> requestParams, bool requestsAuth = true)
        {
            try
            {
                return _genericApiRequestHandlerRepository.Get<T>(path, requestParams);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                return default;
            }
        }

        public AdminPlusStatus PostToAdminPlus<T>(string path, object body, bool requestsAuth = true,
            Dictionary<string, string> requestParams = null, bool hasParams = false)
        {
            try
            {
               var response= _genericApiRequestHandlerRepository.PostToAdminPlus<T>(path, body, requestsAuth, requestParams, hasParams);
               return JsonConvert.DeserializeObject<AdminPlusStatus>(response);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                return default;
            }
        }
    }
}