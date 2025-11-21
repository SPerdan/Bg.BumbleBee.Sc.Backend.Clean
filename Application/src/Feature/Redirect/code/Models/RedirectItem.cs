using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Redirect.Models
{
    [ExcludeFromCodeCoverage]
    public class RedirectItem
    {
        public string TargetItemId { get; set; }

        public string RedirectUrl { get; set; }
    }
}