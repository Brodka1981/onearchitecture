using System;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO;
using Aruba.ServiceReferences.CerberoSecService;
using System.Net.Http;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.WFSSO
{
    public class OPCreateWebmailSessionID : OperationBase<DTO.SsoRequest, string, NullWorkflowOperationValidator<DTO.SsoRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateWebmailSessionID(DTO.SsoRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                CUST_ReadModelInterface custReadInterface = new CUST_ReadModelInterface(UserContext);
                SSO_ReadModelInterface ssoModelInterface = new SSO_ReadModelInterface(UserContext);

                if (Parameter == null || Parameter.AdditionalParameters == null)
                {
                    throw new WorkflowOperationException(MessageCodesSSO.ERR_GET_SSO_INVALID_PARAMETER.AddPar(""));
                }

                if (!Parameter.AdditionalParameters.Exists(p => p.Name == "domain"))
                {
                    throw new WorkflowOperationException(MessageCodesSSO.ERR_GET_SSO_INVALID_PARAMETER.AddPar("domain"));
                }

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

                var domain = "postmaster@" + Parameter.AdditionalParameters.FirstOrDefault(p => p.Name == "domain").Value;
                var password = userPasswordResult.ResponseData.Password;

                //test postmaster@websol.com - 123aruba

                var getSsoDestionationInfo = ssoModelInterface.GetSsoDestination(Parameter.CompanyCode, Parameter.BrandCode, "webmailInternalReq", null);

                string destinationUrl = getSsoDestionationInfo.DestinationUrl
                    .Replace("%Login%", domain)
                    .Replace("%Passwd%", password);

                using (var client = new HttpClient())
                {
                    var response = client.GetAsync(destinationUrl).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = response.Content;

                        // by calling .Result you are synchronously reading the result
                        string responseString = responseContent.ReadAsStringAsync().Result;

                        //If ok get the sessionID
                        if (responseString.Split('\n')[0] == "0")
                        {
                            Result = responseString.Split('\n')[1];
                        }
                        else
                        {
                            string error = responseString.Split('\n')[1];
                            throw new WorkflowOperationException(MessageCodesSSO.ERR_GET_SSO_SESSIONID_FAILED.AddPar(domain, error));
                        }
                    }
                }
                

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
