using System.IO;
using System.Text;

namespace Aruba.Interfaces.Common.XMLUtils
{
    public class StringWriterUTF8 : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }
}
