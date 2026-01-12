using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSubstituteServiceItemArticle : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFSubstituteServiceItemArticle_OK()
        {
            ServiceItemSubstitutions input = new ServiceItemSubstitutions()
            {
                ServiceItemsToSubstitute = new List<ServiceItemSubstitution>
                {
                    new ServiceItemSubstitution() { CommContractsServicesItemsId = 2702, OldArticleId = 1678, NewArticleId = 2584 },
                    new ServiceItemSubstitution() { CommContractsServicesItemsId = 2712, OldArticleId = 899, NewArticleId = 2931 },
                    new ServiceItemSubstitution() { CommContractsServicesItemsId = 2713, OldArticleId = 2063, NewArticleId = 2090 }
                }
                //Substitutions = new List<ServiceItemSubstitution>
                //{
                //    new ServiceItemSubstitution() { CommContractsServicesItemsId = 2702, OldArticleId = 2584, NewArticleId = 1678 },
                //    new ServiceItemSubstitution() { CommContractsServicesItemsId = 2712, OldArticleId = 2931, NewArticleId = 899 },
                //    new ServiceItemSubstitution() { CommContractsServicesItemsId = 2713, OldArticleId = 2090, NewArticleId = 2063 }
                //}
            };

            var messageBrokerRequest = GetMessageBrokerRequest(input, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFSubstituteServiceItemArticle(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}