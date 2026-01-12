using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using MNInterface = Aruba.Interfaces.Connectivity.MessageNet;

namespace UnitTestWorkflow.Voice
{

    [TestClass]
    public class UnitTest_Voice_IntegrationHelperTest
    {
        string userId;
        int workFlowId;
        int serviceId;

        MockedWf mockedWf;

        IntegrationHelper integrationHelper;

        public UnitTest_Voice_IntegrationHelperTest()
        {
            serviceId = 2214019;
            userId = "1011205";
            workFlowId = 100;

            var ctx = new UserContext()
            {
            };

            mockedWf = new MockedWf();

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(ctx);
            var deliveryModelInterface = new DELIVERY_ModelInterface(ctx);


            integrationHelper = new IntegrationHelper(deliveryModelInterface, deliveryReadModelInterface, workFlowId, mockedWf)
            {
                MessageNetServiceProvider = MNInterface.MessageNetServiceProviderFactory.GetProviderMock(),
                AcsClient = new MockedAcsClient()
            };
        }

        [TestMethod]
        public void MNActivateVoiceTest()
        {
            string uri;
            Assert.IsTrue(integrationHelper.MNActivateVoice(userId.ToString(), 1, out uri));
            Assert.IsNotNull(uri);
        }

        [TestMethod]
        public void MNStartNumberPortabilityProcessTest()
        {
            var istatCode = "108051";
            var uri = "12345565";
            string npId = null;

            var data = new CustomerInfoContactData
            {
                FirstName = "test",
                LastName = "test",
                Email = "test",
                FiscalCode = "test",
                VatNumber1 = "test",
                StreetAddress = "test",
                City = "test",
                BusinessName = "test",
                ZipCode = "test",
                Gender = 'M',
                BirthCountryCode = "test"
            };

            var result = integrationHelper.MNStartNumberPortabilityProcess(serviceId, data, istatCode, uri, out npId);

            Assert.IsTrue(result);
            Assert.IsNotNull(npId);
        }

        [TestMethod]
        public void MNSendPrenotificationTest()
        {
            Assert.IsTrue(integrationHelper.MNSendPrenotification(npId: "1", whsCode: "1", dac: DateTime.Now));
        }

        [TestMethod]
        public void MNSendExecutionTest()
        {
            Assert.IsTrue(integrationHelper.MNSendExecution(npId: "1"));
        }

        [TestMethod]
        public void MNUploadDocumentIdentityTest()
        {
            string messageNetDocumentId;

            Assert.IsTrue(integrationHelper.MNUploadDocumentIdentity(userId, 1, out messageNetDocumentId));
            Assert.IsFalse(string.IsNullOrEmpty(messageNetDocumentId));
        }

        [TestMethod]
        public void MNUploadDocumentPortabilityTest()
        {
            string messageNetDocumentId;
            var npId = "5";

            Assert.IsTrue(integrationHelper.MNUploadDocumentPortability(userId, npId, 1, 1, "unitTest", out messageNetDocumentId));
            Assert.IsFalse(string.IsNullOrEmpty(messageNetDocumentId));
        }

        [TestMethod]
        public void AcsCreateConfigurationTest()
        {
            Assert.IsTrue(integrationHelper.AcsCreateConfiguration(provisioningCode: "1", virtualNumber: "123456789", uri: "aaa", messageNetUserId: "gino"));
        }

        [TestMethod]
        public void AcsDeleteConfigurationTest()
        {
            Assert.IsTrue(integrationHelper.AcsDeleteConfiguration("Y1664795077Y"));
        }

        [TestMethod]
        public void MNDeleteUserTest()
        {
            Assert.IsTrue(integrationHelper.MNDeleteUser(messageNetUserId: "1"));
        }

        [TestMethod]
        public void MNCreateUserTest()
        {
            var data = new CustomerInfoContactData
            {
                FirstName = "Rosy",
                LastName = "Cappalimpop",
                Email = "Rosy.cappalimpop@virgilio.it",
                FiscalCode = "RSYCPL80D41H501M",
                VatNumber1 = "",
                StreetAddress = "Via Roma 1",
                City = "RM",
                BusinessName = "Pacman",
                ZipCode = "00042",
                Gender = 'F',
                BirthCountryCode = "RM"
            };

            string userId;
            Assert.IsTrue(integrationHelper.MNCreateUser(data, out userId));
            Assert.IsNotNull(userId);
        }

        [TestMethod]
        public void MNStartActivateNumberProcessTest()
        {

            //TODO:
            //var uri = "123";

            //string number;
           //Assert.IsTrue(integrationHelper.MNStartActivateNumberProcess(serviceId, userId, uri, "02", "43555", "15075", "", out number));
        }
    }
}
