using BG.Foundation.Utilities.Extensions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace BG.Foundation.ExternalWebAPI.Repositories
{
    public class GenericApiRequestHandlerRepository : IGenericApiRequestHandlerRepository
    {
        private readonly HttpClient _httpClient;
        private readonly KeyValuePair<string, string> _header;

        public GenericApiRequestHandlerRepository(string baseUrl, KeyValuePair<string, string> header)
        {
            _header = header;

            if (ServicePointManager.ServerCertificateValidationCallback != null)
            {
                ServicePointManager.ServerCertificateValidationCallback += (se, cert, chain, sslerror) => true;
            }

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl)
            };
        }

        public GenericApiRequestHandlerRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public T Get<T>(string path, Dictionary<string, string> requestParams, bool requestsAuth = true)
        {
            var urlPath = string.Concat(_httpClient.BaseAddress, path);
            if (!Uri.IsWellFormedUriString(urlPath, UriKind.Absolute))
            {
                return default;
            }
            var pathUri = new Uri(urlPath).GetUriWithParameters(requestParams);

            using (var message = new HttpRequestMessage(HttpMethod.Get, pathUri))
            {
                if (requestsAuth && !string.IsNullOrEmpty(_header.Key) && !string.IsNullOrEmpty(_header.Value))
                {
                    message.Headers.Add(_header.Key, _header.Value);
                }

                using (var response = Send(message, HttpCompletionOption.ResponseContentRead))
                {
                    if (response.StatusCode == HttpStatusCode.NotModified ||
                        response.StatusCode == HttpStatusCode.NotFound)
                    {
                        return default;
                    }

                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<T>(responseContent, new JsonSerializerSettings
                    {
                        Error = delegate (object sender, ErrorEventArgs args)
                        {
                            Log.Error("There was an error while trying to call " + path + ". The returned error is: " + responseContent, this);
                            args.ErrorContext.Handled = true;
                        }
                    });
                }
            }
        }

        public T Post<T>(string path, object body, bool requestsAuth = true)
        {
            using (var message = new HttpRequestMessage(HttpMethod.Post, path))
            {
                message.Content = new StringContent(JObject.FromObject(body).ToString());
                message.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(Constants.DynamicsOData.GeneralSetting.ApplicationJson);

                if (requestsAuth && !string.IsNullOrEmpty(_header.Key) && !string.IsNullOrEmpty(_header.Value))
                {
                    message.Headers.Add(_header.Key, _header.Value);
                }

                using (var response = Send(message, HttpCompletionOption.ResponseContentRead))
                {
                    if (response.StatusCode == HttpStatusCode.NotModified ||
                        response.StatusCode == HttpStatusCode.NotFound)
                    {
                        return default;
                    }

                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<T>(responseContent, new JsonSerializerSettings
                    {
                        Error = delegate (object sender, ErrorEventArgs args)
                        {
                            Log.Error("There was an error while trying to call " + path + ". The returned error is: " + responseContent, this);
                            args.ErrorContext.Handled = true;
                        }
                    });
                }
            }
        }

        public string PostToAdminPlus<T>(string path, object body, bool requestsAuth = true, Dictionary<string, string> requestParams = null, bool hasParams = false)
        {
            if (hasParams && requestParams != null)
            {
                var urlPath = string.Concat(_httpClient.BaseAddress, path);
                if (!Uri.IsWellFormedUriString(urlPath, UriKind.Absolute))
                {
                    return default;
                }
                path = new Uri(urlPath).GetUriWithParameters(requestParams).ToString();
            }
            
            using (var message = new HttpRequestMessage(HttpMethod.Post, path))
            {
                if (body != null)
                {
                    message.Content = new StringContent(JObject.FromObject(body).ToString());
                    message.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(Constants.DynamicsOData.GeneralSetting.ApplicationJson);
                }

                if (requestsAuth && !string.IsNullOrEmpty(_header.Key) && !string.IsNullOrEmpty(_header.Value))
                {
                    message.Headers.Add(_header.Key, _header.Value);
                }

                using (var response = Send(message, HttpCompletionOption.ResponseContentRead))
                {
                    if (response.StatusCode != HttpStatusCode.NotModified)
                    {
                        if (response.StatusCode == HttpStatusCode.NotFound)
                        {
                            return default;
                        }

                        return response.Content.ReadAsStringAsync().Result;
                    }

                    return default;
                }
            }
        }

        /// <summary>
        /// Sends all requests with retry capabilities
        /// </summary>
        /// <param name="request">The request to send</param>
        /// <param name="httpCompletionOption">Indicates if HttpClient operations should be considered completed either as soon as a response is available, or after reading the entire response message including the content.</param>
        /// <returns>The response for the request.</returns>
        private HttpResponseMessage Send(
            HttpRequestMessage request,
            HttpCompletionOption httpCompletionOption = HttpCompletionOption.ResponseHeadersRead)
        {
            //The request is cloned so it can be sent again.
            var response = _httpClient.SendAsync(request, httpCompletionOption).Result;
            return response;
        }
    }
}