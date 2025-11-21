using System;
using System.Text.RegularExpressions;
using System.Web;
using Sitecore.Diagnostics;
using Sitecore.Rules;
using Sitecore.Rules.Conditions;

namespace BG.Foundation.BumbleBeeScSettings.CustomPersonalisationRules
{
    public class ConditionalParameterRendering<T> : StringOperatorCondition<T> where T : RuleContext
    {
        public string querystringValue { get; set; }
        public string parameterName { get; set; }

        protected override bool Execute(T ruleContext)
        {
            bool isPersonalized = false;
            var queryStringValueFromRule = querystringValue;
            var queryStringValueFromURL = HttpContext.Current.Request.QueryString[parameterName];

            if (string.IsNullOrEmpty(queryStringValueFromURL))
            {
                return false;
            }

            switch (GetOperator())
            {
                case StringConditionOperator.Equals:
                    isPersonalized = queryStringValueFromURL.Equals(queryStringValueFromRule);
                    break;
                case StringConditionOperator.CaseInsensitivelyEquals:
                    isPersonalized = string.Equals(queryStringValueFromURL, queryStringValueFromRule, StringComparison.OrdinalIgnoreCase);
                    break;
                case StringConditionOperator.NotEqual:
                    isPersonalized = queryStringValueFromURL != queryStringValueFromRule;
                    break;
                case StringConditionOperator.NotCaseInsensitivelyEquals:
                    isPersonalized = !string.Equals(queryStringValueFromURL, queryStringValueFromRule, StringComparison.OrdinalIgnoreCase);
                    break;
                case StringConditionOperator.Contains:
                    isPersonalized = queryStringValueFromURL.IndexOf(queryStringValueFromRule, StringComparison.OrdinalIgnoreCase) >= 0;
                    break;
                case StringConditionOperator.MatchesRegularExpression:
                    isPersonalized = Regex.Match(queryStringValueFromURL, querystringValue, RegexOptions.IgnoreCase).Success;
                    break;
                case StringConditionOperator.StartsWith:
                    isPersonalized = queryStringValueFromURL.StartsWith(queryStringValueFromRule, StringComparison.OrdinalIgnoreCase);
                    break;
                case StringConditionOperator.EndsWith:
                    isPersonalized = queryStringValueFromURL.EndsWith(queryStringValueFromRule, StringComparison.OrdinalIgnoreCase);
                    break;
            };
      
            return isPersonalized;
        }
    }
}