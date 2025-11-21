using System.ComponentModel;

namespace BG.Foundation.QueryStringsManager.Utils
{
    public static class EnumHelper
    {
        public static string Description<T>(this T source)
        {
            var fi = source.GetType().GetField(source.ToString());

            var attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            return attributes.Length > 0 ? attributes[0].Description : source.ToString();
        }
    }
}