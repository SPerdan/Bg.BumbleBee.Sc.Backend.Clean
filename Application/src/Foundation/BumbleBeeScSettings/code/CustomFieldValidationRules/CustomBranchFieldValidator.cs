using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Data.Validators;
using Sitecore.Data.Validators.FieldValidators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace BG.Foundation.BumbleBeeScSettings.CustomFieldValidationRules
{
    [Serializable]
    public class CustomBranchFieldValidator : RequiredFieldValidator
    {
        private static readonly ID DevelopmentPageBranch = new ID(Constants.DevelopmentPageBranch.BrachID);
        /// <summary>
        /// Initializes a new instance of the  class.
        /// </summary>
        public CustomBranchFieldValidator() { }

        /// <summary>
        /// Initializes a new instance of the  class.
        /// </summary>
        /// The Serialization info.
        /// The context.
        protected CustomBranchFieldValidator(SerializationInfo info, StreamingContext context) : base(info, context) { }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// The validator name.
        public override string Name => "Required Field Validator";

        protected override ValidatorResult Evaluate()
        {
            Item currentItem = this.GetItem();

            if (!currentItem.Parent.ID.Equals(DevelopmentPageBranch))
            {
                return base.Evaluate();
            }

            return ValidatorResult.Valid;
        }

        protected override ValidatorResult GetMaxValidatorResult()
        {
            return this.GetFailedResult(ValidatorResult.FatalError);
        }
    }
}