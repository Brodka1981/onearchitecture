using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    public sealed class SnippetNode : TreeNode
    {
        public string Name { get; }
        public ICollection<string> Parameters { get; }

        public SnippetNode(string name, ICollection<string> parameters)
        {
            Name = name;
            Parameters = parameters;
        }

        public override void AddChild(TreeNode child)
        {
            throw new NotSupportedException("Snippet must be a leaf");
        }

        public override void Accept(VisitingContext context, INodeVisitor visitor)
        {
            var snippetsResolver = context as ISnippetsResolver;
            var parametersResolver = context as IParametersResolver;
            if (snippetsResolver != null && 
                parametersResolver != null)
            {
                var text = string.Empty;
                if (snippetsResolver.TryGetSnippet(Name, out text))
                {
                    var parameters = Parameters.Select(p =>
                    {
                        if (p.StartsWith("@"))
                        {
                            var parName = p.Trim('@');
                            NotificationParameter parameter;
                            return parametersResolver.TryGetParameterByName(parName, out parameter) ?
                                parameter.ParameterValue : string.Empty;                               
                        }
                        return p.RemoveLeadingAndTrailingChar('"');
                    }).ToList();
                    var valuesCollection = new SnippetParametersValuesCollection(parameters);
                    for (int i = 0; i < Parameters.Count; i++)
                    {
                        text = text.Replace($"{{{i}}}", valuesCollection[i]);
                    }
                }

                visitor.VisitSnippet(this, text);
            }
            else
            {
                visitor.VisitSnippet(this);
            }
        }

        public override string ToString()
        {
            return "Snippet: " + Name;
        }
    }
}
