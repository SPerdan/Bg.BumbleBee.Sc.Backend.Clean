using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using Sitecore.ExperienceForms.Processing;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.Forms.Extensions
{
    public static class SitecoreFormsExtension
    {
        public static string GetFormFieldValue(string fieldName, FormSubmitContext formSubmitContext)
        {
            var field = GetFieldByName(fieldName, formSubmitContext.Fields);
            if (field == null)
            {
                return string.Empty;
            }
            var value = GetValue(field);
            var fieldValue = value == null ? string.Empty : value.ToString();
            return fieldValue;
        }

        public static IViewModel GetFieldByName(string name, IEnumerable<IViewModel> fields)
        {
            return fields.FirstOrDefault(f => f.Name == name);
        }
        public static bool GetCheckBoxValue(string fieldName, FormSubmitContext formSubmitContext)
        {
            var isChecked = false;
            var fieldValue = SitecoreFormsExtension.GetFormFieldValue(fieldName, formSubmitContext);

            if (!string.IsNullOrWhiteSpace(fieldValue))
            {
                bool.TryParse(fieldValue, out isChecked);
            }

            return isChecked;
        }

        private static object GetValue(object field)
        {
            var type = field.GetType();
            if (!type.IsSubclassOf(typeof(InputViewModel<List<string>>)))
            {
                return field?.GetType().GetProperty(Constants.SitecoreFromsConstants.ValueProperty)?.GetValue(field, null)?.ToString() ?? string.Empty;
            }

            var values = (List<string>)field?.GetType().GetProperty(Constants.SitecoreFromsConstants.ValueProperty)?.GetValue(field, null);

            return values != null ? string.Join(", ", values) : string.Empty;
        }
    }
}