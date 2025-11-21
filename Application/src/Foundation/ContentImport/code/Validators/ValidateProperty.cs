using BG.Foundation.ContentImport.Enums;
using BG.Foundation.ContentImport.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace BG.Foundation.ContentImport.Validators
{
    public static class ValidateProperty
    {
        public static bool IsValid(this PropertyItem propertyItem, out PropertyImportStatus propertyImportStatus)
        {
            propertyImportStatus = new PropertyImportStatus();

            if (ValidateFields(propertyItem, out var result))
            {
                return true;
            }

            propertyImportStatus.Status = ImportStatus.NotValid;
            propertyImportStatus.DevelopmentArticleId = propertyItem.SourceFieldDevelopmentArticleId;
            propertyImportStatus.DevelopmentName = propertyItem.DevelopmentName;
            propertyImportStatus.PropertyName = propertyItem.ItemName;
            propertyImportStatus.ErrorMessages.AddRange(result.Select(validationResult => validationResult.ErrorMessage));
            propertyImportStatus.Language = propertyItem.Language.CultureInfo.Name;
            
            return false;
        }

        private static bool ValidateFields<T>(T obj, out ICollection<ValidationResult> results)
        {
            results = new List<ValidationResult>();

            return Validator.TryValidateObject(obj, new ValidationContext(obj), results, true);
        }
    }
}