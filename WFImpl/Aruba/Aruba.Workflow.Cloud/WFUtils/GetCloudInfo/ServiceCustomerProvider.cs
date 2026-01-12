using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud.WFUtils
{
    public class ServiceCustomerProvider : BaseCustomerProvider
    {
        private string _endPoint;
        public ServiceCustomerProvider(string endPoint, UserContext userContext) : base(userContext)
        {
            this._endPoint = endPoint;
        }

        public override CustomerInfo GetCustomer(GetCustomerRequest request)
        {
            try
            {
                var pars = "?cloudUserID=" + request.UserID;

                using (var httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri(this._endPoint);
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage response = httpClient.GetAsync(pars).Result;  // Blocking call!
                    response.EnsureSuccessStatusCode();

                    var dataAsString = response.Content.ReadAsStringAsync().Result; // Blocking call!
                    var data = JsonConvert.DeserializeObject<ServiceCustomerProviderResponse>(dataAsString);
                    var customerInfo = new CustomerInfo();
                    customerInfo.ContactData = new CustomerInfoContactData();
                    customerInfo.ContactData.CountryCode = data.CountryCode;
                    customerInfo.CustomerCode = data.CustomerCode;

                    return customerInfo;
                }

            }catch(Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GETCLOUDINFO_CUSTOMER_PROVIDER_SERVICE_ERROR.AddPar(e.Message));
            }            
        }

        public override bool IsReseller()
        {
            return false;
        }
    }
}
