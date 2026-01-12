using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPSetCustomerDocumentMISEStatus : OperationBase<DTO.SetCustomerDocumentMISEStatus, bool, NullWorkflowOperationValidator<DTO.SetCustomerDocumentMISEStatus>>
    {
        private static readonly DTO.Enums.CustomerDocumentMISEStatus[] MISEStatusesToSendNotification =
        {
            DTO.Enums.CustomerDocumentMISEStatus.DocumentsUploaded,
            DTO.Enums.CustomerDocumentMISEStatus.Rejected
        };

        private static readonly DTO.Enums.CustomerDocumentMISEStatus[] MISEStatusesToEnqueueInitialFinalization =
        {
            DTO.Enums.CustomerDocumentMISEStatus.WaitingForLastDocuments,
            DTO.Enums.CustomerDocumentMISEStatus.ProcessCompleted
        };

        public OPSetCustomerDocumentMISEStatus(DTO.SetCustomerDocumentMISEStatus parameter) : base(parameter)
        {
        }

        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }

        public override void Run()
        {
            DELIVERY_ModelInterface modelInterface = new DELIVERY_ModelInterface(UserContext);
            DateTime processindDateTime = DateTime.UtcNow;
            try
            {
                modelInterface.BeginTransaction();

                modelInterface.UpdateCustomerDocumentMISEStatus(Parameter.CustomerDocumentId, Parameter.MISEStatus, Parameter.OperatorName, processindDateTime);                

                if (Parameter.SendNotification && MISEStatusesToSendNotification.Contains(Parameter.MISEStatus))
                {
                    SendCustomerNotification();
                }

                modelInterface.CommitTransaction();
                Result = true;

                if (Parameter.SendNotification && MISEStatusesToEnqueueInitialFinalization.Contains(Parameter.MISEStatus))
                {
                    EnqueueInitialMiseFinalization();
                }
            }
            catch (WorkflowOperationException)
            {
                modelInterface.RollbackTransaction();
                throw;
            }
            catch (Exception e)
            {
                modelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_UPDATE_MISE_STATUS_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }

        private void SendCustomerNotification() {
            var document = new DTO.FiberDocumentStatusChangeCustomerNotification()
            {
                CustomerDocumentId = Parameter.CustomerDocumentId,
                MISEStatus = Parameter.MISEStatus
            };

            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberDocumentStatusChangeToCustomer", document);
        }

        private void EnqueueInitialMiseFinalization()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFProcessFiberMiseFinalizations", new DTO.ProcessFiberMiseFinalizationsParameter
            {
                CustomerDocumentId = Parameter.CustomerDocumentId
            });
        }
    }
}