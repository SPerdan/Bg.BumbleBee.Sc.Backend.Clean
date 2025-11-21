using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GenericPageGrid.Model
{
    [ExcludeFromCodeCoverage]
    public class GenericPageGridQuery : IGenericPageGridQuery
    {
        public int Page { get; set; } = 1;
        public int NoOfResults { get; set; }
        public string QueryText { get; set; }
        public ID SourceItemID { get; set; }
    }
}