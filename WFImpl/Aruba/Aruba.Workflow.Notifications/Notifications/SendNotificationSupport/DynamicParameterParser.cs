using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.SendNotificationSupport
{
    public class DynamicParameterParser
    {
        private readonly string DynamicParameterRegex = @"#P:\w+#";
        public static string Execute(string content, List<RM.NotificationParameter> notificationParameters, int channelID)
        {
            DynamicParameterParser parser = new DynamicParameterParser();
            parser.Content = content;
            parser.Parameters = notificationParameters;
            parser.ChannelID = channelID;
            return parser.Parse();
        }
        public string Content { get; set; }
        public int ChannelID { get; set; }
        public List<RM.NotificationParameter> Parameters { get; set; }

        private string Parse()
        {
            if (string.IsNullOrWhiteSpace(Content))
            {
                return Content;
            }
            ParseContent();
            RemoveAllDynamicParameterOccurrance();
            return Content;
        }

        public void ParseContent()
        {
            foreach (var parameter in Parameters)
            {
                var encodedValue = Encode(parameter.ParameterValue);
                if (!string.IsNullOrWhiteSpace(encodedValue))
                {
                    ReplaceMatch($"#{parameter.ParameterName}#", encodedValue);
                }
            }

        }

        public void RemoveAllDynamicParameterOccurrance()
        {
            ReplaceMatch(DynamicParameterRegex, "");
        }
        public string Encode(string parameterValue)
        {
            if (parameterValue == null)
            {
                return null;
            }
            var renderingContext = new RenderingContext(null, null);
            renderingContext.EscapeKind = GetEscapeKind();
            DefaultParameterFormatter converter = new DefaultParameterFormatter(renderingContext);
            var res = converter.FormatParameter(Business.Notifications.Model.Enums.ParameterTypes.String, parameterValue, string.Empty);
            return res;
        }

        private EscapeKind GetEscapeKind()
        {
            switch (ChannelID)
            {
                case 1:
                    return EscapeKind.Html;
                case 3:
                    return EscapeKind.Json;
                case 2:
                default:
                    return EscapeKind.None;
            }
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
