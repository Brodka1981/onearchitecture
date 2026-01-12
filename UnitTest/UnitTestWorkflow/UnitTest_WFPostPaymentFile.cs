using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFPayment;
using Aruba;
using System.IO; 

namespace UnitTestWorkflow
{
   [TestClass]
   public class UnitTest_WFPostPaymentFile : UnitTest_Workflow_Base
    {
       [TestMethod]
       public void TestWFPostPaymentFile_OK()
       {
           var paymentfile = new PaymentFile();
           paymentfile.CompanyCode = "9Net";
           paymentfile.Filename = @"C:\Temp\TEST_pay_file_upload\test.pos";
           paymentfile.PaymentFileTypeID = (int)Aruba.Business.DTO.Enums.PaymentFileType.PayPal;
           paymentfile.Contents = File.ReadAllBytes(paymentfile.Filename);



           //// Incapsulate parameter in MessageBrokerRequest
           var messageBrokerRequest = GetMessageBrokerRequest(paymentfile, DefaultCompanyCodeWebSol, DefaultLoginWebSol);

           //// Instantiate workflow 
           var workflow = new WFPostPaymentFile(messageBrokerRequest);

           //// Run workflow
           workflow.Run();

           //// Test result
           Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
 
       }
    }
}
