namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes
{
    public interface IMergeableNode<T>
    {
        void MergeWith(T content);
    }
}
