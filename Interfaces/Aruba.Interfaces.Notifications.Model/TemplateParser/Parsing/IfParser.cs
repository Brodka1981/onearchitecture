using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using System;
using System.Text.RegularExpressions;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Parsing
{
    public sealed class IfParser : IParser
    {
        static readonly Regex BeginIfRegex =
            new Regex(@"^{IF\s*([\.\w]+)\s*([!=<>]+)\s*([^}]+)}");

        static readonly Regex ElseRegex =
            new Regex(@"^{(ELSEIF)\s*([\.\w]+)\s*([!=<>]+)\s*([^}]+)}|{ELSE}");

        static readonly Regex EndIfRegex =
            new Regex(@"^{\/ENDIF}");

        public void Parse(ParsingContext context, ref string textBlock)
        {
            var match = BeginIfRegex.Match(textBlock);
            if (match.Success) //got new if node
            {
                var ifNode = new IfNode();
                var branch = ifNode.CreateAndAddNewBranch(
                    parameterName: match.Groups[1].Value,
                    comparisonSign: match.Groups[2].Value,
                    constantValue: match.Groups[3].Value);

                context.NodesHierarchy.Peek().AddChild(ifNode);
                context.NodesHierarchy.Push(ifNode);
                context.NodesHierarchy.Push(branch);
                textBlock = textBlock.RemoveMatchAndTrimIfEmpty(match);
            }

            match = ElseRegex.Match(textBlock);
            if (match.Success) //got else: switch to a new branch
            {
                context.NodesHierarchy.Pop(); //remove branch from stack
                var ifNode = (IfNode)context.NodesHierarchy.Peek();
                ConditionBranch branch;
                if ("elseif".Equals(match.Groups[1].Value, StringComparison.OrdinalIgnoreCase))
                {
                    branch = ifNode.CreateAndAddNewBranch(
                        parameterName: match.Groups[2].Value,
                        comparisonSign: match.Groups[3].Value,
                        constantValue: match.Groups[4].Value);
                }
                else
                {
                    branch = ifNode.CreateAndAddNewBranch();
                }

                context.NodesHierarchy.Push(branch);
                textBlock = textBlock.RemoveMatchAndTrimIfEmpty(match);
            }

            match = EndIfRegex.Match(textBlock);
            if (match.Success) //got end if
            {
                context.NodesHierarchy.Pop();
                context.NodesHierarchy.Pop();
                textBlock = textBlock.RemoveMatchAndTrimIfEmpty(match);
            }
        }
    }
}
