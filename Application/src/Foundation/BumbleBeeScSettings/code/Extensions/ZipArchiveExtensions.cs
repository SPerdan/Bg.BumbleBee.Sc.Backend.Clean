using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;

namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    public static class ZipArchiveExtensions
    {
        public static IEnumerable<ZipArchiveEntry> GetEntriesWithoutMacOsXDirectoryItems(this ZipArchive archive)
        {
            if (archive != null)
            {
                return archive.Entries.Where(e => !e.FullName.ToUpperInvariant().Contains("__MACOSX"));
            }
            else
            {
                return new List<ZipArchiveEntry>();
            }
        }
    }
}