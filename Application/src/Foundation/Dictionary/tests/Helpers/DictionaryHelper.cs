using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;

namespace BG.Foundation.Dictionary.Tests.Helpers
{
    public static class DictionaryHelper
    {
        static Db _db { get; set; }

        public static Models.Dictionary PopulateDictionary()
        {
            _db = new Db();
            var dictionaryPhraseId = new ID();

            var dictionaryItem = new DbItem("Dictionary", ItemIDs.Dictionary, TemplateIDs.Node)
            {
                new DbItem("dictionaryPhrase", dictionaryPhraseId, Templates.DictionaryEntry.ID)
                {
                    new DbField(Templates.DictionaryEntry.Fields.Key)
                    {
                        Name = "Key",
                        Value = "random key text"
                    },
                    new DbField(Templates.DictionaryEntry.Fields.Phrase)
                    {
                        Name = "Phrase",
                        Value = "random text {0}"
                    },
                    new DbItem("dictionaryChildItem", ID.NewID, Templates.DictionaryEntry.ID)
                    {
                        new DbField(Templates.DictionaryEntry.Fields.Key)
                        {
                            Name = "dictionaryChildItemKey",
                            Value = "random key text"
                        },
                        new DbField(Templates.DictionaryEntry.Fields.Phrase)
                        {
                            Name = "dictionaryChildItemPhrase",
                            Value = "random text {0}"
                        },
                    }

                }
            };

            _db.Add(dictionaryItem);

            var siteContext = new FakeSiteContext(new StringDictionary()
            {
                ["dictionaryPath"] = "/sitecore/content/Dictionary",
                ["database"] = "master"
            });

            var dictionary = new Models.Dictionary
            {
                Root = _db.GetItem(dictionaryItem.ID),
                AutoCreate = true,
                Site = siteContext
            };

            return dictionary;
        }
    }
}
