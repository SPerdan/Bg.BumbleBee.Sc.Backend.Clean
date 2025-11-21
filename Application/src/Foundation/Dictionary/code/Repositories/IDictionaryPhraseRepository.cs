using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Foundation.Dictionary.Repositories
{
    public interface IDictionaryPhraseRepository
    {
        string Get(string relativePath, string defaultValue = "");

        Item GetItem(string relativePath, string defaultValue = "");

        string AssertRelativePath(string relativePath);

        IDictionary<string, string> GetKeyValuePair(string relativePath, string defaultValue, string replacement);
    }
}
