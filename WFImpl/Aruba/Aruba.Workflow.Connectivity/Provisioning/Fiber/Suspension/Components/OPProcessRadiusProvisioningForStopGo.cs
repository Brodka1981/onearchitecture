using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using Radius = Aruba.Interfaces.Connectivity.Radius;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessRadiusProvisioningForStopGo : OperationBase<DTO.RadiusProvisioningStopGoParameter, ReadModel.RadiusProvisioningStopGoResult, NullWorkflowOperationValidator<DTO.RadiusProvisioningStopGoParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private Radius.ApiClient radiusApiClient;
        private NotificationHelper notificationHelper;

        public OPProcessRadiusProvisioningForStopGo(DTO.RadiusProvisioningStopGoParameter parameter) : base(parameter) { }

        public override void Run()
        {
            radiusApiClient = new Radius.ApiClient();

            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(custReadModelInterface);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            List<ReadModel.StopGoItemToProcessOnRadius> stopGoToProcess = deliveryReadModelInterface.GetStopGoToProcessOnRadius();

            foreach (ReadModel.StopGoItemToProcessOnRadius stopGo in stopGoToProcess)
            {
                if (Parameter != null &&
                    Parameter.ForceOnlyReactivationStopGoId > 0 &&
                    stopGo.StopGoId != Parameter.ForceOnlyReactivationStopGoId)
                {
                    continue;
                }

                string radiusProfileToSet;

                var provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
                try
                {
                    provisioningLock.Set(stopGo.ServiceId);
                    radiusProfileToSet = GetRadiusProfile(stopGo);
                }
                catch
                {
                    provisioningLock.Release();
                    continue; // try next time
                }

                //chiamata a Radius
                Radius.ApiResult result;
                try
                {
                    result = radiusApiClient.UpdateUserGroup(stopGo.OFServiceId, radiusProfileToSet);
                }
                finally
                {
                    provisioningLock.Release();
                }

                //creo una transazione
                deliveryReadModelInterface.BeginTransaction();
                SaveProvisioningResult(stopGo.StopGoId, stopGo.RadiusOperation, new ProvisioningOperation() { Result = result });

                try
                {
                    //committo
                    deliveryReadModelInterface.CommitTransaction();
                }
                catch
                {
                    //rollback se qualcosa va male
                    deliveryReadModelInterface.RollbackTransaction();
                }
                finally
                {
                    var fiberServiceEventType = stopGo.RadiusOperation == ReadModel.Enums.StopGoRadiusOperation.ToActivate ?
                                                                            FiberServiceEventType.StopGoFinished :
                                                                            FiberServiceEventType.StopGoActivation;

                    if (stopGo.CancellationDate == null)
                    {
                        SendNotification(fiberServiceEventType, stopGo.ServiceId, stopGo.EndDate);
                    }
                }
            }
        }

        private string GetRadiusProfile(ReadModel.StopGoItemToProcessOnRadius stopGo)
        {
            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(stopGo.ServiceId);

            return service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.Suspended
                ? OpenFiberProvisioningConstants.SuspendedServiceRadiusProfile
                : stopGo.RadiusProfileCode;
        }

        private void SendNotification(DTO.Enums.FiberServiceEventType fiberServiceEventType, int serviceId, DateTime? endDate)
        {
            try
            {
                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
                notificationHelper.SendCustomerNotification(service, null, BuildSmsNotifications(fiberServiceEventType, service, endDate));
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONFAILURE, ex);
            }
        }

        private FiberCustomerNotification BuildSmsNotifications(DTO.Enums.FiberServiceEventType eventType, ReadModel.FiberService service, DateTime? endDate)
        {
            switch (eventType)
            {
                case DTO.Enums.FiberServiceEventType.StopGoActivation:
                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.StopGoActivationSms,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("DATA_FINE_PAUSA", endDate.Value.ToLocalTime().ToString("dd/MM/yyyy")),
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                        },
                        SendEmailToCustomer = false,
                        SendSmsToCustomer = true,
                        SendOnce = true,
                        ContextCode = $"EventId_{Guid.NewGuid()}"
                    };
                case DTO.Enums.FiberServiceEventType.StopGoFinished:
                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.StopGoFinished,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                        },
                        SendEmailToCustomer = false,
                        SendSmsToCustomer = true,
                        SendOnce = true,
                        ContextCode = $"EventId_{Guid.NewGuid()}"
                    };
                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED);
            }
        }

        private void SaveProvisioningResult(int stopGoId, ReadModel.Enums.StopGoRadiusOperation operation, ProvisioningOperation provisioningOperation)
        {
            try
            {

                //caso in cui la sospensione/riattivazione sono andati a buon fine
                DTO.Enums.FiberServiceEventType radiusResponse = operation == ReadModel.Enums.StopGoRadiusOperation.ToActivate ? DTO.Enums.FiberServiceEventType.LineResumed : DTO.Enums.FiberServiceEventType.LineSuspended;
                //casi in cui qualcosa è andato storto
                if (!provisioningOperation.IsSuccess && operation == ReadModel.Enums.StopGoRadiusOperation.ToActivate)
                {
                    radiusResponse = DTO.Enums.FiberServiceEventType.LineResumeFailed;
                }

                if (!provisioningOperation.IsSuccess && operation == ReadModel.Enums.StopGoRadiusOperation.ToDeactivate)
                {
                    radiusResponse = DTO.Enums.FiberServiceEventType.LineSuspensionFailed;
                }

                deliveryReadModelInterface.UpdateStopGoWithRadiusResponse(stopGoId, (int)radiusResponse);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }
        }

        public override void Reverse()
        {
        }
    }

    class ProvisioningOperation
    {
        public Radius.ApiResult Result { get; set; }

        public void EnsureSuccess() => Result.EnsureSuccess();

        public bool IsSuccess => Result.IsSuccess;

        public ReadModel.FiberProvisioningOperationResult ToResult() => new ReadModel.FiberProvisioningOperationResult
        {
            IsProvisioningSuccess = Result.IsSuccess,
            ProvisioningResultCode = Result != null && !Result.IsSuccess ? $"HTTP{(int)Result.ResponseStatus}" : null,
            ProvisioningResultMessage = Result != null && !Result.IsSuccess ? $"HTTP{(int)Result.ResponseStatus} - {Result.ResponseStatus}" : null
        };
    }
}
