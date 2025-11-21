using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Processing;
using Sitecore.ExperienceForms.Processing.Actions;
using System;

namespace BG.Feature.Developments.SitecoreFormsCustomAction
{
    public class ValidateFieldsBaseAction : SaveData
    {
        public ValidateFieldsBaseAction(ISubmitActionData submitActionData) : base(submitActionData)
        {
        }
        
        private string ErrorMessage { get; set; }

        public void SetErrorMessage(string errorMessage)
        {
            ErrorMessage = errorMessage;
        }

        public override void ExecuteAction(FormSubmitContext formSubmitContext, string parameters)
        {
            Assert.ArgumentNotNull(formSubmitContext, nameof(formSubmitContext));

            if (TryParse(parameters, out var data))
            {
                try
                {
                    if (Execute(data, formSubmitContext))
                    {
                        return;
                    }
                }
                catch (ArgumentNullException exception)
                {
                    formSubmitContext.Abort();
                    Log.Error(("Something was wrong with Registered interest form. error: {0}", exception.Message).ToString(), exception, this);
                }
            }

            formSubmitContext.Errors.Add(new FormActionError
            {
                ErrorMessage = ErrorMessage
            });
            formSubmitContext.Abort();
        }
    }
}