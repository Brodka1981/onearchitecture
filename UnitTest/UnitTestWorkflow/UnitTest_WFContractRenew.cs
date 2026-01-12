using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFContractRenew : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFContractRenew_OK()
        {
            DTO.ContractRenewPar objPwd = new DTO.ContractRenewPar
            {
                ContractCode = "9611_renewzxc", //ContractId = 
                RenewalMonths = 12,
                MinContractDuration = 0,
                sendMailToCustomer = false
            };

            var messageBrokerRequest = GetMessageBrokerRequest(objPwd);
            var workflow = new WFContractRenew(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        [TestMethod]
        public void WFContractRenew_Internal_OK()
        {
            string par_contractCode = "01s_migration_20_03";
            int par_renewalMonths = 3;
            bool? par_sendMailToCustomer = false;
            bool? par_sendMailToSellers = true;
            bool? par_sendMailToOperators = false;
            string par_uniqueContextCode = "RenewAuto";
            bool? par_isAutoRenew = true;
            int? par_minContractDuration = 0;

            var parameter = new DTO.ContractRenewPar()
            {
                ContractCode = par_contractCode,
                RenewalMonths =par_renewalMonths,
                sendMailToCustomer = par_sendMailToCustomer,
                sendMailToSellers = par_sendMailToSellers,
                sendMailToOperators = par_sendMailToOperators,
                uniqueContextCode = par_uniqueContextCode,
                IsAutoRenew= par_isAutoRenew,
                MinContractDuration = par_minContractDuration
            };
      
            var messageBrokerRequest = GetMessageBrokerRequest(parameter);
            var workflow = new WFContractRenew(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
