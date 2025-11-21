using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.JsonResults.Models
{
    [ExcludeFromCodeCoverage]
    public class JsonResponseModel<T>
    {
        public string Status { get; set; }

        public string Message { get; set; }

        public T Data { get; set; }
    }
}