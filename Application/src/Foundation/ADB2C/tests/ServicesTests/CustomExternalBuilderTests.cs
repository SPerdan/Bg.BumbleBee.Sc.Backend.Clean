using BG.Foundation.ADB2C.Services;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using NSubstitute;
using Sitecore.Owin.Authentication.Configuration;
using Sitecore.Owin.Authentication.Identity;
using Sitecore.Owin.Authentication.Identity.Convertors;
using Sitecore.Owin.Authentication.Services;
using Sitecore.SecurityModel.Cryptography;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Xunit;

namespace BG.Foundation.ADB2C.Tests.ServicesTests
{
    public class CustomExternalBuilderTests
    {
        [Fact]
        public void BuildUser_Default_ReturnsValue()
        {
            ApplicationUserFactory applicationFactory = new DefaultApplicationUserFactory(new DefaultUserFactory(), new GuidUserIdConvertor());
            
            var hashEncryption = new HashEncryption(HashEncryption.EncryptionProvider.MD5, new CryptoSettingsWrapper());

            var store = Substitute.For<IUserStore<ApplicationUser>>();
            var userManager = new UserManager<ApplicationUser>(store);
            var userId = Guid.NewGuid().ToString();
            var loginProviderKey = Guid.NewGuid().ToString();
            var providerKeyId = Guid.NewGuid().ToString();
            var loginProvider = "https://unittests.b2clogin.com/" + loginProviderKey + "/v2.0/";
            var claims = new List<Claim>
            {
                new Claim(Constants.Adb2CClaims.ObjectId, userId),
                new Claim("idp", "xp0.azureAD.Berkeley")
            };
            var externalLoginInfo = new ExternalLoginInfo
            {
                DefaultUserName = "test", 
                Email = "test@test.com", 
                ExternalIdentity = new ClaimsIdentity(claims),
                Login = new UserLoginInfo(loginProvider, providerKeyId)
            };

            var idp = new TestIdentityProvider("xp0.azureAD.Berkeley", "extranet", true, "Go To Azure B2C", "signin__azure_adB2C");

            var expectedValue = ExpectedUserName(loginProvider, providerKeyId, hashEncryption);

            var customExternalBuilder = new CustomExternalBuilder(applicationFactory, hashEncryption)
                {
                    IsPersistentUser = false,
                    FederatedAuthenticationConfiguration = new FederatedAuthenticationConfiguration()
            };
            customExternalBuilder.FederatedAuthenticationConfiguration.AddIdentityProvider(idp);
            var result = customExternalBuilder.BuildUser(userManager, externalLoginInfo);

            Assert.NotNull(result);
            Assert.Contains(expectedValue, result.UserName);
        }

        [Fact]
        public void BuildUser_NoIdentityProvider_ThrowsException()
        {
            ApplicationUserFactory applicationFactory = new DefaultApplicationUserFactory(new DefaultUserFactory(), new GuidUserIdConvertor());

            var hashEncryption = new HashEncryption(HashEncryption.EncryptionProvider.MD5, new CryptoSettingsWrapper());

            var store = Substitute.For<IUserStore<ApplicationUser>>();
            var userManager = new UserManager<ApplicationUser>(store);
            var userId = Guid.NewGuid().ToString();
            var loginProviderKey = Guid.NewGuid().ToString();
            var providerKeyId = Guid.NewGuid().ToString();
            var loginProvider = "https://unittests.b2clogin.com/" + loginProviderKey + "/v2.0/";
            var claims = new List<Claim>
            {
                new Claim(Constants.Adb2CClaims.ObjectId, userId),
                new Claim("idp", "xp0.azureAD.Berkeley")
            };
            var externalLoginInfo = new ExternalLoginInfo
            {
                DefaultUserName = "test",
                Email = "test@test.com",
                ExternalIdentity = new ClaimsIdentity(claims),
                Login = new UserLoginInfo(loginProvider, providerKeyId)
            };
            
            var customExternalBuilder = new CustomExternalBuilder(applicationFactory, hashEncryption)
            {
                IsPersistentUser = false,
                FederatedAuthenticationConfiguration = new FederatedAuthenticationConfiguration()
            };

            try
            {
                customExternalBuilder.BuildUser(userManager, externalLoginInfo);
            }
            catch (Exception ex)
            {
                Assert.True(ex.GetType() == typeof(InvalidOperationException));
            }
        }

        private static string ExpectedUserName(string loginProvider, string providerKey, IHashEncryption hashEncryption)
        {
            var s = loginProvider + providerKey + "$";

            var str1 = Convert.ToBase64String(hashEncryption.ComputeHash(Encoding.ASCII.GetBytes(s))).Trim('=').Replace("/", string.Empty).Replace("+", string.Empty);
            var str2 = str1.Substring(0, Math.Min(str1.Length, 10));
            return "extranet\\" + str2;
        }
    }

    public class TestIdentityProvider : IdentityProvider
    {
        public TestIdentityProvider(string name, string domain, bool enabled, string caption, string icon) : base(name)
        {
            base.Domain = domain;
            base.Enabled = enabled;
            base.Caption = caption;
            base.Icon = icon;
        }
    }
}
