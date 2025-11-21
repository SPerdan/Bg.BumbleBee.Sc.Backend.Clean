using Sitecore.ContentSearch.Azure.Query;
using Sitecore.ContentSearch.Linq.Nodes;
using System.Diagnostics.CodeAnalysis;
using WithinRadiusNode = BG.Foundation.AzureSearch.Infrastructure.Geolocation.Nodes.WithinRadiusNode;

namespace BG.Foundation.AzureSearch.Infrastructure.Geolocation.Mapping
{
    [ExcludeFromCodeCoverage]
    public class SpatialCloudQueryOptimizer : CloudQueryOptimizer
    {
        protected override QueryNode Visit(QueryNode node, CloudQueryOptimizerState state)
        {
            if (node.NodeType == QueryNodeType.Custom && node is WithinRadiusNode radiusNode)
            {
                return VisitWithinRadius(radiusNode);
            }

            return base.Visit(node, state);
        }


        private QueryNode VisitWithinRadius(WithinRadiusNode radiusNode)
        {
            return new WithinRadiusNode(radiusNode.Latitude, radiusNode.Longitude, radiusNode.FieldName, radiusNode.Radius, radiusNode.DistanceSort, radiusNode.MaxResults);
        }
    }
}