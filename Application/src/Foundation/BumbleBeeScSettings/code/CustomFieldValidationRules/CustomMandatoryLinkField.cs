using Sitecore;
using Sitecore.Data.Validators;
using Sitecore.Shell.Applications.ContentEditor;
using System;
using System.Runtime.Serialization;

namespace BG.Foundation.BumbleBeeScSettings.CustomFieldValidationRules
{
    [Serializable]
    public class CustomMandatoryLinkField : StandardValidator
    {
        /// <summary>
        /// Initializes a new instance of the  class.
        /// </summary>
        public CustomMandatoryLinkField() { }

        /// <summary>
        /// Initializes a new instance of the  class.
        /// </summary>
        /// The Serialization info.
        /// The context.
        protected CustomMandatoryLinkField(SerializationInfo info, StreamingContext context) : base(info, context) { }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// The validator name.
        public override string Name => "Required Field Validator";

        /// <summary>
        /// When overridden in a derived class, this method contains the code to determine whether the value in the input control is valid.
        /// </summary>
        /// The result of the evaluation.
        protected override ValidatorResult Evaluate()
        {
            var templateId = MainUtil.GetStringList(true, this.Parameters["templateid"]);

            if (!string.IsNullOrWhiteSpace(templateId.ToString()))
            {
                if (string.IsNullOrEmpty(ControlValidationValue) || string.Compare(ControlValidationValue, "<link>", StringComparison.InvariantCulture) == 0)
                    return ValidatorResult.Valid;

                var xmlValue = new XmlValue(ControlValidationValue, "link");
                var linkFieldType = xmlValue.GetAttribute("linktype");

                switch (linkFieldType)
                {
                    case "internal":
                        if (!string.IsNullOrEmpty(xmlValue.GetAttribute("id")))
                            return ValidatorResult.Valid;
                        break;
                    case "external":
                    case "mailto":
                    case "anchor":
                    case "javascript":
                        if (!string.IsNullOrEmpty(xmlValue.GetAttribute("url")))
                            return ValidatorResult.Valid;
                        break;
                    case "media":
                        if (!string.IsNullOrEmpty(xmlValue.GetAttribute("id")))
                            return ValidatorResult.Valid;
                        break;
                }

                Text = GetText("Field \"{0}\" is required for the component", GetFieldDisplayName());
                return GetFailedResult(ValidatorResult.FatalError);

            }

            return ValidatorResult.Valid;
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