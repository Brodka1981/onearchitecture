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
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Cloud
{
    public class OPCloudExpireDeviceNotification : OperationBase<DTO.WFCloudExpireDeviceNotificationParameter, RM.WFCloudExpireDeviceNotificationResult, NullWorkflowOperationValidator<DTO.WFCloudExpireDeviceNotificationParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCloudExpireDeviceNotification(DTO.WFCloudExpireDeviceNotificationParameter parameter) : base(parameter)
        {
            cloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
        }

        private const int _pageSize = 100;
        private const string _uniqueContextPattern = "DEVEXPCLOUD[TYPE:{0},ID:{1}]";
        private static TECHNO_CLOUD_ReadModelInterface cloudReadModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;

        public override void Run()
        {
            Result = new RM.WFCloudExpireDeviceNotificationResult();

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

                                var expiringCloudAutomaticCharges = tecnoCommReadModelInterface.GetCloudAutomaticCharges(lstdeviceIds, deviceType);

                                foreach (var expiringCloudAutomaticCharge in expiringCloudAutomaticCharges)
                                {
                                    //Check if notification is just sent
                                    var serviceId = expiringCloudAutomaticCharge.ServiceID;
                                    var uniqueContextCode = GetUniqueContextCode((int)expiringCloudAutomaticCharge.DeviceType, expiringCloudAutomaticCharge.DeviceID);
                                    var justSentNotification = NTF.NotificationsCaller.IsNotificationSent(
                                        serviceType: NTF.ServiceTypes.CLOUD,
                                        notificationType: NTF.NotificationTypes.PaymentDeviceExpired,
                                        uniqueContextCode: uniqueContextCode,
                                        serviceId: serviceId
                                    );
                                    if (!justSentNotification)
                                    {
                                        var device = expiringDeviceGroups.Devices.FirstOrDefault(cc => cc.DeviceId == expiringCloudAutomaticCharge.DeviceID);
                                        var tokenExpireDate = device.TokenExpiryDate;
                                        //var notfDeviceType = expiringCloudAutomaticCharge.DeviceType;
                                        var tokenMasked = expiringDeviceGroups.TokenMasked;
                                        var email = expiringCloudAutomaticCharge.Email;
                                        var customerId = expiringCloudAutomaticCharge.CustomerID;                                        
                                        var deviceId = device.DeviceId;
                                        var companyId = expiringCloudAutomaticCharge.ParentCompanyId ?? expiringCloudAutomaticCharge.CompanyId;

                                        //Send new notification
                                        SendNotification(serviceId, customerId, uniqueContextCode, tokenMasked, deviceType, tokenExpireDate, deviceId, email, companyId);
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
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_EXPIRE_DEVICE_NOTIFICATION.AddPar(ex.Message), ex);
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

        private string GetUniqueContextCode(int deviceType, int deviceId)
        {
            return string.Format(_uniqueContextPattern, deviceType, deviceId);
        }

        private DateTime GetLastDayInMounth()
        {
            var firstDayDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Parameter.DeviceExpireInMonths);
            var lastDay = DateTime.DaysInMonth(firstDayDate.Year, firstDayDate.Month);
            return new DateTime(firstDayDate.Year, firstDayDate.Month, lastDay, 23, 59, 59);
        }

        private DateTime GetNowDate()
        {
            var dateNow = DateTime.Now;
            return new DateTime(dateNow.Year, dateNow.Month, dateNow.Day, 0, 0, 0);
        }

        private void SendNotification(int serviceId, int customerId, string uniqueContextCode, string tokenMasked, RM.Enums.DeviceType deviceType, DateTime expireDate, int deviceId, string email, int companyId)
        {
            try
            {
                var companySettings = cloudReadModelInterface.GetCloudCompanySettings(companyId);
                var anagrafica = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(customerId);
                var cloudComputing = cloudReadModelInterface.GetCloudComputingByServiceID(serviceId);
                var login = technoCustReadModelInterface.GetLoginByLoginId(cloudComputing.IDLogin);
                var username = technoCustReadModelInterface.GetCloudComputingUsernameByLoginId(cloudComputing.IDLogin);                

                var recipients = new List<NTF.Recipient>()
                {
                    new NTF.Recipient(email, NTF.AddressTypes.Mail)
                };

                var parameters = new List<NTF.Parameter>()
                {
                    new NTF.Parameter("COGNOMEORAGIONESOCIALE", anagrafica.Anagrafica.CognomeRs),
                    new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                    new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                    new NTF.Parameter("LOGIN", login.Login),
                    new NTF.Parameter("P:LOGIN", login.Login),
                    new NTF.Parameter("NOME", anagrafica.Anagrafica.Nome),
                    new NTF.Parameter("USERNAME", username),
                    new NTF.Parameter("DEVICE_EXPIRE_DATE", expireDate),
                    new NTF.Parameter("DEVICE_MASKED_TOKEN", tokenMasked),
                    new NTF.Parameter("DEVICE_TYPE_SECTION", (int)deviceType),
                };

                NTF.NotificationsCaller.SendNotification(
                serviceType: NTF.ServiceTypes.CLOUD,
                notificationType: NTF.NotificationTypes.PaymentDeviceExpired,
                recipients: recipients,
                parameters: parameters,
                languageIsoCode: anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty,
                additionalInfo: new NTF.AdditionalInfo()
                {
                    CompanyID = UserContext.CompanyID,
                    UniqueContextCode = uniqueContextCode,
                    CustomerID = customerId,
                    ServiceID = serviceId
                },
                customInfo: new
                {
                    CompanyCode = "ARUBA",
                    BrandCode = "Aruba"
                });


                Result.Details.Add(new RM.WFCloudExpireDeviceNotificationDetail()
                {
                    DeviceExpireDate = expireDate,
                    DeviceId = deviceId,
                    NotificationSentToEmail = email,
                    CustomerId = customerId,
                    DeviceTypeId = (int)deviceType
                });
                Result.TotNotificationsSent++;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_EXPIRE_DEVICE_NOTIFICATION.AddPar(ex.Message));
            }            
        }

        public override void Reverse()
        {

        }
    }
}
