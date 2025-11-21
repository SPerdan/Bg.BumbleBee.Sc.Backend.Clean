using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ContentImport.Models
{
    [ExcludeFromCodeCoverage]
    public class ProcessSettings
    {
        public bool SkipHidden { get; set; }
        public bool Editable { get; set; } = false;
    }
}