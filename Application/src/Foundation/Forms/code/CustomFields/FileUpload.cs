using Sitecore.ExperienceForms.Mvc.Models.Fields;
using System;
using System.ComponentModel.DataAnnotations;
using System.Web;
using Sitecore;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.Mvc.Models.Validation;
using Sitecore.ExperienceForms.ValueProviders;

namespace BG.Foundation.Forms.CustomFields
{
    [Serializable]
    public class FileUpload : InputViewModel<string>
    {
        private const string AllowedContentTypesParam = Constants.Validation.ValidationField;

        [NonSerialized]
        private HttpPostedFileBase _file;
        [DataType(DataType.Upload)]
        public HttpPostedFileBase File
        {
            get => _file;
            set => _file = value;
        }

        public string AllowedContentTypes { get; set; }
        public string FileName { get; set; }
        public override string Value {
            get => base.Value;

            set => base.Value = value;
        }

        protected override void InitItemProperties(Item item)
        {
            base.InitItemProperties(item);
            AllowedContentTypes = StringUtil.GetString(item.Fields[AllowedContentTypesParam]);
        }

        protected override void UpdateItemFields(Item item)
        {
            base.UpdateItemFields(item);
            item.Fields[AllowedContentTypesParam]?.SetValue(AllowedContentTypes, true);
        }
    }
}