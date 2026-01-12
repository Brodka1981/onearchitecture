using System;
using System.IO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.ArubaWF.WFPayment;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using UnitTest.Common.EF.ArubaCommSys;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFProcessPaymentFile : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFProcessPaymentFile_BancaSella_OK()
        {
            ArubaCommSys_DbContext ArubaCommSys_DbContext = new ArubaCommSys_DbContext();
            COMM_ReadModelInterface COMM_ReadModelInterface = new COMM_ReadModelInterface(ModelInterfaceBase.GetUserContext(DefaultCompanyCodeWebSol, DefaultLoginWebSol));

            string fn = @"C:\Temp\GESPAY58784_1311339_2014102213342.TXT";

            var PaymentFile = new UnitTest.Common.EF.ArubaCommSys.COMM_PaymentFile()
            {
                PaymentFileID = UnitTest_WFUtils.Instance.Get_CommSys_PaymentFile_NotExists(),
                CompanyID = (int)COMM_ReadModelInterface.CompanyID,
                PaymentFileTypeID = (int)DTO.Enums.PaymentFileType.BancaSella,
                Filename = fn,
                Size = File.ReadAllBytes(fn).Length,
                PaymentFileStatusID = 1,
                TotalAmount = null,
                CreatedOnUtc = DateTime.UtcNow,
                CreatedBy = "UnitTest_PaymentFile_CreatedBy",
            };
            ArubaCommSys_DbContext.COMM_PaymentFile.Add(PaymentFile);
            ArubaCommSys_DbContext.SaveChanges();

            var request = new PaymentFileProcessRequest { PaymentFileID = PaymentFile.PaymentFileID };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            
            var workflow = new WFProcessPaymentFile(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }


    }
}
