using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_BloccoFatturazione : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_SetBloccoFatturazione_OK()
        {
            var dto = new DTO.SetBloccoFatturazioneRequest
            {
                UserId = 23370,
                BloccoFatturazione = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(dto);
            var workflow = new WFSetBloccoFatturazione(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.Result.Success, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
