using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CBASEC_ServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD
{
    public class OPDcServiceExpireDeviceNotification : OperationBase<DTO.WFDcServiceExpireDeviceNotificationParameter, RM.WFDcServiceExpireDeviceNotificationResult, NullWorkflowOperationValidator<DTO.WFDcServiceExpireDeviceNotificationParameter>>
    {        
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPDcServiceExpireDeviceNotification(DTO.WFDcServiceExpireDeviceNotificationParameter parameter) : base(parameter) { }

        private const int _pageSize = 1000;
        private const string _uniqueContextPattern = "DEVEXPDCS[TYPE:{0},ID:{1}]";        

        public override void Run()
        {
            Result = new RM.WFDcServiceExpireDeviceNotificationResult();

            var notfReadModelInterface = new NOTF_ReadModelInterface(UserContext);
            var tecnoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            //Prepare parameters
            var dateFrom = GetNowDate();
            var dateTo = GetLastDayInMounth();
            var currentPage = 0;
            var maxPages = 1;

            Result.CheckDeviceFromDate = dateFrom;
            Result.CheckDeviceToDate = dateTo;

            try
            {

                //Make call to CBA 
                var cbaService = ServiceManager.Get_CBASEC_ServiceClient();

                while (maxPages > currentPage)
                {
                    var request = GetSearchExpiringDevicesRequest(dateFrom, dateTo, currentPage);
                    var searchExpiringDevicesResult = cbaService.SearchExpiringDevices(request);
                    maxPages = Convert.ToInt16(Math.Ceiling((double)searchExpiringDevicesResult.VirtualItemCount / (double)_pageSize));
                    currentPage++;

                    foreach (var expiringDeviceGroups in searchExpiringDevicesResult.ExpiringDeviceGroups)
                    {
                        if (expiringDeviceGroups != null && expiringDeviceGroups.Devices != null)
                        {

                            var groupedDevices = expiringDeviceGroups.Devices.ToLookup(d => d.Provider, d => d.DeviceId);

                            foreach (var groupedDevice in groupedDevices)
                            {
                                var lstdeviceIds = groupedDevice.ToList();
                                var deviceType = (RM.Enums.DeviceType)groupedDevice.Key;

                                var expiringDcServiceAutomaticCharges = tecnoCommReadModelInterface.GetDcServiceAutomaticCharges(lstdeviceIds, deviceType);

                                foreach (var expiringDcServiceAutomaticCharge in expiringDcServiceAutomaticCharges)
                                {
                                    //Check if notification is just sent
                                    var uniqueContextCode = GetUniqueContextCode((int)expiringDcServiceAutomaticCharge.DeviceType, expiringDcServiceAutomaticCharge.DeviceID);
                                    var justSentNotification = notfReadModelInterface.ExistsNotificationEventByContextCode(NotificationType.DcService_DeviceExpire, uniqueContextCode);
                                    if (!justSentNotification)
                                    {
                                        var device = expiringDeviceGroups.Devices.FirstOrDefault(cc => cc.DeviceId == expiringDcServiceAutomaticCharge.DeviceID);
                                        var tokenExpireDate = device.TokenExpiryDate;                                        
                                        var tokenMasked = expiringDeviceGroups.TokenMasked;
                                        var email = expiringDcServiceAutomaticCharge.Email;
                                        var customerId = expiringDcServiceAutomaticCharge.CustomerID;
                                        var deviceId = device.DeviceId;
                                        var companyId = 1;

                                        //Send new notification
                                        SendNotification(customerId, uniqueContextCode, tokenMasked, deviceType, tokenExpireDate, deviceId, email, companyId);
                                    }

                                    Result.TotDeviceExaminated++;
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_EXPIRE_DEVICE_NOTIFICATION.AddPar(ex.Message));
            }
        }

        private ServiceReferences.CBASEC_ServiceReference.SearchExpiringDevices_Request GetSearchExpiringDevicesRequest(DateTime dateFrom, DateTime dateTo, int page)
        {                        
            
            var pagination = new SearchExpiringDevices_Request.SearchExpiringDevices_RequestPagination
            {
                PageIndex = page,
                PageSize = _pageSize,
                Descending = false,
                OrderBy = SearchExpiringDevices_Request.SearchExpiringDevices_RequestPagination.OrderByFields.TokenMasked
            };

            var request = new SearchExpiringDevices_Request()
            {
                Card_ExpiryDate_From = dateFrom,
                Card_ExpiryDate_To = dateTo,
                Card_State = CardState.Active,
                Company_ID = UserContext.CompanyID,
                Correlation_ID = Guid.NewGuid(),
                User_IPAddress = ClientIP,
                Pagination = pagination
            };

            return request;
        }

        private string GetUniqueContextCode(int deviceType,int deviceId)
        {
            return string.Format(_uniqueContextPattern, deviceType, deviceId);
        }

        private DateTime GetLastDayInMounth()
        {
            var firstDayDate = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1).AddMonths(Parameter.DeviceExpireInMonths);                       
            var lastDay = DateTime.DaysInMonth(firstDayDate.Year, firstDayDate.Month);            
            return new DateTime(firstDayDate.Year, firstDayDate.Month, lastDay,23,59,59);
        }

        private DateTime GetNowDate()
        {
            var dateNow = DateTime.Now;
            return new DateTime(dateNow.Year, dateNow.Month, dateNow.Day, 0, 0, 0);
        }

        private void SendNotification(int customerId, string uniqueContextCode, string tokenMasked, RM.Enums.DeviceType deviceType, DateTime expireDate, int deviceId, string email, int companyId)
        {
            var postNotificationEvent = new DTO.PostNotificationEvent();

            postNotificationEvent.CompanyCode = "ARUBA";
            postNotificationEvent.BrandCode = "Aruba";
            postNotificationEvent.Username = UserContext.UserName;
            postNotificationEvent.UserID = customerId;
            postNotificationEvent.UniqueContextCode = uniqueContextCode;
            postNotificationEvent.NotificationTypeID = (int)NotificationType.DcService_DeviceExpire;

            List<DTO.PostNotificationEventParameter> parameters = new List<DTO.PostNotificationEventParameter>()
            {
                new DTO.PostNotificationEventParameter()
                {
                    Name = "DEVICE_MASKED_TOKEN",
                    Value = tokenMasked
                },
                new DTO.PostNotificationEventParameter()
                {
                    Name = "DEVICE_TYPE_SECTION",
                    Value = ((int)deviceType).ToString()
                },
                new DTO.PostNotificationEventParameter()
                {
                    Name = "DEVICE_EXPIRE_DATE",
                    Value = expireDate.ToString("dd/MM/yyyy")
                },
                new DTO.PostNotificationEventParameter()
                {
                    Name = "ANNOCOPYRIGHT",
                    Value = DateTime.Today.Year.ToString()
                }
            };

            postNotificationEvent.NotificationEventParameters = parameters;

            string wF_Assembly = "Aruba.Workflow.ArubaWF";
            string wF_Class = "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent";

            var deliveryData = new List<DTO.PostDeliveryData>();
            deliveryData.Add(new DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = email, ChannelID = 1 });

            postNotificationEvent.DeliveryData = deliveryData;

            //REMOVE
            //var op = new ArubaWF.WFNotification.OPSendNotificationEvent(postNotificationEvent);
            //op.Run();

            base.ExecuteWorkflowAsync<DTO.PostNotificationEvent>(wF_Assembly, wF_Class, postNotificationEvent);

            Result.Details.Add(new RM.WFDcServiceExpireDeviceNotificationDetail()
            {
                DeviceExpireDate = expireDate,
                DeviceId = deviceId,
                NotificationSentToEmail = email,
                CustomerId = customerId,
                DeviceTypeId = (int)deviceType                
            });
            Result.TotNotificationsSent++;
        }

        public override void Reverse()
        {
            
        }
    }
}
