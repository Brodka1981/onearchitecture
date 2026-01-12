using System;
using System.Linq;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    public sealed class IfNode : TreeNode
    {
        public override void AddChild(TreeNode child)
        {
            if (!(child is ConditionBranch))
                throw new ArgumentException($"Child must be of type {nameof(ConditionBranch)}");

            base.AddChild(child);
        }

        public ConditionBranch CreateAndAddNewBranch()
        {
            return CreateAndAddNewBranch(null, null, null);
        }

        public ConditionBranch CreateAndAddNewBranch(string parameterName, 
            string comparisonSign, string constantValue)
        {
            var branch = new ConditionBranch(parameterName, comparisonSign, constantValue);
            AddChild(branch);
            return branch;
        }

        public override void Accept(VisitingContext context, INodeVisitor visitor)
        {
            visitor.VisitIf(this);
            var branch = Children.Cast<ConditionBranch>().FirstOrDefault(b => b.Evaluate(context));            
            branch?.Accept(context, visitor);
        }

        public override string ToString()
        {
            return "If";
        }
    }
}
