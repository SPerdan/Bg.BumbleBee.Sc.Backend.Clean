using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BG.Foundation.Forms.CustomFields;
using Sitecore.ExperienceForms.Mvc.Models.Validation;

namespace BG.Foundation.Forms.Validations
{
    public class ContentTypeValidation : ValidationElement<string>
    {
        protected string AllowedContentTypes { get; set; }

        public ContentTypeValidation(ValidationDataModel validationItem) : base(validationItem)
        { }

        public override void Initialize(object validationModel)
        {
            base.Initialize(validationModel);
            if (!(validationModel is FileUpload fileUploadModel))
                return;
            AllowedContentTypes = fileUploadModel.AllowedContentTypes;
        }

        public override ValidationResult Validate(object value)
        {
            var postedFile = value as HttpPostedFileBase;
            if (postedFile == null || AllowedContentTypes.Contains(postedFile.ContentType))
            {
                return ValidationResult.Success;
            }
            return new ValidationResult(FormatMessage(postedFile.ContentType));
        }

        public override IEnumerable<ModelClientValidationRule> ClientValidationRules
        {
            get
            {
                var rule = new ModelClientValidationRule
                {
                    ErrorMessage = FormatMessage(),
                    ValidationType = Constants.Validation.ValidationType
                };
                rule.ValidationParameters[Constants.Validation.ValidationName] = AllowedContentTypes;
                yield return rule;
            }
        }
    }
}