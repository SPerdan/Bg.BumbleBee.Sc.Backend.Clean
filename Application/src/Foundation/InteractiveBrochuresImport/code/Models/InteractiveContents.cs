using System.Collections.Generic;
using System.IO.Compression;

namespace BG.Foundation.InteractiveBrochuresImport.Models
{
    public class InteractiveContents
    {
        public bool TriggerFilePresent { get; set; }

        public string indexPath { get; set; }

        public ZipArchiveEntry[] files { get; set; }

        public InteractiveContents()
        {
            TriggerFilePresent = false;
            indexPath = "";
        }
    }
}