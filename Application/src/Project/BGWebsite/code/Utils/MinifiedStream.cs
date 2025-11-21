using BG.Project.BGWebsite.Services;
using Sitecore.Diagnostics;
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace BG.Project.BGWebsite.Utils
{
    public class MinifiedStream : Stream
    {
        private readonly StringBuilder _responseHtml;
        private readonly Stream _sink;

        public MinifiedStream(Stream sink)
        {
            _sink = sink;
            _responseHtml = new StringBuilder();
        }

        public override bool CanRead
        {
            get { return true; }
        }

        public override bool CanSeek
        {
            get { return true; }
        }

        public override bool CanWrite
        {
            get { return true; }
        }

        public override long Length
        {
            get { return 0; }
        }

        public override long Position { get; set; }

        public override void Flush()
        {
            _sink.Flush();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            return _sink.Read(buffer, offset, count);
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            return _sink.Seek(offset, origin);
        }

        public override void SetLength(long value)
        {
            _sink.SetLength(value);
        }

        public override void Close()
        {
            if (_sink != null)
            {
                _sink.Close();
            }
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            try
            {
                var strBuffer = Encoding.UTF8.GetString(buffer, offset, count);
                var eofHtml = new Regex("</html>", RegexOptions.IgnoreCase);
                _responseHtml.Append(strBuffer);

                if (!eofHtml.IsMatch(strBuffer))
                {
                    return;
                }

                var html = _responseHtml.ToString();
                html = MinifyMarkupService.Minify(html);
                var data = Encoding.UTF8.GetBytes(html);
                _sink.Write(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                Log.Error($"MinifiedStream Error.", ex, this);
            }
        }
    }
}