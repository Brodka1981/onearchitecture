namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors
{
    public interface ISnippetsResolver
    {
        bool TryGetSnippet(string snippetName, out string snippetText);
    }
}
