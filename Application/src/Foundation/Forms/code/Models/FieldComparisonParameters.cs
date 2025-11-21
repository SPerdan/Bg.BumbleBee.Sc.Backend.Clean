using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Forms.Models
{
    [ExcludeFromCodeCoverage]
    public class FieldComparisonParameters
    {
        public string OtherFieldId { get; set; }
        public string Operator { get; set; }
        public string CaseSensitive { get; set; }
    }
}