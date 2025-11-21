using System.Data;

namespace BG.Foundation.Utilities.Utils
{
    public interface IDataTableToHTML
    {
        string Convert(DataTable dt, string tableAttribute = "<table>", string trAttribute = "<tr>", string thAttribute = "<th>", string tdAttribute = "<td>");
    }
}
