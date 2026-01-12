using System;
using System.Text.RegularExpressions;
using System.Linq;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser
{
    static class StringExtensions
    {
        static readonly char[] AllowedNonNumericCharacters = { '.', ',', '+', '-' };

        public static string TrimIfEmpty(this string s) => 
            String.IsNullOrWhiteSpace(s) ? s.Trim() : s;

        public static string RemoveMatch(this string s, Match m) => 
            s.Remove(m.Index, m.Length);

        public static string RemoveMatchAndTrimIfEmpty(this string s, Match m) =>
            RemoveMatch(s, m).TrimIfEmpty();

        public static string RemoveLeadingAndTrailingChar(this string s, char c)
        {
            if (string.IsNullOrEmpty(s))
                return s;

            var cString = c.ToString();
            if (s.StartsWith(cString))
                s = s.Substring(1);

            if (s.EndsWith(cString))
                s = s.Remove(s.Length - 1);

            return s;
        }

        public static string RemoveAnyNonNumericCharacters(this string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                return string.Empty;

            return new string(s.Where(c => char.IsDigit(c) || 
                AllowedNonNumericCharacters.Contains(c)).ToArray());
        }
    }
}
