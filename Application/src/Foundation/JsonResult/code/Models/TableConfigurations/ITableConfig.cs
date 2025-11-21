namespace BG.Foundation.JsonResults.Models.TableConfigurations
{
    public interface ITableConfig
    {
        int ItemsPerPage { get; set; }
        string HeaderTemplateMessage { get; set; }
    }
}