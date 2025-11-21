using BG.Foundation.InteractiveBrochuresImport.Models;

namespace BG.Foundation.InteractiveBrochuresImport.Services
{
    public interface IInteractiveBrochuresImportService
    {
        ImportStatus ImportItem(ImportModel importModel);
    }
}