using BG.Foundation.Forms.Tests.Mocks.Controllers;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.ExperienceForms.Mvc;
using Sitecore.ExperienceForms.Mvc.Models;
using Sitecore.ExperienceForms.Mvc.Pipelines.RenderForm;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Xunit;

namespace BG.Foundation.Forms.Tests.PipelinesTests
{
    public class InitializeAjaxOptionsTests : IDisposable
    {
        private readonly Db _db;
        private readonly IFormRenderingContext _substituteFormRenderingContext;

        private FakeSiteContext SiteContext { get; }

        public InitializeAjaxOptionsTests()
        {
            _db = new Db();
            SiteContext = SetFakeContext();

            _substituteFormRenderingContext = Substitute.For<IFormRenderingContext>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && _db != null)
            {
                _db.Dispose();
            }
        }

        [Fact]
        public void InitializeAjaxOptions_Default_NoValue()
        {
            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var controller = SetController();
            var viewDataContainer = new ViewDataContainer(new ViewDataDictionary());
            var viewResult = SetViewResult(controller);
            var viewData = new ViewDataDictionary();

            StringWriter stringWriter;
            using (stringWriter = new StringWriter())
            {
                var viewContext = new ViewContext(
                    controller.ControllerContext,
                    viewResult.View,
                    viewData,
                    controller.ControllerContext.Controller.TempData,
                    stringWriter);

                var renderFormEventArgs = new RenderFormEventArgs(new HtmlHelper(viewContext, viewDataContainer))
                {
                    ViewModel = new FormViewModel
                    {
                        IsAjax = true
                    },
                    IsPost = false,
                    QueryString = { { "my-test", "my-value" } },

                };

                using (new SiteContextSwitcher(SiteContext))
                {
                    Context.Item = item;
                    var initializeAjaxOptions = new Pipelines.InitializeAjaxOptions(_substituteFormRenderingContext);
                    initializeAjaxOptions.Process(renderFormEventArgs);

                    Assert.NotNull(renderFormEventArgs.QueryString);
                    Assert.Contains(Constants.SetParametersConstants.ContextItem, renderFormEventArgs.QueryString.Keys);
                }
            }
        }

        private static ViewResult SetViewResult(TestController controller)
        {
            var actionResult = controller.Index();

            // Verify
            var viewResult = actionResult as ViewResult;

            if (viewResult != null && viewResult.View == null)
            {
                viewResult.View = new RazorView(controller.ControllerContext, "~/Views/TestView.cshtml", string.Empty, false, new List<string>());
            }

            return viewResult;
        }

        private static TestController SetController()
        {
            var fakeControllerContext = Substitute.For<ControllerContext>();
            var fakeRequest = Substitute.For<HttpRequestBase>();
            var context = Substitute.For<HttpContextBase>();

            var data = new Dictionary<string, object>
            {
                {"server.LocalIpAddress", "127.0.0.1"},
                {"server.RemoteIpAddress",  "127.0.0.1"},
                {"server.IsLocal", true }
            };
            context.Items["owin.Environment"] = data;

            fakeRequest.IsAuthenticated.ReturnsForAnyArgs(false);
            context.Request.Returns(fakeRequest);

            fakeControllerContext.HttpContext.ReturnsForAnyArgs(context);

            var request = new HttpRequest("", "http://tempuri.org", string.Empty)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };

            HttpContext.Current = new HttpContext(
                request,
                new HttpResponse(new StringWriter())
            );
            var controller = new TestController();

            controller.ControllerContext = new ControllerContext(context, new RouteData(), controller);
            controller.Url = Substitute.For<UrlHelper>();
            controller.Url.Action(Arg.Any<string>(), Arg.Any<string>(), new RouteData()).ReturnsForAnyArgs("MyAction");

            return controller;
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }
    }
}
