using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Accounts
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class Account
        {
            public static readonly ID ID = new ID("{69D76EFE-6DA4-40D4-BC0A-A80BD6132804}");

            public static class Fields
            {
                public static readonly ID CreateAccountTitle = new ID("{81ECACA8-3379-42EC-B10D-C584BDF496AE}");
                public static readonly ID CreateAccountDescription = new ID("{6680F0F7-3C1A-4EFE-BA3E-498AEC8376B0}");
                public static readonly ID SignInTitle = new ID("{CA76925C-CA9F-4044-A130-1F53D25C319B}");
                public static readonly ID SignInDescription = new ID("{65011707-AC53-4C12-AC4E-7E071678A6CD}");
            }
        }

        public static class ChangePassword
        {
            public static readonly ID ID = new ID("{A954E2DB-2777-4839-A6B1-ABBBDF0A4A47}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
                public static readonly ID Text = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
            }
        }

        public static class LoginDataLayerTracking
        {
            public static readonly ID ID = new ID("{0B2A8D89-5864-4836-B3A5-3FB93E531AAF}");

            public static class Fields
            {
                public static readonly ID JSSnippet = new ID("{E46E5377-B3C6-46D5-A531-1ACDB0032DED}");
            }
        }
    }
}