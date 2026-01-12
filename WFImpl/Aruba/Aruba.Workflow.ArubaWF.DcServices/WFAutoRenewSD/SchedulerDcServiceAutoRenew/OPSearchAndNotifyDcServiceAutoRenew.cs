using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ArubaWF.DcServices.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD
{
    public class OPSearchAndNotifyDcServiceAutoRenew : OperationBase<DTO.SchedulerDcServiceAutoRenewParameter, ReadModel.SchedulerDcServiceAutoRenewResult, NullWorkflowOperationValidator<DTO.SchedulerDcServiceAutoRenewParameter>>
    {                
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private const string _uniqueContextPattern = "DCS_NAR[TP:{0}-ID:{1}-EXP:{2}]";

        public OPSearchAndNotifyDcServiceAutoRenew(DTO.SchedulerDcServiceAutoRenewParameter parameter) : base(parameter) { }

        public override void Run()
        {
            int daysBeforeToNotify = Parameter.DaysBeforeExpire + Parameter.DaysBeforeAutoRenewReminder;
            int daysBeforeToNotifySdd = Parameter.DaysBeforeExpireSdd + Parameter.DaysBeforeAutoRenewReminderSdd;
            NotificationType _notificationType = NotificationType.DcService_AutoRenew_NextAutoRenew_Reminder;

            var technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            if (Result == null)
            {
                Result = new Business.ReadModel.SchedulerDcServiceAutoRenewResult();
            }

            Result.NextAutorenewReminderNotified = new List<ReadModel.SchedulerDcServiceNextAutorenewReminderNotified>();

            //For others DeviceTypes
            var lstDeviceTypesForOthers = new List<ReadModel.Enums.DeviceType>() { ReadModel.Enums.DeviceType.CreditCard, ReadModel.Enums.DeviceType.Ingenico, ReadModel.Enums.DeviceType.PayPal };
            var dcServicesToNotify = technoServReadModelInterface.GetDcServicesToAutoRenew(daysBeforeToNotify, lstDeviceTypesForOthers);

            //For Sdd
            var lstDeviceTypesForSdd = new List<ReadModel.Enums.DeviceType>() { ReadModel.Enums.DeviceType.Sdd };
            dcServicesToNotify.AddRange(technoServReadModelInterface.GetDcServicesToAutoRenew(daysBeforeToNotifySdd, lstDeviceTypesForSdd));

            foreach (var dcServiceToNotify in dcServicesToNotify)
            {                
                string uniqueContextCode = null;
                
                uniqueContextCode = string.Format(_uniqueContextPattern, (int)dcServiceToNotify.ServiceType, dcServiceToNotify.ServiceId, dcServiceToNotify.ExpireDate.ToString("ddMMyyyy"));
                var notfReadModelInterface = new NOTF_ReadModelInterface(UserContext);
                var justSentNotification = notfReadModelInterface.ExistsNotificationEventByContextCode(_notificationType, uniqueContextCode);
                if (justSentNotification)
                {
                    continue;
                }

                var nowDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
                var expireDate = new DateTime(dcServiceToNotify.ExpireDate.Year, dcServiceToNotify.ExpireDate.Month, dcServiceToNotify.ExpireDate.Day, 0, 0, 0);

                int nDays = 0;
                if(dcServiceToNotify.DeviceType == ReadModel.Enums.DeviceType.Sdd)
                {
                    nDays = (dcServiceToNotify.ExpireDate.AddDays(-Parameter.DaysBeforeExpireSdd) - nowDate).Days;
                }
                else
                {
                    nDays = (dcServiceToNotify.ExpireDate.AddDays(-Parameter.DaysBeforeExpire) - nowDate).Days;
                }                

                if(nDays > 0)
                {
                    var par = new DTO.SendMailForDcServiceAutoRenewParameter();
                    par.UserName = dcServiceToNotify.UserName;
                    par.ServiceId = dcServiceToNotify.ServiceId;
                    par.ServiceType = (DTO.Enums.DcServiceType)dcServiceToNotify.ServiceType;
                    par.CustomerID = dcServiceToNotify.CustomerId;
                    par.UniqueContextCode = uniqueContextCode;
                    par.NotificationType = _notificationType;

                    par.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                    {
                        new DTO.PostNotificationEventParameter()
                        {
                            Name = "SERVICENAME",
                            Value = dcServiceToNotify.ServiceName
                        },
                        new DTO.PostNotificationEventParameter()
                        {
                            Name = "ANNOCOPYRIGHT",
                            Value = DateTime.Today.Year.ToString()
                        },
                        new DTO.PostNotificationEventParameter()
                        {
                            Name = "EXPIREDATE",
                            Value = dcServiceToNotify.ExpireDate.ToString("dd/MM/yyyy")
                        },
                        new DTO.PostNotificationEventParameter()
                        {
                            Name = "DAYS",
                            Value = nDays.ToString()
                        }
                    };

                    ExecuteWorkflowAsync<DTO.SendMailForDcServiceAutoRenewParameter>("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD.WFSendMailForDcServiceAutoRenew", par);

                    Result.NextAutorenewReminderNotified.Add(new Business.ReadModel.SchedulerDcServiceNextAutorenewReminderNotified()
                    {
                        ServiceId = dcServiceToNotify.ServiceId,
                        ServiceType = dcServiceToNotify.ServiceType
                    });
                }
                
            }

        }
        public override void Reverse()
        {

        }
        
    }
}
