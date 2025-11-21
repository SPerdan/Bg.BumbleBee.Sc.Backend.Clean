using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.MailNotifications
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class EmailLoggingControl
        {
            public static readonly ID ID = new ID("{078CD81D-A90D-4E21-BD2E-7C055B0BB317}");

            public static class Fields
            {
                public static readonly ID Log = new ID("{BECA27AE-5F8D-422C-AEC9-796F70A36F5A}");
                public static readonly ID EmailAddress = new ID("{8B87929E-1551-42E8-94D4-73B1D8571F37}");
            }
        }
    }
}