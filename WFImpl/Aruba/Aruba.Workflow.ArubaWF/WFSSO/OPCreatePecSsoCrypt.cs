using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoSecService;
using System;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFSSO
{
    public class OPCreatePecSsoCrypt : OperationBase<DTO.SsoRequest, string, NullWorkflowOperationValidator<DTO.SsoRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreatePecSsoCrypt(DTO.SsoRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                CUST_ReadModelInterface custReadInterface = new CUST_ReadModelInterface(UserContext);
                //string key = ConfigurationManager.AppSettings["AreaClienti.EncriptKey"];
                

                int companyID = custReadInterface.Get_CerberoCompanyId_By_CompanyCode(Parameter.CompanyCode).GetValueOrDefault();
                var serviceManager = new ServiceManager();

                //I GET THE PASSWORD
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

                string key = ConfigurationManager.AppSettings["AreaClienti.AesKey"];
                string iv = ConfigurationManager.AppSettings["AreaClienti.AesIv"];

                if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(iv))
                    throw new ArgumentNullException("Key/IV cannot be null");

                byte[] bakey = System.Text.Encoding.Default.GetBytes(key);
                var hexStringKey = System.BitConverter.ToString(bakey);
                hexStringKey = hexStringKey.Replace("-", "");

                byte[] baiv = System.Text.Encoding.Default.GetBytes(iv);
                var hexStringIv = System.BitConverter.ToString(baiv);
                hexStringIv = hexStringIv.Replace("-", "");

                string urlQueryString;

                using (var aesCryptoExtensions = new TDESCryptoExtensions(new RijndaelManaged(), hexStringKey, hexStringIv))
                {
                    string encriptedPwd = aesCryptoExtensions.Encrypt(userPasswordResult.ResponseData.Password);

                    //I GET THE CRYPTED USERNAME

                    string encriptedLogin = aesCryptoExtensions.Encrypt(Parameter.UserName);

                    //I GET THE CRYPTED DATE

                    string datetimeNowString = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    string encriptedDate = aesCryptoExtensions.Encrypt(datetimeNowString);

                    urlQueryString = string.Format("login={0}&password={1}&date={2}", HttpUtility.UrlEncode(encriptedLogin), HttpUtility.UrlEncode(encriptedPwd), HttpUtility.UrlEncode(encriptedDate));
                }

                if(string.IsNullOrEmpty(urlQueryString))
                    throw new Exception("urlQueryString is null or empty");

                Result = urlQueryString;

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
        {
            if (Result != null)
            {

            }
        }
    }
}
