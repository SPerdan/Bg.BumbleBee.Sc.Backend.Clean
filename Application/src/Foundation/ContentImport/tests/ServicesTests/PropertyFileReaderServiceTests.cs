using BG.Foundation.ContentImport.Services;
using Microsoft.Practices.EnterpriseLibrary.Common.Utility;
using System.Linq;
using System.Reflection;
using Xunit;

namespace BG.Foundation.ContentImport.Tests.ServicesTests
{
    public class PropertyFileReaderServiceTests
    {
        private readonly string _fileName = "property-import-test-file.xlsx";
        private readonly string _embeddedResourcesNamespace = "BG.Foundation.ContentImport.Tests.EmbeddedResources";
        private string ResourceName => $"{_embeddedResourcesNamespace}.{_fileName}";

        [Fact]
        public void PropertyFileReaderService_Import_AllSourceFieldsAreValid()
        {
            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName);

            var propertyItems = new PropertyFileReaderService().GetItems(stream, true);

            propertyItems.ForEach(x => Assert.NotNull(x.SourceFieldHeaderMediaItem));

            foreach (var propertyItem in propertyItems)
            {
                Assert.NotNull(propertyItem.SourceFieldHeaderMediaItem);
                Assert.NotNull(propertyItem.SourceFieldBodyBulletPoints);
                Assert.NotNull(propertyItem.SourceFieldBodyText);
                Assert.NotNull(propertyItem.SourceFieldBrochureArticles);
                Assert.NotNull(propertyItem.SourceFieldMarketingMediaItems);
                Assert.NotNull(propertyItem.SourceFieldBrochureNumber);
                Assert.NotNull(propertyItem.SourceFieldDevelopmentArticleId);
                Assert.NotNull(propertyItem.SourceFieldPlotCode);
                Assert.NotNull(propertyItem.SourceFieldSiteCode);
                Assert.NotNull(propertyItem.SourceLanguage);
            }
        }

        [Fact]
        public void PropertyFileReaderService_ImportStream_IsNull()
        {
            var propertyItems = new PropertyFileReaderService().GetItems(null, true);

            Assert.False(propertyItems.Any());
        }
    }
}