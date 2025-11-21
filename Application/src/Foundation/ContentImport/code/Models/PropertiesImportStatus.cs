using BG.Foundation.ContentImport.Enums;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ContentImport.Models
{
    [ExcludeFromCodeCoverage]
    public class PropertiesImportStatus
    {
        public PropertiesImportStatus()
        {
            PropertyImportStatuses = new List<PropertyImportStatus>();
        }

        public Status Status { get; set; }
        
        public string ErrorMessage { get; set; }

        public List<PropertyImportStatus> PropertyImportStatuses { get; set; }
    }
}