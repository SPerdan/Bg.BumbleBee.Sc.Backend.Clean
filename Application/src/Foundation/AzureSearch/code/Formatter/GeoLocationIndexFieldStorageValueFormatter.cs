using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Azure.Converters;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Formatter
{
    [ExcludeFromCodeCoverage]
    public class GeoLocationIndexFieldStorageValueFormatter : CloudIndexFieldStorageValueFormatter
    {
        public override object FormatValueForIndexStorage(object value, string fieldName)
        {
            var obj = value;

            if (!string.IsNullOrWhiteSpace(fieldName) && fieldName.ToLower().Contains(Sitecore.Configuration.Settings.GetSetting("GeoLocationJsonMatcher", "geo_")))
            {
                return obj;
            }

            return base.FormatValueForIndexStorage(value, fieldName);
        }

        public new void Initialize(ISearchIndex searchIndex)
        {
            base.Initialize(searchIndex);
        }
    }
}