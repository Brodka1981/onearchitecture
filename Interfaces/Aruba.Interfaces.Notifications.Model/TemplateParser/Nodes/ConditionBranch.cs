using System;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    public sealed class ConditionBranch : TreeNode
    {
        readonly IExpressionEvaluator _evaluator;

        public string ParameterName { get; }
        public ComparisonSign ComparisonSign { get; }
        public string ConstantValue { get; }

        public ConditionBranch()
        {
            _evaluator = DefaultExpressionEvaluator.Instance;
        }

        public ConditionBranch(string parameterName,
            string comparisonSign, string constantValue)
            : this()
        {
            ParameterName = parameterName;
            ConstantValue = constantValue;
            if (!string.IsNullOrWhiteSpace(comparisonSign))
            {
                switch (comparisonSign)
                {
                    case "=":
                        ComparisonSign = ComparisonSign.Equal;
                        break;

                    case "!=":
                        ComparisonSign = ComparisonSign.NotEqual;
                        break;

                    case ">":
                        ComparisonSign = ComparisonSign.GreaterThan;
                        break;

                    case ">=":
                        ComparisonSign = ComparisonSign.GreaterOrEqualThan;
                        break;

                    case "<":
                        ComparisonSign = ComparisonSign.LessThan;
                        break;

                    case "<=":
                        ComparisonSign = ComparisonSign.LessOrEqualThan;
                        break;

                    default:
                        throw new ArgumentException($"{comparisonSign} is not supported");
                }
            }
        }

        public override string ToString()
        {
            return "cond.:" +
                (String.IsNullOrEmpty(ParameterName) ? "true" :
                    $"{ParameterName} {ComparisonSign.ToString()} {ConstantValue}");
        }

        public override void Accept(VisitingContext context, INodeVisitor visitor)
        {
            visitor.VisitConditionBranch(this);
            base.Accept(context, visitor);
        }

        public bool Evaluate(VisitingContext context)
        {
            //!!!
            //DO NOT CACHE EVAL RESULT AS PARAMETERS MAY CHANGE DURING EXECUTION (eg. For loop)

            if (string.IsNullOrEmpty(ParameterName))
                return true;

            return _evaluator.Evaluate(this, context, context as IParametersResolver);            
        }
    }
}
