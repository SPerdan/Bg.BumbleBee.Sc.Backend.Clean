using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace BG.Foundation.ExternalWebAPI.Attributes
{
    public static class AttributesExtensions
    {
        public static string GetEntityName<TEntity, TAttribute>() where TAttribute : DynamicsGenericAttribute
        {
            TAttribute attribute = (TAttribute)Attribute.GetCustomAttribute(typeof(TEntity), typeof(TAttribute));
            if (attribute != null)
            {
                return attribute.Name;
            }
            return string.Empty;
        }

        public static List<string> GetEntityJsonProperty<TEntity>()
        {
            List<string> dict = new List<string>();

            PropertyInfo[] props = typeof(TEntity).GetProperties();
            foreach (PropertyInfo prop in props)
            {
                object[] attrs = prop.GetCustomAttributes(true);
                foreach (object attr in attrs)
                {
                    JsonPropertyAttribute attribute = attr as JsonPropertyAttribute;
                    if (attribute != null)
                    {
                        if (attribute.PropertyName.Contains("@"))
                        {
                            dict.Add(attribute.PropertyName.Substring(0, attribute.PropertyName.IndexOf("@", StringComparison.Ordinal)));
                        }
                        else
                        {
                            dict.Add(attribute.PropertyName);
                        }
                    }
                }
            }

            return dict;
        }
    }
}