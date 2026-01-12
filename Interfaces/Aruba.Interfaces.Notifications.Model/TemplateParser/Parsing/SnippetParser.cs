using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using System.Linq;
using System.Text.RegularExpressions;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Parsing
{
    public sealed class SnippetParser : IParser
    {
        static readonly Regex SnippetRegex =
            new Regex(@"^{SNIPPET:(?'snippet_name'\w+)(?'snippet_parameters'(?:\|(?:(?>""(?>\\(?>[""\\\/bfnrt]|u[a-fA-F0-9]{4})|[^""\\\0-\x1F\x7F]+)*"")|@(?:\w+\.)?\w+@| *))*)?}");

        static readonly Regex SnippetParametersRegex =
            new Regex(@"\|(?'parameter'(?>""(?>\\(?>[""\\\/bfnrt]|u[a-fA-F0-9]{4})|[^""\\\0-\x1F\x7F]+)*"")|@(?:\w+\.)?\w+@| *)");

        public void Parse(ParsingContext context, ref string textBlock)
        {
            var match = SnippetRegex.Match(textBlock);
            if (!match.Success)
                return;

            var snippetParameters = match.Groups["snippet_parameters"].Value;
            var parametersMatches = SnippetParametersRegex.Matches(snippetParameters);
            var parameters = parametersMatches.Cast<Match>().Select(m => m.Groups[1].Value).ToList();
            var snippetNode = new SnippetNode(
                name: match.Groups["snippet_name"].Value,
                parameters: parameters);
            context.NodesHierarchy.Peek().AddChild(snippetNode);
            textBlock = textBlock.RemoveMatchAndTrimIfEmpty(match);
        }
    }
}
