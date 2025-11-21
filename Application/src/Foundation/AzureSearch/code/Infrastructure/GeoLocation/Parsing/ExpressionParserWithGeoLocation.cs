using BG.Foundation.AzureSearch.Models.GeoLocation;
using Sitecore.ContentSearch.Linq.Common;
using Sitecore.ContentSearch.Linq.Nodes;
using Sitecore.ContentSearch.Linq.Parsing;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace BG.Foundation.AzureSearch.Infrastructure.Geolocation.Parsing
{
    [ExcludeFromCodeCoverage]
    public class ExpressionParserWithGeoLocation : ExpressionParser
    {
        public ExpressionParserWithGeoLocation(Type elementType, Type itemType, FieldNameTranslator fieldNameTranslator)
            : base(elementType, itemType, fieldNameTranslator) { }

        protected override QueryNode VisitMethodCall(MethodCallExpression methodCall)
        {
            var method = methodCall.Method;

            return method.DeclaringType == typeof(GeoLocationModel) ? VisitLocationPointMethods(methodCall) : base.VisitMethodCall(methodCall);
        }

        protected QueryNode VisitLocationPointMethods(MethodCallExpression methodCall)
        {
            switch (methodCall.Method.Name)
            {
                case "WithinRadius":
                    return VisitWithinRadiusMethod(methodCall);
            }

            throw new NotSupportedException(Constants.ErrorMessages.UnsupportedExtensionMethod + methodCall.Method.Name);
        }

        protected override QueryNode VisitWithinRadiusMethod(MethodCallExpression methodCall)
        {
            var nodeLatitude = Visit(GetArgument(methodCall.Arguments, Constants.Geolocation.NodeLatitudeIndex));
            var nodeLongitude = Visit(GetArgument(methodCall.Arguments, Constants.Geolocation.NodeLongitudeIndex));
            var fieldName = Visit(GetArgument(methodCall.Arguments, Constants.Geolocation.FieldNameIndex));
            var nodeRadius = Visit(GetArgument(methodCall.Arguments, Constants.Geolocation.NodeRadiusIndex));
            var nodeSortByDistance = Visit(GetArgument(methodCall.Arguments, Constants.Geolocation.NodeSortByDistanceIndex));
            var maxResults = Visit(GetArgument(methodCall.Arguments, Constants.Geolocation.MaxResultsIndex));
            var sortByDistanceValue = GetConstantValue<object>(nodeSortByDistance);

            var fieldN = GetConstantValue<string>(fieldName);
            var latitudeValue = GetConstantValue<object>(nodeLatitude);
            var longitudeValue = GetConstantValue<object>(nodeLongitude);
            var radiusValue = GetConstantValue<object>(nodeRadius);
            var maxValue = GetConstantValue<object>(maxResults);

            return new Nodes.WithinRadiusNode(latitudeValue, longitudeValue, fieldN, radiusValue, sortByDistanceValue, maxValue);
        }
    }
}