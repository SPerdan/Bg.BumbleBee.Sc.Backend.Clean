using Polly;
using Polly.Retry;
using Sitecore.Diagnostics;
using System;
using System.Net.Http;

namespace BG.Foundation.ExternalWebAPI.Repositories
{
    public class ConnectToDynamicsRepository : IConnectToDynamicsRepository
    {
        private readonly HttpClient _httpClient;
        private RetryPolicy _retryPolicy;

        private static readonly string DynamicsSubscriptionKey = Sitecore.Configuration.Settings.GetSetting(Constants.SaveToDynamics.DynamicsSubscriptionKey);
        private static readonly string DefaultNoOfRetries = Sitecore.Configuration.Settings.GetSetting(Constants.SaveToDynamics.DefaultNoOfRetries);
        private static readonly string DefaultRetryDelaySeconds = Sitecore.Configuration.Settings.GetSetting(Constants.SaveToDynamics.DefaultRetryDelaySeconds);
        private static readonly string ApiSubscriptionKeyHeader = Sitecore.Configuration.Settings.GetSetting(Constants.SaveToDynamics.ApiSubscriptionKeyHeader);

        public ConnectToDynamicsRepository()
        {
            var dynamicsBaseUrl = Sitecore.Configuration.Settings.GetSetting(Constants.SaveToDynamics.DynamicsBaseUrl);

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(dynamicsBaseUrl)
            };

            Initialize();
        }

        //constructor used for unit tests so we can mock the httpClient
        public ConnectToDynamicsRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
            Initialize();
        }

        public PolicyResult<HttpResponseMessage> PostRetry(HttpContent content)
        {
            return _retryPolicy.ExecuteAndCapture(() =>
                _httpClient.PostAsync(Constants.SaveToDynamics.SaveToDynamicsRequestedUri, content).Result);
        }

        private void OnRetry(Exception exception, TimeSpan timeSpan, int retryCount, Context context)
        {
            Log.Error($"Call {retryCount} error {exception.Message}", exception, this);
        }

        private void Initialize()
        {
            int.TryParse(DefaultNoOfRetries, out var nrOfRetries);
            int.TryParse(DefaultRetryDelaySeconds, out var retryDelaySec);

            _httpClient.DefaultRequestHeaders.Add(ApiSubscriptionKeyHeader, DynamicsSubscriptionKey);

            _retryPolicy = Policy.Handle<HttpRequestException>()
                .WaitAndRetry(nrOfRetries, retryAttempt => TimeSpan.FromSeconds(retryDelaySec), OnRetry);
        }
    }
}