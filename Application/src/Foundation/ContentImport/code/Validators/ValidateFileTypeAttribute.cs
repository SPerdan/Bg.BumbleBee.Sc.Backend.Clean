using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Sitecore.Diagnostics;

namespace BG.Foundation.ContentImport.Validators
{
    public class ValidateFileTypeAttribute : ValidationAttribute
    {
        private readonly List<string> _types;

        public ValidateFileTypeAttribute(string types)
        {
            _types = types.Split(',').ToList();
        }

        public override bool IsValid(object value)
        {
            var isValid = false;
            var file = value as HttpPostedFileBase;

            if (IsFileTypeValid(file))
            {
                isValid = true;
            }

            return isValid;
        }

        private bool IsFileTypeValid(HttpPostedFileBase file)
        {
            var isValid = false;

            try
            {
                if (_types.Contains(System.IO.Path.GetExtension(file.FileName).Substring(1)))
                {
                    isValid = true;
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Unable to get Extension of the file {file?.FileName}", ex, this);
            }

            return isValid;
        }
    }
}