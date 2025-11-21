using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using NSubstitute;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class RelatedDevelopmentsControllerTests : IDisposable
    {
        Db _db { get; set; }

        private readonly IRelatedDevelopmentsService _relatedDevelopmentsService;

        public RelatedDevelopmentsControllerTests()
        {
            _db = new Db();
            _relatedDevelopmentsService = Substitute.For<IRelatedDevelopmentsService>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            _db.Dispose();
        }

        [Fact]
        public void GetRelatedDevelopments_Default_ReturnsValue()
        {
            // Arrange 
            _relatedDevelopmentsService.GetRelatedDevelopments().ReturnsForAnyArgs(SetModel());
            var relatedDevelopmentsController = new RelatedDevelopmentsController(_relatedDevelopmentsService);

            // Act
            var result = relatedDevelopmentsController.GetRelatedDevelopments();

            // Assert
            Assert.NotNull(result);
        }

        private RelatedDevelopments SetModel()
        {
            var dbDatasourceItem = new DbItem("RelatedDevelopments", Templates.RelatedDevelopments.ID)
            {
                new DbField("Title", Templates.RelatedDevelopments.Fields.Title)
                {
                    Value = "These may be of interest"
                }
            };

            _db.Add(dbDatasourceItem);
            var datasourceItem = _db.GetItem(dbDatasourceItem.ID);

            return new RelatedDevelopments
            {
                DataSourceItem = datasourceItem,
                Developments = DevelopmentsHelper.PopulateFakeResults()
            };
        }
    }
}
