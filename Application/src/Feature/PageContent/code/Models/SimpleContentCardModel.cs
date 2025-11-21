using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Web;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class SimpleContentCardModel
    {
        public Item Item { get; set; }
        public string Alignment { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
    }
}