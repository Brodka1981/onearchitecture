using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Globalization;
using System.Text;
using ACS = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO;
using RadiusLog = Aruba.Interfaces.Connectivity.RadiusLog;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPPerformFiberPostDeliveryCheck : OperationBase<DTO.PerformFiberPostDeliveryCheckRequest, ReadModel.PerformFiberPostDeliveryCheckResult, NullWorkflowOperationValidator<DTO.PerformFiberPostDeliveryCheckRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPPerformFiberPostDeliveryCheck(DTO.PerformFiberPostDeliveryCheckRequest parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private FiberAcsProvisioningHelper acsProvisioningHelper;
        private FiberRadiusLogProvisioningHelper radiusLogProvisioningHelper;
        private JiraNotificationHelper jiraIssueHelper;

        private ACS.ApiClient acsApiClient = new ACS.ApiClient();
        private RadiusLog.ApiClient radiusLogApiClient = new RadiusLog.ApiClient();

        private DateTime processingDateUtc;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            acsProvisioningHelper = new FiberAcsProvisioningHelper(deliveryReadModelInterface, deliveryModelInterface);
            radiusLogProvisioningHelper = new FiberRadiusLogProvisioningHelper(deliveryReadModelInterface, deliveryModelInterface);
            jiraIssueHelper = new JiraNotificationHelper();

            processingDateUtc = DateTime.UtcNow;

            Result = new ReadModel.PerformFiberPostDeliveryCheckResult();

            int serviceId = Parameter.ServiceId;

            try
            {
                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
                ReadModel.FiberServiceWorkOrder activationWorkOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(serviceId, DTO.Enums.FiberServiceWorkOrderType.Activation);

                CheckServiceStatuses(service, activationWorkOrder.WorkOrderId);

                CheckResult checkResult = GetCheckResult(Result);
                if (checkResult != CheckResult.Green)
                {
                    CreateJiraIssue(service, activationWorkOrder.OrderCodeOLO, checkResult);
                }

                if (checkResult != CheckResult.Red)
                {
                    NotifyCustomer(activationWorkOrder.ServiceId.Value);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE, ex);
            }
        }

        private void CheckServiceStatuses(ReadModel.FiberService service, int workOrderId)
        {
            FiberAcsCheckServiceStatus acsCheckServiceStatus = null;
            FiberRadiusCheckServiceStatus radiusCheckServiceStatus = null;

            if (service.RouterDeliveryStatus == ReadModel.Enums.FiberServiceAdditionalDeliveryStatus.DeviceDeliveredInstalled)
            {
                acsCheckServiceStatus = AcsCheckServiceStatus(service.OFServiceId, workOrderId);

                Result.IsAcsChecked = true;
                if (acsCheckServiceStatus.IsSuccess == true)
                {
                    Result.IsAcsOk = true;
                    Result.IsRadiusOk = true;
                }
                else
                {
                    radiusCheckServiceStatus = RadiusCheckServiceStatus(service.OFServiceId, workOrderId);

                    Result.IsRadiusChecked = true;
                    if (radiusCheckServiceStatus.IsSuccess == true)
                    {
                        Result.IsRadiusOk = true;
                    }
                }
            }
            else
            {
                radiusCheckServiceStatus = RadiusCheckServiceStatus(service.OFServiceId, workOrderId);

                Result.IsRadiusChecked = true;
                if (radiusCheckServiceStatus.IsSuccess == true)
                {
                    Result.IsAcsOk = true;
                    Result.IsRadiusOk = true;
                }
            }

            StoreOperations(acsCheckServiceStatus, radiusCheckServiceStatus);
        }

        private FiberAcsCheckServiceStatus AcsCheckServiceStatus(string ofServiceId, int workOrderId)
        {
            MessageCode checkingErrorCode = null;
            Exception checkingException = null;

            ACS.ApiResult<ACS.ServiceStatusResult> acsServiceStatus = null;
            try
            {
                acsServiceStatus = acsApiClient.CheckServiceStatus(ofServiceId);
            }
            catch (WorkflowOperationException ex)
            {
                checkingErrorCode = ex.MessageCode;
                checkingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                checkingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERDELIVERYCHECK_CHECKINGOPERATIONFAILURE;
                checkingException = ex;
            }

            return new FiberAcsCheckServiceStatus
            {
                IsSuccess = acsServiceStatus?.ResultData?.IsDevicePresent,
                Operation = new FiberAcsProvisioningOperation
                {
                    WorkOrderId = workOrderId,
                    IsAutomaticExecution = true,
                    IsEffective = true,
                    ProvisioningDateUtc = processingDateUtc,
                    ProvisioningResult = acsServiceStatus,
                    ProvisioningRequest = ParentWorkflow.Message,
                    ProvisioningErrorCode = checkingErrorCode,
                    ProvisioningException = checkingException,
                    SuccessEventType = (acsServiceStatus?.ResultData?.IsDevicePresent ?? false) ? DTO.Enums.FiberServiceEventType.AcsConfigurationChecked : DTO.Enums.FiberServiceEventType.AcsConfigurationCheckFailed,
                    FailureEventType = DTO.Enums.FiberServiceEventType.AcsConfigurationCheckFailed
                }
            };
        }

        private FiberRadiusCheckServiceStatus RadiusCheckServiceStatus(string ofServiceId, int workOrderId)
        {
            MessageCode checkingErrorCode = null;
            Exception checkingException = null;

            RadiusLog.ApiResult<bool?> radiusServiceStatus = null;
            try
            {
                radiusServiceStatus = radiusLogApiClient.CheckServiceStatus(ofServiceId);
            }
            catch (WorkflowOperationException ex)
            {
                checkingErrorCode = ex.MessageCode;
                checkingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                checkingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERDELIVERYCHECK_CHECKINGOPERATIONFAILURE;
                checkingException = ex;
            }

            return new FiberRadiusCheckServiceStatus
            {
                IsSuccess = radiusServiceStatus?.ResultData,
                Operation = new FiberRadiusLogProvisioningOperation
                {
                    WorkOrderId = workOrderId,
                    IsAutomaticExecution = true,
                    IsEffective = true,
                    ProvisioningDateUtc = processingDateUtc,
                    ProvisioningResult = radiusServiceStatus,
                    ProvisioningRequest = ParentWorkflow.Message,
                    ProvisioningErrorCode = checkingErrorCode,
                    ProvisioningException = checkingException,
                    SuccessEventType = (radiusServiceStatus?.ResultData ?? false) ? DTO.Enums.FiberServiceEventType.RadiusUserChecked : DTO.Enums.FiberServiceEventType.RadiusUserCheckFailed,
                    FailureEventType = DTO.Enums.FiberServiceEventType.RadiusUserCheckFailed
                }
            };
        }

        private void StoreOperations(FiberAcsCheckServiceStatus acsCheckServiceStatus, FiberRadiusCheckServiceStatus radiusCheckServiceStatus)
        {
            if (acsCheckServiceStatus != null && acsCheckServiceStatus.Operation != null)
            {
                acsProvisioningHelper.StoreOperation(acsCheckServiceStatus.Operation);
            }

            if (radiusCheckServiceStatus != null && radiusCheckServiceStatus.Operation != null)
            {
                radiusLogProvisioningHelper.StoreOperation(radiusCheckServiceStatus.Operation);
            }
        }

        private CheckResult GetCheckResult(ReadModel.PerformFiberPostDeliveryCheckResult deliveryCheckResult)
        {
            if (deliveryCheckResult.IsAcsOk && deliveryCheckResult.IsRadiusOk)
            {
                return CheckResult.Green;
            }
            else if (deliveryCheckResult.IsAcsChecked && deliveryCheckResult.IsRadiusChecked && deliveryCheckResult.IsRadiusOk)
            {
                return CheckResult.Yellow;
            }
            else
            {
                return CheckResult.Red;
            }
        }

        private void CreateJiraIssue(ReadModel.FiberService service, string orderCodeOLO, CheckResult checkResult)
        {
            var body = new JiraIssueData
            {
                Description = GetDescription(orderCodeOLO, service.OFResourceId, checkResult),
                Label = "CONTROLLO_LINEA_POST_ESPLETATO_KO",
                ExternalReferenceId = service.ServiceID.ToString(),
                Summary = $"{orderCodeOLO} - Verifica linea post attivazione fallita"
            };

            jiraIssueHelper
                .SetContext(service.FiberServiceOrderCustomerTypeId)
                .CreateIssue(body);
        }

        private void NotifyCustomer(int serviceId)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFSendFiberActivationEmail", new DTO.SendFiberActivationEmailRequest
            {
                ServiceId = serviceId
            });
        }

        private string GetDescription(string orderCodeOLO, string ofResourceId, CheckResult checkResult)
        {
            var descriptionBuilder = new StringBuilder();

            descriptionBuilder.AppendLine("E' stato eseguito un controllo post attivazione per cui è necessario un controllo manuale")
                .Append("* Work Order: ")
                .AppendLine(orderCodeOLO)
                .Append("* Id risorsa: ")
                .AppendLine(ofResourceId)
                .Append("* Esito della verifica: ")
                .AppendLine(checkResult.ToString())
                .Append("* Data della verifica: ")
                .AppendLine(DateTime.Now.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));

            return descriptionBuilder.ToString();
        }

        public override void Reverse()
        {
        }

        enum CheckResult
        {
            Green,
            Yellow,
            Red
        }
    }

    class FiberAcsCheckServiceStatus
    {
        public bool? IsSuccess { get; set; }
        public FiberAcsProvisioningOperation Operation { get; set; }
    }

    class FiberRadiusCheckServiceStatus
    {
        public bool? IsSuccess { get; set; }
        public FiberRadiusLogProvisioningOperation Operation { get; set; }
    }
}