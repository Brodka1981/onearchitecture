using System;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    public sealed class TextBlockNode : TreeNode, IMergeableNode<string>
    {
        public string Content { get; private set; }

        public TextBlockNode(string content)
        {
            Content = content;
        }

        public override void AddChild(TreeNode child)
        {
            throw new NotSupportedException("TextBlock must be a leaf");
        }

        public override void Accept(VisitingContext context, INodeVisitor visitor)
        {
            visitor.VisitTextBlock(this);
        }

        public override string ToString()
        {
            return "Text: " + Content.Trim();
        }

        public void MergeWith(string content)
        {
            Content += content;
        }
    }
}
