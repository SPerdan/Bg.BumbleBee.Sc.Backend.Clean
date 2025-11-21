using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Dictionary
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class DictionaryFolder
        {
            public static readonly ID ID = new ID("{1A39EA90-2184-4375-A21F-937D26FBA9CA}");
        }

        public static class DictionaryEntry
        {
            public static readonly ID ID = new ID("{CCCB5597-28BA-4576-B415-8D50ABDEC2BE}");
            public static class Fields
            {

                public static readonly ID Key = new ID("{580C75A8-C01A-4580-83CB-987776CEB3AF}");
                public const string Key_FieldName = "Key";
                public static readonly ID Phrase = new ID("{2BA3454A-9A9C-4CDF-A9F8-107FD484EB6E}");
                public const string Phrase_FieldName = "Phrase";
            }
        }
    }
}