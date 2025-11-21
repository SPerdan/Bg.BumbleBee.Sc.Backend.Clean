using System.Collections.Generic;

namespace BG.Foundation.JsonResults.Models.TableConfigurations
{
    public interface ITableData<T> : IListData<T>
    {
        IDictionary<string, string> Headings { get; set; }
        ITableConfig Configuration { get; set; }
    }
}