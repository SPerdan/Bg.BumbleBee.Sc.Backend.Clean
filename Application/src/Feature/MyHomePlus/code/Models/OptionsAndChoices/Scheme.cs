using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class Scheme : OptionAndChoicesBase
    {
        public Scheme()
        {
            Options = new List<Option>();
            ShowInfoWithOptionsActive = false;
            ShowInfoSelected = false;
        }
        public bool Selected { get; set; }
        public int Status { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public string RoomTitle { get; set; }
        public string BackButtonAction { get; set; }
        public List<Option> Options { get; set; }
        public bool ShowInfoSelected { get; set; }
        public bool ShowInfoWithOptionsActive { get; set; }
        public bool? Success { get; set; }
        public string Message { get; set; }
    }
}
