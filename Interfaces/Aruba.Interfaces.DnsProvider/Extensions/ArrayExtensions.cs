using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DnsProvider.Extensions
{
    public static class ArrayExtensions
    {
        /// <summary>
        /// Returns if two Arrays have same elements
        /// </summary>
        /// <param name="array">Source Array</param>
        /// <param name="toCompare">Array to compare</param>
        /// <returns>True if Equals</returns>
        public static bool EqualsTo(this string[] array, string[] toCompare)
        {
            return array.OrderBy(h => h).SequenceEqual(toCompare.OrderBy(d => d));
        }
    }
}
