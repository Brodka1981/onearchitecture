namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    sealed class ArrayParameterNode : ParameterNode
    {
        public ArrayParameterNode(ParameterNodeConfig config)
            : base(config)
        {
        }

        public override string ToString()
        {
            return "ArrayParameter: " + Name;
        }
    }
}
