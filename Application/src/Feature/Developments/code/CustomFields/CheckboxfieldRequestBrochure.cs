using System;

namespace BG.Feature.Developments.CustomFields
{
    [Serializable]
    public class CheckboxFieldRequestBrochure : BaseCheckboxField
    {
        public bool ShowCheckbox => SetShowCheckbox(Templates.Pages.DevelopmentPage.Fields.SetRequestBrochure);
    }
}