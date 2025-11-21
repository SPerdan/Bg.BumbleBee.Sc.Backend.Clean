using Sitecore.DataExchange.DataAccess;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.DataExchange.Converters.DataAccess.Readers
{
    [ExcludeFromCodeCoverage]
    public class CustomNullValueReader : IValueReader
    {
        public string AttributeName { get; set; }

        public ReadResult Read(object source, DataAccessContext context)
        {
            if (source == null)
            {
                source = "";
            }


            return new ReadResult(DateTime.Now)
            {
                WasValueRead = true,
                ReadValue = source
            };
        }
    }
    }