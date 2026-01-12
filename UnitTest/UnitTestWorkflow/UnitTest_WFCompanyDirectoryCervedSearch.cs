using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCompanyDirectoryCervedSearch : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_UnitTest_UnitTest_WFCompanyDirectoryCervedSearch_OK()
        {
            var request = new CervedSearchRequest
            {
                Query = "86487948",
                EntityType = null,
                HideDeleted = false,
                IgnoreDeleted = false,
                LimitDate = DateTime.Parse("2023-02-28T07:23:42.7991886Z")
            };
           // var messageBrokerRequest = GetMessageBrokerRequest(true);
          var messageBrokerRequest =  GetMessageBrokerRequest(request, "Aruba", "op-admin@aruba.it");

            var workflow = new WFCompanyDirectoryCervedSearch(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}