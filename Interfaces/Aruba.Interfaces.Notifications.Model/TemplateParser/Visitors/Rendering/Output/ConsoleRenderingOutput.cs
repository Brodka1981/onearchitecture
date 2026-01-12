using System;
using System.Text;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering.Output
{
    sealed class ConsoleRenderingOutput : IRenderingOutput
    {
        public ConsoleRenderingOutput()
        {
            Console.OutputEncoding = Encoding.UTF8;
        }

        public void Write(string s)
        {
            Console.Write(s);
        }

        public void WriteLine(string s)
        {
            Console.WriteLine(s);
        }
    }
}
