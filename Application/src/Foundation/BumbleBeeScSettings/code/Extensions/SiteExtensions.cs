using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Configuration;
using System.Globalization;

namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    public static class SiteExtensions
    {
        public static string GetValue(ID fieldId)
        {
            var contextItem = Sitecore.Context.Database;

            if (contextItem == null)
            {
                return null;
            }

            var item = ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.GenericNewsSettings.RelatedArticlesSettingsPath));

            if (item != null)
            {
                return item[fieldId];
            }

            return null;
        }

        public static string GetAsset(Item settingsItem, ID assetFieldId)
        {
            var assetVersion = ConfigurationManager.AppSettings[Constants.AssetSettings.PackageVersion];
            var assetFieldValue = settingsItem?[assetFieldId];
            return string.IsNullOrEmpty(assetFieldValue) ? "" : assetFieldValue.Replace(Constants.AssetSettings.AssetVersionParameter, assetVersion);
        }

        public static string FormatPrice(decimal price, bool rounding = true)
        {
            try
            {
                var siteCulture = Context.Site.Properties["culture"];
                var roundingOption = rounding ? "{0:C0}" : "{0:C}";

                return string.Format(new CultureInfo(siteCulture), roundingOption, price);
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string FormatPrice(double? price, string format)
        {
            try
            {
                return price == null ? string.Empty : price?.ToString(format);
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string FormatNumber(decimal number)
        {
            var siteCulture = Context.Site.Properties["culture"];

            return number.ToString("N0", new CultureInfo(siteCulture));
        }

        public static string FormatPercentage(decimal value)
        {
            var siteCulture = Context.Site.Properties["culture"];

            return string.Format((value / 100).ToString("P02", new CultureInfo(siteCulture)));
        }

    }
}