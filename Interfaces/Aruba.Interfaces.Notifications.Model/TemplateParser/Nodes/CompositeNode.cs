namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    public sealed class CompositeNode : TreeNode
    {
        readonly string _name;

        public CompositeNode(string name = "composite")
        {
            _name = name;
        }

        public override string ToString()
        {
            return _name;
        }
    }
}
