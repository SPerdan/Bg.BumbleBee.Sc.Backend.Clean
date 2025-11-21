using Sitecore.Diagnostics;
using Sitecore.Pipelines.Upload;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;

namespace BG.Foundation.BumbleBeeScSettings.Processors
{
    [ExcludeFromCodeCoverage]
    public class CustomCheckExtension : UploadProcessor
    {
        private readonly bool _isAllowed;
        private readonly string _extensions;

        public CustomCheckExtension(string allowed, string blocked)
        {
            if (!string.IsNullOrEmpty(allowed))
            {
                this._isAllowed = true;
                this._extensions = allowed.Replace(" ", "").ToLower();
                return;
            }
            if (!string.IsNullOrEmpty(blocked))
            {
                this._isAllowed = false;
                this._extensions = blocked.Replace(" ", "").ToLower();
            }
        }

        private List<string> PrepareExtensions(string csvExtensions)
        {
            string[] strArrays = csvExtensions.Split(',');
            List<string> strs = new List<string>();
            string[] strArrays1 = strArrays;

            for (int i = 0; i < strArrays1.Length; i++)
            {
                strs.Add(strArrays1[i]);
            }

            return strs;
        }

        public void Process(UploadArgs args)
        {
            Assert.ArgumentNotNull(args, nameof(args));

            if (string.IsNullOrEmpty(this._extensions))
            {
                return;
            }

            List<string> strs = this.PrepareExtensions(this._extensions);

            foreach (string file in args.Files)
            {
                HttpPostedFile item = args.Files[file];

                if (string.IsNullOrEmpty(item?.FileName))
                {
                    continue;
                }

                ProcessFiles(args, item, strs);

                string str1 = Path.GetExtension(item.FileName.ToLower()).TrimStart('.');
                bool flag1 = strs.Contains(str1);

                if (this._isAllowed && flag1 || (this._isAllowed || !flag1) && (!this._isAllowed || flag1))
                {
                    continue;
                }

                HttpContext.Current.Response.Write(string.Concat("<script type=\"text/JavaScript\">alert(\"Uploading files with .", str1, " extension is restricted\");</script>"));
                Log.Audit($"Upload restricted: {item.FileName}", this);
                new Done().Process(args);
                args.AbortPipeline();

                return;
            }
        }

        private void ProcessFiles(UploadArgs args, HttpPostedFile item, List<string> strs)
        {
            if (IsUnpack(args, item))
            {
                try
                {
                    var archive = new ZipArchive(item.InputStream, ZipArchiveMode.Read).Entries.Where(e => !e.FullName.ToUpperInvariant().Contains("__MACOSX"));

                    foreach (string entryName in archive.Select(entry => entry.Name))
                    {
                        string str = Path.GetExtension(entryName.ToLower()).TrimStart('.');
                        bool flag = strs.Contains(str);

                        if (this._isAllowed && flag || (this._isAllowed || !flag) && (!this._isAllowed || flag))
                        {
                            continue;
                        }

                        HttpContext.Current.Response.Write(string.Concat("<script type=\"text/JavaScript\">alert(\"Uploading files with .", str, " extension is restricted\");</script>"));
                        Log.Audit($"Upload restricted: {entryName}", this);
                        new Done().Process(args);
                        args.AbortPipeline();

                        return;
                    }
                }
                finally
                {
                    item.InputStream.Position = 0;
                }
            }

            return;
        }
    }
}