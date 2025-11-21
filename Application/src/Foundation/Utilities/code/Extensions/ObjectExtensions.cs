using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace BG.Foundation.Utilities.Extensions
{
    public static class ObjectExtensions
    {
        public static Dictionary<string, object> GetPropertyDictionary(this object item, IEnumerable<string> propertyNames)
        {
            var prop = item.GetType().GetProperties();

            return propertyNames.ToDictionary(key => key,
                key => prop.FirstOrDefault(pi => pi.Name.ToLower() == key)?.GetValue(item, null));
        }

        public static PropertyInfo GetPropertyByName<T>(this T obj, string name)
        {
            if (obj == null)
            {
                return null;
            }

            var type = obj.GetType();
            var info = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            return info;
        }
    }
}