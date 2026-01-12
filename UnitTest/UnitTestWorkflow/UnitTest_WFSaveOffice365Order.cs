using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel.TECHNORAIL.Services.Office365;
using Aruba.Interfaces.Common;
using Aruba.Workflow.CommServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSaveOffice365Order : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void SaveOffice365Order()
        {

            var order = new CustomerOrderInternal();
            order.Order = new OrderInternal();

            order.Order.CustomerCode = "4343176";
            order.Order.CompanyCode = "ARUBA";
            order.Order.BrandCode = "PLATFORM";
            order.Order.IdToRenew = 3841;
            order.Order.OrderElements = new List<OrderElementInternal>(1);
            order.Order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 1,
                ProductCode = "MSO365-BUS",
                Quantity = 1,
                Periods = 24
            });

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(order);

            // Instantiate workflow 
            var workflow = new WFSaveOrderOffice365(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;
            

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }
    }
}