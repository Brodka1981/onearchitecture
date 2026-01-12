using Aruba.ServiceReferences;
using Aruba.Workflow.WebApi.Controllers.Contact;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Net.Http;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Contact : UnitTest_WebApi_Base<ContactController>
    {
        public UnitTest_WebApi_Contact()
        {
            //ServiceManager.ServerCertificateValidationCallback_OperationContext = true;

        }
    [TestMethod]
        public void GET_CONTRACT_SIGNATURES_BY_MAIL()
        {

            // Configure controller
            ConfigureController(HttpMethod.Post, "PostContactRequest");

            //DefaultUserAuthData.Login = "7419806@aruba.it";
            //DefaultUserAuthData.Password = "0T2F5Vb1Fd";

            //DefaultUserAuthData.Login = "198151@aruba.it"; //1223109
            DefaultUserAuthData.Login = "24884@aruba.it"; //
            DefaultUserAuthData.Password = "123aruba";
            //DefaultUserAuthData.Login = "7418171@aruba.it";
            //DefaultUserAuthData.Password = "51Bfo1m85d";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            var contactParameters = new DTO.PostContactParameters();
            contactParameters.RequestTypeId = 21;//check this
            //{"RequestTypeId":21,"Parameters":{"@CONTACTNAME@":"pawel szoltysek","@REASON@":"becausetest","@PHONENUMBER@":"123123123","@EMAIL@":"aaaa@aaaa.pl"}}
            contactParameters.Parameters.Add("ADDITIONALINFO", "Login: 7419806@aruba.it<br/>\r\n");
            contactParameters.Parameters.Add("RECIPIENT", "teststaging@staff.aruba.it");
            contactParameters.Parameters.Add("MAILSUBJECT", "Assistance request werwerwerwer");
            contactParameters.Parameters.Add("FIRSTBODYLINE", "An assistance request has been send by");
            contactParameters.Parameters.Add("REASON", "becausetest");

            // Call WebAPi
            var apiResponse = Controller.PostContactRequest(contactParameters);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        //[TestMethod]
        //public void Test_GetSupportRequests_OK()
        //{
            //// Configure controller
            //ConfigureController(HttpMethod.Get, "GetSupportRequests");
            //DefaultUserAuthData.Login = "3636643@aruba.it"; 
            //DefaultUserAuthData.Password = "testdeborah1";
            //// Authenticate login & get token
            //var respAuth = Authenticate(DefaultUserAuthData);
            //Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //// Call WebAPI
            //string searchValue = null;// "Messaggio Davide Calderone 20171114_0938"; 
            //var sortBy = "created";
            //var sortMode = "Desc";
            //var currentPage = 1;
            //var pageSize = 5;
            //var apiResponse = Controller.GetSupportRequests(searchValue: searchValue, sortBy: sortBy, sortMode: sortMode, currentPage: currentPage, pageSize: pageSize);
            //Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        //}

        //[TestMethod]
        //public void Test_GetSupportRequestsByProduct_OK()
        //{
            //// Configure controller
            //ConfigureController(HttpMethod.Get, "GetSupportRequests");
            //DefaultUserAuthData.Login = "24884@aruba.it";
            //DefaultUserAuthData.Password = "123aruba";
            //// Authenticate login & get token
            //var respAuth = Authenticate(DefaultUserAuthData);
            //Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //// Call WebAPI
            //string productName = "ARU-2513";
            //string assetCode = "Cloud";
            //string serviceCode = "Cloud";
            
            //var apiResponse = Controller.GetSupportRequestsByParams(productName: productName, assetCode: assetCode, serviceCode: serviceCode);
            //Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        //}

        //[TestMethod]
        //public void Test_GetSupportRequest_OK()
        //{
            //// Configure controller
            //ConfigureController(HttpMethod.Get, "GetSupportRequest");
            //DefaultUserAuthData.Login = "24884@aruba.it";
            //DefaultUserAuthData.Password = "123aruba";
            //// Authenticate login & get token
            //var respAuth = Authenticate(DefaultUserAuthData);
            //Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //// Call WebAPI
            //int requestId = 660;
            //var apiResponse = Controller.GetSupportRequest(requestId);
            //Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        //}

        //[TestMethod]
        //public void Test_GetSupportRequestAttachment_OK()
        //{
            //// Configure controller
            //ConfigureController(HttpMethod.Get, "GetSupportRequestAttachment");
            //DefaultUserAuthData.Login = "24884@aruba.it";
            //DefaultUserAuthData.Password = "123aruba";
            //// Authenticate login & get token
            //var respAuth = Authenticate(DefaultUserAuthData);
            //Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //// Call WebAPI
            //int requestId = 513;
            //int fileId = 339;
            //var apiResponse = Controller.GetSupportRequestAttachment(requestId, fileId);
            //Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        //}

        //[TestMethod]
        //public void Test_AddSupportRequestComment_OK()
        //{
            //// Configure controller
            //ConfigureController(HttpMethod.Get, "PostSupportRequestComment");
            //DefaultUserAuthData.Login = "24884@aruba.it";
            //DefaultUserAuthData.Password = "123aruba";
            //// Authenticate login & get token
            //var respAuth = Authenticate(DefaultUserAuthData);
            //Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //// Call WebAPI
            //DTO.PostSupportRequestComment comment = new DTO.PostSupportRequestComment
            //{
            //    RequestId = 242,
            //    Note = "Note 242"
            //};
            //var apiResponse = Controller.PostSupportRequestComment(comment);
            //Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        //}

        //[TestMethod]
        //public void Test_AddSupportRequest_OK()
        //{
            //// Configure controller
            //ConfigureController(HttpMethod.Get, "PostSupportRequest");
            //DefaultUserAuthData.Login = "24884@aruba.it";
            //DefaultUserAuthData.Password = "123aruba";
            //// Authenticate login & get token
            //var respAuth = Authenticate(DefaultUserAuthData);
            //Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            //// Call WebAPI
            //DTO.PostSupportRequest supportRequest = new DTO.PostSupportRequest
            //{
            //    Attachments = new System.Collections.Generic.List<DTO.PostSupportRequestFile>(),
            //    Description = "test first support request PASZ",
            //    Subject = "test first support request PASZ",
            //    ProductType = "Sms",
            //    ProductName = "Sms48959",
            //    ServiceCode = "SERV",
            //    ParentCode = "SMS",
            //    RequestTypeCode = "R0001",
            //    PriorityCode = "G3",
            //    Parameters = new System.Collections.Generic.Dictionary<string, string>()
            //    {
            //        { "FIRSTBODYLINE", "A support request has been sent by" },
            //        { "ADDITIONALINFO", "Login: 2624729@aruba.it<br/>\r\nAccount Name: Sms48959<br/>\r\n" }
            //    }
            //};
            //var apiResponse = Controller.PostSupportRequest(supportRequest);
            //Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        //}

    }
}