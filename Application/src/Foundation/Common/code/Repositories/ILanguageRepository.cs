using BG.Foundation.Common.Models;
using System.Collections.Generic;

namespace BG.Foundation.Common.Repositories
{
    public interface ILanguageRepository
    {
        List<LanguageModel> GetLanguages();
    }
}