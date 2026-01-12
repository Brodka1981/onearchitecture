using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoSecService;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFSSO
{
    public class OPCreatePaymentSsoCryptParameter : OperationBase<SsoRequest, string, NullWorkflowOperationValidator<DTO.SsoRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreatePaymentSsoCryptParameter(SsoRequest parameter) : base(parameter) { }

        public override void Run()
        {
            var chiave = ConfigurationManager.AppSettings["PaymentSsoCryptKey"];
            var iv = ConfigurationManager.AppSettings["PaymentSsoCryptIv"];

            try
            {
                var additionalSsoParameters = new List<string>();
                var custReadInterface = new CUST_ReadModelInterface(UserContext);
                var techoInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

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

                string serviceTypeNames = GetParameterValue(Parameter.AdditionalParameters, "ServiceTypeNames");
                string isPreorder = GetParameterValue(Parameter.AdditionalParameters, "IsPreorder");
                string cbaAddCard = GetParameterValue(Parameter.AdditionalParameters, "CbaAddCard");
                string tipoPagamento = GetParameterValue(Parameter.AdditionalParameters, "TipoPagamento");
                string idOrdine = GetParameterValue(Parameter.AdditionalParameters, "IDOrdine");
                var isEsecurityString = GetParameterValue(Parameter.AdditionalParameters, "IsEsecurity");
                bool isEsecuritySso = GetParameterValue(Parameter.AdditionalParameters, "IsEsecurity").Equals(Boolean.TrueString, StringComparison.InvariantCultureIgnoreCase);
                string additionalCustomInfo = GetParameterValue(Parameter.AdditionalParameters, "AdditionalCustomInfo");
                string returnUrl = GetParameterValue(Parameter.AdditionalParameters, "ReturnUrl");
                string serviceIdAddCard = GetParameterValue(Parameter.AdditionalParameters, "ServiceId");
                string serviceTypeAddCard = GetParameterValue(Parameter.AdditionalParameters, "ServiceType");
                string manageCards = GetParameterValue(Parameter.AdditionalParameters, "ManageCards");

                if (!string.IsNullOrWhiteSpace(tipoPagamento))
                {
                    var paramName = isEsecuritySso ? "TipoPagamentoPec" : "TipoPagamento";
                    additionalSsoParameters.Add(string.Format("{0}={1}", paramName, tipoPagamento));
                }

                if (!string.IsNullOrWhiteSpace(idOrdine))
                {
                    var paramName = isEsecuritySso ? "IdOrdinePec" : "IDOrdine";
                    additionalSsoParameters.Add(string.Format("{0}={1}", paramName, idOrdine));
                }

                if (!string.IsNullOrWhiteSpace(isPreorder))
                {
                    additionalSsoParameters.Add(string.Format("IsPreorder={0}", isPreorder));
                }

                if (!string.IsNullOrWhiteSpace(cbaAddCard))
                {
                    additionalSsoParameters.Add(string.Format("CbaAddCard={0}", cbaAddCard));
                }

                if (!string.IsNullOrWhiteSpace(Parameter.SsoToken))
                {
                    additionalSsoParameters.Add(string.Format("SsoToken={0}", Parameter.SsoToken));
                }

                if (!string.IsNullOrWhiteSpace(additionalCustomInfo))
                {
                    additionalSsoParameters.Add(string.Format("AdditionalCustomInfo={0}", additionalCustomInfo));
                }

                if (!string.IsNullOrWhiteSpace(returnUrl))
                {
                    additionalSsoParameters.Add(string.Format("ReturnUrl={0}", returnUrl));
                }

                if (!string.IsNullOrWhiteSpace(serviceIdAddCard))
                {
                    additionalSsoParameters.Add(string.Format("ServiceId={0}", serviceIdAddCard));
                }

                if (!string.IsNullOrWhiteSpace(serviceTypeAddCard))
                {
                    additionalSsoParameters.Add(string.Format("ServiceType={0}", serviceTypeAddCard));
                }

                if (!string.IsNullOrWhiteSpace(manageCards))
                {
                    additionalSsoParameters.Add(string.Format("ManageCards={0}", manageCards));
                }

                if (!string.IsNullOrWhiteSpace(serviceTypeNames))
                {
                    var splittedServiceTypeNames = serviceTypeNames.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    List<int> serviceIds = new List<int>();

                    foreach (var serviceTypeName in splittedServiceTypeNames)
                    {
                        int? serviceId = techoInterface.GetServiceIdByName(serviceTypeName);

                        if (!serviceId.HasValue)
                        {
                            throw new InvalidOperationException(string.Format("Error while trying to get serviceId by serviceName"));
                        }
                        else
                        {
                            serviceIds.Add(serviceId.Value);
                        }
                    }

                    var joinCardService = string.Join(",", serviceIds);

                    if (!string.IsNullOrWhiteSpace(joinCardService))
                    {
                        additionalSsoParameters.Add(string.Format("JoinCardService={0}", joinCardService));
                    }
                }

                //Escape del campo password per evitare errori di conversione dei caratteri speciali (vedi +, interpretato come spazio nelle URL).
                string encryptedPass = Uri.EscapeDataString(userPasswordResult.ResponseData.Password);

                var clearCrypt = string.Format("UserLogin={0}&UserPwd={1}", UserContext.UserName, encryptedPass);

                if (additionalSsoParameters.Any())
                {
                    clearCrypt = clearCrypt + "&" + string.Join("&", additionalSsoParameters);
                }

                using (var cryptoProvider = new TDESCryptoExtensions(chiave, iv))
                {
                    Result = cryptoProvider.Encrypt(clearCrypt);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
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

        private static string GetParameterValue(IEnumerable<SsoRequestParameter> parameters, string paramName)
        {
            if (parameters.Any(p => p.Name == paramName))
            {
                return parameters.First(p => p.Name == paramName).Value;
            }

            return string.Empty;
        }
    }
}
