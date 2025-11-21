using BG.Foundation.ContentImport.Validators;
using System.Diagnostics.CodeAnalysis;
using System.Web;

namespace BG.Foundation.ContentImport.Models
{
    [ExcludeFromCodeCoverage]
    public class ImportModel
    {
        public ImportModel()
        {
            ImportStatus = new PropertiesImportStatus();
        }

        [ValidateFileType(types: "xlt,xls,xlsx", ErrorMessage = "Please select a file with one of the following extensions: xlt | xls | xlsx !")]
        public HttpPostedFileBase File { get; set; }

        public PropertiesImportStatus ImportStatus { get; set; }
    }
}