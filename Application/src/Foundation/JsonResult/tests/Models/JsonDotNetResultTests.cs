using BG.Foundation.JsonResults.Models;
using NSubstitute;
using System;
using System.IO;
using System.Text;
using System.Web.Mvc;
using Xunit;

namespace BG.Foundation.JsonResults.Tests.Models
{
    public class JsonDotNetResultTests
    {
        readonly string _defaultContentType = "application/json";
        readonly string _denyGetErrorMessage = "GET request not allowed";
        readonly JsonDotNetResult _jsonResult = new JsonDotNetResult();
        readonly ControllerContext _controllerContext = Substitute.For<ControllerContext>();

        [Fact]
        public void JsonDotNetResultTests_DefaultContentType_IsJson()
        {
            _jsonResult.ExecuteResult(_controllerContext);

            Assert.Equal(_defaultContentType, _controllerContext.HttpContext.Response.ContentType);
        }

        [Fact]
        public void JsonDotNetResultTests_DenyGet_IsTrue()
        {
            _controllerContext.HttpContext.Request.HttpMethod.Returns("GET");

            try
            {
                _jsonResult.ExecuteResult(_controllerContext);
            }
            catch (InvalidOperationException ex)
            {
                Assert.Equal(_denyGetErrorMessage, ex.Message);
            }
        }

        [Fact]
        public void JsonDotNetResultTests_ContentEncoding_NotNull()
        {
            _jsonResult.ContentEncoding = Encoding.UTF8;

            _jsonResult.ExecuteResult(_controllerContext);

            Assert.Equal(Encoding.UTF8, _controllerContext.HttpContext.Response.ContentEncoding);
        }

        [Fact]
        public void JsonDotNetResultTests_Data_NotNull()
        {
            _jsonResult.Data = new { Title = "Mr", FirstName = "John" };
            _controllerContext.HttpContext.Response.Output.Returns(Substitute.For<TextWriter>());
            _controllerContext.HttpContext.Response.OutputStream.Returns(Substitute.For<Stream>());
            _jsonResult.ExecuteResult(_controllerContext);

            Assert.NotNull(_controllerContext.HttpContext.Response);
        }
    }
}
