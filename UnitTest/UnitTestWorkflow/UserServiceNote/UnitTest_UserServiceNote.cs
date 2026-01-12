using System;
using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.UserServiceNote
{
    [TestClass]
    public class UnitTest_UserServiceNote : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_CreateUserServiceNote()
        {
            Random rnd = new Random(DateTime.Now.Millisecond);
            var request = new CreateUserServiceNoteRequest()
            {
                Note = "Nota di test " + Guid.NewGuid().ToString(),
                NoteType = "LegalNote",
                ServiceType = "CloudComputing",
                ServiceID = 1565,
                OperatorName = "giacomo.bertini"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCreateUserServiceNote(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess);
            Assert.IsTrue(workflow.Result != -1);
        }

        [TestMethod]
        public void Test_UpdateUserServiceNote()
        {
            var request = new UpdateUserServiceNoteRequest()
            {
                UserServiceNoteID = 6,
                TextToAppend = "Nota di update " + Guid.NewGuid().ToString(),
                OperatorName = "giacomo.bertini"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFUpdateUserServiceNote(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess);
        }

        [TestMethod]
        public void Test_DeleteUserServiceNote()
        {
            var request = new DeleteUserServiceNoteRequest()
            {
                UserServiceNoteID = 6,
                TextToAppend = "Nota di delete " + Guid.NewGuid().ToString(),
                OperatorName = "giacomo.bertini deleter"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFDeleteUserServiceNote(messageBrokerRequest);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
