using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Utilities.Utils
{
    public class DateTimeWrapper : IDateTimeWrapper
    {
        [ExcludeFromCodeCoverage]
        public DateTime GetCurrentDateTime()
        {
            return DateTime.Now;
        }
    }
}