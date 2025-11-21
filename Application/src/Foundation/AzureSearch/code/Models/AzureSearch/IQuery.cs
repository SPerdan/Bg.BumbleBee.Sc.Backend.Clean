namespace BG.Foundation.AzureSearch.Models.AzureSearch
{
    public interface IQuery
    {
        string QueryText { get; set; }
        int NoOfResults { get; set; }
        int Page { get; set; }
    }
}
