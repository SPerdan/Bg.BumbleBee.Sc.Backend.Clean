using BG.Foundation.BumbleBeeScSettings.CustomFieldValidationRules;
using NSubstitute;
using Sitecore.Data.Validators;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.CustomFieldValidationRulesTests
{
    public class CustomRegexFieldValidatorTests : CustomRegexFieldValidator
    {
        [Theory]
        [InlineData(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$")]
        public void CustomRegexFieldValidator_Valid(string testPattern)
        {
            Assert.True(CustomRegexFieldValidatorTest(testPattern) == ValidatorResult.Valid);
        }

        [Theory]
        [InlineData(@"^(?:192\.|127\.([0-9]|[0-9][0-9]|1([0-9][0-9])|2([0-4][0-9]|5[0-5]))\." +
                    @"([0-9]|[0-9][0-9]|1([0-9][0-9])|2([0-4][0-9]|5[0-5]))\.([0-9]|[1-9][0-9]|1([0-9][0-9])|2([0-4][0-9]|5[0-4]))$")]
        public void CustomRegexFieldValidator_Invalid(string testPattern)
        {
            Assert.True(CustomRegexFieldValidatorTest(testPattern) == ValidatorResult.FatalError);
        }

        [Fact]
        public void CustomRegexFieldValidator_ControlValidation_IsNull()
        {
            var customRegexFieldValidator = Substitute.For<CustomRegexFieldValidatorTests>();
            customRegexFieldValidator.ControlValidationValue.Returns(string.Empty);
            customRegexFieldValidator.Parameters.Add("templateid", string.Empty);

            Assert.True(customRegexFieldValidator.ExposedEvaluate() == ValidatorResult.Valid);
        }

        [Fact]
        public void CustomRegexFieldValidator_Name_IsValid()
        {
            var customMandatoryLinkField = new CustomRegexFieldValidator();
            Assert.False(string.IsNullOrEmpty(customMandatoryLinkField.Name));
            Assert.Equal("Regex Field Validator", customMandatoryLinkField.Name);
        }

        public ValidatorResult ExposedEvaluate()
        {
            return base.Evaluate();
        }

        private ValidatorResult CustomRegexFieldValidatorTest(string pattern)
        {
            var customRegexFieldValidator = Substitute.For<CustomRegexFieldValidatorTests>();
            customRegexFieldValidator.ControlValidationValue.Returns(pattern);
            customRegexFieldValidator.Parameters.Add("templateid", string.Empty);

            return customRegexFieldValidator.ExposedEvaluate();
        }
    }
}
