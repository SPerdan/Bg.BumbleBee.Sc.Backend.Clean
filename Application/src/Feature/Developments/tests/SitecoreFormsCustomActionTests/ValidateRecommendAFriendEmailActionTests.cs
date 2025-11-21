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
    public class ValidateRecommendAFriendEmailActionTests
    {
        private readonly ValidateRecommendAFriendEmailAction _validateRecommendAFriendEmailAction;
        private const string ErrorMessage = "Emails are not different!";

        public ValidateRecommendAFriendEmailActionTests()
        {
            var dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            dictionaryExtensions.Dictionary("/somePath").ReturnsForAnyArgs(ErrorMessage);

            var dependencyResolver = Substitute.For<IDependencyResolver>();
            dependencyResolver.GetService<IDictionaryExtensions>().Returns(dictionaryExtensions);
            DependencyResolver.SetResolver(dependencyResolver);

            var submitActionData = SetSubmitActionData();
            _validateRecommendAFriendEmailAction = new ValidateRecommendAFriendEmailAction(submitActionData);
        }

        [Fact]
        public void ExecuteAction_Default_DifferentValue()
        {
            var formSubmitContext = new FormSubmitContext(ID.NewID.ToString())
            {
                Fields = new List<IViewModel>
                {
                    new StringInputViewModel
                    {
                        Name = Constants.RegisterInterestForm.FormFieldsNames.EmailAddress,
                        Value = "test@test.com"
                    },
                    new StringInputViewModel
                    {
                        Name = Constants.RegisterInterestForm.FormFieldsNames.RecommendFriendEmail,
                        Value = "tes1t@test.com"
                    }
                }
            };

            _validateRecommendAFriendEmailAction.ExecuteAction(formSubmitContext, string.Empty);

            Assert.Empty(formSubmitContext.Errors);
        }

        [Fact]
        public void ExecuteAction_EmailsNotEqual_SameValue()
        {
            const string email1 = "test@test.com";
            const string email2 = "test@test.com";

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
                        Name = Constants.RegisterInterestForm.FormFieldsNames.RecommendFriendEmail,
                        Value = email2
                    }
                }
            };

            _validateRecommendAFriendEmailAction.ExecuteAction(formSubmitContext, string.Empty);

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

            _validateRecommendAFriendEmailAction.ExecuteAction(formSubmitContext, string.Empty);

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
