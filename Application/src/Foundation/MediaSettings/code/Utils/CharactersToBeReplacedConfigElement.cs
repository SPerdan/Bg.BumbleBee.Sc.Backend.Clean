using Sitecore.Configuration;
using Sitecore.Xml;
using System.Collections.Generic;
using System.Xml;

namespace BG.Foundation.MediaSettings.Utils
{
    public class CharactersToBeReplacedConfigElement
    {
        //The two properties corresponding to the properties into the config
        public string OldValue { get; set; }
        public string NewValue { get; set; }

        //The method returns the characters to be replaced from config
        public static List<CharactersToBeReplacedConfigElement> GetElements()
        {
            var list = new List<CharactersToBeReplacedConfigElement>();

            //Read the custom configuration node
            foreach (XmlNode node in Factory.GetConfigNodes(Constants.ConfigSettings.CharactersToBeReplacedNode))
            {
                var elem = new CharactersToBeReplacedConfigElement
                {
                    OldValue = XmlUtil.GetAttribute(Constants.ConfigSettings.CharactersToBeReplacedOldValueProperty, node),
                    NewValue = XmlUtil.GetAttribute(Constants.ConfigSettings.CharactersToBeReplacedNewValueProperty, node)
                };

                list.Add(elem);
            }
            return list;
        }
    }
}
