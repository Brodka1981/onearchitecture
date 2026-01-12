//using log4net.Core;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Aruba.Log
//{
//    public class Log4netMailLayout : log4net.Layout.LayoutSkeleton
//    {
//        public override void Format(System.IO.TextWriter writer, LoggingEvent loggingEvent)
//        {
//            var loggingEventData = loggingEvent.GetLoggingEventData();

//            writer.WriteLine("");

//            writer.WriteLine("LogDate: {0}", loggingEventData.TimeStamp.ToStringEx());
//            writer.WriteLine("LogLevel: {0}", loggingEventData.Level.DisplayName);

//            var properties = loggingEvent.GetProperties();
//            var keys = properties.GetKeys().OrderBy(x => x);
//            foreach (string key in keys)
//            {
//                if (key.StartsWith("log4net:"))
//                    continue;

//                writer.WriteLine("{0}: {1}", key.ToStringEx().Replace(":", "_"), properties[key].ToStringEx());
//            }

//            writer.WriteLine("");
//        }

//        public override void ActivateOptions()
//        {
//        }
//    }
//}
