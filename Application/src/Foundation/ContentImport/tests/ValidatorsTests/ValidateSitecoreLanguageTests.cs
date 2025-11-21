using BG.Foundation.ContentImport.Models;
using BG.Foundation.ContentImport.Validators;
using Xunit;

namespace BG.Foundation.ContentImport.Tests.ValidatorsTests
{
    public class ValidateSitecoreLanguageTests
    {
        private readonly string _defaultLanguage = "en";
        private readonly string _validLanguage = "zh-CN";
        private readonly string _invalidLanguage = "invalidLang";

        [Fact]
        public void ValidateSitecoreLanguage_IsValid()
        {
            var propertyItem = new PropertyItem() {SourceLanguage = _validLanguage};

            propertyItem.IsValid(out var propertyStatus);

            Assert.NotNull(propertyStatus);
            Assert.Equal(_validLanguage, propertyStatus.Language);
        }

        [Fact]
        public void ValidateSitecoreLanguage_Invalid()
        {
            var propertyItem = new PropertyItem(){SourceLanguage = _invalidLanguage};

            propertyItem.IsValid(out var propertyStatus);

            Assert.NotNull(propertyStatus);
            Assert.Equal(_defaultLanguage, propertyStatus.Language);
        }

        [Fact]
        public void ValidateSitecoreLanguage_LanguageIsNull()
        {
            var propertyItem = new PropertyItem();

            propertyItem.IsValid(out var propertyStatus);

            Assert.NotNull(propertyStatus);
            Assert.Equal(_defaultLanguage, propertyStatus.Language);
        }
    }
}