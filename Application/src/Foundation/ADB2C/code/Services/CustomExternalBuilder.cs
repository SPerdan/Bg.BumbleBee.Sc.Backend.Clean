using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Sitecore.Diagnostics;
using Sitecore.Owin.Authentication.Identity;
using Sitecore.Owin.Authentication.Services;
using Sitecore.SecurityModel.Cryptography;
using System;
using System.Text;

namespace BG.Foundation.ADB2C.Services
{
    public class CustomExternalBuilder : ExternalUserBuilder
    {
        private readonly IHashEncryption _hashEncryption;
        public bool IsPersistentUser { get; set; }

        protected ApplicationUserFactory ApplicationUserFactory { get; }

        public CustomExternalBuilder(ApplicationUserFactory applicationUserFactory,
            IHashEncryption hashEncryption)
        {
            Assert.ArgumentNotNull(applicationUserFactory, nameof(applicationUserFactory));
            Assert.ArgumentNotNull(hashEncryption, nameof(hashEncryption));
            _hashEncryption = hashEncryption;
            ApplicationUserFactory = applicationUserFactory;
        }

        public override ApplicationUser BuildUser(UserManager<ApplicationUser> userManager, ExternalLoginInfo externalLoginInfo)
        {
            var user = ApplicationUserFactory.CreateUser(CreateUniqueUserName(userManager, externalLoginInfo));
            user.IsVirtual = !IsPersistentUser;
            return user;
        }

        protected virtual string CreateUniqueUserName(
            UserManager<ApplicationUser> userManager,
            ExternalLoginInfo externalLoginInfo)
        {
            Assert.ArgumentNotNull(userManager, nameof(userManager));
            Assert.ArgumentNotNull(externalLoginInfo, nameof(externalLoginInfo));
            var identityProvider = FederatedAuthenticationConfiguration.GetIdentityProvider(externalLoginInfo.ExternalIdentity);
            if (identityProvider == null)
            {
                throw new InvalidOperationException("Unable to retrieve an identity provider for the given identity");
            }

            var domain = identityProvider.Domain;
            var s = externalLoginInfo.Login.LoginProvider + externalLoginInfo.Login.ProviderKey;
            string userName;
            do
            {
                s += "$";
                var str1 = Convert.ToBase64String(_hashEncryption.ComputeHash(Encoding.ASCII.GetBytes(s))).Trim('=').Replace("/", string.Empty).Replace("+", string.Empty);
                var str2 = str1.Substring(0, Math.Min(str1.Length, 10));
                userName = domain + "\\" + str2;
            }
            while (userManager.FindByName(userName) != null);
            return userName + DateTime.Now.Ticks;
        }
    }
}