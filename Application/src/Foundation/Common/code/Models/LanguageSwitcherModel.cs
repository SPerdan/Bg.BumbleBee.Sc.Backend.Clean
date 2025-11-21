using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Common.Models
{
    [ExcludeFromCodeCoverage]
    public class LanguageSwitcherModel
    {
        public IEnumerable<LanguageModel> Languages { get; set; } = new List<LanguageModel>();

        public bool IsActive { get; set; } = false;
    }
}