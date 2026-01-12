using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.IO;

namespace Aruba.Interfaces.Common.XMLUtils
{
    public static class XMLHelper
    {
        public static string ToXml(object source)
        {
            using (var stream = new StringWriter())
            {
                var serializer = new XmlSerializer(source.GetType());
                serializer.Serialize(stream, source);
                return stream.ToString();
            }
        }

        public static T ParseXml<T>(string xml) where T : class
        {
            using (var stream = new StringReader(xml))
            {
                var serializer = new XmlSerializer(typeof(T));
                return (T)serializer.Deserialize(stream);
            }
        }
    }
}
