using Aruba.Business.Notifications.Model.Enums;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using System;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering
{
    public sealed class RenderingVisitor : INodeVisitor
    {
        public RenderingContext Context { get; }
        public bool RenderObfustacatedParametersValues { get; set; }

        public RenderingVisitor(RenderingContext context,
            bool renderObfustacatedParametersValues)
        {
            Context = context;
            RenderObfustacatedParametersValues = renderObfustacatedParametersValues;
        }

        public void VisitParameter(ParameterNode parameterNode, NotificationParameter parameter)
        {
            if (parameter != null && 
                parameter.ParameterValue != null)
            {
                string value;
                if (!parameter.ToObfuscate || RenderObfustacatedParametersValues)
                {
                    if (parameterNode.ToBeEncoded)
                    {
                        var parameterType = (ParameterTypes)parameter.ParameterTypeID;

                        var convertedParameter =
                            Context.ParameterConverter.ConvertTo(
                                parameterType,
                                parameter.ParameterValue);

                        value = 
                            Context.ParameterFormatter.FormatParameter(
                                parameterType,
                                convertedParameter, 
                                parameterNode.FormatPattern);
                    }
                    else
                    {
                        value = parameter.ParameterValue;
                    }
                }
                else
                {
                    value = $"@{parameter.ParameterName}@";
                }
                Context.Output.Write(value);
            }
        }

        public void VisitTextBlock(TextBlockNode textBlockNode)
        {
            Context.Output.Write(textBlockNode.Content);
        }

        public void VisitSnippet(SnippetNode snippetNode, string snippetText)
        {
            Context.Output.Write(snippetText);
        }

        #region Unused Visiting Methods
        
        public void VisitParameter(ParameterNode parameterNode)
        {
        }

        public void VisitIf(IfNode ifNode)
        {
        }

        public void VisitConditionBranch(ConditionBranch ifBranch)
        {
        }

        public void VisitFor(ForNode forNode)
        {
        }

        public void VisitSection(SectionNode sectionNode)
        {
        }

        public void VisitSnippet(SnippetNode snippetNode)
        {            
        }

        #endregion
    }
}
