using Aruba.Business.DTO;
using Aruba.Business.DTO.Blacklist;
using Aruba.Business.DTO.CONNECTIVITY;
using Aruba.Workflow.ArubaWF.WFBlacklist;
using Aruba.Workflow.Cloud;
using Aruba.Workflow.Connectivity;
using Aruba.Workflow.Connectivity.Modify.ModifyContactData;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSetFiberServiceContactData : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSetFiberServiceContactData()
        {
            var request = new UpdateFiberServiceContactDataRequest
            {
                ServiceID= 2157579,
                FirstName="unit test name",
                LastName = "unit test last name",
                IpAddress="127.0.0.1",
                Login="2885025",
                PhoneNumber="3887984808",
                PhoneNumberCountryCode="+39"
            };

            var data = GetMessageBrokerRequest(request);

            var workflow = new WFUpdateFiberServiceContactData(data);
            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }
    }
}
