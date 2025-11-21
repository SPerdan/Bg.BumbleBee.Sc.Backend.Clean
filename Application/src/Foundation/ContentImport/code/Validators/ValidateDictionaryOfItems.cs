using Sitecore.Data;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace BG.Foundation.ContentImport.Validators
{
    public class ValidateDictionaryOfItemsAttribute : ValidationAttribute
    {
        public string ErrorMessageTemplate { get; set; }

        public override bool IsValid(object value)
        {
            var isValid = true;
            var ids = value as Dictionary<string, ID>;
            var errorMessages = new StringBuilder();

            if (ids == null)
            {
                return true;
            }

            foreach (var key in ids.Keys.Where(key => ID.IsNullOrEmpty(ids[key])))
            {
                isValid = false;

                errorMessages.AppendLine(string.Format(ErrorMessageTemplate, EscapeCurlyBraces(key)));
            }

            ErrorMessage = errorMessages.ToString();

            return isValid;
        }

        private static string EscapeCurlyBraces(string key)
        {
            return key.Replace("{", "{{").Replace("}", "}}");
        }
    }
}