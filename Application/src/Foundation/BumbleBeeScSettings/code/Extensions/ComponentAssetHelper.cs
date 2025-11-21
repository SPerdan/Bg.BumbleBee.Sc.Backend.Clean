using System.Text;
using System;
using BG.Foundation.BumbleBeeScSettings.Models;
using System.Collections.Generic;

namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    public static class ComponentAssetHelper
    {
        public static string GetComponentAssets(List<ComponentAssetItem> componentJsCssPairs,  bool isJs)
        {
            var sb = new StringBuilder();
            componentJsCssPairs.ForEach(f => sb.Append($"{(isJs ? f.Script : f.Css)}{Environment.NewLine}"));
            return sb.ToString();
        }
    }
}