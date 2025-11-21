using System;

namespace BG.Feature.Developments.CustomFields
{
    [Serializable]
    public class CheckboxRequestCallBack : BaseCheckboxField
    {
        public bool ShowCheckbox => SetShowCheckbox(Templates.Pages.DevelopmentPage.Fields.SetRequestCall);
    }
}