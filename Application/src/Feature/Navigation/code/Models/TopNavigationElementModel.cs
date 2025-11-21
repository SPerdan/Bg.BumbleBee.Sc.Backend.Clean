using Sitecore.Data;
using Sitecore.Data.Fields;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Navigation.Models
{
    [ExcludeFromCodeCoverage]

    public class NavigationElementModelBase
    {
        public string Title { get; set; }
        public string ToolTip { get; set; }
        public string Url { get; set; }
        public string Target { get; set; }
    }

    public class TopNavigationElementModel : NavigationElementModelBase
    {
        public ID ID { get; set; }
        public bool IsActive { get; set; }
        public IEnumerable<SecondLevelElementModel> SecondLevelList { get; set; }
        public IEnumerable<SecondLevelElementModel> SecondSpecialLevelList { get; set; }
        public int NoOfColumns { get; set; }
        public bool IsSpecialTemplate { get; set; }
        public IEnumerable<SubMenuCard> SubMenuCards { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class SecondLevelElementModel : NavigationElementModelBase
    {
        public IEnumerable<ThirdLevelElementModel> ThirdLevelList { get; set; }
        public bool SecondLevelHasChildren { get; set; }
        public int NoOfColumnsSecondLevel { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class ThirdLevelElementModel : NavigationElementModelBase
    {
    }

    [ExcludeFromCodeCoverage]
    public class SubMenuCard
    {
        public string CardImage { get; set; }
        public string CardImageAlt { get; set; }
        public string CardLink { get; set; }
        public string CardLinkTooltip { get; set; }
        public string CardLinkTarget { get; set; }
        public string CardLinkText { get; set; }
        public ImageField CardImageField { get; set; }
    }
}