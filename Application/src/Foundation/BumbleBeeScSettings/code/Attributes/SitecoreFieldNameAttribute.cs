using BG.Foundation.BumbleBeeScSettings.Enums;
using System;

namespace BG.Foundation.BumbleBeeScSettings.Attributes
{
    [AttributeUsage(AttributeTargets.Property, Inherited = false)]
    public class SitecoreFieldNameAttribute : Attribute
    {
        public string Name { get; set; }
        public FieldTypes Type { get; set; }
    }
}