using System;
using Aruba.Business.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.Cloud;
using Aruba.ServiceReferences.CBASEC_ServiceReference;
using Aruba.ServiceReferences;
using Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFExpireDeviceNotification : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFCloudExpireDeviceNotification_OK()
        {
            var serviceOwnerData = new WFCloudExpireDeviceNotificationParameter
            {
                DeviceExpireInMonths = 1               
            };

            var messageBrokerRequest = GetMessageBrokerRequest(serviceOwnerData);
            var json = messageBrokerRequest.GetJson();

            var workflow = new WFCloudExpireDeviceNotification(messageBrokerRequest);

            // Run workflow
            workflow.Run();
            var result = workflow.GetResult();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFDcServiceExpireDeviceNotification_OK()
        {
            var serviceOwnerData = new WFDcServiceExpireDeviceNotificationParameter
            {
                DeviceExpireInMonths = 1
            };

            var messageBrokerRequest = GetMessageBrokerRequest(serviceOwnerData);
            var json = messageBrokerRequest.GetJson();

            var workflow = new WFDcServiceExpireDeviceNotification(messageBrokerRequest);

            // Run workflow
            workflow.Run();
            var result = workflow.GetResult();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_SearchExpireddevice_OK()
        {
            //parameters
            var deviceExpireInMonths = 0;
            var dateFrom = DateTime.Now;
            var dateTo = GetLastDayInMounth(deviceExpireInMonths);
            var currentPage = 0;
            var maxPages = 1;
            var pageSize = 1000;
            var cbaService = ServiceManager.Get_CBASEC_ServiceClient();

            while (maxPages > currentPage)
            {
                var request = GetSearchExpiringDevicesRequest(dateFrom, dateTo, currentPage, pageSize);
                var searchExpiringDevicesResult = cbaService.SearchExpiringDevices(request);
                maxPages = Convert.ToInt16(Math.Ceiling((double)searchExpiringDevicesResult.VirtualItemCount / (double)pageSize));
                currentPage++;
            }
        }

        private Aruba.ServiceReferences.CBASEC_ServiceReference.SearchExpiringDevices_Request GetSearchExpiringDevicesRequest(DateTime dateFrom, DateTime dateTo, int page, int pageSize)
        {

            var pagination = new SearchExpiringDevices_Request.SearchExpiringDevices_RequestPagination
            {
                PageIndex = page,
                PageSize = pageSize,
                Descending = false,
                OrderBy = SearchExpiringDevices_Request.SearchExpiringDevices_RequestPagination.OrderByFields.TokenMasked
            };

            var request = new SearchExpiringDevices_Request()
            {
                Card_ExpiryDate_From = dateFrom,
                Card_ExpiryDate_To = dateTo,
                Card_State = CardState.Active,
                Company_ID = 1,
                Correlation_ID = Guid.NewGuid(),
                User_IPAddress = "127.0.0.1",
                Pagination = pagination
            };

            return request;
        }

        private DateTime GetLastDayInMounth(int deviceExpireInMonths)
        {
            var firstDayDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            firstDayDate.AddMonths(deviceExpireInMonths);

            var lastDay = DateTime.DaysInMonth(firstDayDate.Year, firstDayDate.Month);
            return new DateTime(firstDayDate.Year, firstDayDate.Month, lastDay);
        }
    }
}
