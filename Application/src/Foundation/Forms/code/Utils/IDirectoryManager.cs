using System.IO;

namespace BG.Foundation.Forms.Utils
{
    public interface IDirectoryManager
    {
        bool Exists(string path);
        DirectoryInfo Create(string path);
        string GetPathCombined(string targetPath, string fileName);
    }
}
