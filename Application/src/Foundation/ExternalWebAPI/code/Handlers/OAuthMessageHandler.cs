using BG.Foundation.ExternalWebAPI.Models;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;


namespace BG.Foundation.ExternalWebAPI.Handlers
{
    public class OAuthMessageHandler : DelegatingHandler
    {
        private readonly ConfigModel _config;
        private readonly UserPasswordCredential _credential = null;
        private readonly AuthenticationContext _authContext;

        public OAuthMessageHandler(ConfigModel configParam,
                HttpMessageHandler innerHandler)
            : base(innerHandler)
        {
            _config = configParam;

            if (_config.UserPrincipalName != null && _config.Password != null)
            {
                _credential = new UserPasswordCredential(_config.UserPrincipalName, _config.Password);
            }
            _authContext = new AuthenticationContext(_config.Authority, false);
        }

        /// <summary>
        /// Will refresh the ADAL AccessToken when it expires.
        /// </summary>
        /// <returns></returns>
        private AuthenticationHeaderValue GetAuthHeader()
        {
            AuthenticationResult authResult;
            if (_credential == null)
            {
                authResult = _authContext.AcquireTokenAsync(
                    _config.Url, _config.ClientId,
                    new Uri(_config.RedirectUrl),
                    new PlatformParameters(PromptBehavior.Auto)).Result;
            }
            else
            {
                authResult = _authContext.AcquireTokenAsync(_config.Url, _config.ClientId, _credential).Result;
            }
            return new AuthenticationHeaderValue(Constants.DynamicsOData.AuthenticationHeader.Bearer, authResult.AccessToken);
        }


        /// <summary>
        /// Overrides the default HttpClient.SendAsync operation so that authentication can be done.
        /// </summary>
        /// <param name="request">The request to send</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        protected override Task<HttpResponseMessage> SendAsync(
                  HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.Authorization = GetAuthHeader();
            return base.SendAsync(request, cancellationToken);
        }
    }
}