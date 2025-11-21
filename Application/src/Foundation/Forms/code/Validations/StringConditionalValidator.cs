using BG.Foundation.Forms.Models;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.DependencyInjection;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Mvc;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using Sitecore.ExperienceForms.Mvc.Models.Validation;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace BG.Foundation.Forms.Validations
{
    public class StringConditionalValidator : ValidationElement<FieldComparisonParameters>
    {
        protected virtual string Title { get; set; }
        protected virtual string OtherFieldId { get; set; }
        protected virtual string Operator { get; set; }
        protected virtual string CaseSensitive { get; set; }

        public StringConditionalValidator(ValidationDataModel validationItem) : base(validationItem)
        { }

        public override IEnumerable<ModelClientValidationRule> ClientValidationRules
        {
            get
            {
                var formRenderingContext = ServiceLocator.ServiceProvider.GetService<IFormRenderingContext>();

                // Get the other field's Title (use name if Title not set)
                var otherFieldItemTitle = OtherFieldItemTitle(
                                                Sitecore.Context.Database.GetItem(ID.Parse(OtherFieldId))
                                            );

                // Get the other field's client ID using the Form Rendering Context service
                var otherFieldSitecoreId = OtherFieldId.TrimStart('{').TrimEnd('}').ToLowerInvariant();
                var otherFieldId = Regex.Replace(
                                                    formRenderingContext.CreateFieldPrefix(otherFieldSitecoreId),
                                                    @"[\.\[\]]",
                                                    "_"
                                                ) + "_Value";

                // General rule settings, validation type must match the one used in JS
                var rule = new ModelClientValidationRule
                {
                    ErrorMessage = FormatMessage(Title, otherFieldItemTitle),
                    ValidationType = Constants.ValidationRegisterInterest.ValidationType
                };

                // Validation parameters, names must match the ones used in JS
                rule.ValidationParameters.Add(Constants.ValidationRegisterInterest.ValidationOtherfieldidName, otherFieldId);
                rule.ValidationParameters.Add(Constants.ValidationRegisterInterest.ValidationOperatorName, Operator);
                rule.ValidationParameters.Add(Constants.ValidationRegisterInterest.ValidationCaseSensitiveName, CaseSensitive);

                yield return rule;
            }
        }

        public override void Initialize(object validationModel)
        {
            base.Initialize(validationModel);
            var stringInputViewModel = validationModel as StringInputViewModel;

            if (stringInputViewModel.ValidationDataModels.Count > 0)
            {
                var item = stringInputViewModel.ValidationDataModels
                            .Where(i => i.ModelType.Contains(this.GetType().ToString()))
                            .Select(i => i);

                if (item.First().Parameters != null)
                {
                    var parameters = JsonConvert.DeserializeObject<FieldComparisonParameters>(item.First().Parameters);

                    Assert.IsNotNullOrEmpty(parameters?.OtherFieldId, Constants.ValidationRegisterInterest.OtherFieldIdValue);
                    Assert.IsNotNullOrEmpty(parameters?.Operator, Constants.ValidationRegisterInterest.OtherFieldIdValue);
                    Assert.IsNotNullOrEmpty(parameters?.CaseSensitive, Constants.ValidationRegisterInterest.CaseSensitiveValue);

                    var field = validationModel as TitleFieldViewModel;

                    Title = field.Title;
                    OtherFieldId = Parameters?.OtherFieldId;
                    Operator = Parameters?.Operator;
                    CaseSensitive = Parameters?.CaseSensitive;
                }
            }
        }

        public override ValidationResult Validate(object value)
        {
            // No server-side validation, client side only.
            return ValidationResult.Success;
        }

        private string OtherFieldItemTitle(Item otherFieldItem)
        {
            if (otherFieldItem != null && !string.IsNullOrEmpty(otherFieldItem[Constants.ValidationRegisterInterest.TitleValue]))
            {
                return otherFieldItem[Constants.ValidationRegisterInterest.TitleValue];
            }
            else if (otherFieldItem != null)
            {
                return otherFieldItem.Name;
            }

            return Constants.ValidationRegisterInterest.OtherFieldIdValue;
        }
    }
}