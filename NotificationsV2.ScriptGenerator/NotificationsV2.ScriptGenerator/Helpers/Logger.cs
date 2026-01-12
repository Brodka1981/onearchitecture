using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.ScriptGenerator.Helpers
{
    public class Logger
    {
        public static void Info(string message, params object[] arg)
        {
            Console.WriteLine(FormatMessage(message, arg));
        }

        public static void Warning(string message, params object[] arg)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Error.WriteLine(FormatMessage(message, arg));
            Console.ResetColor();
        }

        public static void Error(string message, params object[] arg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine(FormatMessage(message, arg));
            Console.ResetColor();
        }

        private static string FormatMessage(string message, params object[] arg)
        {
            return string.Format("{0:dd/MM/yyyy hh:mm:ss.ms}: {1}",
                DateTime.Now,
                string.Format(message, arg));
        }
    }
}
