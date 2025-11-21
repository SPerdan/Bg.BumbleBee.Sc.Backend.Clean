using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Foundation.Utilities.Extensions
{
    public static class ModelStateExtensions
    {
        public static IEnumerable<string> ErrorMessages(this ModelStateDictionary modelState)
        {
            var errors = new List<string>();

            if (modelState == null)
            {
                return errors;
            }

            errors.AddRange(from state in modelState from error in state.Value.Errors select error.ErrorMessage);

            return errors;
        }
    }
}