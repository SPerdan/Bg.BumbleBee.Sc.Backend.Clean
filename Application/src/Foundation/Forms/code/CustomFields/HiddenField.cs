using Sitecore;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using System;

namespace BG.Foundation.Forms.CustomFields
{
    [Serializable]
    public class HiddenField : InputViewModel<string>
    {
        protected override void InitItemProperties(Item item)
        {
            base.InitItemProperties(item);
            Value = StringUtil.GetString(item.Fields["Default Value"]);
        }

        protected override void UpdateItemFields(Item item)
        {
            base.UpdateItemFields(item);
            item.Fields["Default Value"]?.SetValue(Value, true);
        }

        protected override void InitializeValue(object value)
        {
            Value = value?.ToString();
        }
    }
}