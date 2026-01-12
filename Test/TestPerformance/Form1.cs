using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Client;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client;
using Aruba.Workflow;
using Aruba.Workflow.WebApi.Common;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestPerformance
{
    public partial class Form1 : Form
    {
        List<Thread> threads = new List<Thread>();
        static Stopwatch timer = new Stopwatch();
        static int numberOfThreads = 0;

        static volatile bool stopRequest = false;

        System.Windows.Forms.Timer TimerStat = new System.Windows.Forms.Timer();

        class TimeTask
        {
            public int TaskId { get; set; }
            public TimeSpan Elapsed { get; set; }

            public TimeTask(int taskId, TimeSpan elapsed)
            {
                TaskId = taskId;
                Elapsed = elapsed;
            }
        }

        class ThreadPar
        {
            public string UrlWebApi { get; set; }
            public string Token { get; set; }
            public bool IsAsync { get; set; }
            public bool NoWebApi { get; set; }
        }

        BlockingCollection<TimeTask> listOfTimeTask = new BlockingCollection<TimeTask>();

        public Form1()
        {
            InitializeComponent();

            tbUrlWebApi.Text = ConfigurationManager.AppSettings.Get("UrlWebApi");
            TimerStat.Tick += TimerStat_Tick;
            TimerStat.Interval = 1000;
            EnableControl(false);
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Start();
        }

        private void btnRunSingle_Click(object sender, EventArgs e)
        {
            EnableControl(true);
            var isAsync = cbAsync.Checked;
            var noWebApi = cbNoWebApi.Checked;

            string token = Authenticate();
            var threadPar = new ThreadPar { UrlWebApi = tbUrlWebApi.Text, Token = token, IsAsync = isAsync, NoWebApi = noWebApi };
            CallWebApi(threadPar);

            EnableControl(false);
        }

        
        private void btnStop_Click(object sender, EventArgs e)
        {
            Stop();
        }

        void Start()
        {
            Cursor.Current = Cursors.WaitCursor;
            EnableControl(true);

            stopRequest = false;
            numberOfThreads = tbNumberOfThreads.Text.ToInt();
            tbNumberOfThreads.Text = numberOfThreads.ToString();
            var isAsync = cbAsync.Checked;
            var noWebApi = cbNoWebApi.Checked;

            string token = Authenticate();
            var threadPar = new ThreadPar { UrlWebApi = tbUrlWebApi.Text, Token = token, IsAsync = isAsync, NoWebApi = noWebApi };

            timer.Reset();
            timer.Start();

            listOfTimeTask = new BlockingCollection<TimeTask>();
            threads = new List<Thread>();
            for (int i = 0; i < numberOfThreads; i++)
            {
                var thread = new Thread(DoWork);
                thread.Start(threadPar);
                threads.Add(thread);
            }

            TimerStat.Start();
        }

        static Stopwatch timerStat = new Stopwatch();
        static int prevCount = 0;
        void TimerStat_Tick(object sender, EventArgs e)
        {
            var list = listOfTimeTask.ToList();

            timerStat.Stop();
            double numberOfCallsPerSecond = 0;
            int count = 0;
            if (list.Count > 0)
            {
                var numThreads = list.GroupBy(x => x.TaskId).Count();
                count = list.Count;

                var totalTimeTicks = list.Sum(x => x.Elapsed.Ticks);
                var totalTimeSec = totalTimeTicks / 1000;
                var mediaTicks = totalTimeTicks / count;

                tbTime.Text = TimeSpan.FromTicks(mediaTicks).ToString();
                tbNumberOfCalls.Text = count.ToString();
                tbLastTime.Text = list.Last().Elapsed.ToString();

                numberOfCallsPerSecond = Math.Round((count - prevCount) / timerStat.Elapsed.TotalSeconds, 2);
                tbNumberOfCallsPerSecond.Text = Math.Round(numberOfCallsPerSecond, 2).ToString();
            }
            prevCount = count;
            timerStat.Reset();
            timerStat.Start();
        }

        // "http://localhost:58074/"
        
        void Stop()
        {   
            timer.Stop();

            stopRequest = true;

            threads.ForEach(x => x.Join());

            TimerStat.Stop();

            Cursor.Current = Cursors.Default;
            EnableControl(false);
        }

        void EnableControl(bool started)
        {
            tbUrlWebApi.Enabled = !started;
            tbNumberOfThreads.Enabled = !started;
            btnOk.Enabled = !started;
            btnRunSingle.Enabled = !started;
            cbAsync.Enabled = !started;
            cbNoWebApi.Enabled = !started;

            btnStop.Enabled = started;
        }

        void DoWork(object par)
        {
            while (true)
            {
                var threadPar = par as ThreadPar;
                if (stopRequest)
                    return;
                var timer = new Stopwatch();
                timer.Start();
                CallWebApi(threadPar);
                timer.Stop();
                listOfTimeTask.Add(new TimeTask(System.Threading.Thread.CurrentThread.ManagedThreadId, timer.Elapsed));
            }
        }

        //void DoWorkNoWebApi()
        //{
        //    while (true)
        //    {
        //        if (stopRequest)
        //            return;
        //        var timer = new Stopwatch();
        //        timer.Start();
        //        CallNoWebApi();
        //        timer.Stop();
        //        listOfTimeTask.Add(new TimeTask(System.Threading.Thread.CurrentThread.ManagedThreadId, timer.Elapsed));
        //    }
        //}

        //void DoWorkNoWebApiAsync()
        //{
        //    while (true)
        //    {
        //        if (stopRequest)
        //            return;
        //        var timer = new Stopwatch();
        //        timer.Start();
        //        CallNoWebApiAsync();
        //        timer.Stop();
        //        listOfTimeTask.Add(new TimeTask(System.Threading.Thread.CurrentThread.ManagedThreadId, timer.Elapsed));
        //    }
        //}

        void CallWebApi(ThreadPar threadPar)
        {

            if (!threadPar.NoWebApi)
            {
                // CALL WEB API - PASSING TOKEN
                var apiRequest = new ApiRequest<Dummy>();
                apiRequest.AuthToken = threadPar.Token;
                apiRequest.IsAsync = threadPar.IsAsync;
                apiRequest.AppName = "ClientAppName";
                apiRequest.ClientIP = "127.0.0.1";
                apiRequest.SessionID = "SessionID";
                apiRequest.Version = "0.1.23";

                apiRequest.Body = new Dummy() { Name = "Test call" };
                var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Dummy, Dummy>(apiRequest, "dummy", "post");

                if (result.Success)
                {

                }
                else
                {
                    //result.ValidationResultSummary
                }
            }
            else
            {
                var messageBrokerRequest = new MessageBrokerRequest();
                messageBrokerRequest.Controller = "Dummy";
                messageBrokerRequest.Action = "POST";

                messageBrokerRequest.ClientIP = "127.0.0.1";
                messageBrokerRequest.AppName = "App";
                //messageBrokerRequest.Login = "WebApiTest";
                //messageBrokerRequest.CompanyID = new Random().Next(1, 3);
                messageBrokerRequest.SessionID = "sessid";
                messageBrokerRequest.RequestID = Guid.NewGuid().ToString();

                messageBrokerRequest.AddWorkflowParameter<Dummy>("Dummy", new Dummy() { Name = "new Dummy", PrefixCode = "NCP" });
                messageBrokerRequest.AddWorkflowParameter<bool>("GenerateTestRandomError", true);
                
                messageBrokerRequest.IsAsync = threadPar.IsAsync;
                var response = new Producer().EnqueueMessage(messageBrokerRequest);
            }
        }

        string Authenticate()
        {
            string login = "admin-cart@aruba.it";
            string password = "123aruba";
            string clientIP = "127.0.0.1";
            string appName = "TestPerformance";
            string sessionID = Guid.NewGuid().ToString();
            string companyCode = "ARUBA";
            string version = "";
            // AUTHENTICATE & GET TOKEN
            var userAuthData = new UserAuthData();
            userAuthData.CompanyCode = companyCode;
            userAuthData.Login = login;
            userAuthData.Password = password;

            var apiRequest = new ApiRequest<UserAuthData>();
            apiRequest.AppName = appName;
            apiRequest.ClientIP = clientIP;
            apiRequest.SessionID = sessionID;
            apiRequest.Version = version;
            apiRequest.Body = userAuthData;

            var apiResponseAuth = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(apiRequest);
            if (apiResponseAuth.Success)
            {
                return apiResponseAuth.Body.SsoToken;
            }
            else
            {
                throw new Exception(apiResponseAuth.ResultMessage);
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            //Producer.Close();
        }

        

        //delegate void SetTextCallback(string text);

        //private void SetText(string text)
        //{
        //    // InvokeRequired required compares the thread ID of the
        //    // calling thread to the thread ID of the creating thread.
        //    // If these threads are different, it returns true.
        //    if (this.tbThreadsDone.InvokeRequired)
        //    {
        //        SetTextCallback d = new SetTextCallback(SetText);
        //        this.BeginInvoke(d, new object[] { text });
        //    }
        //    else
        //    {
        //        this.tbThreadsDone.Text = text;
        //        this.Refresh();
        //    }
        //}


        
    }
}
