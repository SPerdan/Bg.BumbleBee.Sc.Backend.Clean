using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace BG.Feature.Redirect
{
    [ExcludeFromCodeCoverage]
    public class Templates
    {
        [StructLayout(LayoutKind.Sequential, Size = 1)]
        public struct Redirect
        {
            public static ID ID = ID.Parse("{232D252D-7E17-489A-B692-9BFEABB2689F}");

            [StructLayout(LayoutKind.Sequential, Size = 1)]
            public struct Fields
            {
                public static readonly ID RedirectUrl = new ID("{55C4EBDD-A0C6-42E3-9197-4180D3C664ED}");
                public static readonly ID TargetItem = new ID("{627A5131-5F85-4037-A513-FAEE4C0FE169}");
                public static readonly ID RedirectSiteName = new ID("{00CEF1EB-8658-41FD-A984-B08A91336C6C}");
            }
        }

        [StructLayout(LayoutKind.Sequential, Size = 1)]
        public struct RedirectMap
        {
            public static ID ID = ID.Parse("{4F554D94-F449-429C-9DA0-187F316BC95E}");

            [StructLayout(LayoutKind.Sequential, Size = 1)]
            public struct Fields
            {
                public static readonly ID RedirectType = new ID("{57A41BCA-DF6E-45CD-80B1-A840DF5CE724}");
                public static readonly ID PreserveQueryString = new ID("{A15D77B0-F075-4B6E-8D9F-D406C69F1A8D}");
                public static readonly ID UrlMapping = new ID("{3A32FF07-C588-4696-B512-3A553D1AD6A8}");
                public static readonly ID Domain = new ID("{8907CCD5-C4EA-45E3-A989-1721B08A3B86}");
            }
        }

        [StructLayout(LayoutKind.Sequential, Size = 1)]
        public struct RedirectMapGrouping
        {
            public static ID ID = ID.Parse("{57C61BB1-9B1E-4FCC-8CA0-CC580AF337F1}");
        }


        [StructLayout(LayoutKind.Sequential, Size = 1)]
        public struct GroupWebSiteItem
        {
            public static readonly ID ID = new ID("{9441A0B5-58AC-484F-9781-B9C385F26080}");
            public struct Fields
            {
                public static readonly ID Domain = new ID("{C020E73C-0EF6-4E3A-8E7C-10394ABFD854}");
                
            }
        }

        [StructLayout(LayoutKind.Sequential, Size = 1)]
        public struct GlobalSettings
        {
            public static readonly ID Item = new ID("{C70B014A-0995-4352-8947-F312B4A1369C}");

            public static class Fields
            {
                public static readonly ID PortalDomains = new ID("{00403E73-F24F-4CA9-B714-6AF516854848}");
            }
        }

    }
}