using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFSSO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFCreatePaymentSsoCryptParameter : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCreatePaymentSsoCryptParameter_OK()
        {
            var addPar = new List<SsoRequestParameter>();

            addPar.Add(new SsoRequestParameter
            {
                Name = "TipoPagamento",
                Value = "CC"
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "IDOrdine",
                Value = "53781621"
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "ServiceTypeNames",
                Value = "Office 365"
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "CbaAddCard",
                Value = "yes"
            });
            addPar.Add(new SsoRequestParameter
            {
                Name = "IsEsecurity",
                Value = "false"
            });

            var ssoRequest = new SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = "232537@aruba.it",
                SsoType = "pay_order_sso_crypt",
                AdditionalParameters = addPar
            };

            var messageBrokerRequest = GetMessageBrokerRequest(ssoRequest);


            var workflow = new WFCreatePaymentSsoCryptParameter(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
