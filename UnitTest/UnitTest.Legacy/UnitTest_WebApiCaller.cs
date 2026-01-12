using Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using Aruba.WebApi.Client;
using Aruba.WebApi.Client.Notifications;
using Aruba.Workflow.WebApi.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace UnitTest.Legacy
{
    [TestClass]
    public class UnitTest_WebApiCaller
    {

        private ApiRequest<T> GetApiRequest<T>(T body, string authToken = null)
        {
            return new ApiRequest<T>
            {
                AuthToken = authToken,
                AppName = "UniTest.Legacy",
                Version = "Net 3.5",
                Body = body,
                ClientIP = NotificationsCaller.ClientIP,
                SessionID = NotificationsCaller.SessionID,
                RequestID = Guid.NewGuid().ToString(),
                IsAsync = false
            };
        }

        private ApiRequest GetApiRequest(string authToken = null)
        {
            return new ApiRequest(GetApiRequest((bool?)null, authToken));
        }


        [TestMethod]
        public void Test_ServiceType()
        {
            var authResult = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(GetApiRequest(new UserAuthData
            {
                Login = "admin-infrastructure@aruba.it",
                Password = "123456Ab",
                CompanyCode = "ARUBA",
                IncludePermissions = false
            }));

            Assert.IsTrue(authResult.Success);

            var authToken = authResult.Body.SsoToken;


            var client = new WebApiCaller(WebApiCaller.enWebApiUrlType.Notifications);


            var serviceTypeCode = "UnitTest";
            var result = client.CallEncodedWebApiPost<DTO.PostServiceType, bool?>(GetApiRequest(new DTO.PostServiceType
            {
                ServiceTypeCode = serviceTypeCode,
                Description = "Test for Legacy WebApiCaller",
                DeliveryProviders = new List<DTO.ServiceTypeProvider>()
            }, authToken), "ServiceTypes", "PostServiceType");
            Assert.IsTrue(result.Success);


            var serviceTypes = client.CallEncodedWebApiGet<List<RM.ServiceTypeBase>>(GetApiRequest(authToken), "ServiceTypes", "GetServiceTypesBase");
            Assert.IsTrue(serviceTypes.Success);
            Assert.IsNotNull(serviceTypes.Body);


            var serviceTypeID = serviceTypes.Body.Single(s => s.ServiceTypeCode == serviceTypeCode).ServiceTypeID;

            var serviceType = client.CallEncodedWebApiGet<RM.ServiceTypeDetails>(GetApiRequest(authToken), "ServiceTypes", "GetServiceTypeDetails", new QueryParameter[] { new QueryParameter("serviceTypeID", serviceTypeID) });
            Assert.IsTrue(serviceType.Success);
            Assert.IsNotNull(serviceType.Body);


            result = client.CallEncodedWebApiPut<DTO.PutServiceType, bool?>(GetApiRequest(new DTO.PutServiceType
            {
                ServiceTypeID = serviceTypeID,
                ServiceTypeCode = serviceTypeCode,
                Description = "Test for Legacy WebApiCaller modified",
                DeliveryProviders = new List<DTO.ServiceTypeProvider>()
            }, authToken), "ServiceTypes", "PutServiceType");
            Assert.IsTrue(result.Success);


            serviceType = client.CallEncodedWebApiGet<RM.ServiceTypeDetails>(GetApiRequest(authToken), "ServiceTypes", "GetServiceTypeDetails", new QueryParameter[] { new QueryParameter("serviceTypeID", serviceTypeID) });
            Assert.IsTrue(serviceType.Success);
            Assert.IsNotNull(serviceType.Body);


            result = client.CallEncodedWebApiDelete<bool?, bool?>(GetApiRequest((bool?)null, authToken), "ServiceTypes", "DeleteServiceType", new QueryParameter[] { new QueryParameter("serviceTypeID", serviceTypeID) });
            Assert.IsTrue(result.Success);
        }
    }
}
