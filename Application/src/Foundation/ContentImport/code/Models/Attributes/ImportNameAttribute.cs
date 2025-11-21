using BG.Foundation.BumbleBeeScSettings.Enums;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ContentImport.Models.Attributes
{
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Property, Inherited = false)]
    public class ImportFieldNameAttribute : Attribute
    {
        public string Name { get; set; }
        public FieldTypes Type { get; set; }
    }
}