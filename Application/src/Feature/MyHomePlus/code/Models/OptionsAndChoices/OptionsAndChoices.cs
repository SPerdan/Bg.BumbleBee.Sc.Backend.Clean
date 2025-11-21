using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class OptionsAndChoices : AdminPlusStatus
    {
        public OptionsAndChoices()
        {
            Styles = new List<Styles>();
            Schemes = new List<Schemes>();
            ShowChoicesSubmitted = false;
            SalesConfirmed = false;
        }
        public bool ShowChoicesSubmitted { get; set; }
        public bool SalesConfirmed { get; set; }
        public string DataType { get; set; }
        public int Id { get; set; }
        public int Status { get; set; }
        public List<Styles> Styles { get; set; }
        public List<Schemes> Schemes { get; set; }
        public string ConfirmBtnAction{ get; set; }
        public string SaveAsDraftBtnAction { get; set; }
    }
}