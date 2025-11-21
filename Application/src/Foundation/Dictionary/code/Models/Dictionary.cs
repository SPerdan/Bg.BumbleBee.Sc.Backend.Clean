using Sitecore.Data.Items;
using Sitecore.Sites;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Dictionary.Models
{
    [ExcludeFromCodeCoverage]
    public class Dictionary
    {
        public Item Root { get; set; }
        public bool AutoCreate { get; set; }
        public SiteContext Site { get; set; }
    }
}