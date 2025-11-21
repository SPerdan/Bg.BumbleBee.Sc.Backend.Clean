using BG.Foundation.ContentImport.Models;
using System.Collections.Generic;
using System.IO;
using System.Web;

namespace BG.Foundation.ContentImport.Services
{
    public interface IPropertyFileReaderService
    {
        IList<PropertyItem> GetItems(Stream stream, bool skipHiddenLines);
    }
}
