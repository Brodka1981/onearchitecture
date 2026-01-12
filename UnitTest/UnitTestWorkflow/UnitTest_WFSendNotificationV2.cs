using System;
using System.Configuration;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Workflow.Notifications.Notifications.Operations;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Interfaces.DeliveryProvider.Entities;

namespace UnitTestWorkflow
{

    [TestClass]
    public class UnitTest_WFSendNotificationV2 : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSendNotification()
        {
            var dto = new DTO.OPSendNotification()
            {
                ChannelID = 1,
                Recipient = "s.fantini@fastcode.it",
                Sender = "test.ale@staff.aruba.it",
                MessageFormatId = (int)MessageFormats.Html,
                ServiceTypeID = 59, //TEST_ALE
                TemplatedContent = "Ciao @USERNAME@ @PASSWORD@\r\n\r\n{SNIPPET:Test_Pagamenti|@USERNAME@|\"ciao < br />\\n sono una \\\"stringa\\\"\"}\r\n\r\n{FOR value IN DETTAGLI}\r\n\t{SNIPPET:Test_Pagamenti|@value.DESC@|@value.TOT@}\r\n{/END FOR DETTAGLI}\r\n\r\n{SNIPPET:Test_Pagamenti|\"Par0\"|\"Par1\"}\r\n\r\n\r\n{SNIPPET:Signature_ArubaSpa}",
                TemplatedTitle = "Ciao @USERNAME@",
                Parameters = new List<RM.NotificationParameter>()
                {
                    new RM.NotificationParameter() { ParameterName = "USERNAME", ParameterValue = "Simo", ParameterTypeID = 1},
                    new RM.NotificationParameter() {ParameterName = "PASSWORD", ParameterTypeID = 1, ParameterValue = "pippo", ToObfuscate = true},
                    new RM.NotificationParameter() {ParameterName = "DETTAGLI", ParameterValue = @"[
  {
    ""TOT"": ""ValoreTotale1"",
    ""DESC"": ""ValoreDesc1""
  }
]", ParameterTypeID = (int)ParameterTypes.Array }
                }
            };

            var opSendNotification = new OPSendNotificationTemplate(dto);
            opSendNotification.Run();

            // Test result
            Assert.IsTrue(opSendNotification.Result.Success, "Workflow not success: {0}", "");
        }

    }

}
