using Aruba.MessageBrokerSystem.DAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.MessageBrokerSystem.Server;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Aruba.MessageBrokerSystem.Server
{
    public class QueueThread
    {
        public Thread Thread { get; set; }
        public int ThreadId
        {
            get
            {
                if (Thread != null)
                    return Thread.ManagedThreadId;
                return -1;
            }
        }
        public ConfigQueue ConfigQueue { get; set; }
        public volatile bool StopRequest = false;
        public void Stop()
        {
            StopRequest = true;
        }

        private bool _isWorking = false;
        public bool IsWorking
        {
            get
            {
                return _isWorking;
            }
            //set
            //{
            //    _isWorking = value;
            //    if (_isWorking)
            //    {
            //        StartWorkingDate = DateTime.Now;
            //        EndWorkingDate = null;
            //        timer = Stopwatch.StartNew();
            //    }
            //    else
            //    {
            //        timer.Stop();
            //        EndWorkingDate = DateTime.Now;
            //        if (WorkedElapsed.HasValue)
            //            WorkedElapsed = WorkedElapsed.Value.Add(timer.Elapsed);
            //        else
            //            WorkedElapsed = timer.Elapsed;
            //        NumberOfWorkedOperations++;
            //    }
            //}
        }

        public void StartWorking()
        {
            _isWorking = true;
            StartWorkingDate = DateTime.Now;
            EndWorkingDate = null;
            timer = Stopwatch.StartNew();
        }

        public void SetRetryWorking()
        {
            NumberOfWorkedOperationsInRetry++;
        }

        public void EndWorking(bool success)
        {
            if (_isWorking)
            {
                _isWorking = false;
                EndWorkingDate = DateTime.Now;
                if (timer != null)
                {
                    timer.Stop();
                    if (TotalWorkingElapsed.HasValue)
                        TotalWorkingElapsed = TotalWorkingElapsed.Value.Add(timer.Elapsed);
                    else
                        TotalWorkingElapsed = timer.Elapsed;
                }

                NumberOfWorkedOperations++;
                if (!success)
                    NumberOfWorkedOperationsInError++;
                else
                    NumberOfWorkedOperationsInOk++;
            }
        }

        private Stopwatch timer { get; set; }

        public DateTime? StartWorkingDate { get; set; }
        public DateTime? EndWorkingDate { get; set; }
        
        public int NumberOfWorkedOperations { get; set; }
        public int NumberOfWorkedOperationsInOk { get; set; }
        public int NumberOfWorkedOperationsInError { get; set; }
        public int NumberOfWorkedOperationsInRetry { get; set; }

        private int _numberOfNewWorkedOperations = 0;
        public int GetNextNumberOfNewWorkedOperations()
        {
            var ret = NumberOfWorkedOperations - _numberOfNewWorkedOperations;
            _numberOfNewWorkedOperations = NumberOfWorkedOperations;
            return ret;
        }
        public TimeSpan? TotalWorkingElapsed { get; set; }

        public void ResetStats()
        { 
            NumberOfWorkedOperations = 0;
            TotalWorkingElapsed = TimeSpan.FromTicks(0);
            _numberOfNewWorkedOperations = 0;
            NumberOfWorkedOperationsInOk = 0;
            NumberOfWorkedOperationsInError = 0;
            NumberOfWorkedOperationsInRetry = 0;
        }

        public bool IsRecentWorking
        {
            get
            {
                if (IsWorking)
                    return true;
                if (StartWorkingDate.HasValue && EndWorkingDate.HasValue)
                    return (DateTime.Now - EndWorkingDate.Value).TotalSeconds <= 3;
                return false;
            }
        }

        private string _logPathFileThreads = "";
        public string LogPathFileThreads
        {
            get
            {
                SetLogPathFileThread();
                return _logPathFileThreads;
            }
        }

        //private string _logPathFileMessage = "";
        //public string LogPathFileMessage
        //{
        //    get
        //    {
        //        return _logPathFileMessage;
        //    }
        //}

        public QueueThread(ConfigQueue configQueue)
        {   
            ConfigQueue = configQueue;
            Thread = new Thread(Run);
            Thread.Start();
        }

        private void Run()
        {
            Consumer.DequeueMessages(this);
        }

        public bool IsThreadAlive()
        {
            return (Thread != null && Thread.IsAlive);
        }

        public void Restart()
        {
            if (!IsThreadAlive())
            {
                SetLogPathFile(null);
                Thread = new Thread(Run);
                Thread.Start();
            }
        }

        public void Join()
        {
            if (Thread != null)
                Thread.Join();
        }

        public void SetLogPathFile(string messageLogId)
        {
            var path = LoggerPath.GetLogPathThreads();
            _logPathFileThreads = Path.Combine(path, string.Format("Log_{0}_{1}.log", ConfigQueue.Name, ThreadId));

            //if (!string.IsNullOrEmpty(messageLogId))
            //{
            //    path = LoggerPath.GetLogPathMessages();
            //    _logPathFileMessage = Path.Combine(path, string.Format("Message_{0}.log", messageLogId));
            //}
            //else
            //{
            //    _logPathFileMessage = "";
            //}
        }

        public void SetLogPathFileThread()
        {
            var path = LoggerPath.GetLogPathThreads();
            _logPathFileThreads = Path.Combine(path, string.Format("Log_{0}_{1}.log", ConfigQueue.Name, ThreadId));
        }

        public void LogInfo(string text, params object[] args)
        {
            Logger.InfoToFile(LogPathFileThreads, text, args);

            //if (!string.IsNullOrEmpty(LogPathFileMessage))
            //    Logger.InfoToFile(LogPathFileMessage, text, args);
        }

        public void LogWarning(string text, params object[] args)
        {
            Logger.WarningToFile(LogPathFileThreads, text, args);

            //if (!string.IsNullOrEmpty(LogPathFileMessage))
            //    Logger.WarningToFile(LogPathFileMessage, text, args);
        }

        public void LogError(string text, params object[] args)
        {
            Logger.ErrorToFile(LogPathFileThreads, text, args);

            //if (!string.IsNullOrEmpty(LogPathFileMessage))
            //    Logger.ErrorToFile(LogPathFileMessage, text, args);
        }

    }
}
