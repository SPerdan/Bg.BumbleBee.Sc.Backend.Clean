using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ContentImport
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class DynamicDevelopment
        {
            public static readonly ID Id = new ID("{92088132-4C0A-4BC0-B4A4-57C4152CF879}");

            public static class Fields
            {
                public static readonly ID DevelopmentId = new ID("{9D246A4C-9D99-4068-9BC0-621FE5BDCC53}");
                public static readonly string DevelopmentIdFieldName = "Development Id";
            }
        }

        public static class MhpDevelopmentPage
        {
            public static readonly ID Id = new ID("{9CF396BB-0C31-4346-9C93-31FD327B2603}");

            public static class Fields
            {
                public static readonly ID DynamicDevelopmentFieldId = Foundation.BaseTemplates.Templates.MyHomePlusDevelopmentPage.Fields.DynamicsDevelopmentFieldId;
                public static readonly string DynamicDevelopmentFieldName = "Development";
            }
        }

        public static class PropertyPage
        {
            public static readonly ID Id = new ID("{D4095036-62DD-4BDF-A986-A404FE276C3E}");
        }
    }
}