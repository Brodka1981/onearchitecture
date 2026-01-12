using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using System.Text.RegularExpressions;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Parsing
{
    public sealed class SectionParser : IParser
    {
        static readonly Regex BeginSectionRegex =
            new Regex(@"^{(\w+)=(\w+)}");

        static readonly Regex EndSectionRegex =
            new Regex(@"^{\/(?!ENDIF)\w+}"); 

        public void Parse(ParsingContext context, ref string textBlock)
        {
            var match = BeginSectionRegex.Match(textBlock);
            if (match.Success)
            {
                var sectionNode = new SectionNode();
                sectionNode.SetTrueBranch(
                    parameterName: match.Groups[1].Value,
                    comparisonSign: "=",
                    constantValue: match.Groups[2].Value);
                context.NodesHierarchy.Peek().AddChild(sectionNode);
                context.NodesHierarchy.Push(sectionNode.TrueBranch);
                textBlock = textBlock.RemoveMatchAndTrimIfEmpty(match);
            }

            match = EndSectionRegex.Match(textBlock);
            if (match.Success)
            {
                context.NodesHierarchy.Pop();
                textBlock = textBlock.RemoveMatchAndTrimIfEmpty(match);
            }
        }
    }
}
