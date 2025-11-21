using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.QueryStringsManager
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class UrlSeparators
        {
            public const string StartQueryStringsMark = "?";
            public const string LinkQueryStringsMark = "&";
            public const string EqualQueryStringsMark = "=";
        }

        public static class CharactersSettings
        {
            public static readonly string DashCharacter = "-";
            public static readonly string WhitespaceCharacter = " ";
            public static readonly string SlashCharacter = "/";
        }

        public static class RegexPatterns
        {
            public static readonly string KeyPattern = @"[^_\-()0-9a-zA-Z\s,]";
            public static readonly string ValuePattern = @"[^._\-()0-9a-zA-Z\s,]";
        }
    }
}