using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.ExtensionsTests
{
    public class MediaItemHelperTests
    {
        public static IEnumerable<object[]> GetItems()
        {
            // Arrange
            var db = new Db();
            var dbMediaItem = new DbItem("my-image", ID.NewID);
            db.Add(dbMediaItem);

            var data = new List<object[]>
            {
                new object[] { db.GetItem(dbMediaItem.ID) },
                new object[] { null }
            };

            return data;
        }

        [Theory]
        [MemberData(nameof(GetItems))]
        public void MediaItemHelper_CompromisedMediaItem_ReturnsNull(Item item)
        {
            // Act
            var mediaItemUrl = MediaItemHelper.GetMediaUrl(item);

            // Assert
            Assert.Null(mediaItemUrl);
        }
    }
}
