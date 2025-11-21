using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
	public class PropertyFloorPlanControllerTests : IDisposable
    {
	    private readonly Db _db;

	    public void Dispose()
	    {
		    Dispose(true);
		    GC.SuppressFinalize(this);
	    }

	    protected virtual void Dispose(bool disposing)
	    {
		    // clean up code
		    if (!disposing || _db == null)
		    {
			    return;
		    }
		    _db.Dispose();
	    }

	    public PropertyFloorPlanControllerTests()
	    {
		    _db = new Db();
	    }

        [Fact]
        public void PropertyFloorPlan_Default_ReturnsResult()
        {
            // Arrange
            var propertyid = ID.NewID.ToString();
            var queryString = "propertyid=" + propertyid;

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            var substitutePropertyFloorPlan = Substitute.For<IPropertyFloorPlanService>();
            substitutePropertyFloorPlan.GetPropertyFloorPlan(new ID(propertyid)).Returns(new PropertyFloorPlan());

            var propertyFloorPlanController = new PropertyFloorPlanController(substitutePropertyFloorPlan);
            var dbDatasource = new DbItem("PropertyPlan", ID.NewID);
            _db.Add(dbDatasource);

            var floorPlan = _db.GetItem(dbDatasource.ID);
            Context.Item = floorPlan;
            // Act

            var result = propertyFloorPlanController.PropertyFloorPlan();
	            // Assert
	            Assert.NotNull(result);
        }

    }
}
