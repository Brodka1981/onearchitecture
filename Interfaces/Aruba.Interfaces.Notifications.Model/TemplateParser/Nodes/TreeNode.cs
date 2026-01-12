using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    public abstract class TreeNode
    {
        readonly List<TreeNode> _children;

        public IEnumerable<TreeNode> Children => _children.AsEnumerable();

        protected TreeNode()
        {
            _children = new List<TreeNode>();
        }

        public virtual void AddChild(TreeNode child)
        {
            _children.Add(child);
        }

        public virtual void ReplaceChildAtIndex(int index, TreeNode child)
        {
            _children[index] = child;
        }

        public virtual void Accept(VisitingContext context, INodeVisitor visitor)
        {
            foreach (var child in Children)
            {
                child.Accept(context, visitor);
            }
        }
    }
}
