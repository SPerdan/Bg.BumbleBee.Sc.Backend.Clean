using BG.Foundation.Utilities.Extensions;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Foundation.Utilities.Tests.ExtensionsTests
{
    public class ObjectExtensionsTests
    {
        private const string Location = "london";
        private const string Price = "500000";

        private const string SearchLocationKey = "searchlocation";
        private const string SearchPriceKey = "searchprice";

        [Fact]
        public void GetPropertyDictionary_Default_ReturnsValue()
        {
            var propertiesNames = new List<string>
            {
                SearchLocationKey, SearchPriceKey
            };

            var searchParams = SetSearchParameters().ToList();

            var result = searchParams.FirstOrDefault().GetPropertyDictionary(propertiesNames);

            Assert.NotNull(result);
            Assert.Equal(Location, result[SearchLocationKey]);
            Assert.Equal(Price, result[SearchPriceKey]);
        }

        private static IEnumerable<object> SetSearchParameters()
        {
            return new List<object>
            {
                new 
                {
                    Id = 0,
                    SearchPropertyType = "flat",
                    SearchBedrooms = "3",
                    SearchLocation = Location,
                    SearchPrice = Price
                }
            };
        }
    }
}
