using BG.Foundation.Common.Models;

namespace BG.Foundation.Common.Services
{
    public interface ILanguageSwitcherService
    {
        LanguageSwitcherModel GetLanguageSwitcher();

        void SetMhpLanguageCookie(string language);
    }
}