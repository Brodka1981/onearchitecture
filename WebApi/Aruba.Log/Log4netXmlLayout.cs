//using log4net.Core;
//using log4net.Layout;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Xml;

//namespace Aruba.Log
//{   
//    public class Log4netXmlLayout : XmlLayoutBase
//    {
//        protected override void FormatXml(XmlWriter writer, LoggingEvent loggingEvent)
//        {
//            var loggingEventData = loggingEvent.GetLoggingEventData();

//            writer.WriteString(Environment.NewLine);
//            writer.WriteStartElement("LogEntry");
//            writer.WriteString(Environment.NewLine);

//            writer.WriteString("\t");
//            writer.WriteStartElement("LogDate");
//            writer.WriteString(loggingEventData.TimeStamp.ToStringEx());
//            writer.WriteEndElement();
//            writer.WriteString(Environment.NewLine);

//            writer.WriteString("\t");
//            writer.WriteStartElement("LogLevel");
//            writer.WriteString(loggingEventData.Level.DisplayName);
//            writer.WriteEndElement();
//            writer.WriteString(Environment.NewLine);

//            var properties = loggingEvent.GetProperties();
//            var keys = properties.GetKeys().OrderBy(x => x);
//            foreach (string key in keys)
//            {
//                if (key.StartsWith("log4net:"))
//                    continue;

//                writer.WriteString("\t");
//                writer.WriteStartElement(key.ToStringEx().Replace(":", "_"));
//                writer.WriteString(properties[key].ToStringEx());
//                writer.WriteEndElement();
//                writer.WriteString(Environment.NewLine);
//            }

//            writer.WriteEndElement();
//            writer.WriteString(Environment.NewLine);
//        }

//    }
//}
