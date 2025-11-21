using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Navigation.Models
{
    [ExcludeFromCodeCoverage]
    public class BreadcrumbsModel
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public bool Active { get; set; }

    }
}