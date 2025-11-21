using System;

namespace BG.Feature.Developments.CustomFields
{
    [Serializable]
    public class CheckboxRequestViewing : BaseCheckboxField
    {
        public bool ShowCheckbox => SetShowCheckbox(Templates.Pages.DevelopmentPage.Fields.SetRequestView);
    }
}