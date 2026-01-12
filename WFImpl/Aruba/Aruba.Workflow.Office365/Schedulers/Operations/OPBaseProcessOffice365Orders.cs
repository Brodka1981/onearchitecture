using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Provisioning;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Office365.Schedulers
{
    internal abstract class OPBaseProcessOffice365Orders: OperationBase<ProcessOffice365OrdersRequest, ProcessOffice365OrderResult, NullWorkflowOperationValidator<ProcessOffice365OrdersRequest>>
    {
        protected readonly TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        protected readonly TECHNO_SERV_ReadModelInterface technoSrvReadModelInterface;
        protected readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        protected readonly DELIVERY_ModelInterface deliveryModelInterface;
        protected readonly REDIRECT_ModelInterface redirectModelInterface;
        protected readonly LEGL_ReadModelInterface leglReadModelInterface;

        public OPBaseProcessOffice365Orders(ProcessOffice365OrdersRequest parameter)
            : base(parameter)
        {
            this.technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            this.technoSrvReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            this.deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            this.deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            this.redirectModelInterface = new REDIRECT_ModelInterface(UserContext);
            this.leglReadModelInterface = new LEGL_ReadModelInterface(UserContext);
        }

        protected string GetProcessingErrorMessage(ProcessOffice365OrderResult processingResult, Exception ex)
        {
            return "Unable to process Service {0}, Order {1} for Customer {2}: Error{3}".FormatEx(
                                                processingResult.ServiceId,
                                                processingResult.OrderId,
                                                processingResult.RegistryCustomerId,
                                                ex);
        }

        protected void SetFailedStatus(ProcessOffice365OrderResult processingResult, string errorMessage)
        {
            try
            {
                deliveryModelInterface.ResetServiceOrderToProcess(
                                                processingResult.ServiceId,
                                                processingResult.OrderId,
                                                errorMessage);

                processingResult.Status = Office365OrderProcessingStatus.Failed;
                processingResult.ErrorMessage = errorMessage;
                processingResult.ErrorCode = -1;
            }
            catch (Exception ex)
            {
                var error = string.Format("SetFailedStatus error [processingResult:({0}), errorMessage:{1}]", processingResult, errorMessage);
                throw new Exception(error, ex);
            }
        }

        protected bool ValidateOrderData(ProcessOffice365OrderResult processingResult, ReadModel.ServiceOrderToProcess serviceOrderToProcess, DeliveryServiceOrder order, GetOffice365ServiceByServiceIDResult service)
        {
            var result = true;
            if (order.IsCanceled)
            {
                string errMsg = string.Format("Trovato ordine {0} annullato. Aggiornamento stato servizio", serviceOrderToProcess.OrderId);
                Trace.WriteLine(errMsg);

                deliveryModelInterface.InsertServiceNote(serviceOrderToProcess.ServiceId, errMsg, UserContext.UserName);
                deliveryModelInterface.MarkServiceOrderAsProcessed(serviceOrderToProcess.ServiceId,
                    serviceOrderToProcess.OrderId);

                //change status to Deleted
                if (service.ServiceStatusID == (int)ServiceStatus.Created
                    || service.ServiceStatusID == (int)ServiceStatus.ToBeActivated
                    || service.ServiceStatusID == (int)ServiceStatus.Activating
                    || service.ServiceStatusID == (int)ServiceStatus.ActivatingError)
                {
                    deliveryModelInterface.ChangeOffice365Status(serviceOrderToProcess.ServiceId, (int)ServiceStatus.Deleted, null, null, null, null, null, null, null, null);
                }

                // do not process canceled orders
                processingResult.Status = Office365OrderProcessingStatus.Failed;
                processingResult.ErrorMessage = errMsg;

                result = false;
            }

            if (result && order.Lines.Any(x => !x.IsPaid))
            {
                var errMsg = string.Format("Ordine {0} non pagato", serviceOrderToProcess.OrderId);
                Trace.WriteLine(errMsg);

                deliveryModelInterface.ResetServiceOrderToProcess(
                    serviceOrderToProcess.ServiceId,
                    serviceOrderToProcess.OrderId);

                // do not process unpaid services           
                processingResult.Status = Office365OrderProcessingStatus.Skipped;
                processingResult.ErrorMessage = errMsg;

                result = false;
            }

            if (result && order.Lines.All(x => x.IsProcessed))
            {
                // process already processed services
                var errMsg = string.Format("Ordine {0} già processato. Aggiornamento servizio.", serviceOrderToProcess.OrderId);

                deliveryModelInterface.InsertServiceNote(serviceOrderToProcess.ServiceId, errMsg, UserContext.UserName);
                Trace.WriteLine(errMsg);
            }

            return result;
        }

        protected void HandleProcessOrderResult(ProcessOffice365OrderResult processingResult, ReadModel.ServiceOrderToProcess serviceOrderToProcess)
        {
            switch (processingResult.Status)
            {
                case Office365OrderProcessingStatus.Activating:
                case Office365OrderProcessingStatus.InApproval:
                    deliveryModelInterface.ResetServiceOrderToProcess(serviceOrderToProcess.ServiceId, serviceOrderToProcess.OrderId);
                    break;
                case Office365OrderProcessingStatus.Skipped:
                    deliveryModelInterface.ResetServiceOrderToProcess(serviceOrderToProcess.ServiceId, serviceOrderToProcess.OrderId);
                    break;

                case Office365OrderProcessingStatus.Failed:
                    throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365_PROCESS_ORDER_FAILED,
                        processingResult.ErrorMessage);

                case Office365OrderProcessingStatus.Succeeded:
                case Office365OrderProcessingStatus.AlreadyProcessed:
                    deliveryModelInterface.MarkServiceOrderAsProcessed(serviceOrderToProcess.ServiceId, serviceOrderToProcess.OrderId);
                    break;

                default:
                    throw new NotSupportedException("Status not supported:" + processingResult.Status);
            }
        }

        protected void SendNotifications(ProcessOffice365OrderResult processingResult)
        {
            var officeWfAssembly = "Aruba.Workflow.Office365";
            foreach (var notification in processingResult.NotificationsToBeSent)
            {
                switch (notification.Type)
                {
                    case Office365Notification.NotificationType.SERVICE_ACTIVATED:
                        {
                            base.ExecuteWorkflowAsync(officeWfAssembly,
                                "Aruba.Workflow.Office365.Schedulers.WFSendActivationOffice365Email",
                                new SendActivationOffice365EmailInfo()
                                {
                                    Username = notification.Username,
                                    Password = notification.Password,
                                    ServiceID = processingResult.ServiceId,
                                });
                            break;
                        }
                    case Office365Notification.NotificationType.SERVICE_REACTIVATED:
                        {
                            base.ExecuteWorkflowAsync(officeWfAssembly,
                               "Aruba.Workflow.Office365.Schedulers.WFSendReactivatedOffice365Email",
                               new SendReactivatedOffice365EmailInfo()
                               {
                                   ServiceID = processingResult.ServiceId,
                                   OrderID = processingResult.OrderId,
                               });
                            break;
                        }
                    case Office365Notification.NotificationType.SERVICE_UPGRADED:
                        {
                            base.ExecuteWorkflowAsync(officeWfAssembly,
                                "Aruba.Workflow.Office365.Schedulers.WFSendUpgradedOffice365Email",
                                new SendUpgradedOffice365EmailInfo()
                                {
                                    ServiceID = processingResult.ServiceId,
                                    OrderID = processingResult.OrderId,
                                });
                            break;
                        }
                    case Office365Notification.NotificationType.SERVICE_DNS_CONFIGURATION:
                        {
                            base.ExecuteWorkflowAsync(officeWfAssembly,
                                "Aruba.Workflow.Office365.Schedulers.WFSendDnsConfigurationOffice365Email",
                                new SendDnsConfigurationOffice365Email()
                                {
                                    ServiceID = processingResult.ServiceId,
                                });
                            break;
                        }
                    case Office365Notification.NotificationType.SERVICE_ACTIVATING_ERROR:
                        {
                            base.ExecuteWorkflowAsync(officeWfAssembly,
                                "Aruba.Workflow.Office365.Schedulers.WFSendActivatingErrorOffice365Email",
                                new SendActivatingErrorOffice365Email()
                                {
                                    ServiceID = processingResult.ServiceId,
                                });
                            break;
                        }
                    case Office365Notification.NotificationType.SERVICE_PASSWORD_AND_PERMISSIONS:
                        {
                            base.ExecuteWorkflowAsync(officeWfAssembly,
                                "Aruba.Workflow.Office365.Schedulers.WFSendAuthorizationOffice365Email",
                                new SendAuthorizationOffice365EmailInfo() 
                                {
                                    Username = notification.Username,
                                    Password = notification.Password,
                                    ServiceID = processingResult.ServiceId
                                });
                            break;
                        }
                }
            }
        }

        protected void CheckAndTryConfirmCustomerAcceptance(GetOffice365ServiceByServiceIDResult service, Office365ProvisioningHelper office365ProvisioningHelper, Interfaces.Office365.Models.ProvisioningData provisioningData)
        {
            // check acceptance
            if (service != null && service.LoginID.HasValue)
            {
                var contractMsCustomerCode = ConfigurationManager.AppSettings.Get("OfficeMSCUST_ContractCode");
                var justSignedContracts = leglReadModelInterface.GetLegalContractSignaturesByIdLogin(service.LoginID.Value);
                if (justSignedContracts != null && justSignedContracts.Any(c => c.ContractCode == contractMsCustomerCode))
                {
                    office365ProvisioningHelper.TryConfirmCustomerAcceptance(provisioningData);
                }
            }
        }

        protected void CommitTransaction()
        {
            technoSrvReadModelInterface.CommitTransaction();
            Trace.WriteLine("COMMIT TRANSACTION issued to Technorail DB");

            deliveryModelInterface.CommitTransaction();
            Trace.WriteLine("COMMIT TRANSACTION issued to ArubaDelivery DB");

            redirectModelInterface.CommitTransaction();
            Trace.WriteLine("COMMIT TRANSACTION issued to Redirect DB");
        }

        protected void BeginTransaction()
        {
            deliveryModelInterface.BeginTransaction();
            Trace.WriteLine("BEGIN TRANSACTION issued to ArubaDelivery DB");

            technoSrvReadModelInterface.BeginTransaction();
            Trace.WriteLine("BEGIN TRANSACTION issued to Technorail DB");

            redirectModelInterface.BeginTransaction(System.Data.IsolationLevel.ReadUncommitted);
            Trace.WriteLine("BEGIN TRANSACTION issued to Redirect DB");
        }

        protected void SafeRollback()
        {
            try
            {
                technoSrvReadModelInterface.RollbackTransaction();
                Trace.WriteLine("ROLLBACK TRANSACTION issued to Technorail DB.");
            }
            catch (Exception rollbackEx)
            {
                Trace.TraceError("Unable to issue ROLLBACK TRANSACTION to Technorail DB: {0}".FormatEx(
                    rollbackEx.ToString()));
            }

            try
            {
                deliveryModelInterface.RollbackTransaction();
                Trace.WriteLine("ROLLBACK TRANSACTION issued to ArubaDelivery DB.");
            }
            catch (Exception rollbackEx)
            {
                Trace.TraceError("Unable to issue ROLLBACK TRANSACTION to ArubaDelivery DB: {0}".FormatEx(
                    rollbackEx.ToString()));
            }

            try
            {
                redirectModelInterface.RollbackTransaction();
                Trace.WriteLine("ROLLBACK TRANSACTION issued to Redirect DB.");
            }
            catch (Exception rollbackEx)
            {
                Trace.TraceError("Unable to issue ROLLBACK TRANSACTION to Redirect DB: {0}".FormatEx(
                    rollbackEx.ToString()));
            }
        }
    }
}
