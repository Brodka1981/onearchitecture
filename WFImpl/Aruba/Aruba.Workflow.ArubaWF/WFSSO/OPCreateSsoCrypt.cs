using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoSecService;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFSSO
{
    public class OPCreateSsoCrypt : OperationBase<DTO.SsoRequest, string, NullWorkflowOperationValidator<DTO.SsoRequest>>
    {
        private const string _enableAutoRenew = "ENABLEAUTORENEW";
        private const string _urlWithEnableAutoRenew = "UserLogin={0}&UserPwd={1}{2}{3}&CbaAddCard=yes&JoinCardService={4}";
        private const string _urlWithoutEnableAutoRenew = "UserLogin={0}&UserPwd={1}{2}{3}";

        private TECHNO_SERV_ReadModelInterface _technorailInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateSsoCrypt(DTO.SsoRequest parameter) : base(parameter) { }

        public override void Run()
        {
            var chiave = "C232F43D0332C12700D8FD93F14C641C723CFEE592A2E575";
            var iv = "F1F6DD2D251E741D";

            _technorailInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            try
            {
                CUST_ReadModelInterface custReadInterface = new CUST_ReadModelInterface(UserContext);

                int companyID = custReadInterface.Get_CerberoCompanyId_By_CompanyCode(Parameter.CompanyCode).GetValueOrDefault();
                var serviceManager = new ServiceManager();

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

                string orderId;
                if (Parameter.AdditionalParameters.Any(p => p.Name == "ORDERID"))
                {
                    orderId = "&IdOrdine=" + Parameter.AdditionalParameters.FirstOrDefault(p => p.Name == "ORDERID").Value;
                }
                else
                {
                    orderId = "";
                }

                string tpPag;
                if (Parameter.AdditionalParameters.Any(p => p.Name == "TPPAG"))
                {
                    tpPag = "&TipoPagamento=" + Parameter.AdditionalParameters.FirstOrDefault(p => p.Name == "TPPAG").Value;
                }
                else
                {
                    tpPag = "";
                }

                string serviceName;
                if (Parameter.AdditionalParameters.Any(p => p.Name == "SERVICENAME"))
                {
                    serviceName = Parameter.AdditionalParameters.FirstOrDefault(p => p.Name == "SERVICENAME").Value;
                }
                else
                {
                    throw new InvalidOperationException(String.Format("Error while trying to get serviceName"));
                }

                //Find idService
                int? serviceId = _technorailInterface.GetServiceIdByName(serviceName);                
                if (!serviceId.HasValue || serviceId<=0)
                {
                    throw new InvalidOperationException(String.Format("Error while trying to get serviceId for {0}", serviceName));
                }

                var url = EnableAutoRenew() ? _urlWithEnableAutoRenew : _urlWithoutEnableAutoRenew;
                var clearCrypt = string.Format(url, Parameter.UserName, userPasswordResult.ResponseData.Password, orderId, tpPag, serviceId);

                TDESCryptoExtensions asd = new TDESCryptoExtensions(chiave, iv);              
                var cryptedQueryString = asd.Encrypt(clearCrypt);

                Result = cryptedQueryString;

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

        private bool EnableAutoRenew()
        {
            var ssoParameter = Parameter.AdditionalParameters.FirstOrDefault(p => p.Name.ToUpper() == _enableAutoRenew);
            if (ssoParameter == null)
                return true;
            return Convert.ToBoolean(ssoParameter.Value);
        }

        public override void Reverse()
        {
            if (Result != null)
            {

            }
        }
    }
}
