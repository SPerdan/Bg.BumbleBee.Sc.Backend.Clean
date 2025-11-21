using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BG.Foundation.BumbleBeeScSettings.Attributes;
using BG.Foundation.BumbleBeeScSettings.Enums;
using BG.Foundation.BumbleBeeScSettings.Models;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Globalization;

namespace BG.Foundation.InteractiveBrochuresImport.Models
{
    public class InteractiveBrochuresItem : BaseItemModel
    {
        public Item ParentItem { get; set; }

        [SitecoreFieldName(Name = "Value", Type = FieldTypes.SimpleText)]
        public string InteractiveBrochuresUrl { get; set; }

        public override string ItemName { get; set; }

        public override ID TemplateId => Templates.InteractiveBrochures.Id;

        public Language Language => Language.Parse("en");
    }
}