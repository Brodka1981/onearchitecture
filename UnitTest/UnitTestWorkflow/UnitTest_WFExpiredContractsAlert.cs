using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Aruba.Workflow.Operator;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO;
using Aruba;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFExpiringContractsAlert : UnitTest_Workflow_Base
    {
       // [TestMethod]
        public void Test_ExpiringContractsAlertSummary()
        {
        
            /*
            1- "ExpIntAuto"   
            CommercialContractsAutoRenewExpirationSummary -> isAutoRenew = true  
            */
            string par_uniqueContextCode = "ExpIntAuto";
            int? par_daysInAdvanceFrom = 0;
            int? par_daysInAdvanceTo = 45;
            bool? par_isAutoRenew = true;
            int? par_minContractDuration = 2;
            var parameter = new WFExpiringContractsAlertSummary_Request()
            {
                uniqueContextCode = par_uniqueContextCode,
                daysInAdvanceFrom = par_daysInAdvanceFrom,
                daysInAdvanceTo = par_daysInAdvanceTo,
                isAutoRenew = par_isAutoRenew,
                minContractDuration = par_minContractDuration

            };
            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

           var workflow = new WFExpiringContractsAlertSummary(messageBrokerRequest);

            var s = JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;
            
            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            

        }
       // [TestMethod]
        public void Test_ExpiringContractsAlert()
        {
            /*
            1- "ExpIntAuto"   
            CommercialContractsAutoRenewExpirationInternal -> isAutoRenew = true -> sendMailToSellers 
            2- "ExpCustServToDisable"
            CommercialContractsExpiringCustomer_ServToDisable -> isAutoRenew = false -> sendMailToCustomer + sendMailToOperators
            3- "ExpCust"
            CommercialContractsExpirationCustomer -> isAutoRenew = false -> sendMailToCustomer 
            4- "ExpInt"
            CommercialContractsExpirationInternal -> isAutoRenew = false -> sendMailToSellers + sendMailToOperators
            */
            /*
            CommercialContractsExpirationCustomer
            CommercialContractsExpirationInternal
            CommercialContractsExpiringCustomer_ServToDisable
            */
            
            string par_uniqueContextCode = "ExpCustServToDisable";
            int? par_daysInAdvanceFrom = 2;
            int? par_daysInAdvanceTo = 2;
            bool? par_sendMailToCustomer = true;
            bool? par_isAutoRenew= false;
            bool? par_sendMailToSellers = false;
            bool? par_sendMailToOperators = true;
            int? par_minContractDuration = 0;                    
            /*
            string par_uniqueContextCode = "ExpIntAuto";
            int? par_daysInAdvanceFrom = 0;
            int? par_daysInAdvanceTo = 45;
            bool? par_sendMailToCustomer = false;
            bool? par_isAutoRenew = true;
            bool? par_sendMailToSellers = true;
            bool? par_sendMailToOperators = false;
            int? par_minContractDuration = 12;
            */
            /*
            string par_uniqueContextCode = "ExpCust";
            int? par_daysInAdvanceFrom = 11;
            int? par_daysInAdvanceTo = 30;
            bool? par_sendMailToCustomer = true;
            bool? par_isAutoRenew = false;
            bool? par_sendMailToSellers = false;
            bool? par_sendMailToOperators = false;
            int? par_minContractDuration = 0;
            */
            /*
              string par_uniqueContextCode = "ExpInt";
              int? par_daysInAdvanceFrom = 11;
              int? par_daysInAdvanceTo = 30;
              bool? par_sendMailToCustomer = false;
              bool? par_isAutoRenew = false;
              bool? par_sendMailToSellers = true;
              bool? par_sendMailToOperators = true;
              int? par_minContractDuration = 0;
             */
            var parameter = new WFExpiringContractsAlert_Request() {
                uniqueContextCode = par_uniqueContextCode,
                daysInAdvanceFrom = par_daysInAdvanceFrom,
                daysInAdvanceTo = par_daysInAdvanceTo,
                sendMailToCustomer = par_sendMailToCustomer,
                isAutoRenew = par_isAutoRenew,
                sendMailToSellers = par_sendMailToSellers,
                sendMailToOperators = par_sendMailToOperators,
                minContractDuration = par_minContractDuration
               
            };
            //var parameter = new WFExpiringContractsAlert_Request() { uniqueContextCode = "EAday10", daysInAdvance = 10, sendMailToCustomer=false, isAutoRenew = false, sendMailToSellers = true, sendMailToOperators = true, minContractDuration = 12};

            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            var workflow = new WFExpiringContractsAlert(messageBrokerRequest);

            var s = JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

        // Test result
        Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }
        //[TestMethod]
        public void Test_ExpiringContractsAlertOld()
        {

            var parameter = new WFExpiringContractsAlert_Request() { daysInAdvanceFrom = 50, uniqueContextCode ="EAday50"};

            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            var workflow = new WFExpiringContractsAlert(messageBrokerRequest);

            var s= JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;


            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

        //[TestMethod]
        public void Test_ExpiredContractsAlertServToDisable()
        {
            /*
            1- "ServToDisable"   
            CommercialContractsExpiredCustomer_ServToDisable -> sendMailToCustomer  
            CommercialContractsExpiredInternal_ServToDisable -> sendMailToSellers + sendMailToOperators

            2- "ServToDelete"
            CommercialContractsExpiredInternal_ServToDelete -> (sendMailToCustomer + sendMailToSellers )+ sendMailToOperators

            3- "CustToDelete"
            CommercialContractsExpiredInternal_CustToDelete -> sendMailToOperators
            */
            /*
            string par_uniqueContextCode = "ServToDisable";
            int? par_ExpiredFromDays = 0;
            int? par_ExpiredToDays = 14;
            bool? par_sendMailToCustomer = false;
            bool? par_sendMailToSellers = true;
            bool? par_sendMailToOperators = true;
            */
            
            string par_uniqueContextCode = "ServToDisable";
            int? par_ExpiredFromDays = 30;
            int? par_ExpiredToDays = 90;
            bool? par_sendMailToCustomer = false;
            bool? par_sendMailToSellers = false;
            bool? par_sendMailToOperators = true;
            
         
            var parameter = new WFExpiredContractsAlert_Request()
            {
                uniqueContextCode = par_uniqueContextCode,
                ExpiredFromDays = par_ExpiredFromDays,
                ExpiredToDays = par_ExpiredToDays,
                sendMailToCustomer = par_sendMailToCustomer,
                sendMailToSellers = par_sendMailToSellers,
                sendMailToOperators = par_sendMailToOperators
            };
            
            // var parameter = new WFExpiredContractsAlert_Request() { ExpiredFromDays = 1, ExpiredToDays = 14, uniqueContextCode = "ServToDisable" };

            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            var workflow = new WFExpiredContractsAlert(messageBrokerRequest);

            var s = JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;


            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

       // [TestMethod]
        public void Test_ExpiredContractsAlertServToDelete()
        {

            var parameter = new WFExpiredContractsAlert_Request() { ExpiredFromDays = 15, ExpiredToDays = 20, uniqueContextCode = "ServToDelete" };

            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            var workflow = new WFExpiredContractsAlert(messageBrokerRequest);

            var s = JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;


            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }

        [TestMethod]
        public void Test_AutoRenewExpiringContracts()
        {


            string par_uniqueContextCode = "";//"RenewAuto";
            int? par_daysInAdvance = 0;
            bool? par_sendMailToCustomer = false;
            bool? par_sendMailToSellers = true;
            bool? par_sendMailToOperators = false;
            int? par_minContractDuration = 2;

            var parameter = new WFAutoRenewExpiringContracts_Request()
            {
                uniqueContextCode = par_uniqueContextCode,
                daysInAdvance = par_daysInAdvance,
                sendMailToCustomer = par_sendMailToCustomer,
                sendMailToSellers = par_sendMailToSellers,
                sendMailToOperators = par_sendMailToOperators,
                minContractDuration = par_minContractDuration
            };


            //var parameter = new WFAutoRenewExpiringContracts_Request() { daysInAdvance = 1, uniqueContextCode ="Reday1", sendMailToCustomer=true, sendMailToOperators=true, sendMailToSellers=true  };

            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            //var workflow = new WFAutoRenewExpiringContracts(messageBrokerRequest);

            var workflow = new WFAutoRenewExpiringContracts(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;

            var s = JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;


            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }
    }
}
