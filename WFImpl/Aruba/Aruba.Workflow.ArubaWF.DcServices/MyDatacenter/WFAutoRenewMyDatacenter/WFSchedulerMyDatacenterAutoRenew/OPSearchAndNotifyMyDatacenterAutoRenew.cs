using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPSearchAndNotifyMyDatacenterAutoRenew : OperationBase<DTO.SchedulerMyDatacenterAutoRenewParameter, ReadModel.SchedulerMyDatacenterAutoRenewResult, NullWorkflowOperationValidator<DTO.SchedulerMyDatacenterAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private const string _uniqueContextPattern = "DCS_NAR[TP:{0}-ID:{1}-EXP:{2}]";

        public OPSearchAndNotifyMyDatacenterAutoRenew(DTO.SchedulerMyDatacenterAutoRenewParameter parameter) : base(parameter) { }

        public override void Run()
        {
            //initializing result:
            if(Result == null)
            {
                Result = new ReadModel.SchedulerMyDatacenterAutoRenewResult();
            }

            Result.NextAutorenewReminderNotified = new List<ReadModel.SchedulerMyDatacenterNextAutorenewReminderNotified>();

            int daysBeforeToNotify = Parameter.DaysBeforeExpire + Parameter.DaysBeforeAutoRenewReminder;
            int daysBeforeToNotifySdd = Parameter.DaysBeforeExpireSdd + Parameter.DaysBeforeAutoRenewReminderSdd;
            NotificationType _notificationType = NotificationType.DcService_AutoRenew_NextAutoRenew_Reminder;

            var technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            //For others DeviceTypes
            var lstDeviceTypesForOthers = new List<ReadModel.Enums.DeviceType>() { ReadModel.Enums.DeviceType.CreditCard, ReadModel.Enums.DeviceType.Ingenico, ReadModel.Enums.DeviceType.PayPal, ReadModel.Enums.DeviceType.WalletArubaCloud };
            var modulesToNotify = technoServReadModelInterface.GetMyDatacenterModulesToAutoRenew(daysBeforeToNotify, lstDeviceTypesForOthers);

            //For Sdd
            var lstDeviceTypesForSdd = new List<ReadModel.Enums.DeviceType>() { ReadModel.Enums.DeviceType.Sdd };
            modulesToNotify.AddRange(technoServReadModelInterface.GetMyDatacenterModulesToAutoRenew(daysBeforeToNotifySdd, lstDeviceTypesForSdd));

            foreach (var module in modulesToNotify)
            {
                string uniqueContextCode = null;

                uniqueContextCode = string.Format(_uniqueContextPattern, (int)module.ServiceType, module.ServiceId, module.ExpireDate.ToString("ddMMyyyy"));
                var notfReadModelInterface = new NOTF_ReadModelInterface(UserContext);
                var justSentNotification = notfReadModelInterface.ExistsNotificationEventByContextCode(_notificationType, uniqueContextCode);
                if (justSentNotification)
                {
                    continue;
                }

                var nowDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
                var expireDate = new DateTime(module.ExpireDate.Year, module.ExpireDate.Month, module.ExpireDate.Day, 0, 0, 0);

                int nDays = 0;
                if (module.DeviceType == ReadModel.Enums.DeviceType.Sdd)
                {
                    nDays = (module.ExpireDate.AddDays(-Parameter.DaysBeforeExpireSdd) - nowDate).Days;
                }
                else
                {
                    nDays = (module.ExpireDate.AddDays(-Parameter.DaysBeforeExpire) - nowDate).Days;
                }

                if (nDays > 0)
                {
                    var par = new DTO.SendMailForMyDatacenterAutoRenewParameter();
                    par.UserName = module.UserName;
                    par.ServiceId = module.ServiceId;
                    par.MyDcRenewType = (MyDatacenterAutoRenewModuleType)module.ServiceType;
                    par.CustomerID = module.CustomerId;
                    par.UniqueContextCode = uniqueContextCode;
                    par.NotificationType = _notificationType;

                    par.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
                    {
                        new DTO.PostNotificationEventParameter()
                        {
                            Name = "SERVICENAME",
                            Value = module.ServiceName
                        },
                        new DTO.PostNotificationEventParameter()
                        {
                            Name = "ANNOCOPYRIGHT",
                            Value = DateTime.Today.Year.ToString()
                        },
                        new DTO.PostNotificationEventParameter()
                        {
                            Name = "EXPIREDATE",
                            Value = module.ExpireDate.ToString("dd/MM/yyyy")
                        },
                        new DTO.PostNotificationEventParameter()
                        {
                            Name = "DAYS",
                            Value = nDays.ToString()
                        }
                    };

                    ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFSendMailForMyDatacenterAutoRenew", par);

                    Result.NextAutorenewReminderNotified.Add(new Business.ReadModel.SchedulerMyDatacenterNextAutorenewReminderNotified()
                    {
                        ServiceId = module.ServiceId,
                        ServiceType = module.ServiceType
                    });
                }

            }
        }

        public override void Reverse()
        {

        }

    }
}
