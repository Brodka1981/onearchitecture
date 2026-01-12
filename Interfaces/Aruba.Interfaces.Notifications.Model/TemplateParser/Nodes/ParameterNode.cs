using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors;
using System;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    public class ParameterNode : TreeNode
    {
        public string Name { get; }

        public string FormatPattern { get; }

        public bool ToBeEncoded { get; }

        public ParameterNode(ParameterNodeConfig config)
        {
            Name = config.Name;
            FormatPattern = config.FormatPattern;
            ToBeEncoded = config.ToBeEncoded;
        }

        public override void AddChild(TreeNode child)
        {
            throw new NotSupportedException("ParameterNode must be a leaf");
        }

        public override void Accept(VisitingContext context, INodeVisitor visitor)
        {
            var parameterResolver = context as IParametersResolver;
            if (parameterResolver != null)
            {
                NotificationParameter parameter;
                if (parameterResolver.TryGetParameterByName(Name, out parameter))
                {
                    visitor.VisitParameter(this, parameter);
                }
            }
            else
            {
                visitor.VisitParameter(this);
            }
        }

        public override string ToString()
        {
            return "Parameter: " + Name;
        }
    }
}
