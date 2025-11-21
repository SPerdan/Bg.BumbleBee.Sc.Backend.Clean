using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.JsonResults.Models.TableConfigurations
{
    [ExcludeFromCodeCoverage]
    public class TableConfig : ITableConfig
    {
        public int ItemsPerPage { get; set; }

        public string HeaderTemplateMessage { get; set; }

        public Tooltips Tooltips { get; }

        public TableConfig()
        {
            Tooltips = new Tooltips();
        }
    }
}