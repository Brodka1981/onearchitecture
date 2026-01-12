using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.Infrastructure.Model.DTO.Operator;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator;
using Aruba.Workflow.Operator.Infrastructure.WFOperator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Configuration;
using UnitTestWorkflow;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WF_Operator : UnitTest_Workflow_Base
    {
        private string defaultUsername = "OperatorUser";
        private string defaultPassword = "operatorSecret";

        [TestMethod]
        public void PostOperator()
        {
            var crypted = new SecureString(defaultPassword);

            var postOperatorInternal = new PostOperatorInternal { Username = defaultUsername, CryptedPassword = crypted, SubjectId = 1 };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(postOperatorInternal);

            // Instantiate workflow 
            var workflow = new WFPostOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void PutOperatorRoles()
        {
            var putRolesInternal = new PutOperatorRolesInternal { UserId = 39, RoleIds = new List<int>() { 17 } };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(putRolesInternal);

            // Instantiate workflow 
            var workflow = new WFPutOperatorRoles(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void PutOperatorStatus()
        {
            var putStatusInternal = new PutOperatorStatusInternal { UserId = 1, StatusId = (int)OperatorStatuses.Active };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(putStatusInternal);

            // Instantiate workflow 
            var workflow = new WFPutOperatorStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void SyncIngenicoReport_Test()
        {
            var par = new WFSyncSFTPFiles_Request();
            par.ConfigurationsPrefix = "SyncIngenicoReport";
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(par);

            // Instantiate workflow 
            var workflow = new WFSyncSFTPFiles(messageBrokerRequest);
            var s = JsonSerializer.ObjectToString(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;
            
            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void PostReconciliation()
        {


            //103849    09/09/2022    67,10
            //101241    14/07/2022    159,70
            //106489    09/09/2022    67,10
            //104928    09/09/2022    6,10
            //108032    25/08/2022    67,10
            //107158    25/08/2022    67,10
            //108257    25/08/2022    67,10
            //109134    14/07/2022    438,47
            //107612    13/07/2022    92,60
            //105999    18/06/2022    19,89

            var crypted = new SecureString(defaultPassword);


            //      {
            //          "Id":0,
            //"Amount":12.08,
            //"CollectionDate":"2023-10-01T00:00:00",
            //"PaymentDate":"2023-10-01T00:00:00",
            //"PaymentDetails":"1H159947DF625582K",
            //"PaymentType":"PayPal",
            //"ExtraInfo":{
            //              "Orders":"143971906",
            //   "PayPalFee":"-0.24",
            //   "PaypalNet":"11.84"
            //}
            //      }



            //            {
            //   "Id":0,
            //   "Amount":17.07,
            //   "CollectionDate":"2024-01-12T10:27:49",
            //   "PaymentDate":"2024-01-12T10:27:49",
            //   "PaymentDetails":"",
            //   "PaymentType":"Ingenico",
            //   "ExtraInfo":{
            //      "Orders":"95867950",
            //      "PayPalFee":"",
            //      "PaypalNet":"",
            //      "CustomerID":"10853873",
            //      "PaymentReference":""
            //   }
            //}

            //var paymentReconciliation = new PaymentReconciliation
            //{
            //    Id = 1,
            //    Amount = Convert.ToDecimal(17.07),
            //    CollectionDate = new DateTime(2024, 01, 12, 10, 27, 49),
            //    PaymentDate = new DateTime(2024, 01, 12, 10, 27, 49),
            //    PaymentDetails = "000000932810000274400000100001",
            //    PaymentType = "Ingenico",

            //    ExtraInfo = new Dictionary<string, string>()
            //    {
            //        { "Orders", "95867950" },
            //        { "PayPalFee", "" },
            //        { "PaypalNet", "" },
            //        { "CustomerID", "10853873" },
            //        { "PaymentReference", "" }
            //    },


            //};

            //var paymentReconciliation = new PaymentReconciliation
            //{
            //    Id = 1,
            //    Amount = Convert.ToDecimal(13.41),
            //    CollectionDate = new DateTime(2024, 01, 10),
            //    PaymentDate = new DateTime(2024, 01, 10, 11, 25, 58),
            //    PaymentDetails = "4SS58559SR194830W",
            //    PaymentType = "PayPal",

            //    ExtraInfo = new Dictionary<string, List<string>>()
            //    {
            //        { "Orders", new List<string> { "95821523" }  },
            //        { "PayPalFee", new List<string> { "1.06" } },
            //        { "PaypalNet", new List<string> { "12.35" } }
            //    },


            //};


            var paymentReconciliation = JsonSerializer.StringToObject<PaymentReconciliation>(
@"{
  ""Id"": 84552,
  ""ReconciliationSystems"": [
    {
      ""Id"": 0,
      ""IdProvider"": 0,
      ""ProjectId"": ""3f2504e0-4f89-11d3-9a0c-0305e82c3301"",
      ""Description"": ""Ecommerce Payments reconciliation system""
    },
    {
      ""Id"": 1,
      ""IdProvider"": 0,
      ""ProjectId"": ""3f2504e0-4f89-11d3-9a0c-0305e82c3301"",
      ""Description"": ""Legacy Payments reconciliation system""
    }
  ],
  ""CollectionDate"": ""2025-02-12T00:00:00Z"",
  ""PaymentDate"": ""2025-02-12T10:20:19Z"",
  ""Amount"": 6.1,
  ""Sender"": "" "",
  ""PaymentType"": ""Ingenico"",
  ""PaymentDetails"": ""000000932810000510570000100001"",
  ""ProviderTransactionReference"": ""119548891-1"",
  ""MainTarget"": ""119548891-1"",
  ""ExtraInfo"": {
    ""CustomerID"": [
      ""12331545""
    ],
    ""Recordcategory"": [
      ""+""
    ],
    ""Recordtype"": [
      ""IP""
    ],
    ""Operation"": [
      ""+/IP""
    ],
    ""PaymentStatus"": [
      ""1000""
    ],
    ""AdditionalReference"": [
      ""119548891-1-8fc598c8""
    ],
    ""PaymentReference"": [
      ""932810000510""
    ],
    ""PaymentCountry"": [
      ""ES""
    ],
    ""Orders"": [
      ""119548891""
    ],
    ""PaymentType"": [
      ""Ingenico""
    ],
    ""PaymentDetails"": [
      ""000000932810000510570000100001""
    ]
  }
}");


        var messageBrokerRequest = new MessageBrokerRequest();
            messageBrokerRequest.UserContext = new Aruba.Interfaces.Common.UserContext();
            messageBrokerRequest.AddWorkflowParameter(paymentReconciliation);

            messageBrokerRequest.ClientIP = "127.0.0.1";
            messageBrokerRequest.AppName = "Unit Test";
            messageBrokerRequest.RequestID = Guid.NewGuid().ToString();
            messageBrokerRequest.SessionID = Guid.NewGuid().ToString();
            messageBrokerRequest.Version = "0.1.23";

            //// Incapsulate parameter in MessageBrokerRequest
            //var messageBrokerRequest = GetMessageBrokerRequest(postOperatorInternal);

            // Instantiate workflow 
            var workflow = new WFPostReconciliation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
