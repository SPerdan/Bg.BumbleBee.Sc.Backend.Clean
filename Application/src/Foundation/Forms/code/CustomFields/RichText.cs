using Sitecore;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using System;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.SessionManager.Models;
using BG.Foundation.SessionManager.Repositories;
using BG.Foundation.SessionManager.Services;
using Newtonsoft.Json;
using BG.Foundation.Utilities.Extensions;
using System.Collections.Generic;
using BG.Foundation.Forms.Extensions;

namespace BG.Foundation.Forms.CustomFields
{
    [Serializable]
    public class RichText : FieldViewModel
    {
        public string Html { get; set; }
        public string Script { get; set; }


        protected override void InitItemProperties(Item item)
        {
            Assert.ArgumentNotNull(item, "item");
            base.InitItemProperties(item);
            Html = StringUtil.GetString(item.Fields[Templates.CustomFormHtmlAreaField.HtmlTextfieldID].Value);
            if (Sitecore.Context.PageMode.IsNormal && !HtmlHelpers.IsExperienceFormsEditMode())
            {
                string scriptTempale = StringUtil.GetString(item.Fields[Templates.CustomFormHtmlAreaField.ScriptTextfieldID].Value);
                var sessionManager = new SessionManagerService(new SessionManagerRepository(), new DictionaryExtensions());
                var data = sessionManager.GetSessionValue<GtmLeadDataModel>(BG.Foundation.SessionManager.Constants.SessionKeys.GmtLeadDataKey, true);
                if (!string.IsNullOrEmpty(scriptTempale))
                {
                    if (data != null)
                    {
                        string dataJson = JsonConvert.SerializeObject(data);

                        var replacements = new Dictionary<string, string>
                        {
                            {Constants.SitecoreFromsConstants.ScriptToken, dataJson}
                        };
                        Script = scriptTempale.ReplaceKeywords(replacements);
                    }
                    else
                    {
                        Script = scriptTempale;
                    }
                }
            }
        }

        protected override void UpdateItemFields(Item item)
        {
            Assert.ArgumentNotNull(item, "item");
            base.UpdateItemFields(item);
            item.Fields[Templates.CustomFormHtmlAreaField.HtmlTextfieldID]?.SetValue(Html, true);
        }
    }
}