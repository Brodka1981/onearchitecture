using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPSetCustomerDocumentStatus : OperationBase<DTO.SetCustomerDocumentStatus, bool, NullWorkflowOperationValidator<DTO.SetCustomerDocumentStatus>>
    {
        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }

        private static readonly DTO.Enums.CustomerDocumentMISEStatus[] MISEStatusesToEnqueueInitialFinalization =
        {
            DTO.Enums.CustomerDocumentMISEStatus.WaitingForLastDocuments,
            DTO.Enums.CustomerDocumentMISEStatus.ProcessCompleted
        };


        ReadModel.CustomerDocument customerDocument;
        DELIVERY_ModelInterface modelInterface;
        DELIVERY_ReadModelInterface readModelInterface;
        private static readonly string OperationServiceNote = ConfigurationManager.AppSettings.Get("CustomerDocument.SetCustomerDocumentStatus.NoteContent") ?? "OPSetCustomerDocumentStatus";

        public OPSetCustomerDocumentStatus(DTO.SetCustomerDocumentStatus parameter) : base(parameter)
        {
            modelInterface = new DELIVERY_ModelInterface(UserContext);
            readModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            bool canEnqueueMiseFinalization = Parameter.MISEStatus.HasValue && MISEStatusesToEnqueueInitialFinalization.Contains(Parameter.MISEStatus.Value);
            bool canSetMiseCode = Parameter.MISEStatus.HasValue && Parameter.MISEStatus.Value == DTO.Enums.CustomerDocumentMISEStatus.Approved;

            customerDocument = readModelInterface.GetCustomerDocumentById(Parameter.CustomerDocumentId);
            try
            {
                DateTime processingDateTimeOnUtc = DateTime.UtcNow;
                modelInterface.BeginTransaction();

                UpdateValidationStatus(processingDateTimeOnUtc);
                InitConservationStatus(processingDateTimeOnUtc);
                UpdateMiseStatus(processingDateTimeOnUtc);

                modelInterface.CommitTransaction();

                if (Parameter.SendNotification && !canEnqueueMiseFinalization)
                {
                    SendCustomerNotification();
                }

                Result = true;

                if (Parameter.SendNotification && canEnqueueMiseFinalization)
                {
                    EnqueueInitialMiseFinalization();
                }

                if(canSetMiseCode)
                {
                    var fiberService = readModelInterface.GetFiberServices(null, null, null, null, null, Parameter.CustomerDocumentId, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null)
                    .FirstOrDefault();

                    SetMiseCode(fiberService);
                    AddOperationServiceNote(fiberService.ServiceId);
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
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_POST_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }

        private void UpdateValidationStatus(DateTime modifiedDateTimeOnUtc)
        {
            modelInterface.UpdateCustomerDocumentStatus(Parameter.CustomerDocumentId, Parameter.ValidationStatus, Parameter.OperatorName, modifiedDateTimeOnUtc, Parameter.RejectionReasonDescription);
        }

        private void UpdateMiseStatus(DateTime modifiedDateTimeOnUtc)
        {
            if (Parameter.MISEStatus != null)
            {
                modelInterface.UpdateCustomerDocumentMISEStatus(Parameter.CustomerDocumentId, Parameter.MISEStatus.Value, Parameter.OperatorName, modifiedDateTimeOnUtc);
            }
            else if (Parameter.ValidationStatus == DTO.Enums.CustomerDocumentValidationStatus.Invalid && customerDocument.MISEStatus != null && customerDocument.MISEStatus == ReadModel.Enums.CustomerDocumentMISEStatus.ProcessingLastDocuments)
            {
                modelInterface.UpdateCustomerDocumentMISEStatus(Parameter.CustomerDocumentId, DTO.Enums.CustomerDocumentMISEStatus.WaitingForLastDocuments, Parameter.OperatorName, modifiedDateTimeOnUtc);
            }
        }

        private void InitConservationStatus(DateTime modifiedDateTimeOnUtc)
        {
            if (Parameter.ValidationStatus == DTO.Enums.CustomerDocumentValidationStatus.Valid && !IsConservationPostponedForFiberVoice())
            {
                modelInterface.SetCustomerDocumentConservation(Parameter.CustomerDocumentId, DTO.Enums.CustomerDocumentConservationStatus.Ready, null, null, Parameter.OperatorName, modifiedDateTimeOnUtc);
            }
        }

        private bool IsConservationPostponedForFiberVoice()
        {
            var fiberService = readModelInterface.GetFiberServices(serviceCustomerDocumentId: customerDocument.CustomerDocumentId)
                .FirstOrDefault();
            if (fiberService == null) // No fiber service linked to document
            {
                return false;
            }

            var voiceAdditionalService = readModelInterface.GetFiberServiceAdditionalServices(fiberService.ServiceId)
                .FirstOrDefault(v => v.AdditionalServiceType == ReadModel.Enums.FiberServiceAdditionalServiceType.Voice);
            if (voiceAdditionalService == null) // No voice
            {
                return false;
            }

            var voiceService = readModelInterface.GetFiberServiceVoice(fiberService.ServiceId);
            if (voiceService == null || voiceService.RequestedFrom == ReadModel.Enums.TypologyRequestedFrom.CustomerArea) // Casi 3, 4 (Request from CA or Voice included but not NumberPortability) see OPSaveOrderConnectivityFiber for details
            {
                return false;
            }

            if (!voiceAdditionalService.PendingWorkOrderId.HasValue) // Legacy or already Activated/Deactivated
            {
                if (voiceService.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.Active
                    || voiceService.VoiceServiceStatus == ReadModel.Enums.ServiceStatuses.Deactivated)
                {
                    return false;
                }

                if (voiceService.ProvisioningStatus == ReadModel.Enums.FiberServiceVoiceProvisioningStatus.ManualActivation)
                {
                    return false;
                }

                return true;
            }

            var voiceWorkOrder = readModelInterface.GetFiberServiceWorkOrder(voiceAdditionalService.PendingWorkOrderId.Value);
            if (voiceWorkOrder.Type != ReadModel.Enums.FiberServiceWorkOrderType.VoiceActivation) // Deactivation
            {
                return false;
            }

            var isUserCreated = readModelInterface.GetFiberServiceOperations(workOrderId: voiceWorkOrder.WorkOrderId,
                eventType: DTO.Enums.FiberServiceEventType.VoiceMNUserCreated).Operations.Any();
            if (isUserCreated) // User created automatically
            {
                return false;
            }

            if (!string.IsNullOrEmpty(voiceService.MessageNetUserId)) // User created manually
            {
                return false;
            }

            return true; // User not yet created, block conservation
        }

        private void SendCustomerNotification()
        {
            var document = new DTO.FiberDocumentStatusChangeCustomerNotification()
            {
                CustomerDocumentId = Parameter.CustomerDocumentId,
                RejectionReasonDescription = Parameter.RejectionReasonDescription,
                ValidationStatus = Parameter.ValidationStatus,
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

        private void AddOperationServiceNote(int serviceId)
        {
            try
            {
                modelInterface.InsertServiceNote(serviceId, OperationServiceNote, Parameter.OperatorName);
            }
            catch
            {
                // it's not a very important operation so do nothing
            }
        }

        private void SetMiseCode(ReadModel.FiberServiceBasicInfo fiberService)
        {
            if(fiberService != null)
            {
                ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFUpdateFiberServiceMiseVoucherInfo", new DTO.SetFiberServiceMiseVoucherInfoRequest
                {
                    Code = Parameter.BULCode,
                    Note = null,
                    OperatorName = Parameter.OperatorName,
                    RequestDate = (DateTime)Parameter.MISERequestDate,
                    ServiceId = fiberService.ServiceId,
                    SkipNote = true
                });
            }
        }
    }
}
