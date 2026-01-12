using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Net.Http;
using Aruba.Business.DTO.Enums;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using Aruba.Workflow.WebApi.Managers;
using System.Web;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.WebApi.Controllers.GoogleRecaptcha
{
    public class GoogleRecaptchaController : ApiControllerBase
    {

        public ApiResponse<ReadModel.CustomRecaptchaResponse> PostCustomRecaptcha(DTO.CustomRecaptchaRequest request)
        {
            GoogleRecaptchaEngine engine = new GoogleRecaptchaEngine();
            var response = new ApiResponse<ReadModel.CustomRecaptchaResponse>();
            var ip = Helper.GetApiRequest().ClientIP ?? HttpContext.Current.Request.UserHostAddress;
            var debugAddresses = ConfigurationManager.AppSettings["GoogleRecaptchaDevelopAddresses"];
            bool isDebug = false;

            try
            {
                // FASE -1 | Check if we are in Debug

                if (!String.IsNullOrWhiteSpace(debugAddresses) && debugAddresses.Split(';').Where((x) => x.Equals(ip)).Any())
                    isDebug = true;

                if (request.version == GoogleRecaptchaVersionEnum.V3 && isDebug == true)
                {
                    response.Success = true;
                    response.Body = new ReadModel.CustomRecaptchaResponse()
                    {
                        score = 1,
                        success = true
                    };
                    return response;
                }

                // FASE 0 | Secret Key 

                string secretKey = isDebug == true && request.version == GoogleRecaptchaVersionEnum.V2 ? "6LeIxAcTAAAAAGG-vFI1TnRWxMZNFuojJ4WifJWe" : engine.getGoogleKeyByHostAndVersion(true, request.nameId, request.version);


                // FASE 1 | Invio a Google


                var client = new HttpClient();

                var requestData = new Dictionary<string, string>
                {
                    { "secret", secretKey },
                    { "response", request.token },
                    { "remoteip", ip }
                };

                var requestGoogle = new HttpRequestMessage()
                {
                    RequestUri = new Uri("https://www.google.com/recaptcha/api/siteverify"),
                    Method = HttpMethod.Post,
                    Content = new FormUrlEncodedContent(requestData)
                };


                var responseFromGoogle = client.SendAsync(requestGoogle).Result;


                // FASE 2 | Analisi risposta da Google


                //usare per DEBUG
                var responseFromGoogleString = responseFromGoogle.Content.ReadAsStringAsync().Result;

                JavaScriptSerializer serializer = new JavaScriptSerializer();

                dynamic dinamicGoogleResponse = serializer.Deserialize<object>(responseFromGoogleString);


                // FASE 3 | Controllo errori


                if (((IDictionary<string, object>)dinamicGoogleResponse).ContainsKey("error-codes"))
                {
                    throw new Exception(JsonConvert.SerializeObject((Array)dinamicGoogleResponse["error-codes"]));
                }


                // FASE 4 | Build della risposta


                var responseObject = new ReadModel.CustomRecaptchaResponse();

                //Secondo la documentazione di google ritorna sempre un success
                responseObject.success = dinamicGoogleResponse["success"];

                if (request.version == GoogleRecaptchaVersionEnum.V3)
                    responseObject.score = dinamicGoogleResponse["score"];

                response.Success = true;
                response.Body = responseObject;

            }
            catch (WorkflowOperationException e)
            {
                response.SetMessageCode(e.MessageCode);
                response.ExceptionMessage = e.SystemException.ToStringEx(null);
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesAuthentication.ERR_AUTHENTICATION_RECAPTCHA_KO);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        public ApiResponse<string> GetRecaptchaSiteKey(GoogleRecaptchaVersionEnum version, string nameId)
        {
            var response = new ApiResponse<string>();
            var ip = Helper.GetApiRequest().ClientIP ?? HttpContext.Current.Request.UserHostAddress;
            string siteKey = null;
            var debugAddresses = ConfigurationManager.AppSettings["GoogleRecaptchaDevelopAddresses"];

            try
            {
                if (version == GoogleRecaptchaVersionEnum.V2 && !String.IsNullOrWhiteSpace(debugAddresses) && debugAddresses.Split(';').Where((x) => x.Equals(ip)).Any())
                {
                    siteKey = "6LeIxAcTAAAAAJcZVRqyHh71UMIEGNQ_MXjiZKhI";
                }
                else
                {
                    GoogleRecaptchaEngine engine = new GoogleRecaptchaEngine();
                    siteKey = engine.getGoogleKeyByHostAndVersion(false, nameId, version);
                }
                response.Success = true;
                response.Body = siteKey;
            }
            catch (WorkflowOperationException e)
            {
                response.SetMessageCode(e.MessageCode);
                response.ExceptionMessage = e.SystemException.ToStringEx(null);
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesAuthentication.ERR_AUTHENTICATION_RECAPTCHA_KO);
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }
        public ApiResponse<ReadModel.GoogleRecaptchaSettings> GetSettings()
        {
            var response = new ApiResponse<ReadModel.GoogleRecaptchaSettings>();
            try
            {
                var settings = GoogleRecaptchaServiceManager.GetAndMapSettings<ReadModel.GoogleRecaptchaSettings>("GoogleRecaptchaSettings");
                response.Success = true;
                response.Body = settings;
            }
            catch (WorkflowOperationException e)
            {
                response.SetMessageCode(e.MessageCode);
                response.ExceptionMessage = e.SystemException.ToStringEx(null);
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesAuthentication.ERR_AUTHENTICATION_RECAPTCHA_KO);
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }
    }
}