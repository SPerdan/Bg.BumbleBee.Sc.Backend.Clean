using BG.Foundation.InteractiveBrochuresImport.Models;
using Sitecore.Data;
using Sitecore.Globalization;

namespace BG.Foundation.InteractiveBrochuresImport.Services
{
    public interface IInteractiveBrochuresDataService
    {
        ID BaseTemplate { get; }
        InteractiveBrochuresItem CreateItem(InteractiveBrochuresItem model, Language language);
    }
}