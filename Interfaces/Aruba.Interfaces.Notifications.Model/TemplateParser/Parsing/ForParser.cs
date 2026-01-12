using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using System.Text.RegularExpressions;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Parsing
{
    public sealed class ForParser : IParser
    {
        static readonly Regex BeginForRegex =
            new Regex(@"^{FOR (?<var>\w+) IN (?<param>[A-Z0-9_]+)}");

        static readonly Regex EndForRegex =
            new Regex(@"^{\/END FOR \w+}");

        public void Parse(ParsingContext context, ref string textBlock)
        {
            var match = BeginForRegex.Match(textBlock);
            if (match.Success) //got new for loop
            {
                var forNode = new ForNode(
                    itemParameterName: match.Groups[1].Value,
                    collectionParameterName: match.Groups[2].Value);

                context.NodesHierarchy.Peek().AddChild(forNode);
                context.NodesHierarchy.Push(forNode);
                textBlock = textBlock.RemoveMatchAndTrimIfEmpty(match);
            }

            match = EndForRegex.Match(textBlock);
            if (match.Success) //loop end 
            {
                context.NodesHierarchy.Pop();
                textBlock = textBlock.RemoveMatchAndTrimIfEmpty(match);
            }
        }
    }
}
