using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Models;
using Sitecore.Configuration;
using Sitecore.Data.Managers;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.Common.Repositories
{
    public class LanguageRepository : ILanguageRepository
    {
        public List<LanguageModel> GetLanguages()
        {
            var data = new List<LanguageModel>();

            var languagesPath = Settings.GetSetting(Constants.Languages.LanguagesPath);
            var languagesFolder = ItemExtensions.GetItemByPath(languagesPath);
            if (languagesFolder == null)
            {
                return data;
            }

            var languageItems = languagesFolder.GetChildren().Where(x => x.TemplateID == BumbleBeeScSettings.Templates.LanguageItem.ID).ToList();
            if (!languageItems.Any())
            {
                return data;
            }

            data = languageItems.Select(languageItem => new LanguageModel
            {
                Name = languageItem.Name,
                LanguageItem = LanguageManager.GetLanguage(languageItem.Fields[BumbleBeeScSettings.Templates.LanguageItem.Fields.Language]?.Value),
                FlagIcon = MediaItemHelper.GetImageData(languageItem, BumbleBeeScSettings.Templates.LanguageItem.Fields.Flag)
            }).ToList();
            
            return data;
        }
    }
}