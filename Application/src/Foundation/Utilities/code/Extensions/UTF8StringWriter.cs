using System.IO;
using System.Text;

namespace BG.Foundation.Utilities.Extensions
{
    public class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }
}