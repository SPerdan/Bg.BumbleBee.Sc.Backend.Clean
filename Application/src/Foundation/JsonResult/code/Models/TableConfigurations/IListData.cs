using System.Collections.Generic;

namespace BG.Foundation.JsonResults.Models.TableConfigurations
{
    public interface IListData<T> : IData
    {
        IEnumerable<T> Items { get; set; }
    }
}