using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem
{
    public static class Logger
    {   
        public static volatile bool WriteLogToConsole = false;
        public static volatile bool WriteLogToFile = true;

        public static object _objLock = new object();

        public static void InfoToConsole(string text, params object[] args)
        {
            if (WriteLogToConsole)
                Console.WriteLine(string.Format(text, args));
        }

        public static void InfoToFile(string filePathName, string text, params object[] args)
        {
            try
            {
                if (!string.IsNullOrEmpty(filePathName) && WriteLogToFile)
                {
                    using (StreamWriter sw = new StreamWriter(filePathName, true))
                    {
                        sw.WriteLine(string.Format(text, args));
                    }
                }
                if (WriteLogToConsole)
                    InfoToConsole(text, args);
            }
            catch (Exception ex) 
            {
                //WriteLogToConsole = true;
                Console.WriteLine(string.Format("Unable to write log to file: {0}, error: {1}, text to write: {2}", filePathName, ex.Message, string.Format(text, args)));
            }
        }

        public static void InfoToFileThreadSafe(string filePathName, string text, params object[] args)
        {
            lock (_objLock)
            {
                InfoToFile(filePathName, text, args);
            }
        }

        public static void StatsToFile(string filePathName, string text)
        {
            try
            {
                if (!string.IsNullOrEmpty(filePathName) && WriteLogToFile)
                {
                    using (StreamWriter sw = new StreamWriter(filePathName, false))
                    {
                        sw.WriteLine(text);
                    }
                }
            }
            catch (Exception ex)
            {
                //WriteLogToConsole = true;
                Console.WriteLine(string.Format("Unable to write statistics to file: {0}, error: {1}", filePathName, ex.Message));
            }
        }

        public static void WarningToConsole(string text, params object[] args)
        {
            if (WriteLogToConsole)
                Console.WriteLine(string.Format(text, args));
        }

        public static void WarningToFile(string filePathName, string text, params object[] args)
        {
            try
            {
                if (!string.IsNullOrEmpty(filePathName) && WriteLogToFile)
                {
                    using (StreamWriter sw = new StreamWriter(filePathName, true))
                    {
                        sw.WriteLine(string.Format(text, args));
                    }
                }
                if (WriteLogToConsole)
                    WarningToConsole(text, args);
            }
            catch (Exception ex)
            {
                //WriteLogToConsole = true;
                Console.WriteLine(string.Format("Unable to write log to file: {0}, error: {1}, text to write: {2}", filePathName, ex.Message, string.Format(text, args)));
            }
        }

        public static void ErrorToConsole(string text, params object[] args)
        {
            if (WriteLogToConsole)
                Console.WriteLine(string.Format(text, args));
        }

        public static void ErrorToFile(string filePathName, string text, params object[] args)
        {
            try
            {
                if (!string.IsNullOrEmpty(filePathName) && WriteLogToFile)
                {
                    using (StreamWriter sw = new StreamWriter(filePathName, true))
                    {
                        sw.WriteLine(string.Format(text, args));
                    }
                }
                if (WriteLogToConsole)
                    ErrorToConsole(text, args);
            }
            catch (Exception ex)
            {
                //WriteLogToConsole = true;
                Console.WriteLine(string.Format("Unable to write log to file: {0}, error: {1}, text to write: {2}", filePathName, ex.Message, string.Format(text, args)));
            }
        }

        public static void ErrorToFileThreadSafe(string filePathName, string text, params object[] args)
        {
            lock (_objLock)
            {
                ErrorToFile(filePathName, text, args);
            }
        }
    }
}
