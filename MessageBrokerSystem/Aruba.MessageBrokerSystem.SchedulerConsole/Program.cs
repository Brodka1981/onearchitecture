using Aruba.MessageBrokerSystem.Client;
using Aruba.MessageBrokerSystem.DAL;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace Aruba.MessageBrokerSystem.SchedulerConsole
{
    class Program
    {
        static bool StopRequest { get; set; }
        static Thread ThreadExecuteSchedulers;
        static Thread ThreadExecuteFixDiedSchedulers;
        static Thread NamedPipeExternalCommandThread;
        static int PollingExecuteSchedulersSec { get; set; }
        static int PollingExecuteSchedulersMilliSec
        {
            get
            {
                return PollingExecuteSchedulersSec * 1000;
            }
        }

        static int PollingFixDiedSchedulersSec { get; set; }
        static int PollingFixDiedSchedulersMillisec
        {
            get
            {
                return PollingFixDiedSchedulersSec * 1000;
            }
        }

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
                return System.IO.Path.Combine(LogPathThreads, "SchedulerConsole.log");
            }
        }

        static void Main(string[] args)
        {
            // FORCE LOAD ASSEMBLIES
            InitAssemblies();

            Config.ConsoleName = ConfigurationManager.AppSettings.Get("ConsoleName").ToStringEx("SchedulerConsole");
            if (args.Length > 0)
            {
                // EXAMPLE: 1
                var consoleId = args[0].Trim().ToIntNull();
                if (consoleId.HasValue)
                {
                    Config.ConsoleId = consoleId.Value;
                }
            }
            ArubaMessageBrokerDal.ConsoleId = Config.ConsoleId.ToString();

            PollingExecuteSchedulersSec = ConfigurationManager.AppSettings.Get("PollingExecuteSchedulersSec").ToInt(30);
            PollingFixDiedSchedulersSec = ConfigurationManager.AppSettings.Get("PollingFixDiedSchedulersSec").ToInt(300);

            // Init Path
            var initLogPathThreads = LogPathThreads;
            //var initAssemblyPath = RuntimeAssemblyResolver.AssemblyPath;
            //var initAssemblyPathWorkSpace = RuntimeAssemblyResolver.AssemblyPathWorkSpace;

            Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "");
            Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Start Console {1}.{2}", DateTime.Now, Config.ConsoleName, Config.ConsoleId);

            NamedPipeExternalCommandThread = new Thread(NamedPipeExternalCommandWorker);
            NamedPipeExternalCommandThread.Start();

            ThreadExecuteSchedulers = new Thread(ExecuteSchedulersWorker);
            ThreadExecuteSchedulers.Start();

            ThreadExecuteFixDiedSchedulers = new Thread(ExecuteFixDiedSchedulers);
            ThreadExecuteFixDiedSchedulers.Start();

            ThreadExecuteSchedulers.Join();
            SchedulerThreadsManager.WaitAll();

            Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: End Console {1}.{2}, StopRequest: {3}", DateTime.Now, Config.ConsoleName, Config.ConsoleId, StopRequest);
        }

        static void ExecuteSchedulersWorker()
        {
            Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Start ExecuteSchedulersWorker {1}.{2}", DateTime.Now, Config.ConsoleName, Config.ConsoleId);

            while (!StopRequest)
            {
                try
                {
                    var scheduler = ArubaMessageBrokerDal.PickNextScheduler(Config.ConsoleId, null);
                    while (scheduler != null)
                    {
                        if (!scheduler.NextDate.HasValue)
                            scheduler.NextDate = scheduler.InitialDate;

                        var currentDate = ArubaMessageBrokerDal.GetServerDbCurrentDate();
                        TimeSpan? diff = TimeSpan.FromSeconds(0);

                        if (scheduler.NextDate < currentDate)
                        {
                            diff = currentDate - scheduler.NextDate;
                        }

                        // If the difference of time is less of the DeltaTryExecution -> Execute
                        if (scheduler.DeltaTryExecution == null || diff <= scheduler.DeltaTryExecution)
                        {
                            Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Execute scheduler: {1} - {2}", DateTime.Now, scheduler.SchedulerID, scheduler.Name);

                            var schedulerPar = scheduler;
                            var schedulerThread = new Thread(() => { ExecuteSchedulerWorker(schedulerPar); });
                            schedulerThread.Start();
                        }
                        else // Otherwise update db with the next date
                        {
                            Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Skip scheduler: {1} - {2} - (Delta check, only update next date)", DateTime.Now, scheduler.SchedulerID, scheduler.Name);

                            scheduler.NextDate = GetNextDate(scheduler);
                            scheduler.IsRunning = false;
                            ArubaMessageBrokerDal.UpdateScheduler(scheduler);
                        }


                        scheduler = ArubaMessageBrokerDal.PickNextScheduler(Config.ConsoleId, scheduler.SchedulerID);
                    }
                }
                catch (Exception ex)
                {
                    Logger.ErrorToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Error executing scheduler: {1}", DateTime.Now, ex.ToString());
                }

                System.Threading.Thread.Sleep(PollingExecuteSchedulersMilliSec);

            }

            Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: End ExecuteSchedulersWorker {1}.{2}, StopRequest: {3}", DateTime.Now, Config.ConsoleName, Config.ConsoleId, StopRequest);
        }

        static void ExecuteSchedulerWorker(Scheduler scheduler)
        {
            // ADDITIONAL LOG
            Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: SCHEDULER: {1} - {2}, START ExecuteSchedulerWorker", DateTime.Now, scheduler.SchedulerID, scheduler.Name);
            //

            SchedulerThreadsManager.Add(Thread.CurrentThread);
            ActionTimer stayAliveActionTimer = null;

            var startDate = ArubaMessageBrokerDal.GetServerDbCurrentDate();

            try
            {
                var schedulerExecutions = scheduler.NewSchedulerExecutions();
                schedulerExecutions.StartDate = startDate;

                // INSERT SCHEDULEREXECUTIONS
                try
                {
                    // ADDITIONAL LOG
                    Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: SCHEDULER: {1} - {2}, INSERT SCHEDULEREXECUTIONS", DateTime.Now, scheduler.SchedulerID, scheduler.Name);
                    //

                    ArubaMessageBrokerDal.InsertSchedulerExecutions(schedulerExecutions);
                    scheduler.CurrentSchedulerExecutionsID = schedulerExecutions.SchedulerExecutionsID;
                }
                catch (Exception ex)
                {
                    Logger.ErrorToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Error executing ExecuteSchedulerWorker - InsertSchedulerExecutions ({1}): {2}", DateTime.Now, scheduler.SchedulerID, ex.ToString());
                    scheduler.CurrentSchedulerExecutionsID = null;
                }

                // UPDATE SCHEDULER (CurrentSchedulerExecutionsID)
                try
                {
                    // ADDITIONAL LOG
                    Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: SCHEDULER: {1} - {2}, UPDATE SCHEDULER (CurrentSchedulerExecutionsID)", DateTime.Now, scheduler.SchedulerID, scheduler.Name);
                    //

                    ArubaMessageBrokerDal.UpdateScheduler(scheduler);
                }
                catch (Exception ex)
                {
                    Logger.ErrorToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Error executing ExecuteSchedulerWorker UpdateScheduler ({1}): {2}", DateTime.Now, scheduler.SchedulerID, ex.ToString());
                }

                try
                {
                    // START STAY ALIVE WORKER
                    stayAliveActionTimer = new ActionTimer(() => UpdateSchedulerStayAliveWorker(scheduler.SchedulerID), Config.UpdateSchedulerStayAlivePollingSec, Config.UpdateSchedulerStayAlivePollingSec);
                    //

                    try
                    {
                        Exception exception;
                        
                        var messageBrokerRequest = RuntimeAssemblyResolver.DeserializeMessage(scheduler.MessageBrokerRequest, out exception);

                        if (messageBrokerRequest == null)
                        {
                            throw new Exception(string.Format("Invalid MessageBrokerRequest: {0}", exception != null ? exception.ToString() : null));
                        }

                        messageBrokerRequest.WorkflowClassAssembly = scheduler.WorkflowClassAssembly;
                        messageBrokerRequest.WorkflowClassName = scheduler.WorkflowClassName;
                        messageBrokerRequest.Controller = "SchedulerConsole";
                        messageBrokerRequest.Action = scheduler.Name;
                        messageBrokerRequest.ClientIP = Config.GetLocalIPAddress();
                        messageBrokerRequest.AppName = string.Format("{0}.{1}", Config.ConsoleName, Config.ConsoleId);
                        messageBrokerRequest.ReferenceId = scheduler.SchedulerID;
                        messageBrokerRequest.ReferenceValue = scheduler.Name;
                        messageBrokerRequest.SessionID = Guid.NewGuid().ToString();
                        messageBrokerRequest.RequestID = Guid.NewGuid().ToString();
                        messageBrokerRequest.IsAsync = false;

                        // ADDITIONAL LOG
                        Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: SCHEDULER: {1} - {2}, START CALL WORKFLOW", DateTime.Now, scheduler.SchedulerID, scheduler.Name);
                        //

                        var response = new Producer().EnqueueMessage(messageBrokerRequest);

                        // ADDITIONAL LOG
                        Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: SCHEDULER: {1} - {2}, END CALL WORKFLOW", DateTime.Now, scheduler.SchedulerID, scheduler.Name);
                        //

                        schedulerExecutions.MessageID = response.MessageId;
                        schedulerExecutions.IsSuccess = response.Success;
                        schedulerExecutions.EndDate = ArubaMessageBrokerDal.GetServerDbCurrentDate();
                        schedulerExecutions.WorkflowResult = JsonSerializer.ObjectToString(response);
                        schedulerExecutions.Error = string.Format("{0} - {1} - {2}", response.ResultCode, response.ResultMessage, response.ResultSystemMessage);

                    }
                    catch (Exception ex)
                    {
                        schedulerExecutions.IsSuccess = false;
                        schedulerExecutions.EndDate = ArubaMessageBrokerDal.GetServerDbCurrentDate();
                        schedulerExecutions.Error = ex.ToString();
                    }
                }
                catch (Exception ex)
                {
                    schedulerExecutions.IsSuccess = false;
                    schedulerExecutions.EndDate = ArubaMessageBrokerDal.GetServerDbCurrentDate();
                    schedulerExecutions.Error = ex.ToString();
                }
                finally
                {
                    // STOP STAY ALIVE
                    if (stayAliveActionTimer != null)
                        stayAliveActionTimer.Stop();
                    //
                }

                scheduler.IsRunning = false;
                scheduler.LastExecutionDate = startDate;
                scheduler.NextDate = GetNextDate(scheduler);

                // UPDATE SCHEDULEREXECUTIONS
                try
                {
                    // ADDITIONAL LOG
                    Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: SCHEDULER: {1} - {2}, UPDATE SCHEDULEREXECUTIONS", DateTime.Now, scheduler.SchedulerID, scheduler.Name);
                    //

                    ArubaMessageBrokerDal.UpdateSchedulerExecutions(schedulerExecutions);
                }
                catch (Exception ex)
                {
                    Logger.ErrorToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Error executing ExecuteSchedulerWorker - UpdateSchedulerExecutions ({1}): {2}", DateTime.Now, scheduler.SchedulerID, ex.ToString());
                }

                // UPDATE SCHEDULER
                try
                {
                    // ADDITIONAL LOG
                    Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: SCHEDULER: {1} - {2}, UPDATE SCHEDULER", DateTime.Now, scheduler.SchedulerID, scheduler.Name);
                    //

                    ArubaMessageBrokerDal.UpdateScheduler(scheduler);
                }
                catch (Exception ex)
                {
                    Logger.ErrorToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Error executing ExecuteSchedulerWorker UpdateScheduler ({1}): {2}", DateTime.Now, scheduler.SchedulerID, ex.ToString());
                }
            }
            catch (Exception ex)
            {
                Logger.ErrorToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Error executing ExecuteSchedulerWorker: {1}", DateTime.Now, ex.ToString());
                // STOP STAY ALIVE
                if (stayAliveActionTimer != null)
                    stayAliveActionTimer.Stop();
                //
            }

            SchedulerThreadsManager.Remove(Thread.CurrentThread);

            // ADDITIONAL LOG
            Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: SCHEDULER: {1} - {2}, END ExecuteSchedulerWorker", DateTime.Now, scheduler.SchedulerID, scheduler.Name);
            //
        }

        static void ExecuteFixDiedSchedulers()
        {
            while (!StopRequest)
            {
                try
                {
                    DAL.ArubaMessageBrokerDal.FixDiedSchedulers(Config.CheckSchedulerRunningEffectiveSec);
                }
                catch
                { }

                System.Threading.Thread.Sleep(PollingFixDiedSchedulersMillisec);
            }
        }

        static DateTime GetNextDate(Scheduler scheduler)
        {
            DateTime date = scheduler.InitialDate;

            var currentDate = ArubaMessageBrokerDal.GetServerDbCurrentDate();

            if (scheduler.UM.Equals("MI", StringComparison.InvariantCultureIgnoreCase))
            {
                while (date < currentDate)
                {
                    date = date.AddMinutes(scheduler.NextQuantity);
                }
            }
            else if (scheduler.UM.Equals("HH", StringComparison.InvariantCultureIgnoreCase))
            {
                while (date < currentDate)
                {
                    date = date.AddHours(scheduler.NextQuantity);
                }
            }
            else if (scheduler.UM.Equals("DD", StringComparison.InvariantCultureIgnoreCase))
            {
                while (date < currentDate)
                {
                    date = date.AddDays(scheduler.NextQuantity);
                }
            }
            else if (scheduler.UM.Equals("WW", StringComparison.InvariantCultureIgnoreCase))
            {
                while (date < currentDate)
                {
                    date = date.AddDays(scheduler.NextQuantity * 7);
                }
            }
            else if (scheduler.UM.Equals("MM", StringComparison.InvariantCultureIgnoreCase))
            {
                while (date < currentDate)
                {
                    date = date.AddMonths(scheduler.NextQuantity);
                }
            }
            else if (scheduler.UM.Equals("YY", StringComparison.InvariantCultureIgnoreCase))
            {
                while (date < currentDate)
                {
                    date = date.AddYears(scheduler.NextQuantity);
                }
            }
            else
            {
                throw new Exception(string.Format("Invalid UM {0}", scheduler.UM));
            }

            return date;
        }

        static void UpdateSchedulerStayAliveWorker(int schedulerId)
        {
            try
            {
                DAL.ArubaMessageBrokerDal.UpdateSchedulerStayAlive(schedulerId);
            }
            catch { }
        }

        static void ShutDown()
        {
            Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Stop Request! Wait for active threads", DateTime.Now);

            StopRequest = true;

            SchedulerThreadsManager.WaitAll();

            Logger.InfoToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Exit Console {1}.{2}, StopRequest: {3}", DateTime.Now, Config.ConsoleName, Config.ConsoleId, StopRequest);

            System.Environment.Exit(0);
        }

        static void NamedPipeExternalCommandWorker()
        {
            while (!StopRequest)
            {
                try
                {
                    string pipeName = string.Format("{0}-{1}", "Aruba.MessageBrokerSystem.SchedulerConsole", Config.ConsoleId);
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
                Logger.ErrorToFileThreadSafe(LogPathFileThreadsConsole, "{0:dd-MM-yyyy HH:mm:ss:fff}: Error force loading assemblies: {1}", DateTime.Now, ex.ToStringEx());
            }
        }
    }

    public static class SchedulerThreadsManager
    {
        private static object _objLock = new object();
        private static object _objLock2 = new object();
        private static List<Thread> Threads = new List<Thread>();

        public static void Add(Thread thread)
        {
            if (thread == null)
                return;

            lock (_objLock)
            {
                try
                {
                    Threads.Add(thread);
                }
                catch { }
            }
        }

        public static void Remove(Thread thread)
        {
            if (thread == null)
                return;

            lock (_objLock)
            {
                try
                {
                    var i = Threads.FindIndex(x => x.ManagedThreadId == thread.ManagedThreadId);
                    if (i >= 0)
                        Threads.RemoveAt(i);
                }
                catch { }
            }
        }

        public static void WaitAll()
        {
            List<Thread> threads = null;
            lock (_objLock)
            {
                try
                {
                    threads = Threads.ToList();
                }
                catch { }
            }

            lock (_objLock2)
            {
                try
                {
                    if (threads != null)
                        threads.ForEach(x => x.Join());
                }
                catch { }
            }
        }
    }
}
