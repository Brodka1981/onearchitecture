using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD;
using Aruba.Workflow.ArubaWF.DcServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.ArubaWF.DcServices.MyDatacenter;

namespace UnitTestWorkflow.DedicatedServer.MyDatacenter
{
    [TestClass]
    public class UnitTest_MyDC_WFAutoRenew : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void WFSchedulerMyDatacenterAutoRenew_OK()
        {
            // Create parameter to pass to workflow
            var param = new SchedulerMyDatacenterAutoRenewParameter()
            {
                DaysBeforeAutoRenewReminder = 10,
                DaysBeforeAutoRenewReminderSdd = 5,
                DaysBeforeExpire = 7,
                DaysBeforeExpireSdd = 15,
                IsAsync = false
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(param);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFSchedulerMyDatacenterAutoRenew(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow WFSchedulerMyDatacenterAutoRenew success");
        }

        [TestMethod]
        public void WFMakeMyDatacenterAutoRenew_OK()
        {
            // Create parameter to pass to workflow
            //SWITCH
            //var param = new MakeMyDatacenterAutoRenewParameter()
            //{
            //    DurationRenew = 1,
            //    SendOrderMail = false,
            //    ServiceId = 658,
            //    ModuleType = MyDatacenterAutoRenewModuleType.Switch,
            //    OrderIdRenew = null,
            //    NextRenewDate = new System.DateTime(2025, 6, 5),
            //    CloudDcsUsername = "PRSLSD-25457"
            //};

            //SWITCH SWAAS
            //var param = new MakeMyDatacenterAutoRenewParameter() {
            //    DurationRenew = 1,
            //    SendOrderMail = false,
            //    ServiceId = 277,
            //    ModuleType = MyDatacenterAutoRenewModuleType.Switch,
            //    OrderIdRenew = null,
            //    NextRenewDate = new System.DateTime(2023, 12, 13)
            //};

            //FIREWALL
            //var param = new MakeMyDatacenterAutoRenewParameter()
            //{
            //    DurationRenew = 1,
            //    SendOrderMail = false,
            //    ServiceId = 57,
            //    ModuleType = MyDatacenterAutoRenewModuleType.Firewall,
            //    OrderIdRenew = null,
            //    NextRenewDate = new System.DateTime(2023, 5, 21)
            //};

            //CLOUD BACKUP
            //var param = new MakeMyDatacenterAutoRenewParameter()
            //{
            //    DurationRenew = 1,
            //    SendOrderMail = false,
            //    ServiceId = 171,
            //    ModuleType = MyDatacenterAutoRenewModuleType.CloudBackup,
            //    OrderIdRenew = null,//92510826,
            //    NextRenewDate = new System.DateTime(2023, 11, 21)
            //};

            //////BOX STORAGE
            //var param = new MakeMyDatacenterAutoRenewParameter()
            //{
            //    DurationRenew = 1,
            //    SendOrderMail = false,
            //    ServiceId = 253,
            //    ModuleType = MyDatacenterAutoRenewModuleType.BoxStorage,
            //    OrderIdRenew = 99288014,
            //    NextRenewDate = new System.DateTime(2025, 07, 25)
            //};

            ////SERVER
            var param = new MakeMyDatacenterAutoRenewParameter()
            {
                DurationRenew = 1,
                SendOrderMail = false,
                ServiceId = 53838,
                ModuleType = MyDatacenterAutoRenewModuleType.DedicatedServer,
                OrderIdRenew = 99305592,//93902081,//92510826,
                NextRenewDate = new System.DateTime(2025, 12, 10),
                CloudDcsUsername = "PRSLSD-25460"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(param);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFMakeMyDatacenterAutoRenew(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow WFMakeMyDatacenterAutoRenew success");
        }


    }

}