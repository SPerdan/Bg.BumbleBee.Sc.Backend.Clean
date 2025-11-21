using BG.Foundation.ExternalWebAPI.Repositories;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public class GenericApiHandlerService : IGenericApiHandlerService
    {
        private static readonly string DynamicsBaseUrl = Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.DynamicsBaseUrl);
        private static readonly string ApiSubscriptionKeyHeader = Sitecore.Configuration.Settings.GetSetting(Constants.SaveToDynamics.ApiSubscriptionKeyHeader);
        private static readonly string UserApiSubscriptionKey = Sitecore.Configuration.Settings.GetSetting(Constants.SaveToDynamics.DynamicsSubscriptionKey);

        private readonly IGenericApiRequestHandlerRepository _genericApiRequestHandlerRepository;
        public GenericApiHandlerService()
        {
            var header = new KeyValuePair<string, string>(ApiSubscriptionKeyHeader, UserApiSubscriptionKey);
            _genericApiRequestHandlerRepository = new GenericApiRequestHandlerRepository(DynamicsBaseUrl, header);
        }

        protected GenericApiHandlerService(IGenericApiRequestHandlerRepository genericApiRequestHandlerRepository)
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

        public T Post<T>(string path, object body, bool requestsAuth = true)
        {
            try
            {
                return _genericApiRequestHandlerRepository.Post<T>(path, body, requestsAuth);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                return default;
            }
        }
    }
}