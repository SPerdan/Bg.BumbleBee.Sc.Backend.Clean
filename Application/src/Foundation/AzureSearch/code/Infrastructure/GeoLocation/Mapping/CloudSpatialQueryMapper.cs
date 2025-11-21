using Sitecore.ContentSearch.Azure.Query;
using Sitecore.ContentSearch.Linq.Nodes;
using System.Diagnostics.CodeAnalysis;
using WithinRadiusNode = BG.Foundation.AzureSearch.Infrastructure.Geolocation.Nodes.WithinRadiusNode;

namespace BG.Foundation.AzureSearch.Infrastructure.Geolocation.Mapping
{
    [ExcludeFromCodeCoverage]
    public class CloudSpatialQueryMapper : CloudQueryMapper
    {
        public CloudSpatialQueryMapper(CloudIndexParameters parameters) : base(parameters)
        {
        }

        protected override string HandleCloudQuery(QueryNode node, CloudQueryMapperState mappingState)
        {
            if (node.NodeType == QueryNodeType.Custom && node is WithinRadiusNode radiusNode)
            {
                return VisitWithinRadius(radiusNode, mappingState);
            }

            return base.HandleCloudQuery(node, mappingState);
        }

        protected virtual string VisitWithinRadius(WithinRadiusNode radiusNode, CloudQueryMapperState state)
        {
            var orderBy = string.Empty;

            if ((bool)radiusNode.DistanceSort)
            {
                orderBy = $"&$orderby=geo.distance({radiusNode.FieldName}, geography'POINT({radiusNode.Longitude} {radiusNode.Latitude})') asc";
            }

            var queryText = $"&search=*&$top={radiusNode.MaxResults}&$filter=geo.distance({radiusNode.FieldName}, geography'POINT({radiusNode.Longitude} {radiusNode.Latitude})') le {radiusNode.Radius}{orderBy}";

            return queryText;
        }
    }
}