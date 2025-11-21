
using BG.Feature.Redirect.Enums;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace BG.Feature.Redirect.Models
{
    [ExcludeFromCodeCoverage]
    public class RedirectMapping
    {
        private Regex _regex;

        public bool IsRegex { get; set; }

        public string Pattern { get; set; }

        public bool PreserveQueryString { get; set; }

        public RedirectType RedirectType { get; set; }

        public Regex Regex
        {
            get
            {
                if (!this.IsRegex)
                    return (Regex)null;
                Regex regex1 = this._regex;
                if (regex1 == null)
                {
                    Regex regex2 = new Regex(this.Pattern, RegexOptions.IgnoreCase);
                    this._regex = regex2;
                    regex1 = regex2;
                }
                return regex1;
            }
        }

        public string Target { get; set; }
        public string Domain { get; set; }
    }
}