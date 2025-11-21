using System;
using System.Diagnostics.CodeAnalysis;
using Sitecore.DataExchange.DataAccess;
using Sitecore.DataExchange.DataAccess.Readers;

namespace BG.Foundation.DataExchange.Converters.DataAccess.Readers
{
    [ExcludeFromCodeCoverage]
    public class CustomGuidAsStringValueReader : GuidAsStringValueReader
    {
        public override ReadResult Read(object source, DataAccessContext context)
        {
            if (source == null)
            {
                return new ReadResult((DateTime.Now))
                {
                    WasValueRead = true,
                    ReadValue = ""
                };
            }

            return base.Read(source, context);
        }
    }
}