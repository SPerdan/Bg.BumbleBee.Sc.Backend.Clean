using BG.Foundation.MediaSettings.Utils;
using Sitecore.Data.Items;
using Sitecore.IO;
using Sitecore.Resources.Media;
using System.IO;

namespace BG.Foundation.MediaSettings.Infrastructure
{
    public class CustomMediaCreator : MediaCreator
    {
        public override Item CreateFromStream(Stream stream, string filePath,
            MediaCreatorOptions options)
        {
            var parentFilePath = FileUtil.GetParentPath(options.Destination);
            var fileName = Path.GetFileNameWithoutExtension(filePath);

            var charactersToBeReplaced = CharactersToBeReplacedConfigElement.GetElements();

            foreach (var characterToBeReplaced in charactersToBeReplaced)
            {
                fileName = fileName.Replace(characterToBeReplaced.OldValue, characterToBeReplaced.NewValue);
            }

            options.Destination = parentFilePath + "/" + fileName;

            return BaseCreateFromStream(stream, filePath, options);
        }

        protected Item BaseCreateFromStream(Stream stream, string filePath,
            MediaCreatorOptions options)
        {
            return base.CreateFromStream(stream, filePath, options);
        }
    }
}