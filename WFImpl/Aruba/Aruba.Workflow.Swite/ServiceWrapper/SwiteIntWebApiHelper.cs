using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Web;
using Newtonsoft.Json;
using System.IO;
using System.Text;

namespace Aruba.Workflow.Swite
{
    public class SwiteIntWebApiHelper
    {
        public static SwiteApiResponse<T> SwiteIntWebApiExecute<T>(Func<SwiteAuthResponse, SwiteApiResponse<T>> operation)
        {
            var authResult = default(SwiteAuthResponse);
            
            if (authResult == null || string.IsNullOrEmpty(authResult.AccessToken))
            {
                authResult = SwiteIntWebApiAuthenticate();
            }

            SwiteApiResponse<T> apiResponse;
            try
            {
                apiResponse = operation(authResult);
            }
            catch (WebException webexc)
            {
                throw new Exception(string.Format("SwiteIntWebApiExecute fail StatusCode: {0} Description: {1}", ((HttpWebResponse)webexc.Response).StatusCode, ((HttpWebResponse)webexc.Response).StatusDescription));
                //HttpWebResponse response = (HttpWebResponse)webexc.Response;
                //var encoding = (response == null || response.CharacterSet == null || response.CharacterSet == "")
                //    ? Encoding.UTF8
                //    : Encoding.GetEncoding(response.CharacterSet);

                //var responseString = string.Empty;
                //using (var stream = response.GetResponseStream())
                //{
                //    var reader = new StreamReader(stream, encoding);
                //    responseString  = reader.ReadToEnd();
                //}

                //var statusCode = response.StatusCode;

                //if (statusCode == HttpStatusCode.Unauthorized)
                //{
                //    authResult = SwiteIntWebApiAuthenticate();
                //    apiResponse = operation(authResult);
                //}
                //else
                //{
                //    throw(new Exception(string.Format("Call SwiteIntWebApiExecute fail! StatusCode {0} and Message {1}",statusCode, responseString)));
                //}
            }

            return apiResponse;
        }

        private static SwiteAuthResponse SwiteIntWebApiAuthenticate()
        {
            var webApiCaller = new SwiteWebApiCaller(SwiteWebApiType.SwiteInt);
            var apiResponseAuth = webApiCaller.Authenticate(new SwiteApiRequest<SwiteAuthRequest>
            {
                Body = new SwiteAuthRequest
                {
                    ApiKey = ConfigurationManager.AppSettings["SwiteInt_ApiKey"],
                    ApiPassword = ConfigurationManager.AppSettings["SwiteInt_ApiPassword"]
                }
            });
            return apiResponseAuth.Body;
        }
    }
}