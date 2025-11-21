using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.JsonResults.Models;
using System.Text;
using System.Web.Mvc;

namespace BG.Foundation.JsonResults.Controllers
{
    public class JsonController : Controller
    {
        protected JsonResult JsonSuccess<T>(T data)
        {
            return this.JsonSuccess(data, string.Empty);
        }

        protected JsonResult JsonSuccess<T>(T data, string message)
        {
            return this.Json(
                new JsonResponseModel<T>
                {
                    Status = "success",
                    Message = message ?? string.Empty,
                    Data = data
                }, JsonRequestBehavior.AllowGet);
        }

        protected JsonResult JsonFailure(string message = null)
        {
            var errorMessage = string.IsNullOrWhiteSpace(message) ?
                DictionaryHelper.Dictionary("/ErrorReceivingJson",
                "Data could not be loaded. Please refresh your page or try again later.") : message;

            return this.Json(
                new JsonResponseModel<object>
                {
                    Status = "failure",
                    Message = errorMessage,
                    Data = null
                },
                JsonRequestBehavior.AllowGet);
        }

        protected override JsonResult Json(object data, string contentType, Encoding contentEncoding, JsonRequestBehavior behavior)
        {
            return new JsonDotNetResult
            {
                ContentType = contentType,
                Data = data,
                ContentEncoding = contentEncoding,
                JsonRequestBehavior = behavior
            };
        }
    }
}