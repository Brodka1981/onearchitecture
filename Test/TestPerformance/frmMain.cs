using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Client;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Client;
using Aruba.Workflow;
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
    public partial class frmMain : Form
    {
        List<Thread> threads = new List<Thread>();
        static Stopwatch timer = new Stopwatch();
        static int numberOfThreads = 0;

        static volatile bool stopRequest = false;

        System.Windows.Forms.Timer TimerStat = new System.Windows.Forms.Timer();
        
        BlockingCollection<TimeTask> listOfTimeTask = new BlockingCollection<TimeTask>();
        
        DateTime dateStart = DateTime.Now;
        DateTime dateEnd = DateTime.Now;

        Aruba.Business.ReadModel.AuthResult LastAuthResult = null;

        public frmMain()
        {
            InitializeComponent();

            //tbUrlWebApi.Text = ConfigurationManager.AppSettings.Get("UrlWebApi");
            TimerStat.Tick += TimerStat_Tick;
            TimerStat.Interval = 1000;
            EnableControl(false);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            EnableControl(true);

            stopRequest = false;
            numberOfThreads = tbNumberOfThreads.Value.ToInt();
            var isAsync = cbAsync.Checked;
            var noWebApi = cbNoWebApi.Checked;

            string token;
            string error;
            if (!Authenticate(out token, out error))
            {
                MessageBox.Show(string.Format("Auth Error: {0}", error));
                Cursor.Current = Cursors.Default;
                EnableControl(false);
                return;
            }
            var threadPar = new ThreadPar { UrlWebApi = cmbUrlWebApi.Text, Queue = cmbQueue.Text, Token = token, IsAsync = isAsync, NoWebApi = noWebApi };

            listOfTimeTask = new BlockingCollection<TimeTask>();

            timer.Reset();
            timer.Start();
            dateStart = DateTime.Now;

            threads = new List<Thread>();
            for (int i = 0; i < numberOfThreads; i++)
            {
                var thread = new Thread(DoWork);
                thread.Start(threadPar);
                threads.Add(thread);
            }

            TimerStat.Start();
        }

        private void btnRunSingle_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            EnableControl(true);
            
            var isAsync = cbAsync.Checked;
            var noWebApi = cbNoWebApi.Checked;

            string token;
            string error;
            if (!Authenticate(out token, out error))
            {
                MessageBox.Show(string.Format("Auth Error: {0}", error));
                Cursor.Current = Cursors.Default;
                EnableControl(false);
                return;
            }
            var threadPar = new ThreadPar { UrlWebApi = cmbUrlWebApi.Text, Queue = cmbQueue.Text, Token = token, IsAsync = isAsync, NoWebApi = noWebApi };

            listOfTimeTask = new BlockingCollection<TimeTask>();
            dateStart = DateTime.Now;

            var timerLocal = new Stopwatch();
            timerLocal.Start();
            var bSuccess = CallWebApi(threadPar, out error);
            timerLocal.Stop();
            listOfTimeTask.Add(new TimeTask(System.Threading.Thread.CurrentThread.ManagedThreadId, timerLocal.Elapsed, bSuccess, error));

            dateEnd = DateTime.Now;

            CalcStat(dateEnd);

            Cursor.Current = Cursors.Default;
            EnableControl(false);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            stopRequest = true;

            TimerStat.Stop();
                        
            threads.ForEach(x => x.Join());

            timer.Stop();
            dateEnd = DateTime.Now;

            CalcStat(dateEnd);

            Cursor.Current = Cursors.Default;
            EnableControl(false);
        }

        void DoWork(object par)
        {
            while (true)
            {
                var threadPar = par as ThreadPar;
                if (stopRequest)
                    return;

                var timerLocal = new Stopwatch();
                timerLocal.Start();
                string error;
                var bSuccess = CallWebApi(threadPar, out error);
                timerLocal.Stop();
                listOfTimeTask.Add(new TimeTask(System.Threading.Thread.CurrentThread.ManagedThreadId, timerLocal.Elapsed, bSuccess, error));
            }
        }
        
        void TimerStat_Tick(object sender, EventArgs e)
        {
            var count = CalcStat(DateTime.Now);

            if (rbForSec.Checked)
            {
                if ((DateTime.Now - dateStart) >= TimeSpan.FromSeconds(txtTimerSec.Value.ToInt()))
                {
                    btnStop_Click(sender, e);
                }
            }
            else if (rbForCalls.Checked)
            {
                if (count >= txtCalls.Value.ToInt())
                {
                    btnStop_Click(sender, e);
                }
            }
        }

        int CalcStat(DateTime dateEndPar)
        {

            var list = listOfTimeTask.ToList();
            var count = list.Count;
            var totalSec = (dateEndPar - dateStart).TotalSeconds;
            
            tbNumberOfCalls.Text = count.ToString();
            txtTime.Text = Math.Round(totalSec, 2).ToString();

            var numThreads = list.GroupBy(x => x.TaskId).Count();
            txtThreadNum.Text = numThreads.ToString();
            
            tbNumberOfCallsPerSecond.Text = Math.Round(count / totalSec, 2).ToString();

            txtNumErrors.Text = list.Count(x => x.Success == false).ToStringEx();

            if (count > 0)
            {
                var totalTimeTicks = list.Sum(x => x.Elapsed.Ticks);
                var mediaTicks = totalTimeTicks / count;
                txtTimeAvgCall.Text = TimeSpan.FromTicks(mediaTicks).ToString();
                tbLastTime.Text = list.Last().Elapsed.ToString();
            }
            return count;
        }
        

        void EnableControl(bool started)
        {
            cmbUrlWebApi.Enabled = !started;
            tbNumberOfThreads.Enabled = !started;
            btnStart.Enabled = !started;
            btnRunSingle.Enabled = !started;
            cbAsync.Enabled = !started;
            cbNoWebApi.Enabled = !started;
            cmbQueue.Enabled = !started;
            btnDetail.Enabled = !started;
            btnLoginDetail.Enabled = !started;
            cmbLogin.Enabled = !started;
            cmbPwd.Enabled = !started;

            if (started)
            {
                txtTimerSec.Enabled = false;
                txtCalls.Enabled = false;
            }
            else
            {
                txtTimerSec.Enabled = rbForSec.Checked;
                txtCalls.Enabled = rbForCalls.Checked;
            }

            btnStop.Enabled = started;
        }

        bool CallWebApi(ThreadPar threadPar, out string error)
        {
            error = "";
            if (!threadPar.NoWebApi)
            {
                // CALL WEB API - PASSING TOKEN
                var apiRequest = new ApiRequest<string>();
                apiRequest.AuthToken = threadPar.Token;
                apiRequest.IsAsync = threadPar.IsAsync;
                apiRequest.AppName = "TestPerformance";
                apiRequest.ClientIP = "127.0.0.1";
                apiRequest.SessionID = "SessionID";
                apiRequest.Version = "0.1.23";

                apiRequest.Body = threadPar.Queue;
                var webApiCaller = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common);
                webApiCaller.UrlWebApi = threadPar.UrlWebApi;
                var response = webApiCaller.CallWebApiPost<string, bool>(apiRequest, "Monitor", "Ping");

                error = string.Format("{0} - {1} - {2}", response.ResultCode, response.ResultMessage, response.ExceptionMessage);

                return response.Success;
            }
            else
            {
                var messageBrokerRequest = new MessageBrokerRequest();
                messageBrokerRequest.Controller = "Monitor";
                messageBrokerRequest.Action = "Ping";

                messageBrokerRequest.AppName = "TestPerformance";
                messageBrokerRequest.ClientIP = "127.0.0.1";
                //messageBrokerRequest.Login = "WebApiTest";
                //messageBrokerRequest.CompanyID = new Random().Next(1, 3);
                //messageBrokerRequest.UserContext = new UserContext()
                messageBrokerRequest.SessionID = "SessionID";
                messageBrokerRequest.RequestID = Guid.NewGuid().ToString();

                messageBrokerRequest.AddWorkflowParameter<string>(threadPar.Queue);
                //messageBrokerRequest.AddWorkflowParameter<bool>("GenerateTestRandomError", true);

                messageBrokerRequest.QueueConfigName = threadPar.Queue;

                messageBrokerRequest.IsAsync = threadPar.IsAsync;
                var response = new Producer().EnqueueMessage(messageBrokerRequest);

                error = string.Format("{0} - {1} - {2}", response.ResultCode, response.ResultMessage, response.Error);

                return response.Success;
            }
        }

        bool Authenticate(out string ssoToken, out string error)
        {
            try
            {
                Stopwatch locTimer = new Stopwatch();
                locTimer.Start();
                //string login = ConfigurationManager.AppSettings.Get("Default_WeabApiLogin").ToStringEx("admin-cart@aruba.it");
                //string password = ConfigurationManager.AppSettings.Get("Default_WeabApiLoginPwd").ToStringEx("123aruba");
                string login = cmbLogin.Text;
                string password = cmbPwd.Text;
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

                var webApiCaller = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common);
                webApiCaller.UrlWebApi = ConfigurationManager.AppSettings.Get("UrlWebApi_Common").ToStringEx("http://api.aruba.it/common");
                var apiResponseAuth = webApiCaller.Authenticate(apiRequest);
                locTimer.Stop();
                txtLoginTime.Text = locTimer.Elapsed.ToString();

                LastAuthResult = apiResponseAuth.Body;

                if (apiResponseAuth.Success)
                {
                    ssoToken = apiResponseAuth.Body.SsoToken;
                    error = "";
                    return true;
                }
                else
                {
                    ssoToken = "";
                    error = string.Format("{0} - {1} - {2}", apiResponseAuth.ResultCode, apiResponseAuth.ResultMessage, apiResponseAuth.ResultMessage);
                    return false;
                }
            }
            catch (Exception ex)
            {
                ssoToken = "";
                error = ex.ToString();
                return false;
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            //Producer.Close();
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            if (listOfTimeTask != null)
            {
                dlgDetail dlgDetail = new dlgDetail(listOfTimeTask.ToList());
                dlgDetail.ShowDialog();
            }
        }

        private void rbForSec_CheckedChanged(object sender, EventArgs e)
        {
            txtTimerSec.Enabled = rbForSec.Checked;
            txtCalls.Enabled = rbForCalls.Checked;
        }

        private void rbForCalls_CheckedChanged(object sender, EventArgs e)
        {
            txtTimerSec.Enabled = rbForSec.Checked;
            txtCalls.Enabled = rbForCalls.Checked;
        }

        private void btnLoginDetail_Click(object sender, EventArgs e)
        {
            if (LastAuthResult != null)
            {
                dlgLoginDetail dlgLoginDetail = new dlgLoginDetail(LastAuthResult);
                dlgLoginDetail.ShowDialog();
            }
        }
    }


    public class TimeTask
    {
        public int TaskId { get; set; }
        public TimeSpan Elapsed { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
        public TimeTask(int taskId, TimeSpan elapsed, bool success, string error)
        {
            TaskId = taskId;
            Elapsed = elapsed;
            Success = success;
            Error = error;
        }
    }

    public class ThreadPar
    {
        public string UrlWebApi { get; set; }
        public string Token { get; set; }
        public bool IsAsync { get; set; }
        public bool NoWebApi { get; set; }
        public string Queue { get; set; }
    }

}

