using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Project.MicroSites
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class MicroSites
        {
            public static readonly ID ID = new ID("{9441A0B5-58AC-484F-9781-B9C385F26080}");

            public static class Fields
            {
                public static readonly ID FontCdnPath = new ID("{3AB39614-4891-407A-AE33-AE7A02122932}");
                public static readonly ID CssRules = new ID("{EA6F8F6F-4A41-46F3-AB43-561B253F12BC}");
            }
        }
    }
}