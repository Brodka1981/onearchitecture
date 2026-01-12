using System;
using Aruba.Workflow.Cloud;
using DTO = Aruba.Business.DTO;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using System.Configuration;

namespace UnitTestWorkflow.Cloud.Abuse
{
    [TestClass]
    public class UnitTest_WFAbuseloudPostSupportRequest : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFAbuseCloudPostSupportRequest_OK()
        {
            int request = 3940;
            var a = new DTO.AbuseCloud() { IDSegnalazione = request };
            var messageBrokerRequest = GetMessageBrokerRequest(a);
            var workflow = new WFAbuseCloudPostSupportRequestAsync(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, workflow.GetErrorDescription());
        }

        //[TestMethod]
        //[Obsolete("ASKME methods are deprecated.")]
        //public void Test_OpenAskMeTicketAndSearchWithPars_OK()
        //{
            //string login = "24884@aruba.it";
            //UserContext uc = this.GetUserContext("ARUBA", login);
            //var askmeReadModelInterface = new ASKME_ReadModelInterface(uc);
            //var askmeModelInterface = new ASKME_ModelInterface(uc);
            //var customerReadModelInterface = new CUST_ReadModelInterface(uc);

            //SupportRequestUser supportRequestUser = askmeReadModelInterface.GetSupportRequestUser(login);
            //CustomerInfo ci = customerReadModelInterface.GetCustomer(login, uc.SubjectCode);
            //if (supportRequestUser == null)
            //{
            //    try
            //    {
            //        supportRequestUser = askmeModelInterface.AddContact(login, ci);
            //    }
            //    catch (Exception ex)
            //    {
            //        throw ex;
            //    }
            //}

            //Assert.IsNotNull(supportRequestUser);

            //DTO.PostSupportRequest psr = new DTO.PostSupportRequest
            //{
            //    PriorityCode = ConfigurationManager.AppSettings["Askme.PriorityCode"], //"G3",
            //    ParentCode = ConfigurationManager.AppSettings["Askme.ParentCode"], //"CLAB",
            //    RequestTypeCode = ConfigurationManager.AppSettings["Askme.RequestTypeCode"], //"MON",
            //    ServiceCode = ConfigurationManager.AppSettings["Askme.ServiceCode"], //"CLOUD",
            //    Subject = "TEST",
            //    Description = "TESTDESC"
            //};

            //int askMeRequestID = 0;
            //try
            //{
            //    askMeRequestID = askmeModelInterface.AddSupportRequest(psr, supportRequestUser.Id, ci);
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}

            //Assert.IsTrue(askMeRequestID > 0);

            ////Get tt by pars
            //SupportRequest tt = askmeReadModelInterface.GetSupportRequest(askMeRequestID);
            //var pars = askmeReadModelInterface.GetSupportRequests(null, null, null, 1, 100);
        //}
    }
}
