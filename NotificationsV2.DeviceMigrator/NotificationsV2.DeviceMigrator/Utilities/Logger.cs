using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationsV2.DeviceMigrator.Utilities
{
    public static class Logger
    {

        private enum Level
        {
            INFO,
            WARN,
            ERROR
        }

        private static int _currTop;


        private static string _logFile;

        static Logger()
        {
            _currTop = Console.CursorTop;

            try
            {   
                if (!System.IO.Directory.Exists(Configurations.LogPath))
                    System.IO.Directory.CreateDirectory(Configurations.LogPath);

                var fileName = string.Format("{0:yyyyMMddHHmmss}_Log.txt", DateTime.Now);
                _logFile = System.IO.Path.Combine(Configurations.LogPath, fileName);

                System.IO.File.AppendAllText(_logFile, string.Empty);
            }
            catch(Exception ex)
            {
                Error(ex.ToString());
            }
        }

        public static void Info(string message, params object[] arg)
        {
            WriteTop(Level.INFO, message, arg);
        }

        public static void Warning(string message, params object[] arg)
        {
            WriteTop(Level.WARN, message, arg);
        }

        public static void Error(string message, params object[] arg)
        {
            WriteTop(Level.ERROR, message, arg);
        }


        public static void Progress(string report)
        {
            Console.SetCursorPosition(0, _currTop);
            Console.Write(report);
        }


        private static void WriteTop(Level level, string message, params object[] arg)
        {
            Console.SetCursorPosition(0, _currTop);

            ConsoleColor? color = null;
            switch (level)
            {
                case Level.WARN: color = ConsoleColor.Yellow; break;
                case Level.ERROR: color = ConsoleColor.Red; break;
            }

            var log = FormatMessage(level, message, arg);

            if (color != null)
            {
                Console.ForegroundColor = color.Value;
                Console.Error.WriteLine(log);
                Console.ResetColor();
            }
            else
                Console.WriteLine(log);

            _currTop = Console.CursorTop;

            WriteFile(log);
        }

        private static void WriteFile(string log)
        {
            try { System.IO.File.AppendAllLines(_logFile, new[] { log }); }
            catch { }
        }

        private static string FormatMessage(Level level, string message, params object[] arg)
        {
            return string.Format("{0:dd/MM/yyyy HH:mm:ss.ms}{1}: {2}",
                DateTime.Now,
                level != Level.INFO ? $" {level.ToString()}" : string.Empty,
                string.Format(message, arg));
        }
    }
}
