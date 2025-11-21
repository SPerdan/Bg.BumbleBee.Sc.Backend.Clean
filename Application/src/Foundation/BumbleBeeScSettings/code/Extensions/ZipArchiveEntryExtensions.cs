using System;
using System.IO.Compression;

namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    public static class ZipArchiveEntryExtensions
    {
        public static bool GetIsDirectory(this ZipArchiveEntry entry)
        {
            if (entry != null)
            {
                return entry.FullName.EndsWith("/", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(entry.Name);
            }
            else
            {
                return false;
            }
        }
    }
}