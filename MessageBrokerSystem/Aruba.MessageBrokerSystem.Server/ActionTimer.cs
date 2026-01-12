//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;

//namespace Aruba.MessageBrokerSystem.Server
//{
//    public class ActionTimer : IDisposable
//    {
//        private ManualResetEvent ManualResetEvent { get; set; }
//        private Thread Thread { get; set; }
//        private Action Action { get; set; }

//        public Stopwatch Timer { get; private set; }

//        public int StartDelaySec { get; private set; }
//        public int StartDelayMs
//        {
//            get
//            {
//                return StartDelaySec * 1000;
//            }
//        }

//        public int FrequencySec { get; private set; }
//        public int FrequencyMs
//        {
//            get
//            {
//                return FrequencySec * 1000;
//            }
//        }

//        public int MaxPeriodSec { get; private set; }
//        public int MaxPeriodMs
//        {
//            get
//            {
//                return MaxPeriodSec * 1000;
//            }
//        }

//        private bool _stopRequest = false;
//        public bool StopRequest
//        {
//            get
//            {
//                if (_stopRequest)
//                    return true;

//                if (MaxPeriodMs > 0 && Timer != null && Timer.ElapsedMilliseconds > MaxPeriodMs)
//                    return true;

//                return false;
//            }
//        }

//        public bool Stopped { get; private set; }
//        public bool Executing { get; private set; }
//        public int Executions { get; private set; }

//        public ActionTimer(Action action, int startDelaySec, int frequencySec, int maxPeriodSec = 0)
//        {
//            if (action == null)
//                return;

//            if (frequencySec <= 0)
//                return;

//            this.Action = action;
//            this.FrequencySec = frequencySec;
//            this.StartDelaySec = startDelaySec;
//            this.MaxPeriodSec = maxPeriodSec;

//            ManualResetEvent = new ManualResetEvent(false);
//            Timer = new Stopwatch();
//            Thread = new Thread(Worker);

//            Timer.Start();
//            Thread.Start();
//        }

//        private void Worker()
//        {
//            ManualResetEvent.WaitOne(StartDelayMs);
//            while (!StopRequest)
//            {
//                try
//                {
//                    Executing = true;
//                    Action();
//                }
//                catch { }
//                finally
//                {
//                    Executing = false;
//                    Executions += 1;
//                }

//                if (StopRequest)
//                    break;

//                ManualResetEvent.WaitOne(FrequencyMs);
//            }

//            try
//            {
//                Stopped = true;
//                if (Timer != null)
//                    Timer.Stop();
//            }
//            catch { }
//        }

//        public void Stop()
//        {
//            try
//            {
//                _stopRequest = true;
//                ManualResetEvent.Set();
//            }
//            catch { }
//        }

//        public void StopJoin()
//        {
//            try
//            {
//                Stop();
//                Thread.Join();
//            }
//            catch { }
//        }

//        public void Dispose()
//        {
//            try
//            {
//                Stop();
//            }
//            catch { }
//        }
//    }
    
//}
