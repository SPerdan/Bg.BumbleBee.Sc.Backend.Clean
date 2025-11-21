using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class RegisterInterest
    {
        public Item ContainerDataSource { get; set; }

        public string FormRenderingId { get; set; }

        public string FormDataSourceId { get; set; }
    }
}