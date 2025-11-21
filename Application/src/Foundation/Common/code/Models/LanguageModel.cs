using Sitecore.Globalization;
using System.Diagnostics.CodeAnalysis;
using BG.Foundation.BumbleBeeScSettings.Models;

namespace BG.Foundation.Common.Models
{
    [ExcludeFromCodeCoverage]
    public class LanguageModel
    {
        public Language LanguageItem { get; set; }

        public Image FlagIcon { get; set; }

        public string Name { get; set; }

        public bool IsActive => LanguageItem == Sitecore.Context.Language;
    }
}