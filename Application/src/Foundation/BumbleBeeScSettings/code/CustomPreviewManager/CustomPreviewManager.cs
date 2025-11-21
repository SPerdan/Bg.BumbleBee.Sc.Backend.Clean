using Sitecore;
using Sitecore.Abstractions;
using Sitecore.Diagnostics;
using Sitecore.Owin.Authentication.Security;
using Sitecore.Owin.Authentication.Services;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.BumbleBeeScSettings.CustomPreviewManager
{
    [ExcludeFromCodeCoverage]
    public class CustomPreviewManager : Sitecore.Owin.Authentication.Publishing.PreviewManager
    {
        private static bool IsSitePreviewing() =>
            Context.Site != null && Context.Site.DisplayMode == Sitecore.Sites.DisplayMode.Preview &&
            !Sitecore.Configuration.Settings.Preview.AsAnonymous;

        private Sitecore.Sites.SiteContext Site
        {
            get
            {
                try
                {
                    return Client.Site;
                }
                catch (InvalidOperationException ex)
                {
                    Log.Error($"Error {ex.Message}", typeof(CustomPreviewManager));
                    return null;
                }
            }
        }

        public CustomPreviewManager(AuthenticationTypeResolver authenticationTypeResolver, BaseClient client, UserFactory userFactory) : base(authenticationTypeResolver, client, userFactory)
        {
        }

        public override void SetUserContext()
        {
            var name = Site != null ? Context.GetSiteName() : null;

            if (name == Constants.SitecoreTerms.ShellContextName || name == Constants.SitecoreTerms.ShellModulesContextName || IsSitePreviewing())
            {
                RestoreUser();
            }
        }
    }
}