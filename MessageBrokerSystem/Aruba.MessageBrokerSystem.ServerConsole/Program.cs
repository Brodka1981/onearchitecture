using Aruba.MessageBrokerSystem;
using Aruba.MessageBrokerSystem.DAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.MessageBrokerSystem.Server;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.ServerConsole
{
    class Program
    {   
        enum KeyAction
        {
            None,
            Quit,
            Restart,
            ReloadConfigCache,
            Logs,
            Statistics,
            ResetStatistics,
            DisableLog
        }

        static KeyAction CurrentKeyAction = KeyAction.None;

        static int TaskManagerPollingSeconds = 10;
        static int TaskManagerPollingMilliSeconds
        {
            get
            {
                return TaskManagerPollingSeconds * 1000;
            }
        }

        static int ReloadConfigCachePollingSeconds = 60;
        static int ReloadConfigCachePollingMilliSeconds
        {
            get
            {
                return ReloadConfigCachePollingSeconds * 1000;
            }
        }
        
        static int StatisticsPollingSeconds = 3;
        static int StatisticsPollingMilliSeconds
        {
            get
            {
                return StatisticsPollingSeconds * 1000;
            }
        }

        static int CheckDatabaseConnectionPollingSeconds = 60;
        static int CheckDatabaseConnectionPollingMilliSeconds
        {
            get
            {
                return CheckDatabaseConnectionPollingSeconds * 1000;
            }
        }
        
        static string QueuesToDequeueConfig { get; set; }

        static bool ActiveFinishOrRestart { get; set; }

        static string LogPathThreads
        {
            get
            {
                return LoggerPath.GetLogPathThreads();
            }
        }
        static string LogPathFileThreadsConsole
        {
            get
            {
                return System.IO.Path.Combine(LogPathThreads, "Console.log");
            }
        }
        static string LogPathFileThreadsStats
        {
            get
            {
                return System.IO.Path.Combine(LogPathThreads, "ConsoleStats.log");
            }
        }

        //static string LogPathMessage
        //{
        //    get
        //    {
        //        return LoggerPath.GetLogPathMessages();
        //    }
        //}

        static Thread TaskManagerThread = null;
        static Thread ReloadConfigCacheThread = null;
        static Thread PrintQueueStatisticsThread = null;
        static Thread CheckDatabaseConnectionThread = null;
        static Thread NamedPipeExternalCommandThread = null;
        static List<QueueThread> QueueThreads = new List<QueueThread>();
        static Stopwatch timerStat = new Stopwatch();

        static bool? DatabaseConnectionStateOk = null;
        static string CurrentDatabaseConnection = null;
        static bool? MessageProviderStateOk = null;
        static MessageQueueProvider CurrentConnectedMessageQueueProvider = null;

        static bool SubclassConfigurationManager
        {
            get
            {
                return ConfigurationManager.AppSettings.Get("SubclassConfigurationManager").ToBool();
            }
        }
        static List<string> SubclassConfigurationManagerAssembliePrefixNames
        {
            get
            {
                var s = ConfigurationManager.AppSettings.Get("SubclassConfigurationManagerAssembliePrefixNames").ToStringEx();
                var arr = s.Split(',');
                return arr.ToList();
            }
        }

        static void Main(string[] args)
        {   
            // CONFIGURE CONSOLE
            // FORCE PRELOAD ASSEMBLIES
            Console.WriteLine("Init assemblies...");
            InitAssemblies();
            Console.WriteLine("Configuring console...");
            Console.CursorVisible = false;
            Console.TreatControlCAsInput = false;
            Console.CancelKeyPress += new ConsoleCancelEventHandler(Console_CancelKeyPress);
            Console.Title = "Aruba.MessageBrokerSystem.ServerConsole";
            Console.BufferWidth = 120;
            Console.BufferHeight = 300;
            Console.WindowWidth = 120;
            Console.WindowHeight = 40;
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;

            //// CHECK SINGLE INSTANCE ID
            //Console.WriteLine("Check single console id instance...");
            //if (!ConsoleInstance.IsSingleConsoleIdInstance)
            //{
            //    Console.WriteLine("Another instance of console {0} is allready running, configure another ConsoleId", ConsoleInstance.ConsoleId);
            //    Console.WriteLine("This instance will exit, press any key to exit");
            //    Console.ReadLine();
            //    System.Environment.Exit(0);
            //    return;
            //}

            // READ CONFIG
            Console.WriteLine("Reading configurations...");
            Config.ConsoleName = ConfigurationManager.AppSettings.Get("ConsoleName").ToStringEx("ServerConsole");
            QueuesToDequeueConfig = ConfigurationManager.AppSettings.Get("QueuesToDequeue").ToStringEx();
            if (args.Length > 0)
            {
                // EXAMPLE: 1 queue1 queue2 queue3
                var consoleId = args[0].Trim().ToIntNull();
                if (consoleId.HasValue)
                {
                    Config.ConsoleId = consoleId.Value;
                    QueuesToDequeueConfig = string.Join(",", args.Skip(1));
                }
                else
                {
                    QueuesToDequeueConfig = string.Join(",", args);
                }
            }
            ArubaMessageBrokerDal.ConsoleId = Config.ConsoleId.ToString();

            TaskManagerPollingSeconds = ConfigurationManager.AppSettings.Get("TaskManagerPollingSeconds").ToInt(10);
            StatisticsPollingSeconds = ConfigurationManager.AppSettings.Get("StatisticsPollingSeconds").ToInt(3);
            ReloadConfigCachePollingSeconds = ConfigurationManager.AppSettings.Get("ReloadConfigCachePollingSeconds").ToInt(60);
            CheckDatabaseConnectionPollingSeconds = ConfigurationManager.AppSettings.Get("CheckDatabaseConnectionPollingSeconds").ToInt(60);

            // INIT PATHS
            Console.WriteLine("Initializing paths...");
            var initLogPathThreads = LogPathThreads;
            var initLogPathFileThreadsStats = LogPathFileThreadsStats;
            //var initLogPathMessage = LogPathMessage;
            //var initAssemblyPath = RuntimeAssemblyResolver.AssemblyPath;
            //var initAssemblyPathWorkSpace = RuntimeAssemblyResolver.AssemblyPathWorkSpace;

            // CHECK 
            Console.WriteLine("Checking initial providers connections...");
            CheckProvidersConnection(true);

            // SUBCLASS CONFIGURATION MANAGER
            if (SubclassConfigurationManager)
            {
                Console.WriteLine("Subclass configuration manager...");
                Aruba.ConfigurationManagerSubclasser.ConfigSystem.SubclassConfigurationManager(SubclassConfigurationManagerAssembliePrefixNames);
            }

            // START NamedPipeExternalCommandWorker THREAD
            Console.WriteLine("Starting NamedPipeExternalCommandWorker thread...");
            NamedPipeExternalCommandThread = new Thread(NamedPipeExternalCommandWorker);
            NamedPipeExternalCommandThread.Start();

            // START TASK MANAGER & QUEUE THREADS
            Console.WriteLine("Starting task manager & queue threads...");
            TaskManagerThread = new Thread(TaskManagerWorker);
            TaskManagerThread.Start();

            // START ReloadConfigCacheThread THREAD
            Console.WriteLine("Starting ReloadConfigCacheThread thread...");
            ReloadConfigCacheThread = new Thread(ReloadConfigCacheThreadWorker);
            ReloadConfigCacheThread.Start();
            
            // START STATISTIC THREAD
            Console.WriteLine("Starting statistic thread...");
            PrintQueueStatisticsThread = new Thread(PrintQueueStatisticsWorker);
            PrintQueueStatisticsThread.Start();

            // START CHECK PROVIDERS THREAD
            Console.WriteLine("Starting check providers thread...");
            CheckDatabaseConnectionThread = new Thread(CheckProvidersConnectionWorker);
            CheckDatabaseConnectionThread.Start();

            // JOIN THREADS
            TaskManagerThread.Join();
            QueueThreads.ForEach(x => x.Join());
        }

        static void TaskManagerWorker()
        {   
            while (!Consumer.StopRequest)
            {
                bool skip = false;
                List<ConfigQueue> configQueues = new List<ConfigQueue>();
                try
                {
                    //DAL.ArubaMessageBrokerDal.ReloadConfigCache();
                    configQueues = GetConfigQueuesToDequeue();
                }
                catch (Exception ex)
                {
                    skip = true;
                    Logger.ErrorToFile(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Error reading config from database: {1}", DateTime.Now, ex.Message);
                }

                try
                {
                    if (!skip)
                    {
                        // Crea i thread (se non sono già stati creati)
                        foreach (var configQueue in configQueues)
                        {
                            var queueTasksCreated = QueueThreads.Where(x => x.ConfigQueue.Name == configQueue.Name).Count();
                            for (int i = 1; i <= configQueue.ConsumerInstances - queueTasksCreated; i++)
                            {
                                var queueThread = new QueueThread(configQueue);
                                QueueThreads.Add(queueThread);
                                Logger.InfoToFile(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Create thread {1} for queue {2}", DateTime.Now, queueThread.ThreadId, queueThread.ConfigQueue.Name);
                            }
                        }

                        // Stoppa i thread in eccesso
                        var configQueueNames = QueueThreads.GroupBy(x => x.ConfigQueue.Name).Select(x => x.Key);
                        foreach (var configQueueName in configQueueNames)
                        {
                            var numberOfThreadsRequired = configQueues.Where(x => x.Name == configQueueName).Select(x => x.ConsumerInstances).FirstOrDefault();
                            var numberOfThreadsActive = QueueThreads.Where(x => x.ConfigQueue.Name == configQueueName && !x.StopRequest).Count();

                            if (numberOfThreadsActive > numberOfThreadsRequired)
                            {
                                for (int i = 0; i < numberOfThreadsActive - numberOfThreadsRequired; i++)
                                {
                                    var queueThread = QueueThreads.Where(x => x.ConfigQueue.Name == configQueueName && !x.StopRequest).FirstOrDefault();
                                    if (queueThread != null)
                                    {
                                        Logger.InfoToFile(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Stop exceeded thread {1} for queue {2}", DateTime.Now, queueThread.ThreadId, queueThread.ConfigQueue.Name);
                                        queueThread.Stop();
                                    }
                                }
                            }
                        }

                        // Controlla i thread non attivi, li riavvia o elimina
                        for (int i = 0; i < QueueThreads.Count; i++)
                        {
                            var queueThread = QueueThreads[i];
                            if (!queueThread.IsThreadAlive())
                            {
                                if (queueThread.StopRequest)
                                {
                                    QueueThreads.Remove(queueThread);
                                    i--;
                                }
                                else
                                {
                                    Logger.InfoToFile(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Restart dead thread {1} for queue {2}", DateTime.Now, queueThread.ThreadId, queueThread.ConfigQueue.Name);
                                    queueThread.Restart();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.ErrorToFile(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Task manager error: {1}", DateTime.Now, ex.Message);
                }

                System.Threading.Thread.Sleep(TaskManagerPollingMilliSeconds);
            }

        }

        static void ReloadConfigCacheThreadWorker()
        {
            while (!Consumer.StopRequest)
            {
                try
                {
                    if (DAL.ArubaMessageBrokerDal.ReloadConfigCache())
                    {
                        ConfigurationManager.RefreshSection("appSettings");
                        ConfigurationManager.RefreshSection("connectionStrings");

                        TaskManagerPollingSeconds = ConfigurationManager.AppSettings.Get("TaskManagerPollingSeconds").ToInt(10);
                        StatisticsPollingSeconds = ConfigurationManager.AppSettings.Get("StatisticsPollingSeconds").ToInt(3);
                        ReloadConfigCachePollingSeconds = ConfigurationManager.AppSettings.Get("ReloadConfigCachePollingSeconds").ToInt(60);
                        CheckDatabaseConnectionPollingSeconds = ConfigurationManager.AppSettings.Get("CheckDatabaseConnectionPollingSeconds").ToInt(60);

                        Config.LoadMessageQueueProvidersConfiguration();

                        DAL.ArubaMessageBrokerDal.RefreshConfigurationSections();
                    }
                }
                catch { }

                System.Threading.Thread.Sleep(ReloadConfigCachePollingMilliSeconds);
            }
        }

        static void PrintQueueStatisticsWorker()
        {
            timerStat.Start();

            while (true)
            {   
                // Calculate statistics
                timerStat.Stop();
                var queueStatistics = new List<QueueStatistic>();
                try
                {
                    var listQueueThreads = QueueThreads.Select(x => new { 
                        ConfigQueueName = x.ConfigQueue.Name, 
                        IsThreadAlive = x.IsThreadAlive(),
                        IsWorking = x.IsWorking,
                        IsRecentWorking = x.IsRecentWorking,
                        StopRequest = x.StopRequest,
                        NumberOfWorkedOperations = x.NumberOfWorkedOperations,
                        NumberOfWorkedOperationsInOk = x.NumberOfWorkedOperationsInOk,
                        NumberOfWorkedOperationsInError = x.NumberOfWorkedOperationsInError,
                        NumberOfWorkedOperationsInRetry = x.NumberOfWorkedOperationsInRetry,
                        GetNextNumberOfNewWorkedOperations = x.GetNextNumberOfNewWorkedOperations(),
                        TotalWorkingElapsed = x.TotalWorkingElapsed
                    }).ToList();

                    var configQueueNames = listQueueThreads.GroupBy(x => x.ConfigQueueName).OrderBy(x => x.Key).Select(x => x.Key).ToList();
                    foreach (var configQueueName in configQueueNames)
                    {
                        var queueThreads = listQueueThreads.Where(x => x.ConfigQueueName == configQueueName).ToList();

                        var numberOfThreadsActive = queueThreads.Where(x => x.IsThreadAlive).Count();
                        var numberOfThreadsWorking = queueThreads.Where(x => (x.IsWorking || x.IsRecentWorking)).Count();
                        var numberOfThreadsStopping = queueThreads.Where(x => (x.StopRequest || Consumer.StopRequest)).Count();

                        var numberOfMessagesProcessed = queueThreads.Sum(x => x.NumberOfWorkedOperations);
                        var numberOfMessagesProcessedInOk = queueThreads.Sum(x => x.NumberOfWorkedOperationsInOk);
                        var numberOfMessagesProcessedInError = queueThreads.Sum(x => x.NumberOfWorkedOperationsInError);
                        var numberOfMessagesProcessedInRetry = queueThreads.Sum(x => x.NumberOfWorkedOperationsInRetry);

                        var numberOfNewWorkedOperations = queueThreads.Sum(x => x.GetNextNumberOfNewWorkedOperations);
                        var numberOfMessagesProcessedPerSec = Math.Round(numberOfNewWorkedOperations / timerStat.Elapsed.TotalSeconds, 2);

                        var averageTimeProcessingMessage = queueThreads.Where(x => x.TotalWorkingElapsed.HasValue && x.NumberOfWorkedOperations > 0).DefaultIfEmpty().Average(x => x != null ? x.TotalWorkingElapsed.Value.Ticks / x.NumberOfWorkedOperations : 0);

                        queueStatistics.Add(new QueueStatistic(configQueueName, numberOfThreadsActive, numberOfThreadsWorking, numberOfThreadsStopping, numberOfMessagesProcessed, numberOfMessagesProcessedInOk, numberOfMessagesProcessedInError, numberOfMessagesProcessedInRetry, numberOfMessagesProcessedPerSec, TimeSpan.FromTicks((long)averageTimeProcessingMessage)));
                    }
                }
                catch (Exception ex)
                {
                    Logger.StatsToFile(LogPathFileThreadsStats, string.Format("Error calculating statistics: {0}", ex.Message));
                }
                timerStat.Reset();
                timerStat.Start();

                // Print statistics
                var stringStats = queueStatistics.ToStringTable(
                        new[] { "Queue", "Active", "Working", "Stopping", "Msg", "Ok", "Err", "Ret", "Mps", "Avg" },
                        q => q.ConfigQueueName, q => q.NumberOfThreadsActive, q => q.NumberOfThreadsWorking, q => q.NumberOfThreadsStopping, q => q.NumberOfMessagesProcessed, q => q.NumberOfMessagesProcessedInOk, q => q.NumberOfMessagesProcessedInError, q => q.NumberOfMessagesProcessedInRetry, q => q.NumberOfMessagesProcessedPerSec, q => q.AverageTimeProcessingMessage);


                var sb = new StringBuilder();
                sb.AppendLine(" *** Queue Statistics ***");
                sb.AppendLine("");
                sb.AppendLine(stringStats);

                sb.AppendLine("");
                sb.AppendLine(string.Format(" Console id: {0}", Config.ConsoleId));
                sb.AppendLine(string.Format(" Machine:    {0} - (Proc: {1}, Mem: {2:N1}GB)", ConsoleInstance.MachineName, ConsoleInstance.ProcessorCount, ConsoleInstance.MemoryGB));
                sb.AppendLine(string.Format(" OS:         {0}", ConsoleInstance.OSVersion));
                sb.AppendLine("");
                sb.AppendLine(string.Format(" Database state:    {0} - {1} ", CurrentDatabaseConnection, GetTristateBoolDescr(DatabaseConnectionStateOk, "?", "OK", "ERR!")));
                if (CurrentConnectedMessageQueueProvider != null)
                    sb.AppendLine(string.Format(" Message provider:  {0} - {1}", CurrentConnectedMessageQueueProvider.GetConnectionHostInfo(), GetTristateBoolDescr(MessageProviderStateOk, "?", "OK", "ERR!")));
                else
                    sb.AppendLine(string.Format(" Message provider:  {0}", GetTristateBoolDescr(MessageProviderStateOk, "?", "OK", "ERR!")));
                sb.AppendLine("");
                sb.AppendLine(string.Format(" Last update:       {0:dd-MM-yyyy HH:mm:ss}", DateTime.Now));
                sb.AppendLine(string.Format(" Last loaded cache: {0:dd-MM-yyyy HH:mm:ss}", DAL.ArubaMessageBrokerDal.LastReloadCacheDate));
                sb.AppendLine("");

                if (Logger.WriteLogToFile)
                {
                    sb.AppendLine(string.Format(" Log threads to:  {0}", LogPathThreads));
                    //sb.AppendLine(string.Format(" Log messages to: {0}", LogPathMessage));
                }
                else
                {
                    sb.AppendLine(" LOG DISABLED!");
                }

                sb.AppendLine("");

                var consoleBuffer = sb.ToString();

                if (!Logger.WriteLogToConsole)
                {
                    Console.Clear();
                    Console.WriteLine(consoleBuffer);
                    PrintKeyInfo();
                }

                if (Logger.WriteLogToFile)
                {
                    Logger.StatsToFile(LogPathFileThreadsStats, consoleBuffer);
                }

                System.Threading.Thread.Sleep(StatisticsPollingMilliSeconds);
            }
        }

        static void CheckProvidersConnectionWorker()
        {
            while (true)
            {
                CheckProvidersConnection();

                System.Threading.Thread.Sleep(CheckDatabaseConnectionPollingMilliSeconds);
            }
        }

        static void CheckProvidersConnection(bool forceInit = false)
        {
            try
            {
                if (forceInit)
                    Consumer.Init();

                DatabaseConnectionStateOk = ArubaMessageBrokerDal.CheckDatabaseConnenction();
                CurrentDatabaseConnection = ArubaMessageBrokerDal.GetCurrentDatabaseConnection();
                MessageProviderStateOk = Consumer.ProviderStateOk;
                CurrentConnectedMessageQueueProvider = Consumer.MessageQueueProvider;
            }
            catch { }
        }

        static void ResetStatistics()
        {
            QueueThreads.ForEach(x => x.ResetStats());
        }

        static List<ConfigQueue> GetConfigQueuesToDequeue()
        {
            // Read Config
            var queuesToDequeue = new List<string>();
            var queuesToDequeueConfig = QueuesToDequeueConfig;
            if (!string.IsNullOrEmpty(queuesToDequeueConfig))
            {
                foreach (var s in queuesToDequeueConfig.Split(','))
                {
                    if (s.Trim().Length > 0)
                        queuesToDequeue.Add(s.Trim());
                }
            }

            // Read db
            var configQueues = Aruba.MessageBrokerSystem.DAL.ArubaMessageBrokerDal.GetConfigQueues();
            if (queuesToDequeue != null && queuesToDequeue.Count > 0)
                configQueues = configQueues.Where(x => queuesToDequeue.Contains(x.Name)).ToList();

            return configQueues;
        }

        static void Console_CancelKeyPress(object sender, ConsoleCancelEventArgs e)
        {
            e.Cancel = true;
            if (Logger.WriteLogToConsole)
            {
                Console.TreatControlCAsInput = true;
                Logger.WriteLogToConsole = false;
                ClearConsoleReadKeyBuffer();
                Console.TreatControlCAsInput = false;
                return;
            }
            Console.TreatControlCAsInput = true;
            FinishOrRestart();
            Console.TreatControlCAsInput = false;
        }

        static void PrintKeyInfo()
        {
            if (!Logger.WriteLogToConsole)
            {
                if (ActiveFinishOrRestart)
                {
                    switch (CurrentKeyAction)
                    {
                        case KeyAction.Quit:
                            Console.WriteLine(" Shutting down... Please wait...");
                            break;
                        case KeyAction.Restart:
                            Console.WriteLine(" Restarting... Please wait...");
                            break;
                        case KeyAction.ReloadConfigCache:
                            Console.WriteLine(" Reloading configuration cache... Please wait...");
                            break;
                        case KeyAction.Logs:
                            Console.WriteLine(" View logs on console: {0}", Logger.WriteLogToConsole);
                            break;
                        case KeyAction.Statistics:
                            Console.WriteLine(" View statistics: {0}", !Logger.WriteLogToConsole);
                            break;
                        case KeyAction.ResetStatistics:
                            Console.WriteLine(" Resetting statistics... Please wait...");
                            break;
                        case KeyAction.DisableLog:
                            Console.WriteLine(" Write log to file: {0}", Logger.WriteLogToFile);
                            break;
                        default:
                            System.Console.WriteLine("");
                            System.Console.WriteLine(" Press [Q] to safety quit");
                            System.Console.WriteLine(" Press [R] to restart");
                            System.Console.WriteLine(" Press [A] to reload configuration cache");
                            System.Console.WriteLine(" Press [L] to view log");
                            System.Console.WriteLine(" Press [S] to view statistics");
                            System.Console.WriteLine(" Press [T] to reset statistics");
                            if (Logger.WriteLogToFile)
                                System.Console.WriteLine(" Press [X] to suppress log to file");
                            else
                                System.Console.WriteLine(" Press [X] to enable log to file");
                            System.Console.WriteLine("");
                            System.Console.WriteLine(" Press [other key] to cancel");
                            System.Console.WriteLine("");
                            break;
                    }

                }
                else
                {
                    //System.Console.WriteLine("");
                    Console.WriteLine(" Press CTRL+C for options");
                    System.Console.WriteLine("");
                }
            }
        }

        static void FinishOrRestart()
        {
            if (ActiveFinishOrRestart)
                return;
            ActiveFinishOrRestart = true;

            ClearConsoleReadKeyBuffer();
            var info = Console.ReadKey(true);
            ClearConsoleReadKeyBuffer();

            if (info.Key == ConsoleKey.Q)
            {
                ShutDown();
            }
            else if (info.Key == ConsoleKey.R)
            {
                Restart();
            }
            else if (info.Key == ConsoleKey.A)
            {
                ReloadConfigCacheManualSingle();
            }
            else if (info.Key == ConsoleKey.L)
            {
                CurrentKeyAction = KeyAction.Logs;

                Logger.WriteLogToConsole = true;
            }
            else if (info.Key == ConsoleKey.S)
            {
                CurrentKeyAction = KeyAction.Statistics;

                Logger.WriteLogToConsole = false;
            }
            else if (info.Key == ConsoleKey.T)
            {
                CurrentKeyAction = KeyAction.ResetStatistics;

                ResetStatistics();
            }
            else if (info.Key == ConsoleKey.X)
            {
                CurrentKeyAction = KeyAction.DisableLog;

                Logger.WriteLogToFile = !Logger.WriteLogToFile;
            }

            CurrentKeyAction = KeyAction.None;
            ActiveFinishOrRestart = false;
        }

        static void ClearConsoleReadKeyBuffer()
        {
            while (Console.KeyAvailable)
                Console.ReadKey(true);
        }

        static string GetTristateBoolDescr(bool? b, string ifNull, string ifTrue, string ifFalse)
        {
            if (!b.HasValue)
                return ifNull;
            else if (b.Value)
                return ifTrue;
            else
                return ifFalse;
        }

        static Thread ThreadReloadConfigCacheManualSingle = null;
        static void ReloadConfigCacheManualSingle()
        {   
            try
            {
                if (ThreadReloadConfigCacheManualSingle != null && ThreadReloadConfigCacheManualSingle.IsAlive)
                {
                    return;
                }

                ThreadReloadConfigCacheManualSingle = new Thread(() =>
                    {
                        ConfigurationManager.RefreshSection("appSettings");
                        ConfigurationManager.RefreshSection("connectionStrings");

                        TaskManagerPollingSeconds = ConfigurationManager.AppSettings.Get("TaskManagerPollingSeconds").ToInt(10);
                        StatisticsPollingSeconds = ConfigurationManager.AppSettings.Get("StatisticsPollingSeconds").ToInt(3);
                        ReloadConfigCachePollingSeconds = ConfigurationManager.AppSettings.Get("ReloadConfigCachePollingSeconds").ToInt(60);
                        CheckDatabaseConnectionPollingSeconds = ConfigurationManager.AppSettings.Get("CheckDatabaseConnectionPollingSeconds").ToInt(60);

                        Config.LoadMessageQueueProvidersConfiguration();

                        DAL.ArubaMessageBrokerDal.RefreshConfigurationSections();
                        DAL.ArubaMessageBrokerDal.ReloadConfigCache(true);
                        
                    });
                ThreadReloadConfigCacheManualSingle.Start();
            }
            catch
            { }
        }

        static void ShutDown()
        {
            CurrentKeyAction = KeyAction.Quit;

            Consumer.Stop();
            //ConsoleInstance.CloseMutex();

            QueueThreads.ForEach(x => x.Join());
            System.Environment.Exit(0);
        }

        static void Restart()
        {
            CurrentKeyAction = KeyAction.Restart;

            Consumer.Stop();
            //ConsoleInstance.CloseMutex();

            var fileName = Assembly.GetExecutingAssembly().Location;
            System.Diagnostics.Process.Start(fileName);

            QueueThreads.ForEach(x => x.Join());
            System.Environment.Exit(0);
        }

        static void NamedPipeExternalCommandWorker()
        {
            while (!Consumer.StopRequest)
            {
                try
                {
                    string pipeName = string.Format("{0}-{1}", "Aruba.MessageBrokerSystem.ServerConsole", Config.ConsoleId);
                    using (var pipeServer = new System.IO.Pipes.NamedPipeServerStream(pipeName, System.IO.Pipes.PipeDirection.InOut, -1))
                    {
                        pipeServer.WaitForConnection();

                        StreamWriter streamWriter = new StreamWriter(pipeServer) { AutoFlush = true };
                        StreamReader streamReader = new StreamReader(pipeServer);

                        var message = streamReader.ReadLine();

                        streamWriter.WriteLine("{0}", Process.GetCurrentProcess().Id);
                        streamWriter.Flush();
                        pipeServer.WaitForPipeDrain();

                        if (message.Equals("Close", StringComparison.InvariantCultureIgnoreCase))
                        {
                            ShutDown();
                            return;
                        }
                        else if (message.Equals("Restart", StringComparison.InvariantCultureIgnoreCase))
                        {
                            Restart();
                            return;
                        }
                    }
                }
                catch
                { }
            }
        }

        static void InitAssemblies()
        {
            Exception ex;
            if (!RuntimeAssemblyResolver.InitAssemblies(out ex))
            {
                Logger.ErrorToFile(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Error force loading assemblies: {1}", DateTime.Now, ex.ToStringEx());
            }
        }
    }
}
