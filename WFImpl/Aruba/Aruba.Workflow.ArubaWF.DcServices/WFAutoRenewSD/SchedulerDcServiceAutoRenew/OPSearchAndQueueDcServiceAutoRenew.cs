using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ArubaWF.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD
{
    public class OPSearchAndQueueDcServiceAutoRenew : OperationBase<DTO.SchedulerDcServiceAutoRenewParameter, ReadModel.SchedulerDcServiceAutoRenewResult, NullWorkflowOperationValidator<DTO.SchedulerDcServiceAutoRenewParameter>>
    {                
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSearchAndQueueDcServiceAutoRenew(DTO.SchedulerDcServiceAutoRenewParameter parameter) : base(parameter) { }

        public override void Run()
        {
            var technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            Result = new Business.ReadModel.SchedulerDcServiceAutoRenewResult()
            {
                Details = new List<Business.ReadModel.SchedulerDcServiceAutoRenewResultDetail>()
            };

            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            //For others DeviceTypes
            var lstDeviceTypesForOthers = new List<ReadModel.Enums.DeviceType>() { ReadModel.Enums.DeviceType.CreditCard, ReadModel.Enums.DeviceType.Ingenico, ReadModel.Enums.DeviceType.PayPal };
            var dcServicesToRenew = technoServReadModelInterface.GetDcServicesToAutoRenew(Parameter.DaysBeforeExpire, lstDeviceTypesForOthers);

            //For Sdd
            var lstDeviceTypesForSdd = new List<ReadModel.Enums.DeviceType>() { ReadModel.Enums.DeviceType.Sdd };
            dcServicesToRenew.AddRange(technoServReadModelInterface.GetDcServicesToAutoRenew(Parameter.DaysBeforeExpireSdd, lstDeviceTypesForSdd));

            Result.DcServicesFound = dcServicesToRenew.Count;

            foreach (var dcServiceToRenew in dcServicesToRenew)
            {
                var addebitiServiceType = AutoRenewUtilities.GetAddebitiServiceType((DTO.Enums.DcServiceType)dcServiceToRenew.ServiceType);
                var saa = technorailReadModelInterface.GetServizioAddebitoAutomatico((int)addebitiServiceType, dcServiceToRenew.ServiceId);

                DateTime nextRenewDate; 
                if(dcServiceToRenew.DeviceType == DeviceType.Sdd)
                {
                    nextRenewDate = dcServiceToRenew.ExpireDate.AddMonths(dcServiceToRenew.FrequencyDuration).AddDays(-Parameter.DaysBeforeExpireSdd);
                }
                else
                {
                    nextRenewDate = dcServiceToRenew.ExpireDate.AddMonths(dcServiceToRenew.FrequencyDuration).AddDays(-Parameter.DaysBeforeExpire);
                }

                var parameter = new DTO.MakeDcServiceAutoRenewParameter()
                {
                    DurationRenew = dcServiceToRenew.FrequencyDuration,
                    SendOrderMail = false,
                    ServiceId = dcServiceToRenew.ServiceId,
                    ServiceType = (DTO.Enums.DcServiceType)dcServiceToRenew.ServiceType,
                    OrderIdRenew = dcServiceToRenew.OrderIdNotPaid,
                    NextRenewDate = nextRenewDate
                };

                var result = ExecuteWorkflow<DTO.MakeDcServiceAutoRenewParameter>("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD.WFMakeDcServiceAutoRenew", parameter, Parameter.IsAsync);
                
                if (!Parameter.IsAsync)
                {
                    if (result.Success)
                    {
                        var renewResult = result.GetResultValue<ReadModel.MakeDcServiceAutoRenewResult>();
                        Result.DcServicesRenewed++;
                        Result.Details.Add(new Business.ReadModel.SchedulerDcServiceAutoRenewResultDetail()
                        {
                            FrequencyRenew = dcServiceToRenew.FrequencyDuration,
                            ServiceId = dcServiceToRenew.ServiceId,
                            ServiceType = (ReadModel.Enums.DcServiceType)dcServiceToRenew.ServiceType,
                            OrderId = renewResult.OrderId,
                            RetryOfOrderId = dcServiceToRenew.OrderIdNotPaid,
                            IsSuccess = true,
                            OrderJustPaid = renewResult.OrderJustPaid
                        });

                        //string messageLog;

                        //if (!dcServiceToRenew.OrderIdNotPaid.HasValue)
                        //{
                        //    messageLog = string.Format("Creato ordine di rinnovo {0} e accodato pagamento", renewResult.OrderId);
                        //}else
                        //{
                        //    messageLog = string.Format("Accodato pagamento ordine di rinnovo creato precedentemente {0}", dcServiceToRenew.OrderIdNotPaid.Value);
                        //}
                        
                        //var nextRenewDate = dcServiceToRenew.ExpireDate.AddMonths(dcServiceToRenew.FrequencyDuration).AddDays(-Parameter.DaysBeforeExpire);
                        //AutoRenewUtilities.SetTicket(saa, AutoRenewUtilities.TicketStatus.AutoRenewSuccess, messageLog, nextRenewDate);
                    }
                    else
                    {
                        
                        Result.DcServicesError++;
                        Result.Details.Add(new Business.ReadModel.SchedulerDcServiceAutoRenewResultDetail()
                        {
                            FrequencyRenew = dcServiceToRenew.FrequencyDuration,
                            ServiceId = dcServiceToRenew.ServiceId,
                            ServiceType = (ReadModel.Enums.DcServiceType)dcServiceToRenew.ServiceType,
                            ErrorMessage = result.ResultSystemMessage,
                            RetryOfOrderId = dcServiceToRenew.OrderIdNotPaid,
                            IsSuccess = false                            
                        });

                        string messageLog = string.Format("Errore durante il rinnovo automatico {0}", result.ResultSystemMessage);
                        var nextRenewDateRetry = DateTime.Now.AddDays(1);
                        AutoRenewUtilities.SetTicket(saa, AutoRenewUtilities.TicketStatus.AutoRenewFailed, messageLog, nextRenewDateRetry);
                    }

                }

            }

        }
        public override void Reverse()
        {

        }
        
    }
}
