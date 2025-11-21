using BG.Foundation.MediaSettings.Infrastructure;
using NSubstitute;
using NSubstitute.Extensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Resources.Media;
using System.IO;
using Xunit;

namespace BG.Foundation.MediaSettings.Tests.Infrastructure
{
    public class CustomMediaCreatorTests : CustomMediaCreator
    {


        [Fact]
        public void CustomMediaCreatorTests_CreateFromStream_NotNull()
        {
            var itemName = "Item~Name";
            var expectedItemName = "Item-Name";
            var customMediaCreator = Substitute.ForPartsOf<CustomMediaCreatorTests>();
            var mediaCreatorOptions = Substitute.For<MediaCreatorOptions>();
            var stream = Substitute.For<Stream>();
            var dbItem = new DbItem(itemName, ID.NewID);
            var db = new Db { dbItem };
            var item = db.GetItem(dbItem.ID);

            // NSubstitute return configuration
            customMediaCreator.Configure().BaseCreateFromStream(stream, $"filePath/{itemName}.yml", mediaCreatorOptions).Returns(item);
            mediaCreatorOptions.Destination.Returns("/");

            var itm = customMediaCreator.CreateFromStream(stream, $"filePath/{itemName}.yml", mediaCreatorOptions);

            Assert.NotNull(itm);
            Assert.Equal(mediaCreatorOptions.Destination, $"/{expectedItemName}");
        }
    }
}
