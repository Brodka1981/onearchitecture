using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    interface IExpressionEvaluator
    {
        bool Evaluate(ConditionBranch branch, VisitingContext context, IParametersResolver parametersResolver);
    }
}
