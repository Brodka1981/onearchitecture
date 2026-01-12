namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering.Output
{
    public interface IRenderingOutput
    {
        void Write(string s);
        void WriteLine(string s);
    }
}
