using System;
using System.Data.Entity.Core.Metadata.Edm;
using System.Net.Http;
using Aruba;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class  UnitTest_WFCompanyDirectoryCervedSearch : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void GET_CompanyDirectory_Search_OK()
        { 
            DTO.CervedSearchRequest input = new DTO.CervedSearchRequest();

            input.Query = "02245250598";

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(input);

            // Instantiate workflow 
            var workflow = new WFCompanyDirectoryCervedSearch(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess);
            Assert.IsTrue(workflow.Error.MessageCode == MessageCodesCustomer.VLD_ANAGRAFICA_IDANAGRAFICA_REQUIRED);

            //var apiResponse = Controller.CompanyDirectoryCervedSearch(input);
            //Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            //return apiResponse;
        }

    }
}
