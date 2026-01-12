using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors
{
    public interface INodeVisitor
    {
        void VisitParameter(ParameterNode parameterNode);
        void VisitParameter(ParameterNode parameterNode, NotificationParameter parameter);
        void VisitTextBlock(TextBlockNode textBlockNode);
        void VisitIf(IfNode ifNode);
        void VisitConditionBranch(ConditionBranch ifBranch);
        void VisitFor(ForNode forNode);
        void VisitSnippet(SnippetNode snippetNode);
        void VisitSnippet(SnippetNode snippetNode, string snippetText);
        void VisitSection(SectionNode sectionNode);
    }
}
