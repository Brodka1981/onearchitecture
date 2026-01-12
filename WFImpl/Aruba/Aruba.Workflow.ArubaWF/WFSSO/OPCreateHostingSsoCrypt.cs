using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoSecService;
using System;
using System.Configuration;
using System.Security.Cryptography;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFSSO
{
    public class OPCreateHostingSsoCrypt : OperationBase<DTO.SsoRequest, string, NullWorkflowOperationValidator<DTO.SsoRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateHostingSsoCrypt(DTO.SsoRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var custReadInterface = new CUST_ReadModelInterface(UserContext);

                var companyID = custReadInterface.Get_CerberoCompanyId_By_CompanyCode(Parameter.CompanyCode).GetValueOrDefault();
                var serviceManager = new ServiceManager();

                //GET THE USER PASSWORD
                var cerberoSecService = serviceManager.GetCerberoSecService();
                var userPasswordResult = cerberoSecService.GetUserPassword(new GetUserPasswordRequest
                {
                    Authorization = new CerberoAuthorization
                    {
                        CerberoUsr = ConfigurationManager.AppSettings["CerberoSecUserName"],
                        CerberoKey = ConfigurationManager.AppSettings["CerberoSecUserPassword"]
                    },
                    Data = new GetUserPasswordRequestData
                    {
                        UserName = Parameter.UserName
                    },
                    IPRequest = ClientIP
                },
                companyID);

                if (!userPasswordResult.ResponseResult.Success)
                {
                    throw new InvalidOperationException(String.Format("Error while trying to get old customer password from CerberoSec: {0} - {1}",
                        userPasswordResult.ResponseResult.Result, userPasswordResult.ResponseResult.Message));
                }

                var pwd = userPasswordResult.ResponseData.Password;
                var login = Parameter.UserName;
                var date = DateTime.Now; ;
                var request = new
                {
                    Login = login,
                    Password = pwd,
                    Date = date,
                    NomeDominio = (string)null
                };
                string jsonRequest = Newtonsoft.Json.JsonConvert.SerializeObject(request);
                var tokenCrypt = System.Web.HttpUtility.HtmlEncode(AESEncrypt(jsonRequest));
                Result = tokenCrypt;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSSO.ERR_GET_SSO_TOKEN_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        { }

        private static string AESEncrypt(string valueToEncrypt)
        {
            string key = ConfigurationManager.AppSettings["HostingSsoCryptKey"];
            string iv = ConfigurationManager.AppSettings["HostingSsoCryptIv"];

            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(iv))
                throw new ArgumentNullException("Key/IV cannot be null");

            using (var tDESCryptoExtensions = new TDESCryptoExtensions(new RijndaelManaged(), key, iv))
            {
                return tDESCryptoExtensions.Encrypt(valueToEncrypt);
            }
        }
    }
}
