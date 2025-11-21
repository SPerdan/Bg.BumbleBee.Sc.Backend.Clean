using BG.Foundation.BumbleBeeScSettings.Models;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class PropertyFloorPlanItem
    {
        public string Title { get; set; }
        public Image Image { get; set; }
        public int ItemPosition { get; set; }
    }
}