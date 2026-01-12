using Aruba.Business.DTO.Office365;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Provisioning;
using System;

namespace Aruba.Workflow.Office365.Management.Operations
{
    /// <summary>
    /// OPProcessOffice365ExpiredServices: wf/op lanciato dall'operatore della intranet di Aruba che sospende le sottoscrizioni in caso di licenze attive o previste per la sospensione
    /// </summary>
    public class OPSuspendOffice365Service : OperationBase<Office365Service, SuspendOffice365ServiceResult, NullWorkflowOperationValidator<Office365Service>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPSuspendOffice365Service(Office365Service parameter)
            : base(parameter)
        {
            this.deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            this.deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            var serviceId = this.Parameter.ServiceID;
            var processingResult = new ProcessOffice365OrderResult();
            var service = deliveryReadModelInterface.GetOffice365ServiceByServiceID(serviceId);

            processingResult.ServiceId = service.ServiceID;
            processingResult.InitialServiceStatusId = service.ServiceStatusID;

            using (var office365ProvisioningHelper = new Office365ProvisioningHelper(this.UserContext, this.ClientIP, this.ParentWorkflow.IsAsync))
            {
                //chiamata metodo helper suspend-subscription 
                office365ProvisioningHelper.SuspendSusbscription(service.PartnerCenterCustomerId, service.SubscriptionId);

                try
                {
                    this.deliveryModelInterface.BeginTransaction();

                    deliveryModelInterface.ChangeOffice365Status(service.ServiceID, (int)ServiceStatuses.Suspended, null, null, null, null, null, null, DateTime.UtcNow, null);
                    deliveryModelInterface.InsertServiceNote(service.ServiceID, "Servizio sospeso", this.Parameter.Operator);

                    processingResult.Status = service.ServiceStatusID == (int)ServiceStatuses.Suspended ? Office365OrderProcessingStatus.AlreadyProcessed : Office365OrderProcessingStatus.Succeeded;
                    processingResult.ResultingServiceStatusId = (int)ServiceStatuses.Suspended;

                    this.deliveryModelInterface.CommitTransaction();

                    Result = new SuspendOffice365ServiceResult();
                }
                catch (Exception ex)
                {
                    this.deliveryModelInterface.RollbackTransaction();

                    // misalignment
                    throw new WorkflowOperationException(MessageCodesOffice365.ERR_CHANGE_OFFICE365_SERVICE_STATUS_FAILED, ex);
                }
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
