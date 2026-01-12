using System;
using System.Text.RegularExpressions;

namespace Aruba.Workflow.Notifications.Notifications.SendNotificationSupport
{
    public class SystemParameterParser
    {
        private readonly string SystemParameterRegex = @"#S:(\w+)#";
        private const string YearSystemParameter = "YEAR";

        public static string Execute(string content)
        {
            SystemParameterParser parser = new SystemParameterParser();
            parser.Content = content;
            return parser.Parse();
        }

        public string Content { get; set; }
        private string Parse()
        {
            if (string.IsNullOrWhiteSpace(Content))
            {
                return Content;
            }
            ParseContent();
            return Content;
        }
        public void ParseContent()
        {
            ParseYearSystemParameters();
            RemoveAllSystemParameterOccurrance();
        }

        private void ParseYearSystemParameters()
        {
            int year = DateTime.Now.Year;
            var regex = SystemParameterRegex.Replace("(\\w+)", YearSystemParameter);
            ReplaceMatch(regex, year.ToString());
        }
        public void RemoveAllSystemParameterOccurrance()
        {
            ReplaceMatch(SystemParameterRegex, "");
        }

        private void ReplaceMatch(string regex, string value)
        {
            var match = Regex.Match(Content, regex, RegexOptions.IgnoreCase);
            if (match.Success)
            {
                Content = Regex.Replace(Content, regex, value, RegexOptions.IgnoreCase);
            }
        }
    }
}
