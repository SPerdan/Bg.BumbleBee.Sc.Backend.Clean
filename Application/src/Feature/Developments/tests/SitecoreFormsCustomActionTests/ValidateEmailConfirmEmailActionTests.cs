using BG.Feature.Developments.SitecoreFormsCustomAction;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore.Data;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Mvc.Models;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using Sitecore.ExperienceForms.Processing;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.Developments.Tests.SitecoreFormsCustomActionTests
{
    public class ValidateEmailConfirmEmailActionTests
    {
        private readonly ValidateEmailConfirmEmailAction _validateEmailConfirmEmailAction;
        private const string ErrorMessage = "Emails are not equal!";

        public ValidateEmailConfirmEmailActionTests()
        {
            var dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            dictionaryExtensions.Dictionary("/somePath").ReturnsForAnyArgs(ErrorMessage);

            var dependencyResolver = Substitute.For<IDependencyResolver>();
            dependencyResolver.GetService<IDictionaryExtensions>().Returns(dictionaryExtensions);
            DependencyResolver.SetResolver(dependencyResolver);

            var submitActionData = SetSubmitActionData();
            _validateEmailConfirmEmailAction = new ValidateEmailConfirmEmailAction(submitActionData);
        }

        [Fact]
        public void ExecuteAction_Default_NoValue()
        {
            const string email = "test@test.com";

            var formSubmitContext = new FormSubmitContext(ID.NewID.ToString())
            {
                Fields = new List<IViewModel>
                {
                    new ListViewModel
                    {
                        Name = Constants.RegisterInterestForm.FormFieldsNames.EmailAddress,
                        Value = new List<string>{ email }
                    },
                    new StringInputViewModel
                    {
                        Name = Constants.RegisterInterestForm.FormFieldsNames.ConfirmEmail,
                        Value = email
                    }
                }
            };

            _validateEmailConfirmEmailAction.ExecuteAction(formSubmitContext, string.Empty);

            Assert.Empty(formSubmitContext.Errors);
        }

        [Fact]
        public void ExecuteAction_EmailsNotEqual_NoValue()
        {
            const string email1 = "test@test.com";
            const string email2 = "test2@test.com";

            var formSubmitContext = new FormSubmitContext(ID.NewID.ToString())
            {
                Fields = new List<IViewModel>
                {
                    new StringInputViewModel
                    {
                        Name = Constants.RegisterInterestForm.FormFieldsNames.EmailAddress,
                        Value = email1
                    },
                    new StringInputViewModel
                    {
                        Name = Constants.RegisterInterestForm.FormFieldsNames.ConfirmEmail,
                        Value = email2
                    }
                }
            };

            _validateEmailConfirmEmailAction.ExecuteAction(formSubmitContext, string.Empty);

            Assert.NotEmpty(formSubmitContext.Errors);
            Assert.Equal(ErrorMessage, formSubmitContext.Errors.FirstOrDefault()?.ErrorMessage);
        }

        [Fact]
        public void ExecuteAction_NoFields_ThrowsException()
        {
            var formSubmitContext = new FormSubmitContext(ID.NewID.ToString())
            {
                Fields = null
            };

            _validateEmailConfirmEmailAction.ExecuteAction(formSubmitContext, string.Empty);

            Assert.NotEmpty(formSubmitContext.Errors);
            Assert.Null(formSubmitContext.Errors.FirstOrDefault()?.ErrorMessage);
        }

        private static SubmitActionData SetSubmitActionData()
        {
            return new SubmitActionData
            {
                DisplayName = "TestItem",
                ErrorMessage = "Something went wrong",
                ItemId = ID.NewID.ToString(),
                Name = "TestItem",
                SubmitActionType = "Submit",
                Editor = ""
            };
        }
    }
}