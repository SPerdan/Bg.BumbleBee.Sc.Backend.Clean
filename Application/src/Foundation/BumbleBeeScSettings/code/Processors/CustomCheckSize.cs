using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using Sitecore.Pipelines.Upload;
using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
using System.Web;

namespace BG.Foundation.BumbleBeeScSettings.Processors
{
    [ExcludeFromCodeCoverage]
    public class CustomCheckSize : UploadProcessor
    {
        /// <summary>
        /// Runs the processor.
        /// </summary>
        /// <param name="args">The arguments.</param>
        public void Process(UploadArgs args)
        {
            Assert.ArgumentNotNull(args, nameof(args));

            if (args.Destination == UploadDestination.File)
            {
                return;
            }

            foreach (string file in args.Files)
            {
                HttpPostedFile item = args.Files[file];

                if (string.IsNullOrEmpty(item?.FileName))
                {
                    continue;
                }

                if (!IsUnpack(args, item))
                {
                    if (item.ContentLength <= Settings.Media.MaxSizeInDatabase)
                    {
                        continue;
                    }
                    string fileName = item.FileName;
                    HttpContext.Current.Response.Write(string.Concat("<html><head><script type=\"text/JavaScript\" language=\"javascript\">window.top.scForm.getTopModalDialog().frames[0].scForm.postRequest(\"\", \"\", \"\", 'ShowFileTooBig(", StringUtil.EscapeJavascriptString(fileName), ")')</script></head><body>Done</body></html>"));
                    args.ErrorText = $"The file \"{fileName}\" is too big to be uploaded. The maximum size for uploading files is {MainUtil.FormatSize(Settings.Media.MaxSizeInDatabase)}.";
                    args.AbortPipeline();
                    return;
                }

                var archive = new ZipArchive(item.InputStream, ZipArchiveMode.Read);

                try
                {
                    foreach (ZipArchiveEntry entry in archive.GetEntriesWithoutMacOsXDirectoryItems())
                    {
                        if (entry.GetIsDirectory() || entry.Length <= Settings.Media.MaxSizeInDatabase)
                        {
                            continue;
                        }

                        string str = string.Concat(item.FileName, "/", entry.Name);
                        HttpContext.Current.Response.Write(string.Concat("<html><head><script type=\"text/JavaScript\" language=\"javascript\">window.top.scForm.getTopModalDialog().frames[0].scForm.postRequest(\"\", \"\", \"\", 'ShowFileTooBig(", StringUtil.EscapeJavascriptString(str), ")')</script></head><body>Done</body></html>"));
                        args.ErrorText = $"The file \"{str}\" is too big to be uploaded. The maximum size for uploading files is {MainUtil.FormatSize(Settings.Media.MaxSizeInDatabase)}.";
                        args.AbortPipeline();

                        return;
                    }
                }
                finally
                {
                    item.InputStream.Position = 0;
                }
            }
        }
    }
}