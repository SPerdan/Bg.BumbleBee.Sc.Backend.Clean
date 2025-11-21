using DocumentFormat.OpenXml.Spreadsheet;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ContentImport.Models
{
    [ExcludeFromCodeCoverage]
    public class ExcelData
    {
        public Columns ColumnConfigurations { get; set; }
        public List<string> Headers { get; set; }
        public List<List<string>> DataRows { get; set; }
        public string SheetName { get; set; }

        public ExcelData()
        {
            Headers = new List<string>();
            DataRows = new List<List<string>>();
        }
    }
}