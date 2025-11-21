using BG.Foundation.BumbleBeeScSettings.Models;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.ConstructionProgress
{
    [ExcludeFromCodeCoverage]
    public class ConstructionProgressArticle
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Image Image { get; set; }
        public ViewButton ViewButton { get; set; }
    }
}