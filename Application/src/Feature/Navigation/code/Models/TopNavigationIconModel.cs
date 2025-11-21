using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Navigation.Models
{
    [ExcludeFromCodeCoverage]
    public class TopNavigationIconModel
    {
        public string IconName { get; set; }
        public string Title { get; set; }
        public string IconId { get; set; }
        public string Url { get; set; }
    }
}