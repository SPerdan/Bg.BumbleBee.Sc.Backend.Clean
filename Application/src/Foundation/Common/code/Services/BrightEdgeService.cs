using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;

namespace BG.Foundation.Common.Services
{
    public class BrightEdgeService : IBrightEdgeService
    {
        private readonly Item _groupWebsite;
        private bool _isEnabled;

        public BrightEdgeService()
        {
            _groupWebsite = Sitecore.Context.Database.GetItem(Sitecore.Context.Site.ContentStartPath);
            if (_groupWebsite != null)
            {
                var enabled = (CheckboxField)_groupWebsite.Fields[Templates.BrightEdge.Fields.Enable];
                _isEnabled = enabled.Checked;
            }
        }

        public string GetScript()
        {
            return GetValue(Templates.BrightEdge.Fields.Script);
        }

        public string GetFooterMarkup()
        {
            return GetValue(Templates.BrightEdge.Fields.FooterMarkup);
        }

        private string GetValue(ID id)
        {
            if (_isEnabled && _groupWebsite != null)
            {
                return _groupWebsite[id] ?? string.Empty;
            }
            return string.Empty;
        }
    }
}