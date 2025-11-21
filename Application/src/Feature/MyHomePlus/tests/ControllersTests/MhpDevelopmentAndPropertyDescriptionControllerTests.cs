using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Models;
using BG.Feature.MyHomePlus.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests
{
    public class MhpDevelopmentAndPropertyDescriptionControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly IMhpDevelopmentAndPropertyDescriptionService _substituteMhpDevelopmentAndPropertyDescriptionService;
        public MhpDevelopmentAndPropertyDescriptionControllerTests()
        {
            _db = new Db();
            _substituteMhpDevelopmentAndPropertyDescriptionService = Substitute.For<IMhpDevelopmentAndPropertyDescriptionService>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void GetDescription_Default_ReturnsNotNull()
        {
            var dbItem = new DbItem("SomeDevelopmentPage", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var descriptionModel = new DevelopmentAndPropertyDescription()
            {
                Address = "address",
                AncestorItem = null,
                CurrentItem = item,
                Description = "Description",
                Title = "page title"
            };

            _substituteMhpDevelopmentAndPropertyDescriptionService.GetDevelopmentAndPropertyDescriptionFields()
                .ReturnsForAnyArgs(descriptionModel);

            var descriptionController =
                new MhpDevelopmentAndPropertyDescriptionController(_substituteMhpDevelopmentAndPropertyDescriptionService);

            var result = descriptionController.GetDescription();

            Assert.NotNull(result);
        }
    }
}
