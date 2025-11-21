using Newtonsoft.Json;
using Sitecore;
using Sitecore.Data;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using Sitecore.ExperienceForms.Mvc.Models.Validation;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Web.Mvc;

namespace BG.Foundation.Forms.Validations
{
    public class CaptchaResponse
    {
        [JsonProperty(Constants.GoogleRecaptcha.Success)]
        public bool Success { get; set; }

        [JsonProperty(Constants.GoogleRecaptcha.ErrorCodes)]
        public IList ErrorMessage { get; set; }
    }

    public class CaptchaValidator : ValidationElement<string>
    {
        protected virtual string PrivateKey { get; set; }
        protected virtual string Title { get; set; }
        protected virtual string FieldName { get; set; }

        public override IEnumerable<ModelClientValidationRule> ClientValidationRules
        {
            get
            {
                if (string.IsNullOrEmpty(this.PrivateKey))
                {
                    yield break;
                }
            }
        }

        public CaptchaValidator(ValidationDataModel validationItem) : base(validationItem)
        {
        }

        public override void Initialize(object validationModel)
        {
            base.Initialize(validationModel);
            StringInputViewModel stringInputViewModel = validationModel as StringInputViewModel;

            if (stringInputViewModel != null)
            {
                var fieldItem = Context.Database.GetItem(ID.Parse(stringInputViewModel.ItemId));
                if (fieldItem != null)
                {
                    this.PrivateKey = fieldItem[Constants.GoogleRecaptcha.PrivateKey];
                }
                this.Title = stringInputViewModel.Title;
                this.FieldName = stringInputViewModel.Name;
            }
        }

        public override ValidationResult Validate(object value)
        {
            if (value == null)
            {
                return new ValidationResult(this.FormatMessage(this.Title));
            }

            var isCaptchaValid = ValidateCaptcha((string)value, this.PrivateKey);
            if (!isCaptchaValid)
            {
                return new ValidationResult(this.FormatMessage(this.Title));
            }

            return ValidationResult.Success;
        }

        public static bool ValidateCaptcha(string response, string secret)
        {
            using (WebClient webClient = new WebClient())
            {
                try
                {
                    var reply = webClient.DownloadString(string.Format(Constants.GoogleRecaptcha.APIVerify, secret, response));
                    var captchaResponse = JsonConvert.DeserializeObject<CaptchaResponse>(reply);

                    Log.Info($"Validate Google Captcha - " + string.Format(Constants.GoogleRecaptcha.APIVerify, secret, response), captchaResponse);

                    var returnVal = System.Convert.ToBoolean(captchaResponse.Success);

                    if (captchaResponse.ErrorMessage != null && captchaResponse.ErrorMessage.Count > 0)
                    {
                        returnVal = false;
                    }

                    return returnVal;
                }
                catch (Exception ex)
                {
                    Log.Error($"Google Recaptcha Error - {ex.Message}", ex, typeof(CaptchaResponse));
                    return false;
                }
            }
        }

    }
}