using System;
using System.Text.RegularExpressions;

namespace BG.Foundation.Utilities.Extensions
{
    public static class RegexValidationHelper
    {
        public static bool VerifyRegEx(string regexPattern)
        {
            bool isValid = true;

            if ((regexPattern != null) && (regexPattern.Trim().Length > 0))
            {
                try
                {
                    Regex.Match("", regexPattern);
                }
                catch (ArgumentException)
                {
                    isValid = false;
                }
            }
            else
            {
                isValid = false;
            }

            return isValid;
        }
    }
}