using BG.Feature.Developments.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;

namespace BG.Feature.Developments.Services
{
    public class OwnNewFormService : IOwnNewFormService
    {
        public OwnNewFormModel GetOwnNewFormModel()
        {
            var item = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.OwnNew.Settings.FormPath));

            return new OwnNewFormModel
            {
                Header = item[Templates.OwnNewForm.Fields.Header],
                Image = item.Fields[Templates.OwnNewForm.Fields.Image],
                Description = item[Templates.OwnNewForm.Fields.Description],
                ButtonText = item[Templates.OwnNewForm.Fields.ButtonText],
                FormDataSourceId = Constants.OwnNew.Form.ID,
                FormRenderingId = Constants.OwnNew.Form.FormRenderingId
            };
        }
    }
}