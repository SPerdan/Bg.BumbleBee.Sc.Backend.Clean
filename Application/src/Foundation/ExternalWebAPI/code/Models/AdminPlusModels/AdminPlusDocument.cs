using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusDocument
    {
        public string Date { get; set; }
        public string FileSize { get; set; }
        public string DownloadUrl { get; set; }
        public string Title { get; set; }
        public int Id { get; set; }
        public string Type { get; set; }
    }
}