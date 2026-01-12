using Aruba.ServiceReferences.CerberoSecService;
using System;
using System.Configuration;

namespace Aruba.ServiceReferences
{
    public class WsAdminCompanyAdministrator
    {
        public static int CloudCompanyUserAdmins_CerberoCompanyId = ConfigurationManager.AppSettings.Get("CloudCompanyUserAdmins_CerberoCompanyId").ToInt();

        public static string ClientIP = Helper.GetLocalIPAddress();

        private object _objLock = new object();

        public int CompanyID { get; set; }
        public string UserName { get; set; }

        public bool LoadedPassword { get; private set; }

        private string _password;

        public bool HasErrorLoadingPassword { get; private set; }
        public string ErrorLoadingPassword { get; private set; }

        public WsAdminCompanyAdministrator(int companyID, string userName)
        {
            CompanyID = companyID;
            UserName = userName;
        }

        public string GetPassword()
        {
            if (!LoadedPassword)
            {
                LoadPassword();
            }
            return _password;
        }

        private void SetPassword(string password)
        {
            _password = password;
            LoadedPassword = true;
        }

        public void LoadPassword(bool force = false)
        {
            if (!force && LoadedPassword)
            {
                return;
            }

            lock (_objLock)
            {

                if (!force && LoadedPassword)
                {
                    return;
                }

                try
                {
                    var clientIP = ClientIP;
                    var serviceManager = new ServiceManager();
                    var cerberoSecService = serviceManager.GetCerberoSecService();
                    var getUserPasswordRequest = cerberoSecService.GetUserPassword(new GetUserPasswordRequest
                    {
                        Authorization = new CerberoAuthorization
                        {
                            CerberoUsr = ConfigurationManager.AppSettings["CerberoSecUser"] ?? ConfigurationManager.AppSettings["CerberoSecUserName"],
                            CerberoKey = ConfigurationManager.AppSettings["CerberoSecKey"] ?? ConfigurationManager.AppSettings["CerberoSecUserPassword"]
                        },
                        Data = new GetUserPasswordRequestData
                        {
                            UserName = this.UserName
                        },
                        IPRequest = clientIP
                    },
                        CloudCompanyUserAdmins_CerberoCompanyId);

                    if (getUserPasswordRequest.ResponseResult.Success)
                    {
                        this.SetPassword(getUserPasswordRequest.ResponseData.Password);
                        HasErrorLoadingPassword = false;
                        ErrorLoadingPassword = "";
                    }
                    else
                    {
                        HasErrorLoadingPassword = true;
                        ErrorLoadingPassword = string.Format("Error loading password: {0} - {1}", getUserPasswordRequest.ResponseResult.Code, getUserPasswordRequest.ResponseResult.Message);
                    }
                }
                catch (Exception ex)
                {
                    HasErrorLoadingPassword = true;
                    ErrorLoadingPassword = string.Format("Error loading password: {0}", ex.ToString());
                }
            }
        }
    }
}
