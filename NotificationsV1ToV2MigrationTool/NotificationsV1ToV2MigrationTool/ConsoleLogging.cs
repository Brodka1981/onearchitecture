using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace NotificationsV1ToV2MigrationTool
{
    static class ConsoleLogging
    {
        private static string latestLogLine = null;
        private static ConsoleColor latestLogLineColor = ConsoleColor.White;
        private static int notificationEventsCount;
        private static int currentNotificationEventsNr;
        private static DateTime? startTime, lastUpdatedTime;
        private static Stopwatch stopWatch = new Stopwatch();
        private static List<double> stopWatchValues = new List<double>();

        public static int NotificationEventsCount
        {
            get { return notificationEventsCount; }
            set
            {
                notificationEventsCount = value;
                RefreshConsole();
            }
        }

        public static void IncrementCurrentNotificationEventBy(int size)
        {
            currentNotificationEventsNr += size;
            if (!stopWatch.IsRunning)
            {
                stopWatch.Start();
            }
            if (currentNotificationEventsNr % 100 == 0)
            {
                stopWatchValues.Add(stopWatch.Elapsed.TotalSeconds);
                stopWatch.Restart();
            }
            RefreshConsole();
        }

        public static void SetStartTime()
        {
            startTime = DateTime.Now;
        }

        public static void UpdateTime()
        {
            lastUpdatedTime = DateTime.Now;
            RefreshConsole();
        }

        private static void RefreshConsole()
        {
            Console.SetCursorPosition(0, 0);
            if (NotificationEventsCount > 0)
            {
                var perc = (float)currentNotificationEventsNr / NotificationEventsCount * 100.0f;
                WriteLine($"Progresso: {currentNotificationEventsNr} su {NotificationEventsCount} - {perc:00}%");
            }
            if (lastUpdatedTime != null && startTime != null)
            {
                var duration = lastUpdatedTime.Value - startTime.Value;
                WriteLine($"Durata: {duration.ToString()}");
                if (currentNotificationEventsNr > 0)
                {
                    var nePerSecond = (float)currentNotificationEventsNr / duration.TotalSeconds;
                    WriteLine($"Notification events / s: {nePerSecond.ToString()}");
                }
                if (stopWatchValues.Any())
                {
                    WriteLine($"Stop watch values: {string.Join(", ", stopWatchValues)}");
                }
            }
            if (latestLogLine != null)
            {
                //Console.ForegroundColor = latestLogLineColor;
                WriteLine(latestLogLine);
                //Console.ResetColor();
            }
        }

        private static void WriteLine(string line)
        {
            Console.WriteLine(line.PadRight(Console.WindowWidth));
        }

        private static void Log(string s, ConsoleColor textColor)
        {
            latestLogLine = s;
            latestLogLineColor = textColor;
            RefreshConsole();
        }

        public static void Info(string s) => Log(s, ConsoleColor.Cyan);
        public static void Warn(string s) => Log(s, ConsoleColor.Yellow);
        public static void Error(string s) => Log(s, ConsoleColor.Red);

    }
}
