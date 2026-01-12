using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO.CONNECTIVITY.Acs;

namespace UnitTestWorkflow.Acs
{

    [TestClass]
    public class UnitTest_WFAcsPushVoipSettings : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFAcsPushVoipSettings_OK()
        {
            var parameters = new DTO.FiberServicePushVoipSettingsRequest();
            parameters.Domain = "testdomain";
            parameters.DN = "testDN";
            parameters.Group = "root.mt.aruba.properties.VoiceEnable";
            parameters.Password = "password";
            parameters.ServiceId = 2222917;
            parameters.Uri = "testuri";
            parameters.Username = "ursername";

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFAcsPushVoipSettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
