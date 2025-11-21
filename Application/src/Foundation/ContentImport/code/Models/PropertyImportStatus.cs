using BG.Foundation.ContentImport.Enums;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ContentImport.Models
{
    [ExcludeFromCodeCoverage]
    public class PropertyImportStatus
    {
        public PropertyImportStatus()
        {
            ErrorMessages = new List<string>();
        }

        public ImportStatus Status { get; set; }

        public string DevelopmentArticleId { get; set; }

        public string DevelopmentName { get; set; }

        public string PropertyName { get; set; }

        public List<string> ErrorMessages { get; set; }
        public string Language { get; set; }
    }
}