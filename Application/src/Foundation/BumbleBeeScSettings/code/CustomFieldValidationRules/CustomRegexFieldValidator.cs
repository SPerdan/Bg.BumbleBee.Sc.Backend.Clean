using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Data.Validators;
using System;
using System.Runtime.Serialization;

namespace BG.Foundation.BumbleBeeScSettings.CustomFieldValidationRules
{
    [Serializable]
    public class CustomRegexFieldValidator : StandardValidator
    {
        /// <summary>
        /// Initializes a new instance of the  class.
        /// </summary>
        public CustomRegexFieldValidator() { }

        /// <summary>
        /// Initializes a new instance of the  class.
        /// </summary>
        /// The Serialization info.
        /// The context.
        protected CustomRegexFieldValidator(SerializationInfo info, StreamingContext context) : base(info, context) { }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// The validator name.
        public override string Name => "Regex Field Validator";

        /// <summary>
        /// When overridden in a derived class, this method contains the code to determine whether the value in the input control is valid.
        /// </summary>
        /// The result of the evaluation.
        protected override ValidatorResult Evaluate()
        {
            var templateId = MainUtil.GetStringList(true, this.Parameters["templateid"].Split('|'));

            if (string.IsNullOrWhiteSpace(templateId.ToString()) || string.IsNullOrWhiteSpace(ControlValidationValue))
            {
                return ValidatorResult.Valid;
            }

            if (RegexValidationHelper.VerifyRegEx(ControlValidationValue))
            {
                return ValidatorResult.Valid;
            }

            Text = GetText("Field \"{0}\" does not contain a valid regex rule", GetFieldDisplayName());

            return GetFailedResult(ValidatorResult.FatalError);
        }

        /// <summary>
        /// Gets the max validator result.
        /// </summary>
        /// The max validator result.
        /// This is used when saving and the validator uses a thread. If the Max Validator Result
        /// is Error or below, the validator does not have to be evaluated before saving.
        /// If the Max Validator Result is CriticalError or FatalError, the validator must have
        /// been evaluated before saving.
        protected override ValidatorResult GetMaxValidatorResult()
        {
            return this.GetFailedResult(ValidatorResult.FatalError);
        }
    }
}