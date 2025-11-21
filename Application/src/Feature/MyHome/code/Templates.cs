using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome
{
	[ExcludeFromCodeCoverage]
	public static class Templates
	{
		public static class DashboardMenuSettings
		{
			public static readonly ID ID = new ID("{2DC6C15C-7F13-4F20-ABD9-FB296AB6EEEA}");

			public static class Fields
			{
				public static readonly ID MenuItems = new ID("{D41CEE6E-1438-474E-939B-A64187436E84}");
			}
		}

		public static class DashboardMenuSettingsParametersSettings
		{
			public static class Fields
			{
				public static readonly string DisplayOnDesktop = "Display On Desktop";
			}
		}

		public static class CommonFields
		{
			public static readonly ID MenuTitle = new ID("{1D143F12-07DB-4633-AB06-54207E71D8E7}");
			public static readonly ID MenuIcon = new ID("{47101B27-5597-40A3-91DE-A464F03E60E7}");
		}

		public static class SavedSearchesAndSearchHistory
		{
			public static readonly ID ID = new ID("{9288E6FF-5868-4344-A9AF-CB9F741BECB7}");

			public static class Fields
			{
				public static readonly ID FirstTabName = new ID("{84BEC623-B41D-4279-943D-9CDF02AE40E2}");
				public static readonly ID FirstTabTitle = new ID("{D17D8EBE-75C7-4BCC-8018-B03AD129955F}");
				public static readonly ID SecondTabName = new ID("{7B656B83-B744-4CCD-A4B4-87A48B806E84}");
				public static readonly ID SecondTabTitle = new ID("{68104348-D45F-41A2-B5FE-0FD3FFA8C507}");
				public static readonly ID SearchResultsPageUrl = new ID("{CBB20B16-0D73-4A8E-B00D-871DFB0E7211}");
			}
		}

        public static class Notifications
        {
            public static readonly ID Messages = new ID("{576AC60B-6712-453C-B16C-1B6F4B8E5D8A}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{576AC60B-6712-453C-B16C-1B6F4B8E5D8A}");
            }
        }
    }
}