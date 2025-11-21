using System.Data;
using System.Text;

namespace BG.Foundation.Utilities.Utils
{
    public class DataTableToHTML : IDataTableToHTML
    {
        public string Convert(DataTable dt, string tableAttribute = "<table>", string trAttribute = "<tr>", string thAttribute = "<th>", string tdAttribute = "<td>")
        {
            StringBuilder html = new StringBuilder(tableAttribute);

            // Header row
            html.Append(trAttribute);
            foreach (var column in dt.Columns)
            {
                html.Append(thAttribute + column.ToString() + "</th>");
            }
            html.Append("</tr>");

            // Table rows
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                html.Append(trAttribute);
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    html.Append(tdAttribute + dt.Rows[i][j].ToString() + "</td>");
                }
                html.Append("</tr>");
            }
            html.Append("</table>");

            return html.ToString();
        }
    }
}