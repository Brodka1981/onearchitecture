using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using System.Linq;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Parsing
{
    /// <summary>
    /// This parser will treat the first character of the input text block as a TextNode
    /// </summary>
    public sealed class DefaultLastChanceParser : IParser
    {
        public void Parse(ParsingContext context, ref string textBlock)
        {
            var capturedText = textBlock.Substring(0, 1);
            textBlock = textBlock.Remove(0, 1);

            var parent = context.NodesHierarchy.Peek();
            var mergeableChild = parent.Children.LastOrDefault() as IMergeableNode<string>;
            if (mergeableChild != null)
            {
                mergeableChild.MergeWith(capturedText);
            }
            else
            {
                var textBlockNode = new TextBlockNode(capturedText);
                parent.AddChild(textBlockNode);
            }
        }
    }
}
