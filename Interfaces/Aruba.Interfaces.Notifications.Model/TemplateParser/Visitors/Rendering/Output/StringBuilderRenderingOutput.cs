using System.Text;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering.Output
{
    public sealed class StringBuilderRenderingOutput : IRenderingOutput
    {
        readonly StringBuilder _sb;

        public StringBuilderRenderingOutput(StringBuilder sb)
        {
            _sb = sb;
        }

        public void Write(string s) => _sb.Append(s);

        public void WriteLine(string s) => _sb.AppendLine(s);
    }
}
