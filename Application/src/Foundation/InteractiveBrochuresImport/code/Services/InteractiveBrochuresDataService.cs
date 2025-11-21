using BG.Foundation.BumbleBeeScSettings.Services;
using BG.Foundation.InteractiveBrochuresImport.Models;
using Sitecore.Data;

namespace BG.Foundation.InteractiveBrochuresImport.Services
{
    public class InteractiveBrochuresDataService : ItemDataService<InteractiveBrochuresItem>, IInteractiveBrochuresDataService
    {
        public override ID BaseTemplate { get; }
    }
}