using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.Utilities.Extensions
{
    public static class ListExtensions
    {
        public static IEnumerable<T> ExceptWhere<T>(this IEnumerable<T> source, Predicate<T> predicate)
        {
            return source.Where(x => predicate(x));
        }
    }
}