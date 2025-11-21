using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.MediaSettings
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class ConfigSettings
        {
            public const string CharactersToBeReplacedNode = "ReplaceCharactersSection/CharacterToBeReplaced";
            public const string CharactersToBeReplacedOldValueProperty = "OldValue";
            public const string CharactersToBeReplacedNewValueProperty = "NewValue";
        }
    }
}