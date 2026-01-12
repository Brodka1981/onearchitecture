using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem
{
    public static class LoggerPath
    {
        private static Object thisLock = new Object();
        
        private static string _configLogPathThreads;
        public static string ConfigLogPathThreads
        {
            get
            {
                if (string.IsNullOrEmpty(_configLogPathThreads))
                    _configLogPathThreads = ConfigurationManager.AppSettings.Get("LogPathThreads");
                return _configLogPathThreads;
            }
        }

        private static string _dateRifCache = "";

        private static string _logPathThreads = "";
        //private static string _logPathMessages = "";

        public static string GetLogPathThreads()
        {
            try
            {
                setLogPathThreads();
            }
            catch (Exception ex)
            {
                Console.WriteLine(string.Format("Unable to set log threads path: {0}", ex.Message));
            }
            return _logPathThreads;
        }

        private static void setLogPathThreads()
        {
            var dateRif = string.Format("{0:yyyy-MM-dd}", DateTime.Now);

            if (_dateRifCache == dateRif)
                return;

            lock (thisLock)
            {
                if (_dateRifCache == dateRif)
                    return;

                var path = ConfigLogPathThreads;
                if (string.IsNullOrEmpty(path))
                    path = AppDomain.CurrentDomain.BaseDirectory; // System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetName().CodeBase);

                path = Path.Combine(path, dateRif);

                path = Path.Combine(path, string.Format("{0}.{1}#{2}", Config.ConsoleName, Config.ConsoleId, Config.InstanceIdentifier.ToString()));

                Directory.CreateDirectory(path);

                _dateRifCache = dateRif;
                _logPathThreads = path;
            }
        }

        //public static string GetLogPathMessages()
        //{
        //    try
        //    {
        //        setLogPathMessages();
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(string.Format("Unable to set log messages path: {0}", ex.Message));
        //    }
        //    return _logPathMessages;
        //}

        //private static void setLogPathMessages()
        //{   
        //    if (!string.IsNullOrEmpty(_logPathMessages))
        //        return;

        //    lock (thisLock)
        //    {
        //        if (!string.IsNullOrEmpty(_logPathMessages))
        //            return;

        //        var path = ConfigurationManager.AppSettings.Get("LogPathMessage");
        //        if (string.IsNullOrEmpty(path))
        //            path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Messages");
                
        //        Directory.CreateDirectory(path);

        //        _logPathMessages = path;
        //    }
        //}
    }
}
