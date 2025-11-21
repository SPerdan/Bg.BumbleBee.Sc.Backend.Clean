using Sitecore.DataExchange;
using Sitecore.Services.Core.Model;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.DataExchange.PublishStep
{
    [ExcludeFromCodeCoverage]
    public class PublishItemSettings : IPlugin
    {
        public ItemModel ItemModel { get; set; }
        public string[] TargetDatabaseNames { get; set; }
        public bool PublishSubitems { get; set; }
        public static bool NewItems { get; set; } = false;
    }
}