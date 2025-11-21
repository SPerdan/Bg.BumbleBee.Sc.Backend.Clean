using BG.Foundation.JsonResults.Models.TableConfigurations;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class GenericNews
    {
        public IEnumerable<GenericNewsArticle> News { set; get; }
        public ITableConfig Configuration { get; set; }
    }
}