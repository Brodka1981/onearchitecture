using System.Collections.Generic;
using System.Linq;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Validation
{
    public sealed class ValidationVisitor : INodeVisitor
    {
        public ValidationContext Context { get; }
        public bool IsValidTemplate { get; private set; }
        public ICollection<string> ErrorMessages { get; }

        public ValidationVisitor(ValidationContext context)
        {
            Context = context;
            IsValidTemplate = true;
            ErrorMessages = new List<string>();
        }

        private void AddError(string msg)
        {
            IsValidTemplate = false;
            ErrorMessages.Add(msg);
        }

        public void VisitFor(ForNode forNode)
        {
            // The collection parameter must be valid
            var parameterExists = Context.ParameterExists(forNode.CollectionParameterName);            
            if (!parameterExists)
            {
                AddError($"The parameter '{forNode.CollectionParameterName}' used in a For node does not exists.");
            }
        }

        public void VisitConditionBranch(ConditionBranch ifBranch)
        {
            var parameterExists = Context.ParameterExists(ifBranch.ParameterName);
            if (!parameterExists)
            {
                AddError($"The parameter '{ifBranch.ParameterName}' used in a condition branch node does not exists.");
            }

            // Only numeric comparisons are valid if sign is either < or >
            if (ifBranch.ComparisonSign != ComparisonSign.Equal &&
                    ifBranch.ComparisonSign != ComparisonSign.NotEqual)
            {
                if (ifBranch.ConstantValue.FirstOrDefault() == '"')
                {
                    AddError($"Invalid comparison: {ifBranch.ToString()}");
                }
            }
        }
        
        public void VisitParameter(ParameterNode parameterNode)
        {
            // The parameter must be valid
            var parameterExists = Context.ParameterExists(parameterNode.Name);
            if (!parameterExists)
            {
                AddError($"The parameter '{parameterNode.Name}' does not exists.");
            }
        }
        
        public void VisitSnippet(SnippetNode snippetNode)
        {
            var snippetExists = Context.SnippetExists(snippetNode.Name);
            if (!snippetExists)
            {
                AddError($"The snippet '{snippetNode.Name}' does not exists.");
            }
        }


        #region Unused Visiting Methods

        public void VisitIf(IfNode ifNode)
        {
        }

        public void VisitTextBlock(TextBlockNode textBlockNode)
        {            
        }

        public void VisitSnippet(SnippetNode snippetNode, string snippetText)
        {
        }

        public void VisitParameter(ParameterNode parameterNode, NotificationParameter parameter)
        {
        }

        public void VisitSection(SectionNode sectionNode)
        {
        }

        #endregion
    }
}
