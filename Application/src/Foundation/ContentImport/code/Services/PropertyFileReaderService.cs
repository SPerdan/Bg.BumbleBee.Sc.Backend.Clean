using BG.Foundation.ContentImport.Models;
using BG.Foundation.ContentImport.Processors;
using System.Collections.Generic;
using System.IO;

namespace BG.Foundation.ContentImport.Services
{
    public class PropertyFileReaderService : IPropertyFileReaderService
    {
        private readonly ExcelProcessor _excelProcessor;

        public PropertyFileReaderService()
        {
            _excelProcessor = new ExcelProcessor();
        }

        public IList<PropertyItem> GetItems(Stream stream, bool skipHiddenLines)
        {
            if (stream == null)
            {
                return new List<PropertyItem>();
            }

            var processSettings = new ProcessSettings()
            {
                SkipHidden = skipHiddenLines
            };

            var items = _excelProcessor.Process<PropertyItem>(stream, processSettings);

            return items;
        }
    }
}