using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.FullDAL;
using DTO = Aruba.Business.DTO;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoSecService;
using System.Configuration;
using System.Net.Http;
using System.Web;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Model
{
    public class CONNECTIVITY_ModelInterface : ModelInterfaceBase
    {
        ArubaConnectivityAddressesReadDAL connectivityDal = new ArubaConnectivityAddressesReadDAL();

        private static readonly string ApiUrl = ConfigurationManager.AppSettings["FreeAdsl.ApiUrl"];
        private static readonly int? RequestTimeoutSec = ConfigurationManager.AppSettings["FreeAdsl.RequestTimeoutSec"].ToIntNull();


        public CONNECTIVITY_ModelInterface(UserContext userContext)
            : base(userContext)
        {   
        }        

        public void InsertEGONLog(string actionType, string parameters)
        {
            connectivityDal.Context.InsertEGONLog(actionType, parameters);
        }

        public ChangeFreeAdslPasswordResponse SynchronizeFreeAdslPassword(string login, string clientAdressIp, int companyId)
        {                              
            ChangeFreeAdslPasswordResponse result = new ChangeFreeAdslPasswordResponse();
            var serviceManager = new ServiceManager();
            var cerberoSecService = serviceManager.GetCerberoSecService();

            var loginNormalized = GetLoginNormalized(login);

            var userPasswordResult = cerberoSecService.GetUserPassword(new GetUserPasswordRequest
            {
                Authorization = new CerberoAuthorization
                {
                    CerberoUsr = ConfigurationManager.AppSettings["CerberoSecUserName"],
                    CerberoKey = ConfigurationManager.AppSettings["CerberoSecUserPassword"]
                },
                Data = new GetUserPasswordRequestData
                {
                    UserName = loginNormalized.Item1
                },
                IPRequest = clientAdressIp
            }, companyId);

            if (!userPasswordResult.ResponseResult.Success)
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_RADIUS_GETCERBEROPASSWORD_FAILED.AddPar(login, userPasswordResult.ResponseResult.Code, userPasswordResult.ResponseResult.Message));

            using (var client = new HttpClient())
            using (var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiUrl}?user={HttpUtility.UrlEncode(loginNormalized.Item2)}&pasw={HttpUtility.UrlEncode(userPasswordResult.ResponseData.Password)}"))
            {               
                if (RequestTimeoutSec.HasValue)
                {
                    client.Timeout = TimeSpan.FromSeconds(RequestTimeoutSec.Value);
                }

                try
                {
                    using (var response = client.SendAsync(request).GetAwaiter().GetResult())
                    {
                        if (!response.IsSuccessStatusCode)
                        {
                            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_RADIUS_SETFREEADSLPASSWORD_FAILED.AddPar(response.ReasonPhrase));
                        }

                        result.Message = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                        result.IsChanged = result.Message.Contains("result=OK") ? true : false;                            
                    }                    
                }
                catch (WorkflowOperationException ex)
                {
                    throw ex;
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_RADIUS_SETFREEADSLPASSWORD_FAILED.AddPar(ex.Message), ex);                    
                }                                
            }
            return result;
        }

        private Tuple<string, string> GetLoginNormalized(string login)
        {
            var adslLogin = login;
            if (String.IsNullOrWhiteSpace(login))
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_RADIUS_LOGIN_NULL);
                        
            int charLocation = login.IndexOf('@');
            if (charLocation > 0)
            {
                return new Tuple<string, string>(login, login.Substring(0, charLocation));                    
            }
            else
            {
                return new Tuple<string, string>($"{login}@aruba.it", login);
            }            
        }


    }
}