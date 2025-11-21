using BG.Foundation.ADB2C.Manager;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Owin.Host.SystemWeb;
using Microsoft.Owin.Infrastructure;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Notifications;
using Microsoft.Owin.Security.OpenIdConnect;
using Owin;
using Sitecore.Abstractions;
using Sitecore.Diagnostics;
using Sitecore.Owin.Authentication.Configuration;
using Sitecore.Owin.Authentication.Extensions;
using Sitecore.Owin.Authentication.Pipelines.IdentityProviders;
using Sitecore.Owin.Authentication.Services;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;

namespace BG.Foundation.ADB2C.Pipelines.Processors
{
    [ExcludeFromCodeCoverage]
    public class IdentityProviderProcessor : IdentityProvidersProcessor
    {
        public static readonly string ClientId = Sitecore.Configuration.Settings.GetSetting("Berkeley_ClientId");
        public static readonly string Tenant = Sitecore.Configuration.Settings.GetSetting("Berkeley_Tenant");
        public static readonly string Metadata = Sitecore.Configuration.Settings.GetSetting("Berkeley_Metadata");

        public static readonly string SignInPolicyId = Sitecore.Configuration.Settings.GetSetting("Berkeley_SignInPolicyId");
        public static readonly string SignUpPolicyId = Sitecore.Configuration.Settings.GetSetting("Berkeley_SignUpPolicyId");
        public static readonly string DeleteAccountPolicyId = Sitecore.Configuration.Settings.GetSetting("Berkeley_DeleteAccountPolicyId");
        public static readonly string EditProfilePolicyId = Sitecore.Configuration.Settings.GetSetting("Berkeley_EditProfilePolicyId");
        public static readonly string ResetPasswordPolicyId = Sitecore.Configuration.Settings.GetSetting("Berkeley_ResetPasswordPolicyId");

        public readonly string RedirectUri = Sitecore.Configuration.Settings.GetSetting("Berkeley_RedirectUrl");
        public readonly string PostLogoutRedirectUri = Sitecore.Configuration.Settings.GetSetting("Berkeley_PostLogoutRedirectURI");


        public IdentityProviderProcessor(
            FederatedAuthenticationConfiguration federatedAuthenticationConfiguration, ICookieManager cookieManager, BaseSettings settings)
            : base(federatedAuthenticationConfiguration, cookieManager, settings)
        {
        }
        protected override string IdentityProviderName => "xp0.azureAD.Berkeley";

        protected override void ProcessCore(IdentityProvidersArgs args)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            Assert.ArgumentNotNull(args, nameof(args));

            args.App.UseOpenIdConnectAuthentication(this.CreateOptionsFromPolicy(SignInPolicyId));
            args.App.UseOpenIdConnectAuthentication(this.CreateOptionsFromPolicy(SignUpPolicyId));
            args.App.UseOpenIdConnectAuthentication(this.CreateOptionsFromPolicy(DeleteAccountPolicyId));
            args.App.UseOpenIdConnectAuthentication(this.CreateOptionsFromPolicy(EditProfilePolicyId));
            args.App.UseOpenIdConnectAuthentication(this.CreateOptionsFromPolicy(ResetPasswordPolicyId));
        }

        private OpenIdConnectAuthenticationOptions CreateOptionsFromPolicy(string policy = "B2C_1A_SignIn")
        {
            var options = new OpenIdConnectAuthenticationOptions
            {
                MetadataAddress = string.Format(Metadata, Tenant, policy),
                AuthenticationType = policy,
                AuthenticationMode = AuthenticationMode.Passive,
                ClientId = ClientId,
                Scope = "openid profile offline_access",
                ResponseType = "id_token",
                Notifications = new OpenIdConnectAuthenticationNotifications
                {
                    AuthenticationFailed = OnAuthenticationFailed,
                    RedirectToIdentityProvider = OnRedirectToIdentityProvider,
                    SecurityTokenValidated = OnSecurityTokenValidated
                },
                CookieManager = new SameSiteCookieManager(new SystemWebCookieManager()),

                TokenValidationParameters = new TokenValidationParameters
                {
                    NameClaimType = "name"
                }
            };

            return options;
        }

        private Task OnRedirectToIdentityProvider(RedirectToIdentityProviderNotification<OpenIdConnectMessage, OpenIdConnectAuthenticationOptions> notification)
        {
            var protocolMessage = notification.ProtocolMessage;

            var uri = notification.OwinContext?.Request?.Uri ?? HttpContext.Current.Request.Url;
            var host = uri.GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);

            if (protocolMessage.RequestType == OpenIdConnectRequestType.Authentication)
            {
                protocolMessage.RedirectUri = $"{host}/{RedirectUri}";
            }
            else if (protocolMessage.RequestType == OpenIdConnectRequestType.Logout && string.IsNullOrWhiteSpace(protocolMessage.PostLogoutRedirectUri))
            {
                protocolMessage.PostLogoutRedirectUri = $"{host}/identity/postexternallogout?ReturnUrl=/{PostLogoutRedirectUri}";
            }

            // format redirect URI so Sitecore cleans up after itself
            var revokeProperties = notification.OwinContext?.Authentication.AuthenticationResponseRevoke?.Properties?.Dictionary;
            if (revokeProperties != null && revokeProperties.ContainsKey("nonce"))
            {
                var path = Constants.Adb2CSettings.SlashDelimiter + uri.GetComponents(UriComponents.Path, UriFormat.Unescaped);

                var nonce = revokeProperties["nonce"];

                // for single sign-out, Sitecore expects the URI used below with the nonce in the query string
                // this URI was found in Sitecore.Owin.Authentication.Pipelines.Initialize.HandlePostLogoutUrl
                notification.ProtocolMessage.PostLogoutRedirectUri = $"{host}/identity/postexternallogout?ReturnUrl={path}&nonce={nonce}";
            }

            return Task.FromResult(0);
        }

        private Task OnSecurityTokenValidated(SecurityTokenValidatedNotification<OpenIdConnectMessage, OpenIdConnectAuthenticationOptions> notification)
        {
            notification.AuthenticationTicket.Identity.AddClaim(new Claim("idp", "xp0.azureAD.Berkeley"));

            // transform all claims
            notification.AuthenticationTicket.Identity.ApplyClaimsTransformations(new TransformationContext(FederatedAuthenticationConfiguration, GetIdentityProvider()));

            return Task.CompletedTask;
        }

        private Task OnAuthenticationFailed(AuthenticationFailedNotification<OpenIdConnectMessage, OpenIdConnectAuthenticationOptions> notification)
        {
            notification.HandleResponse();

            if (notification.ProtocolMessage.ErrorDescription != null && notification.ProtocolMessage.ErrorDescription.Contains("AADB2C90118"))
            {
                Log.Error($" Error during ad b2c authentication. The user has forgotten their password: AADB2C90118 error code", this);
                notification.Response.Redirect("api/forgotpassword");
            }
            else if (notification.ProtocolMessage.ErrorDescription != null && (notification.ProtocolMessage.ErrorDescription.Contains("AADB2C99002") || notification.ProtocolMessage.ErrorDescription.Contains("AADB2C: An exception has occurred")))
            {
                Log.Error($" Error during ad b2c authentication. The User does not exist: AADB2C99002 error code", this);
                notification.Response.Redirect("api/signup");
            }
            else if (notification.ProtocolMessage.ErrorDescription != null && notification.ProtocolMessage.ErrorDescription.Contains("AADB2C90273"))
            {
                Log.Error($" Error during ad b2c authentication. The user canceled the flow (possible from social media): AADB2C99002 error code", this);

                notification.Response.Redirect("api/signin");
            }
            else if (notification.ProtocolMessage.ErrorDescription != null && notification.ProtocolMessage.ErrorDescription.Contains("AADB2C90157"))
            {
                Log.Error($" Error during ad b2c authentication. User has exceeded the maximum number for retries for a self-asserted step: AADB2C99002 error code", this);
                Log.Error($" Error during ad b2c authentication. Most probably user pressed multiple time continue button on forgot password/register flows while having an error: AADB2C99002", this);
                notification.Response.Redirect("api/signin");
            }
            else if (notification.ProtocolMessage.Error == "access_denied" && notification.ProtocolMessage.ErrorDescription.StartsWith("AADB2C90091"))
            {
                Log.Error($" Error during ad b2c authentication (cancel flow): AADB2C90091 error code & access_denied", this);
                notification.Response.Redirect("/");
            }
            else if (notification.Exception.Message == "access_denied")
            {
                Log.Error($" Error during ad b2c authentication: access_denied {notification.Exception.InnerException}", this);
                notification.Response.Redirect("/");
            }
            else if (notification.Exception.Message.Contains("IDX21323"))
            {
                Log.Error($" Error during ad b2c authentication: IDX21323 error code ", this);
                notification.Response.Redirect("api/signin");
            }
            else
            {
                Log.Error($" Error during ad b2c authentication: {notification.Exception.Message}", this);
                Log.Error($" Error during ad b2c authentication: {notification.Exception.InnerException}", this);
                Log.Error(notification.ProtocolMessage.ErrorDescription, this);
                notification.Response.Redirect("/");
            }

            return Task.FromResult(0);
        }
    }
}