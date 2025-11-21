using BG.Foundation.BumbleBeeScSettings.CustomFieldValidationRules;
using NSubstitute;
using Sitecore.Data.Validators;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.CustomFieldValidationRulesTests
{
    public class CustomMandatoryLinkFieldTests : CustomMandatoryLinkField
    {
        private const string _invalidMediaUrl = "<link text=\"\" anchor=\"\" linktype=\"media\" class=\"\" title=\"\"  querystring=\"\" />";

        private const string _externalValidUrl = "<link linktype=\"external\" url=\"https:domain.com\"/>";
        private const string _externalInvalidUrl = "<link linktype=\"external\"/>";
        private const string _internalValidUrl = "<link text=\"\" anchor=\"\" linktype=\"internal\" class=\"\" title=\"\"  querystring=\"\" id=\"{471F7567-62B0-414E-BF98-E3AB009B12BA}\" />";
        private const string _mediaValidUrl = "<link text=\"\" anchor=\"\" linktype=\"media\" class=\"\" title=\"\"  querystring=\"\" id=\"{471F7567-62B0-414E-BF98-E3AB009B12BA}\" />";
        private const string _internalInvalidUrl = "<link text=\"\" anchor=\"\" linktype=\"internal\" class=\"\" title=\"\"  querystring=\"\" />";

        [Fact]
        public void CustomMandatoryLinkField_ExternalLink_Valid()
        {
            Assert.True(CustomMandatoryLinkFieldTest(_externalValidUrl) == ValidatorResult.Valid);
        }

        [Fact]
        public void CustomMandatoryLinkField_ExternalLink_Invalid()
        {
            Assert.False(CustomMandatoryLinkFieldTest(_externalInvalidUrl) == ValidatorResult.Valid);
        }

        [Fact]
        public void CustomMandatoryLinkField_InternalLink_Valid()
        {
            Assert.True(CustomMandatoryLinkFieldTest(_internalValidUrl) == ValidatorResult.Valid);
        }

        [Fact]
        public void CustomMandatoryLinkField_MediaLink_IsValid()
        {
            Assert.True(CustomMandatoryLinkFieldTest(_mediaValidUrl) == ValidatorResult.Valid);
        }

        [Fact]
        public void CustomMandatoryLinkField_Name_IsValid()
        {
            var customMandatoryLinkField = new CustomMandatoryLinkField();
            Assert.False(string.IsNullOrEmpty(customMandatoryLinkField.Name));
            Assert.Equal("Required Field Validator", customMandatoryLinkField.Name);
        }

        [Fact]
        public void CustomMandatoryLinkField_Link_NotValid()
        {
            Assert.False(CustomMandatoryLinkFieldTest(_invalidMediaUrl) == ValidatorResult.Valid);
        }

        [Fact]
        public void CustomMandatoryLinkField_InternalLink_Invalid()
        {
            Assert.False(CustomMandatoryLinkFieldTest(_internalInvalidUrl) == ValidatorResult.Valid);
        }

        public ValidatorResult ExposedEvaluate()
        {
            return base.Evaluate();
        }

        private ValidatorResult CustomMandatoryLinkFieldTest(string url)
        {
            var customMandatoryLinkField = Substitute.For<CustomMandatoryLinkFieldTests>();
            customMandatoryLinkField.ControlValidationValue.Returns(url);

            return customMandatoryLinkField.ExposedEvaluate();
        }
    }
}
