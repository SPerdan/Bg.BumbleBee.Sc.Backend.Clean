using System.IO;

namespace BG.Foundation.Forms.Utils
{
    public class DirectoryManager : IDirectoryManager
    {
        public bool Exists(string path)
        {
            return Directory.Exists(path);
        }

        public DirectoryInfo Create(string path)
        {
            return string.IsNullOrWhiteSpace(path) ? null : Directory.CreateDirectory(path);
        }

        public string GetPathCombined(string targetPath, string fileName)
        {
            return Path.Combine(targetPath, fileName);
        }
    }
}