using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.Operator.CommercialContract;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UniTest_CommercialContract_Helper : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFOperatorCommercialContracts_GetContractExpirationDate()
        {
            bool? isFlexible = null;
            var helper = new CommercialContractHelpers();
            
            Assert.AreEqual(new DateTime(2018, 4, 28), helper.GetContractExpirationDate(new DateTime(2017, 4, 29), 12, 1, isFlexible, null));
            Assert.AreEqual(new DateTime(2018, 4, 29), helper.GetContractExpirationDate(new DateTime(2017, 4, 29), 12, 12, isFlexible, null));
            Assert.AreEqual(new DateTime(2017, 6, 29), helper.GetContractExpirationDate(new DateTime(2017, 4, 29), 2, 1, isFlexible, null));
            Assert.AreEqual(new DateTime(2017, 6, 29), helper.GetContractExpirationDate(new DateTime(2017, 4, 29), 2, 2, isFlexible, null));
            Assert.AreEqual(new DateTime(2017, 7, 30), helper.GetContractExpirationDate(new DateTime(2017, 5, 31), 2, 1, isFlexible, null));
            Assert.AreEqual(new DateTime(2017, 7, 31), helper.GetContractExpirationDate(new DateTime(2017, 5, 31), 2, 2, isFlexible, null));
        }
        
    }
}
