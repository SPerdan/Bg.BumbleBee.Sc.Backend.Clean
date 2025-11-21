using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.BumbleBeeScSettings.Models
{
    [ExcludeFromCodeCoverage]
    public class BaseItemModel
    {
        public ID Id { get; set; }
        public virtual ID TemplateId { get; set; }
        public ID ParentId { get; set; }
        public virtual string ItemName { get; set; }
    }
}