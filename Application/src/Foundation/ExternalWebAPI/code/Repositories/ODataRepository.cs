using BG.Foundation.ExternalWebAPI.Extensions;
using BG.Foundation.ExternalWebAPI.Handlers;
using BG.Foundation.ExternalWebAPI.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;

namespace BG.Foundation.ExternalWebAPI.Repositories
{
    public class ODataRepository : IODataRepository
    {
        private readonly HttpClient _httpClient;
        private readonly ConfigModel _config;

        /// <summary>
        /// The BaseAddresss property of the HttpClient.
        /// </summary>
        public Uri BaseAddress { get { return _httpClient.BaseAddress; } }

        public ODataRepository(HttpClient httpClient, ConfigModel configModel)
        {
            _config = configModel;
            _httpClient = httpClient;
            Initialize();
        }

        public ODataRepository()
        {
            var connectionString = ConfigurationManager.ConnectionStrings[Constants.DynamicsOData.ConnectionStrings.DynamicsOdataConnectionStringName].ConnectionString;
            _config = new ConfigModel(connectionString);
            HttpMessageHandler messageHandler = new OAuthMessageHandler(
                _config,
                new HttpClientHandler() { UseCookies = false }
            );

            _httpClient = new HttpClient(messageHandler)
            {
                BaseAddress = new Uri($"{_config.Url}{Constants.DynamicsOData.Urls.ApiSegmentUrl}{_config.Version}/")
            };
            Initialize();
        }

        public void Patch(string path, object body, Dictionary<string, List<string>> headers = null)
        {
            Patch(new Uri($"{BaseAddress}{path}"), body, headers);
        }

        /// <summary>
        /// Sends a PATCH request to update a resource asynchronously
        /// </summary>
        /// <param name="path">The path to the resource.</param>
        /// <param name="body">The payload to send to update the resource.</param>
        /// <param name="headers">Any custom headers to control optional behaviors.</param>
        /// <returns>Task</returns>
        private void Patch(Uri uri, object body, Dictionary<string, List<string>> headers = null)
        {
            using (var message = new HttpRequestMessage(new HttpMethod("PATCH"), uri))
            {
                message.Content = new StringContent(JObject.FromObject(body).ToString());
                message.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(Constants.DynamicsOData.GeneralSetting.ApplicationJson);
                if (headers != null)
                {
                    foreach (KeyValuePair<string, List<string>> header in headers)
                    {
                        message.Headers.Add(header.Key, header.Value);
                    }
                }
                HttpResponseMessage response = Send(message);
                response.Dispose();
            }
        }

        /// <summary>
        /// Gets a typed response from a specified resource.
        /// </summary>
        /// <typeparam name="T">The type of response</typeparam>
        /// <param name="path">The path to the resource.</param>
        /// <param name="headers">Any custom headers to control optional behaviors.</param>
        /// <returns>The typed response from the request.</returns>
        public T Get<T>(string path, Dictionary<string, List<string>> headers = null)
        {
            var result = Get(path, headers);

            return result != null ? result.ToObject<T>() : default;
        }

        /// <summary>
        /// Retrieves data from a specified resource asychronously.
        /// </summary>
        /// <param name="path">The path to the resource.</param>
        /// <param name="headers">Any custom headers to control optional behaviors.</param>
        /// <returns>The response to the request.</returns>
        private JToken Get(string path, Dictionary<string, List<string>> headers = null)
        {
            using (var message = new HttpRequestMessage(HttpMethod.Get, path))
            {
                if (headers != null)
                {
                    foreach (KeyValuePair<string, List<string>> header in headers)
                    {
                        message.Headers.Add(header.Key, header.Value);
                    }
                }

                using (HttpResponseMessage response = Send(message, HttpCompletionOption.ResponseContentRead))
                {
                    if (response.StatusCode != HttpStatusCode.NotModified)
                    {
                        if (response.StatusCode == HttpStatusCode.NotFound)
                        {
                            return JValue.CreateNull();
                        }
                        var result = JToken.Parse(response.Content.ReadAsStringAsync().Result);
                        return result;
                    }

                    return JValue.CreateNull();
                }
            }
        }

        /// <summary>
        /// Used to update metadata sychronously.
        /// </summary>
        /// <param name="path">The path to the metadata resource.</param>
        /// <param name="metadataItem">The payload to send to update the metadata resource.</param>
        /// <param name="mergeLabels">Whether any existing language labels should be merged.</param>
        public void Put(string path, JObject metadataItem, bool mergeLabels)
        {
            using (var message = new HttpRequestMessage(HttpMethod.Put, path))
            {
                if (mergeLabels)
                {
                    message.Headers.Add(Constants.DynamicsOData.RequestHeaders.MscrmMergeLabels, Constants.DynamicsOData.RequestHeadersValues.TrueValue);
                    message.Headers.Add(Constants.DynamicsOData.RequestHeaders.Consistency, Constants.DynamicsOData.RequestHeadersValues.StrongValue);
                }

                message.Content = new StringContent(metadataItem.ToString());
                message.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(Constants.DynamicsOData.GeneralSetting.ApplicationJson);
                HttpResponseMessage response = Send(message);
                response.Dispose();
            }
        }

        /// <summary>
        /// Updates a property of an entity asychronously
        /// </summary>
        /// <param name="path">The path to the entity.</param>
        /// <param name="property">The name of the property to update.</param>
        /// <param name="value">The value to set.</param>
        /// <returns>Task</returns>
        public void Put(string path, string property, string value)
        {
            if (!path.StartsWith(BaseAddress.ToString()))
            {
                path = BaseAddress + path;
            }
            using (var message = new HttpRequestMessage(HttpMethod.Put, new Uri($"{path}/{property}")))
            {
                var body = new JObject
                {
                    ["value"] = value
                };
                message.Content = new StringContent(body.ToString());
                message.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(Constants.DynamicsOData.GeneralSetting.ApplicationJson);
                HttpResponseMessage response = Send(message);
                response.Dispose();
            }
        }

        /// <summary>
        /// Sends all requests with retry capabilities
        /// </summary>
        /// <param name="request">The request to send</param>
        /// <param name="httpCompletionOption">Indicates if HttpClient operations should be considered completed either as soon as a response is available, or after reading the entire response message including the content.</param>
        /// <param name="retryCount">The number of retry attempts</param>
        /// <returns>The response for the request.</returns>
        private HttpResponseMessage Send(
            HttpRequestMessage request,
            HttpCompletionOption httpCompletionOption = HttpCompletionOption.ResponseHeadersRead,
            int retryCount = 0)
        {
            //The request is cloned so it can be sent again.
            var response = _httpClient.SendAsync(request.Clone(), httpCompletionOption).Result;

            if (!response.IsSuccessStatusCode)
            {
                if ((int)response.StatusCode != 429)
                {
                    if (response.StatusCode == HttpStatusCode.NotFound)
                    {
                        return response;
                    }
                    //Not a service protection limit error
                    throw ParseError(response);
                }

                // Give up re-trying if exceeding the maxRetries
                if (++retryCount >= _config.MaxRetries)
                {
                    throw ParseError(response);
                }

                int seconds;
                //Try to use the Retry-After header value if it is returned.
                if (response.Headers.Contains(Constants.DynamicsOData.ResponseHeaders.RetryAfter))
                {
                    seconds = int.Parse(response.Headers.GetValues(Constants.DynamicsOData.ResponseHeaders.RetryAfter).FirstOrDefault() ?? _config.TimeoutInSeconds.ToString());
                }
                else
                {
                    //Otherwise, use an exponential backoff strategy
                    seconds = (int)Math.Pow(2, retryCount);
                }
                Thread.Sleep(TimeSpan.FromSeconds(seconds));

                return Send(request, httpCompletionOption, retryCount);
            }

            return response;
        }

        /// <summary>
        /// Parses the Web API error
        /// </summary>
        /// <param name="response">The response that failed.</param>
        /// <returns></returns>
        private ODataRequestException ParseError(HttpResponseMessage response)
        {
            int code = 0;
            string message = Constants.DynamicsOData.ErrorHandling.ErrorMessageNoContentReturned,
                content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            if (content.Length > 0)
            {
                var errorObject = JObject.Parse(content);
                message = errorObject[Constants.DynamicsOData.ErrorHandling.ErrorLabel][Constants.DynamicsOData.ErrorHandling.MessageLabel].Value<string>();
                code = Convert.ToInt32(errorObject[Constants.DynamicsOData.ErrorHandling.ErrorLabel][Constants.DynamicsOData.ErrorHandling.CodeLabel].Value<string>(), 16);
            }
            int statusCode = (int)response.StatusCode;
            string reasonPhrase = response.ReasonPhrase;

            return new ODataRequestException(code, statusCode, reasonPhrase, message);
        }

        ~ODataRepository()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);

            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                ReleaseClient();
            }
            ReleaseClient();
        }

        private void ReleaseClient()
        {
            if (_httpClient != null)
            {
                _httpClient.Dispose();
            }
        }

        private void Initialize()
        {
            _httpClient.Timeout = TimeSpan.FromSeconds(_config.TimeoutInSeconds);
            _httpClient.DefaultRequestHeaders.Add(Constants.DynamicsOData.DefaultRequestHeaders.ODataMaxVersion, Constants.DynamicsOData.DefaultRequestHeadersValues.ODataMaxVersionValue);
            _httpClient.DefaultRequestHeaders.Add(Constants.DynamicsOData.DefaultRequestHeaders.ODataVersion, Constants.DynamicsOData.DefaultRequestHeadersValues.ODataVersionValue);
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(Constants.DynamicsOData.GeneralSetting.ApplicationJson));
            if (_config.CallerObjectId != Guid.Empty)
            {
                _httpClient.DefaultRequestHeaders.Add(Constants.DynamicsOData.DefaultRequestHeaders.CallerObjectId, _config.CallerObjectId.ToString());
            }
        }
    }
}