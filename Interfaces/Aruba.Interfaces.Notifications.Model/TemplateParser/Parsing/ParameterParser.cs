using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using System.Text.RegularExpressions;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Parsing
{
    public sealed class ParameterParser : IParser
    {
        const string NoEncodeSignal = "NOENCODE";

        static readonly Regex ParameterRegex =
            new Regex(@"^@(\w+)(:(NOENCODE|""(?:(?:(?=\\)\\(?:[""\\\/bfnrt]|u[0-9a-fA-F]{4}))|[^""\\\0-\x1F\x7F]+)*""))?@");

        static readonly Regex ArrayParameterRegex =
            new Regex(@"^@(\w+\.[A-Z0-9_]+)(:(NOENCODE|""(?:(?:(?=\\)\\(?:[""\\\/bfnrt]|u[0-9a-fA-F]{4}))|[^""\\\0-\x1F\x7F]+)*""))?@");

        public void Parse(ParsingContext context, ref string textBlock)
        {
            var match = ParameterRegex.Match(textBlock);
            if (match.Success)
            {
                textBlock = textBlock.RemoveMatch(match);
                var parameterNode = new ParameterNode(BuildConfigFromRegexMatch(match));
                context.NodesHierarchy.Peek().AddChild(parameterNode);
            }

            match = ArrayParameterRegex.Match(textBlock);
            if (match.Success)
            {
                textBlock = textBlock.RemoveMatch(match);
                var arrayParameterNode = new ArrayParameterNode(BuildConfigFromRegexMatch(match));
                context.NodesHierarchy.Peek().AddChild(arrayParameterNode);
            }
        }

        public static ParameterNodeConfig BuildConfigFromRegexMatch(Match match)
        {
            var pattern = match.Groups[3].Value;
            if (!string.IsNullOrEmpty(pattern))
                pattern = Regex.Unescape(pattern.RemoveLeadingAndTrailingChar('"'));

            return new ParameterNodeConfig(
                name: match.Groups[1].Value,
                formatPattern: pattern,
                toBeEncoded: !NoEncodeSignal.Equals(pattern, System.StringComparison.InvariantCultureIgnoreCase)
            );
        }
    }
}
