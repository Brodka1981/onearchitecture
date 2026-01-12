using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ArubaWF.Common;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPSearchAndQueueMyDatacenterAutoRenew : OperationBase<DTO.SchedulerMyDatacenterAutoRenewParameter, ReadModel.SchedulerMyDatacenterAutoRenewResult, NullWorkflowOperationValidator<DTO.SchedulerMyDatacenterAutoRenewParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        private const string _uniqueContextPattern = "DCS_NAR[TP:{0}-ID:{1}-EXP:{2}]";

        public OPSearchAndQueueMyDatacenterAutoRenew(DTO.SchedulerMyDatacenterAutoRenewParameter parameter) : base(parameter) { }

        public override void Run()
        {
            var technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            Result = new Business.ReadModel.SchedulerMyDatacenterAutoRenewResult()
            {
                Details = new List<Business.ReadModel.SchedulerMyDatacenterAutoRenewResultDetail>()
            };


            //For others DeviceTypes
            var lstDeviceTypesForOthers = new List<ReadModel.Enums.DeviceType>() { ReadModel.Enums.DeviceType.CreditCard, ReadModel.Enums.DeviceType.Ingenico, ReadModel.Enums.DeviceType.PayPal, ReadModel.Enums.DeviceType.WalletArubaCloud };
            var modulesToRenew = technoServReadModelInterface.GetMyDatacenterModulesToAutoRenew(Parameter.DaysBeforeExpire, lstDeviceTypesForOthers);

            //For Sdd
            var lstDeviceTypesForSdd = new List<ReadModel.Enums.DeviceType>() { ReadModel.Enums.DeviceType.Sdd };
            modulesToRenew.AddRange(technoServReadModelInterface.GetMyDatacenterModulesToAutoRenew(Parameter.DaysBeforeExpireSdd, lstDeviceTypesForSdd));

            Result.MyDCServicesFound = modulesToRenew.Count;

            foreach (var module in modulesToRenew)
            {
                var addebitiServiceType = AutoRenewUtilities.GetAddebitiServiceType((DTO.Enums.MyDatacenterAutoRenewModuleType)module.ServiceType);
                //TODO: Sistemare questa chiamata
                var saa = technorailReadModelInterface.GetServizioAddebitoAutomatico((int)addebitiServiceType, module.ServiceId);

                DateTime nextRenewDate;
                if (module.DeviceType == ReadModel.Enums.DeviceType.Sdd)
                {
                    nextRenewDate = module.ExpireDate.AddMonths(module.FrequencyDuration).AddDays(-Parameter.DaysBeforeExpireSdd);
                }
                else
                {
                    nextRenewDate = module.ExpireDate.AddMonths(module.FrequencyDuration).AddDays(-Parameter.DaysBeforeExpire);
                }

                var parameter = new DTO.MakeMyDatacenterAutoRenewParameter()
                {
                    DurationRenew = module.FrequencyDuration,
                    SendOrderMail = false,
                    ServiceId = module.ServiceId,
                    ModuleType = (DTO.Enums.MyDatacenterAutoRenewModuleType)module.ServiceType,
                    OrderIdRenew = module.OrderIdNotPaid,
                    NextRenewDate = nextRenewDate,
                    CloudDcsUsername = module.CloudDcsUsername
                };

                var result = ExecuteWorkflow("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.MyDatacenter.WFMakeMyDatacenterAutoRenew", parameter, Parameter.IsAsync);

                if (!Parameter.IsAsync)
                {
                    if (result.Success)
                    {
                        var renewResult = result.GetResultValue<ReadModel.MakeMyDatacenterAutoRenewResult>();
                        Result.MyDCModuleRenewed++;
                        Result.Details.Add(new Business.ReadModel.SchedulerMyDatacenterAutoRenewResultDetail()
                        {
                            FrequencyRenew = module.FrequencyDuration,
                            ServiceId = module.ServiceId,
                            ServiceType = module.ServiceType,
                            OrderId = renewResult.OrderId,
                            RetryOfOrderId = module.OrderIdNotPaid,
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

                        Result.MyDCModulesError++;
                        Result.Details.Add(new Business.ReadModel.SchedulerMyDatacenterAutoRenewResultDetail()
                        {
                            FrequencyRenew = module.FrequencyDuration,
                            ServiceId = module.ServiceId,
                            ServiceType = module.ServiceType,
                            ErrorMessage = result.ResultSystemMessage,
                            RetryOfOrderId = module.OrderIdNotPaid,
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
