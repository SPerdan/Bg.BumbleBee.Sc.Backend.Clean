using Microsoft.Xrm.Sdk;
using Sitecore.DataExchange.DataAccess;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.DataExchange.Converters.DataAccess.Readers
{
    [ExcludeFromCodeCoverage]
    public class CustomStringValueReader : IValueReader
    {
        public string AttributeName { get; set; }

        public ReadResult Read(object source, DataAccessContext context)
        {
            bool wasValueRead = false;
            string readValue = null;
            if (source is Entity entity)
            {
                wasValueRead = true;
                if (entity.Attributes.ContainsKey(AttributeName))
                {
                    readValue = entity.Attributes[AttributeName].ToString();

                    if (!string.IsNullOrWhiteSpace(readValue))
                    {
                        var _readValue = RemoveSpecialCharacters(readValue);
                        if (_readValue != readValue)
                        {
                            if (string.IsNullOrWhiteSpace(_readValue))
                            {
                                _readValue = Constants.CustomStringValueReader.MissingName;
                            }
                            Sitecore.DataExchange.Context.Logger.Warn($"Processing Item Name -> original '{readValue}' >> new '{_readValue}'");
                            readValue = _readValue;
                        }
                    }
                }
            }

            return new ReadResult(DateTime.Now)
            {
                WasValueRead = wasValueRead,
                ReadValue = readValue
            };
        }

        private static string RemoveSpecialCharacters(string str)
        {
            char[] buffer = new char[str.Length];
            int idx = 0;

            foreach (char c in str)
            {
                if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z')
                    || (c >= 'a' && c <= 'z') || (c == '_'))
                {
                    buffer[idx] = c;
                    idx++;
                }
            }

            return new string(buffer, 0, idx);
        }
    }
}