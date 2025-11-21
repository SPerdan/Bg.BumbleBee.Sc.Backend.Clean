using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Sitecore.Diagnostics;
using Sitecore.Owin.Authentication.Identity;
using Sitecore.Owin.Authentication.Services;
using Sitecore.SecurityModel.Cryptography;

namespace BG.Foundation.AzureAD.ExternalUserBuilder
{
    public class ExternalCustomUserBuilder : DefaultExternalUserBuilder
    {
        public ExternalCustomUserBuilder(ApplicationUserFactory applicationUserFactory, IHashEncryption hashEncryption) : base(applicationUserFactory, hashEncryption) { }
        protected override string CreateUniqueUserName(UserManager<ApplicationUser> userManager, ExternalLoginInfo externalLoginInfo)
        {
            base.IsPersistentUser = true;
            if (externalLoginInfo != null)
            {
                if (!string.IsNullOrWhiteSpace(externalLoginInfo.Email))
                {
                    return externalLoginInfo.Email;
                }
                else
                {
                    var validUserName = externalLoginInfo.DefaultUserName.Replace(",", "");
                    return "sitecore\\" + validUserName.Replace(" ", "");

                }
            }
            Log.Error("null UserInfo when creating UserName", this);

            return "nullUserInfo";
        }

    }
}