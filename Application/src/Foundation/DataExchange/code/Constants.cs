using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.DataExchange
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class PublishItemPipelineStep
        {
            public const string PublishingTarget = "Publishing Targets";
            public const string Item = "Item";
            public const string TargetDatabase = "Target database";
            public const string PublishSubitems = "Publish Subitems";
            public const string ItemLocation = "ItemLocation";
            public const string EndpointFrom = "EndpointFrom";
        }

        public static class CustomStringValueReader
        {
            public const string MissingName = "MISSING_NAME";
        }

        public static class CollectionMappingItems
        {
            public const string CollectionId = "Collection Id";
        }
    }
}