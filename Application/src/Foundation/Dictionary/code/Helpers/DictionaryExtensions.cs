using System.Collections.Generic;

namespace BG.Foundation.Dictionary.Helpers
{
    public interface IDictionaryExtensions
    {
        string Dictionary(string relativePath, string defaultValue = "");
        string Dictionary(object[] parameters, string relativePath, string defaultValue = "");
        IDictionary<string, string> DictionaryItems(string relativePath);
        IDictionary<string, string> DictionaryKeyValuePair(string relativePath, string defaultValue = "", string replacement = "");
    }

    public class DictionaryExtensions : IDictionaryExtensions
    {
        public string Dictionary(string relativePath, string defaultValue = "")
        {
            return DictionaryHelper.Dictionary(relativePath, defaultValue);
        }

        public string Dictionary(object[] parameters, string relativePath, string defaultValue = "")
        {
            return DictionaryHelper.Dictionary(parameters, relativePath, defaultValue);
        }
        public IDictionary<string, string> DictionaryItems(string relativePath)
        {
            return DictionaryHelper.DictionaryItems(relativePath);
        }

        public IDictionary<string, string> DictionaryKeyValuePair(string relativePath, string defaultValue = "", string replacement = "")
        {
            return DictionaryHelper.DictionaryKeyValuePair(relativePath, defaultValue, replacement);
        }
    }
}