using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceDeactivate : OperationBase<DTO.FiberServiceVoiceDeactivateRequest, ReadModel.FiberServiceVoiceDeactivateResult, NullWorkflowOperationValidator<DTO.FiberServiceVoiceDeactivateRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        //private static readonly string OperationReasonMessage = ConfigurationManager.AppSettings.Get("Fiber.Provisioning.StaticIP.Deactivation.ReasonMessage") ?? "Requested by {0}";

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ServiceProvisioningLock provisioningLock;

        private DateTime processingDateUtc;
        private int serviceId;
        private ReadModel.FiberService service;

        public OPFiberServiceVoiceDeactivate(DTO.FiberServiceVoiceDeactivateRequest parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceDeactivateResult();

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            serviceId = Parameter.ServiceID;

            try
            {
                provisioningLock.Set(serviceId);
                service = deliveryReadModelInterface.GetFiberService(serviceId);

                EnsureRequestAllowed();
                SaveRequest();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_DEACTIVATION_REQUESTSAVEFAILURE.AddPar("Fibra Voice"), ex);
            }
            finally
            {
                provisioningLock.Release();
            }
        }


        private void EnsureRequestAllowed()
        {
            if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_DEACTIVATION_FIBERNOTACTIVE.AddPar("Fibra Voice"));
            }

            //if (service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.ToBeDeactivated || service.StaticIpv4ServiceStatus == ReadModel.Enums.ServiceStatuses.Deactivating)
            //{
            //    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_DEACTIVATION_ALREADYREQUESTED.AddPar("Fibra Voice"));
            //}
            //else if (service.StaticIpv4ServiceStatus != ReadModel.Enums.ServiceStatuses.Active)
            //{
            //    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_STATICIP_DEACTIVATION_ALREADYINACTIVE.AddPar("Fibra Voice"));
            //}
        }

        private void SaveRequest()
        {
            int additionalServiceId = service.VoiceAdditionalServiceId.Value;
            DateTime deactivationDay = GetScheduledDeactivationDay();

            try
            {
                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(additionalServiceId, DTO.Enums.ServiceStatus.ToBeDeactivated, null, deactivationDay);

                NotifyOperator(deactivationDay);

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEVOICE_ADD_REQUEST_DEACTIVATE.AddPar("Fibra Voice"));
            }
        }

        private DateTime GetScheduledDeactivationDay()
        {
            ReadModel.FiberServiceAdditionalService staticIpService = deliveryReadModelInterface.GetFiberServiceAdditionalServices(serviceId)
                .Single(srv => srv.AdditionalServiceId == service.VoiceAdditionalServiceId.Value);

            DateTime nextBillingCycleDate = service.GetNextBillingCycleDate().Date;
            DateTime initialRenewDate = staticIpService.FirstBilledOnUtc.Value.ToLocalTime().Date;

            return nextBillingCycleDate < initialRenewDate ? initialRenewDate : nextBillingCycleDate;
        }

        private void NotifyOperator(DateTime deactivationDay)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberVoiceServiceEventToOperator", new DTO.FiberVoiceServiceEventOperatorNotification
            {
                ServiceId = serviceId,
                EventType = DTO.Enums.FiberServiceEventType.VoiceServiceDeactivationRequested,
                EventDate = deactivationDay
            });
        }

        public override void Reverse()
        {
            provisioningLock?.Release();
        }
    }
}