using System.Diagnostics.CodeAnalysis;
using System.Web.Helpers;

namespace BG.Foundation.Utilities.Validators
{
    public class AntiForgeryTokenValidator : IAntiForgeryTokenValidator
    {
        [ExcludeFromCodeCoverage]
        public void ValidateAntiForgeryToken()
        {
            AntiForgery.Validate();
        }
    }
}