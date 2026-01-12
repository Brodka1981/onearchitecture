using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Aruba.WebApi.Client;
using Aruba.Workflow.WebApi.Entities;
using Newtonsoft.Json;
using Aruba;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;

namespace WebApiMonitor
{
    public partial class Monitor : System.Web.UI.Page
    {
        private string company;
        private string login;
        private string password;
        private string loginCustomer;
        private string passwordCustomer;
        
        private string appName = "Monitor";
        private string sourceIP = "1.1.1.1";
        private string sessionID = Guid.NewGuid().ToString();
        private string version = "1";

        private const string ConfigKeyPrefix_UrlWebApi = "UrlWebApi_";
        private const string ConfigKeyPrefix_MonitoredQueues = "MonitoredQueues_";

        private int count = 1;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            bool hasError = false;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            lblStartDate.Text = "<span class=\"success\">START DATE: " + string.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now) + "</span>";

            try
            {
                Stopwatch stopwatch2 = new Stopwatch();
                
                company = ConfigurationManager.AppSettings["ApiCompany"];
                login = ConfigurationManager.AppSettings["ApiLogin"];
                password = ConfigurationManager.AppSettings["ApiPassword"];
                loginCustomer = ConfigurationManager.AppSettings["ApiCustomerLogin"];
                passwordCustomer = ConfigurationManager.AppSettings["ApiCustomerPassword"];

                sessionID = Guid.NewGuid().ToString();
                
                WebApiCaller caller = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common);

                stopwatch2.Reset();
                stopwatch2.Start();
                var authData = Authenticate(caller, true);
                stopwatch2.Stop();
                if (!CheckAuthenticationResult(authData, true, stopwatch2.Elapsed))
                {
                    hasError = true;
                    return;
                }

                if (!string.IsNullOrEmpty(loginCustomer))
                {
                    stopwatch2.Reset();
                    stopwatch2.Start();
                    var authDataCustomer = Authenticate(caller, false);
                    stopwatch2.Stop();
                    if (!CheckAuthenticationResult(authDataCustomer, false, stopwatch2.Elapsed))
                    {
                        hasError = true;
                    }
                }

                int idCount = 2;
                var listAsyncPingTask = new List<AsyncPingTask>();

                foreach (var config_UrlWebApi in ConfigurationManager.AppSettings.AllKeys)
                {
                    if (config_UrlWebApi.StartsWith(ConfigKeyPrefix_UrlWebApi))
                    {
                        string configKeySuffix_MonitoredQueues = "";

                        var arrTmp = config_UrlWebApi.Split('_');
                        if (arrTmp.Length == 2)
                            configKeySuffix_MonitoredQueues = arrTmp[1];
                        
                        var queues = ConfigurationManager.AppSettings.Get(string.Format("{0}{1}", ConfigKeyPrefix_MonitoredQueues, configKeySuffix_MonitoredQueues)).ToListString(' ');

                        foreach (var queue in queues)
                        {
                            if (queue != null && queue.Trim() != "")
                            {
                                idCount++;

                                var asyncPingTask = new AsyncPingTask(idCount, config_UrlWebApi, queue, authData);
                                asyncPingTask.Start();

                                listAsyncPingTask.Add(asyncPingTask);
                            }
                        }
                    }
                }

                listAsyncPingTask.ForEach(x => x.Join());
                foreach (var asyncPingTask in listAsyncPingTask)
                {
                    lblResultCalls.Text += "<span class=\"" + (asyncPingTask.HasError ? "error" : "success") + "\">" + asyncPingTask.Id.ToString().PadLeft(3, '0') + " - [ELAPSED: " + asyncPingTask.Elapsed.ToString() + "]" + " - " + asyncPingTask.LogMessage + "</span><br/>";

                    if (asyncPingTask.HasError)
                    {
                        hasError = true;
                        lblDescription.Text += "<span class=\"" + (asyncPingTask.HasError ? "error" : "success") + "\">" + asyncPingTask.Id.ToString().PadLeft(3, '0') + ": " + asyncPingTask.LogDetail + "</span><br /><br />";
                    }
                }

            }
            catch (Exception ex)
            {
                hasError = true;
                lblResultAuth.Text += "<br/>";
                Log("ALERT KO: " + ex.Message, ex.ToString(), true, stopwatch.Elapsed);
                lblResultAuth.Text += "<br/>";
            }
            finally
            {
                stopwatch.Stop();
                lblElapsed.Text = "<span class=\"success\">TOTAL ELAPSED TIME: " + stopwatch.Elapsed.ToString() + "</span>";
                lblStatus.Text = "<span class=\"" + (hasError ? "error" : "success") + "\">STATUS: " + (hasError ? "ALERT KO" : "SUCCESS") + "</span>";
                lblEndDate.Text = "<span class=\"success\">END DATE: " + string.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now) + "</span>";
            }
        }
        
        private ApiResponse<Aruba.Business.ReadModel.AuthResult> Authenticate(WebApiCaller caller, bool isAdmin)
        {
            var authData = caller.Authenticate(new ApiRequest<Aruba.Business.DTO.UserAuthData>()
            {
                AppName = appName,
                ClientIP = sourceIP,
                IsAsync = false,
                SessionID = sessionID,
                Version = version,
                Body = new Aruba.Business.DTO.UserAuthData()
                {
                    CompanyCode = company,
                    Login = isAdmin ? login : loginCustomer,
                    Password = isAdmin ? password : passwordCustomer,
                    RequiredBrandCodes = new List<string>(),
                    RequiredRoles = new List<string>(),
                    RequiredSubjectTypes = new List<int>()
                }
            });
            return authData;
        }
        private bool CheckAuthenticationResult(ApiResponse<Aruba.Business.ReadModel.AuthResult> authData, bool isAdmin, TimeSpan elapsed)
        {
            if (!authData.Success)
            {
                Log("api.aruba.it/common: ALERT KO: Authentication Error " + (isAdmin ? "ADMIN" : "CUSTOMER") + ": " + authData.ResultCode, JsonConvert.SerializeObject(authData, Formatting.Indented), true, elapsed);
            }
            else
            {
                Log("api.aruba.it/common: AUTH OK " + (isAdmin ? "ADMIN" : "CUSTOMER"), JsonConvert.SerializeObject(authData.Body, Formatting.Indented), false, elapsed);
            }

            return authData.Success;

        }
        private void Log(string message, string details, bool error, TimeSpan elapsed)
        {
            lblResultAuth.Text += "<span class=\"" + (error ? "error" : "success") + "\">" + count.ToString().PadLeft(3, '0') + " - " + " [ELAPSED: " + elapsed.ToString() + "]" + " - " + message + "</span><br/>";

            if (error)
                lblDescription.Text += "<span class=\"" + (error ? "error" : "success") + "\">" + count.ToString().PadLeft(3, '0') + ": " + details + "</span><br /><br />";
            
            count++;
        }

    }

    class AsyncPingTask
    {
        private string AppName = "Monitor";
        private string SourceIP = "1.1.1.1";
        private string SessionID = Guid.NewGuid().ToString();
        private string Version = "1";

        public int Id { get; private set; }
        private string Config_UrlWebApi { get; set; }
        private string UrlWebApi
        {
            get
            {
                if (WebApiCaller != null)
                    return WebApiCaller.UrlWebApi;
                else
                    return "";
            }
        }
        private string Queue { get; set; }
        private ApiResponse<Aruba.Business.ReadModel.AuthResult> AuthData { get; set; }
        private WebApiCaller WebApiCaller { get; set; }
        
        private Thread Thread { get; set; }

        private Stopwatch Stopwatch = new Stopwatch();
        public TimeSpan Elapsed {
            get
            {
                return Stopwatch.Elapsed;
            }
        }

        public string LogMessage { get; private set; }
        public string LogDetail { get; private set; }
        public bool HasError { get; private set; }

        public AsyncPingTask(int id, string config_UrlWebApi, string queue, ApiResponse<Aruba.Business.ReadModel.AuthResult> authData)
        {
            Id = id;
            Config_UrlWebApi = config_UrlWebApi;
            Queue = queue;
            AuthData = authData;

            WebApiCaller = new WebApiCaller(config_UrlWebApi);
        }

        public void Start()
        {   
            Thread = new Thread(Ping);
            Thread.Start();
        }

        public void Join()
        {
            if (Thread != null)
                Thread.Join();
        }

        private void Ping()
        {
            Stopwatch.Start();

            try
            {
                var result = WebApiCaller.CallWebApiPost<string, bool>(new ApiRequest<string>()
                {
                    AppName = AppName,
                    ClientIP = SourceIP,
                    IsAsync = false,
                    SessionID = SessionID,
                    Version = Version,
                    AuthToken = AuthData.Body.SsoToken,
                    Body = Queue
                }, "Monitor", "Ping");

                if (!result.Success)
                {
                    LogMessage = "URL: " + UrlWebApi + " - QUEUE: " + Queue + " - ALERT KO: API Call Error: " + result.ResultCode;
                    LogDetail = JsonConvert.SerializeObject(result, Formatting.Indented);
                    HasError = true;
                }
                else if (!result.Body)
                {
                    LogMessage = "URL: " + UrlWebApi + " - QUEUE: " + Queue + " - ALERT KO: API Application Error: " + result.ResultCode;
                    LogDetail = JsonConvert.SerializeObject(result, Formatting.Indented);
                    HasError = true;
                }
                else
                {
                    LogMessage = "URL: " + UrlWebApi + " - QUEUE: " + Queue + " - API OK";
                    LogDetail = JsonConvert.SerializeObject(result, Formatting.Indented);
                    HasError = false;
                }
            }
            catch { }
            finally
            {
                Stopwatch.Stop();
            }

        }
        
        
    }

}