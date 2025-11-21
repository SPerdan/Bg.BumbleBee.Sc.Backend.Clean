using Sitecore.ContentSearch.Linq.Common;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace BG.Foundation.AzureSearch.Infrastructure.Geolocation.Common
{
    [ExcludeFromCodeCoverage]
    public class GenericDumpable : IDumpable
    {
        protected object Value { get; set; }

        public GenericDumpable(object value)
        {
            Value = value;
        }

        public virtual void WriteTo(TextWriter writer)
        {
            var dumpable = Value as IDumpable;
            if (dumpable != null)
            {
                dumpable.WriteTo(writer);
            }
            else
            {
                writer.WriteLine(Value);
            }
        }
    }
}