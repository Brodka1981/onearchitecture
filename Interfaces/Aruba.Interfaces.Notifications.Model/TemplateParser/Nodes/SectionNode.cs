using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors;
using System.Linq;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    public class SectionNode : TreeNode
    {
        protected const int TrueBranchIndex = 0;

        public ConditionBranch TrueBranch => (ConditionBranch)Children.ElementAt(TrueBranchIndex);

        public SectionNode()
        {
            AddChild(new ConditionBranch());
        }

        public void SetTrueBranch(string parameterName,
            string comparisonSign, string constantValue)
        {
            ReplaceChildAtIndex(TrueBranchIndex,
                new ConditionBranch(parameterName, comparisonSign, constantValue));
        }

        public override void Accept(VisitingContext context, INodeVisitor visitor)
        {
            visitor.VisitSection(this);
            if (TrueBranch.Evaluate(context))
                TrueBranch.Accept(context, visitor);
        }

        public override string ToString()
        {
            return "Section";
        }
    }
}
