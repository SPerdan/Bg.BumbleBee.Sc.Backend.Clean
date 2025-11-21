using BG.Foundation.Utilities.Extensions;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.Utilities.Tests.ExtensionsTests
{
    public class DatetimeHelperTests
    {
        public static IEnumerable<object[]> GetItems()
        {
            // Arrange
            var st = "dd'st' MMMM yyyy";
            var nd = "dd'nd' MMMM yyyy";
            var rd = "dd'rd' MMMM yyyy";
            var th = "dd'th' MMMM yyyy";

            var data = new List<object[]>
            {
                new object[] { new DateTime(2020,01,1), st },
                new object[] { new DateTime(2020, 01, 21), st },
                new object[] { new DateTime(2020, 01, 31), st },
                new object[] { new DateTime(2020, 01, 2), nd },
                new object[] { new DateTime(2020, 01, 22), nd },
                new object[] { new DateTime(2020, 01, 3), rd },
                new object[] { new DateTime(2020, 01, 23), rd },
                new object[] { new DateTime(2020, 01, 4), th }
            };

            return data;
        }

        [Theory]
        [MemberData(nameof(GetItems))]
        public void GetLongSuffixedDateFormat_Datetime_ReturnsString(DateTime date, string format)
        {
            //Act
            var result = DatetimeHelper.GetLongSuffixedDateFormat(date);

            //Assert
            Assert.Equal(result, format);
        }
    }
}
