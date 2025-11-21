using Sitecore.Diagnostics;
using Sitecore.Globalization;
using System;
using System.ComponentModel.DataAnnotations;

namespace BG.Foundation.ContentImport.Validators
{
    public class ValidateSitecoreLanguageAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            var language = value as string;

            return string.IsNullOrEmpty(language) || LanguageIsValid(language);
        }

        private bool LanguageIsValid(string language)
        {
            return Language.TryParse(language, out _);
        }
    }
}