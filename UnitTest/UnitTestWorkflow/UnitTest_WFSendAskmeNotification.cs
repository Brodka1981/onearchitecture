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

using Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

using UnitTest.Common.EF.ArubaNotification;

using UnitTest.Common;
using Aruba.Workflow.ArubaWF.WFNotification;
using Aruba.MessageBrokerSystem.Entities;
using Aruba;

using UnitTest.Common.EF.ArubaCommSys;
using Aruba.Business.DTO;

namespace UnitTestWorkflow
{    

    [TestClass]
    public class UnitTest_WFSendAskmeNotification : UnitTest_Workflow_Base
    {       

        [TestMethod]
        public void Test_WFSendAskmeNotification_OK()
        {
            var postAskmeNotification = new Aruba.Business.DTO.PostAskmeNotification();
            postAskmeNotification.PriorityCode = "G3";
            postAskmeNotification.ParentCode = "CLOUD";
            postAskmeNotification.RequestTypeCode = "PAGFE";
            postAskmeNotification.ServiceCode = "CLOUD";
            postAskmeNotification.RequestTypeId = 21;
            postAskmeNotification.Parameters.Add("REASON", "Richiesta di assistenza generica per l'account Cloud ARU-2513 - Messaggio.");
            postAskmeNotification.Parameters.Add("ADDITIONALINFO", "Login: 7422582@aruba.it<br/>\r\nCloud Account: <br/>\r\n");
            postAskmeNotification.Parameters.Add("FIRSTBODYLINE", "A support request has been sent by");
            postAskmeNotification.Parameters.Add("MAILSUBJECT", "Richiesta di assistenza generica per l'account Cloud ARU-2513 - Messaggio.");



            var messageBrokerRequest = GetMessageBrokerRequest(postAskmeNotification,"Aruba", "7422582@aruba.it");

            var workflow = new WFSendAskmeNotification(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }
        
        

    }

}
