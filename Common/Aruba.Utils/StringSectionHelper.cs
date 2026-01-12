using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Aruba
{
    public class StringSectionHelper
    {
        private string _stringFormatStartTag;
        private string _stringFormatEndTag;

        public StringSectionHelper(string stringFormatStartTag, string stringFormatEndTag)
        {
            _stringFormatStartTag = stringFormatStartTag;
            _stringFormatEndTag = stringFormatEndTag;
        }

        public string BuildSection(string text, string sectionName, List<string> values)
        {
            string result = text;

            foreach (var value in values)
            {
                var searchOpenPattern = string.Format(_stringFormatStartTag, sectionName, value);
                var searchClosePattern = string.Format(_stringFormatEndTag, sectionName, value);

                Regex regex = new Regex(searchOpenPattern + "(.*?)" + searchClosePattern, RegexOptions.Singleline | RegexOptions.IgnoreCase);
                foreach (Match match in regex.Matches(result))
                {
                    string newValue = match.Value
                        .Remove(0, match.Value.IndexOf(searchOpenPattern))
                        .Remove(match.Value.IndexOf(searchClosePattern) - 1)
                        .Replace(searchOpenPattern, "");
                    result = result.Replace(match.Value, newValue);
                }
            }

            //Removed un passed sections
            var searchOpenPatternRemove = string.Format(_stringFormatStartTag, sectionName, "(.*?)");
            var searchClosePatternRemove = string.Format(_stringFormatEndTag, sectionName, "(.*?)");

            Regex regexToRevoce = new Regex(searchOpenPatternRemove + "(.*?)" + searchClosePatternRemove, RegexOptions.Singleline | RegexOptions.IgnoreCase);
            foreach (Match match in regexToRevoce.Matches(result))
            {
                result = result.Replace(match.Value, string.Empty);
            }

            return result;
        }
    }
}
