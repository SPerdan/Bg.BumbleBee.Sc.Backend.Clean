using NSubstitute;
using Sitecore.ExperienceForms;
using Sitecore.ExperienceForms.Mvc.Models;
using Sitecore.ExperienceForms.Mvc.Pipelines.RenderForm;
using Sitecore.Mvc.Presentation;
using System.Collections.Specialized;
using System.Web.Mvc;
using Xunit;

namespace BG.Foundation.Forms.Tests.PipelinesTests
{
    public class SetFormParametersTests
    {
        private readonly IQueryStringProvider _substituteQueryStringProvider;

        public SetFormParametersTests()
        {
            _substituteQueryStringProvider = Substitute.For<IQueryStringProvider>();
        }

        [Fact]
        public void SetFormParameters_Default_NoValue()
        {
            var queryStrings = new NameValueCollection { { "my-test", "my-value" }, { null, "my-second-value" } };
            _substituteQueryStringProvider.QueryParameters.ReturnsForAnyArgs(queryStrings);

            var viewDataContainer = new ViewDataContainer(new ViewDataDictionary());
            var renderFormEventArgs = new RenderFormEventArgs(new HtmlHelper(new ViewContext(), viewDataContainer))
            {
                ViewModel = new FormViewModel
                {
                    CssClass = "my-class"
                }
            };

            var setFormParameters = new Pipelines.SetFormParameters(_substituteQueryStringProvider);
            setFormParameters.Process(renderFormEventArgs);

            Assert.NotNull(renderFormEventArgs.Attributes);
            Assert.True(renderFormEventArgs.Attributes.ContainsKey(Constants.SetParametersConstants.CssClass));
            Assert.Single(renderFormEventArgs.QueryString);
        }
    }
}
