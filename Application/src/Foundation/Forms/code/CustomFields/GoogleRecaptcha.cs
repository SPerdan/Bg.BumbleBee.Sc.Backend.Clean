using Sitecore;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using System;

namespace BG.Foundation.Forms.CustomFields
{
    [Serializable]
    public class GoogleRecaptcha : StringInputViewModel 
    {
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
        public string ErrorMessage { get; set; }

        protected override void InitItemProperties(Item item)
        {
            base.InitItemProperties(item);

            PublicKey = StringUtil.GetString(item.Fields[Constants.GoogleRecaptcha.PublicKey]);
            PrivateKey = StringUtil.GetString(item.Fields[Constants.GoogleRecaptcha.PrivateKey]);
            ErrorMessage = StringUtil.GetString(item.Fields[Constants.GoogleRecaptcha.ErrorMessage]);
        }

        protected override void UpdateItemFields(Item item)
        {
            base.UpdateItemFields(item);

            item.Fields[Constants.GoogleRecaptcha.PublicKey].SetValue(PublicKey, true);
            item.Fields[Constants.GoogleRecaptcha.PrivateKey].SetValue(PrivateKey, true);
            item.Fields[Constants.GoogleRecaptcha.ErrorMessage].SetValue(ErrorMessage, true);
        }
    }
}