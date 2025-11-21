using BG.Foundation.ContentImport.Validators;
using System.Diagnostics.CodeAnalysis;
using System.Web;

namespace BG.Foundation.InteractiveBrochuresImport.Models
{
    [ExcludeFromCodeCoverage]
    public class ImportModel
    {
        public ImportModel()
        {
            ImportStatus = new ImportStatus();
        }

        public ImportStatus ImportStatus { get; set; }

        [ValidateFileType(types: "zip", ErrorMessage = "Interactive Brochures need to be uploaded as a compressed zip file!")]

        public HttpPostedFileBase File { get; set; }

        public bool Imported  { get; set; }

        public string ImportedSitecoreItemPath { get; set; }

        public string InteractiveBrochuresUrl { get; set; }
    }
}