using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using System.Linq;
using System.Text.RegularExpressions;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Parsing
{
    public sealed class TextBlockParser : IParser
    {
        static readonly Regex TextBlockRegex =
            new Regex(@"^[^{}@]+");

        public void Parse(ParsingContext context, ref string textBlock)
        {
            var match = TextBlockRegex.Match(textBlock);
            if (!match.Success)
                return;

            textBlock = textBlock.RemoveMatch(match);

            var parent = context.NodesHierarchy.Peek();
            var mergeableChild = parent.Children.LastOrDefault() as IMergeableNode<string>;
            if (mergeableChild != null)
            {
                mergeableChild.MergeWith(match.Value);
            }
            else
            {
                var textBlockNode = new TextBlockNode(match.Value);
                parent.AddChild(textBlockNode);
            }
        }
    }
}
