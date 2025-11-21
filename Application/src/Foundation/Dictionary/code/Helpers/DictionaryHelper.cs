using BG.Foundation.Dictionary.Repositories;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Foundation.Dictionary.Helpers
{
    public static class DictionaryHelper
    {
        public static string Dictionary(string relativePath, string defaultValue = "")
        {
            return DictionaryPhraseRepository.Current.Get(relativePath, defaultValue);
        }

        public static string Dictionary(object[] parameters, string relativePath, string defaultValue = "")
        {
            var dictionaryValue = DictionaryPhraseRepository.Current.Get(relativePath, defaultValue);

            return string.Format(dictionaryValue, parameters);
        }

        public static IDictionary<string, string> DictionaryItems(string relativePath)
        {
            IEnumerable<Item> dictionariesItems = DictionaryPhraseRepository.Current.GetItem(relativePath)?.GetChildren();

            var phraseId = Templates.DictionaryEntry.Fields.Phrase;
            var keyId = Templates.DictionaryEntry.Fields.Key;
            var items = new Dictionary<string, string>();

            if (dictionariesItems == null)
            {
                return items;
            }

            foreach (var dictionary in dictionariesItems)
            {
                items.Add(dictionary.Fields[keyId].Value, dictionary.Fields[phraseId].Value);
            }

            return items;
        }

        public static IDictionary<string, string> DictionaryKeyValuePair(string relativePath, string defaultValue = "", string replacement = "")
        {
            return DictionaryPhraseRepository.Current.GetKeyValuePair(relativePath, defaultValue, replacement);
        }
    }
}