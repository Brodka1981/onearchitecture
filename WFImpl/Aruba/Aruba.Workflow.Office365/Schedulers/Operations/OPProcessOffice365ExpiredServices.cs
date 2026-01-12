using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Provisioning;
using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Office365.Schedulers
{
    /// <summary>
    /// OPProcessOffice365ExpiredServices: wf/op che sospende le sottoscrizioni in caso di licenze attive o previste per la sospensione 
    /// </summary>
    public class OPProcessOffice365ExpiredServices : OperationBase<ProcessOffice365OrdersRequest, ProcessOffice365OrdersResult, NullWorkflowOperationValidator<ProcessOffice365OrdersRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private static readonly DTO.Enums.ClassOfService[] classOfService = new[] {
            DTO.Enums.ClassOfService.Office365,
            DTO.Enums.ClassOfService.Office365_Business,
            DTO.Enums.ClassOfService.Office365_Business_Premium,
            DTO.Enums.ClassOfService.Office365_Online_Essentials
        };

        private readonly TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface technoSrvReadModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        public OPProcessOffice365ExpiredServices(ProcessOffice365OrdersRequest parameter)
            : base(parameter)
        {
            this.technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            this.technoSrvReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            this.deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            this.deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ProcessOffice365OrdersResult();
            int processCounter = 0;

            using (var office365ProvisioningHelper = new Office365ProvisioningHelper(this.UserContext, this.ClientIP))
            {
                var serviceStatusIds = (int)ServiceStatuses.Active;
                var expirationEndDate = DateTime.UtcNow.AddDays(-1).Date;
                var expirationStartDate = expirationEndDate.AddDays(-30);

                var expiredServices = deliveryReadModelInterface.GetOffice365ServiceByServiceStatusIDsByExpiresOnUtc(serviceStatusIds.ToString(), expirationStartDate, expirationEndDate)
                    .Take(Parameter.NumberOfElements);

                foreach (var serviceOrderToProcess in expiredServices)
                {
                    var processingResult = new ProcessOffice365OrderResult();
                    ReadModel.DeliveryServiceOrder order = null;

                    Result.Results.Add(processingResult);

                    using (var scope = new SingleOperationMemoryTraceScope())
                    {
                        try
                        {
                            processCounter++;

                            processingResult.ServiceId = serviceOrderToProcess.ServiceID;

                            var orders = technoCommReadModelInterface.GetDeliveryServiceOrder(serviceOrderToProcess.ServiceID, "ArubaDelivery.Office365Services", serviceOrderToProcess.OrderID);
                            order = orders.Where(p => p.Id == serviceOrderToProcess.OrderID.Value).FirstOrDefault();

                            if (order == null)
                            {
                                var orderNotFoundMsg = "Service Order {1} not found.".FormatEx(serviceOrderToProcess.OrderID);

                                Trace.TraceWarning(orderNotFoundMsg);

                                processingResult.Status = Office365OrderProcessingStatus.Failed;
                                processingResult.ErrorMessage = orderNotFoundMsg;

                                continue;
                            }

                            processingResult.RegistryCustomerId = order.RegistryCustomerId;

                            var skipServiceSuspension = orders
                                .Where(p => !p.IsCanceled && p.Lines.Any(x => x.ServiceEndsOn > DateTime.Now))
                                .Any(p => p.Lines.Any(x => x.IsPaid));

                            if (skipServiceSuspension)
                            {
                                string errMsg = "Service renewed";
                                Trace.WriteLine(errMsg);

                                // do not process unpaid services           
                                processingResult.Status = Office365OrderProcessingStatus.Skipped;
                                processingResult.ErrorMessage = errMsg;

                                continue;
                            }

                            Trace.WriteLine("Processing Service {1}, Order {2} for Customer {3}...".FormatEx(
                                serviceOrderToProcess.ServiceID,
                                serviceOrderToProcess.OrderID,
                                order.RegistryCustomerId));

                            deliveryModelInterface.BeginTransaction();
                            Trace.WriteLine("BEGIN TRANSACTION issued to ArubaDelivery DB");

                            technoSrvReadModelInterface.BeginTransaction();
                            Trace.WriteLine("BEGIN TRANSACTION issued to Technorail DB");
                            //chiamata process-order per la sospensione della sottoscrizione 
                            processingResult = ProcessOrder(serviceOrderToProcess, order, office365ProvisioningHelper, processingResult);

                            technoSrvReadModelInterface.CommitTransaction();
                            Trace.WriteLine("COMMIT TRANSACTION issued to Technorail DB");

                            deliveryModelInterface.CommitTransaction();
                            Trace.WriteLine("COMMIT TRANSACTION issued to ArubaDelivery DB");

                            // send notifications after commit
                            SendNotifications(processingResult);

                            Trace.WriteLine("Service {1}, Order {2} for Customer {3} processed with Status {4}.".FormatEx(
                                serviceOrderToProcess.ServiceID,
                                serviceOrderToProcess.OrderID,
                                order.RegistryCustomerId,
                                processingResult.Status));
                        }
                        catch (Exception ex)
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

                            string errMsg;
                            var workflowEx = ex as WorkflowOperationException;
                            if (workflowEx != null)
                            {
                                errMsg = workflowEx.GetDescription();
                            }
                            else
                            {
                                errMsg = "Unable to process Service {0}, Order {1} for Customer {2}: Error{3}".FormatEx(
                                        serviceOrderToProcess.ServiceID,
                                        serviceOrderToProcess.OrderID,
                                        order.RegistryCustomerId,
                                        ex);
                            }
                            Trace.TraceError(errMsg);

                            processingResult.Status = Office365OrderProcessingStatus.Failed;
                            processingResult.ErrorMessage = errMsg;
                            processingResult.ErrorCode = -1;
                        }

                        processingResult.Trace = scope.ToString();
                    }
                }
            }

            Result = PrepareProcessingResult(Result);
        }

        private void SendNotifications(ProcessOffice365OrderResult processingResult)
        {
            // send notifications after commit
            foreach (var notification in processingResult.NotificationsToBeSent)
            {
                switch (notification.Type)
                {
                    case Office365Notification.NotificationType.SERVICE_SUSPENDED:
                        base.ExecuteWorkflowAsync("Aruba.Workflow.Office365",
                               "Aruba.Workflow.Office365.Schedulers.WFSendSuspendedOffice365Email",
                               new SendSuspendedOffice365EmailInfo()
                               {
                                   ServiceID = processingResult.ServiceId,
                               });
                        break;
                }
            }
        }

        private ProcessOffice365OrderResult ProcessOrder(GetOffice365ServiceByServiceIDResult service, DeliveryServiceOrder order, Office365ProvisioningHelper office365ProvisioningHelper, ProcessOffice365OrderResult processingResult)
        {
            processingResult.InitialServiceStatusId = service.ServiceStatusID;

            switch (service.ServiceStatusID)
            {
                case (int)ServiceStatuses.Active:
                case (int)ServiceStatuses.Suspending:
                    {
                        //chiamata metodo helper suspend-subscription 
                        office365ProvisioningHelper.SuspendSusbscription(service.PartnerCenterCustomerId, service.SubscriptionId);

                        deliveryModelInterface.ChangeOffice365Status(service.ServiceID, (int)ServiceStatuses.Suspended, null, null, null, null, null, null, DateTime.UtcNow, null);
                        
                        processingResult.NotificationsToBeSent.Add(new Office365Notification()
                        {
                            Type = Office365Notification.NotificationType.SERVICE_SUSPENDED,
                        });

                        processingResult.Status = Office365OrderProcessingStatus.Succeeded;
                        processingResult.ResultingServiceStatusId = (int)ServiceStatuses.Suspended;
                    }
                    break;

                case (int)ServiceStatuses.Suspended:
                    {
                        processingResult.Status = Office365OrderProcessingStatus.AlreadyProcessed;
                        processingResult.ResultingServiceStatusId = (int)ServiceStatuses.Suspended;
                    }
                    break;

                default:

                    break;
            }

            return processingResult;
        }

        private static ProcessOffice365OrdersResult PrepareProcessingResult(ProcessOffice365OrdersResult response)
        {
            var results = response.Results;
            var totalRecordsProcessed = results.Count();
            var totalSucceededProcs = results.Count(r => r.Status == Office365OrderProcessingStatus.Succeeded);
            var totalAlreadyProcessed = results.Count(r => r.Status == Office365OrderProcessingStatus.AlreadyProcessed);
            var failedProcs = results.Where(r => r.Status == Office365OrderProcessingStatus.Failed).ToList();
            var totalFailedProcs = failedProcs.Count;
            var totalSkippedProcs = results.Count(r => r.Status == Office365OrderProcessingStatus.Skipped);

            var procResultMsg = "{0} total service orders processed, {1} already processed, {2} succeeded, {3} failed, {4} skipped."
                .FormatEx(totalRecordsProcessed,
                          totalAlreadyProcessed,
                          totalSucceededProcs,
                          totalFailedProcs,
                          totalSkippedProcs);
            Trace.WriteLine(procResultMsg);

            if (totalFailedProcs > 0)
            {
                var failedProcsLog = failedProcs.Aggregate(
                        new StringBuilder().AppendLine(),
                        (sb, r) =>
                        {
                            sb.AppendLine("Service: " + r.ServiceId);
                            sb.AppendLine("Order: " + r.OrderId);
                            sb.AppendLine("Error Code: " + r.ErrorCode.GetValueOrDefault(0));
                            sb.AppendLine("Error: " + (r.ErrorMessage ?? "An unexpected error occurred. No additional information."));
                            sb.AppendLine();
                            return sb;
                        }).AppendLine().ToString();

                throw new WorkflowOperationException(
                    MessageCodesOffice365.ERR_OFFICE365_PROCESS_ORDER_FAILED,
                    "The following Service Orders were not provisioned: {0}\n{1}".FormatEx(
                        failedProcsLog,
                        procResultMsg));
            }

            // remove skipped items from resultset
            response.Results = results.Where(x => x.Status != Office365OrderProcessingStatus.Skipped).ToList();
            response.TotalRecordsProcessed = totalRecordsProcessed;
            response.TotalAlreadyProcessed = totalAlreadyProcessed;
            response.TotalSkipped = totalSkippedProcs;
            response.TotalSucceeded = totalSucceededProcs;
            return response;
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
