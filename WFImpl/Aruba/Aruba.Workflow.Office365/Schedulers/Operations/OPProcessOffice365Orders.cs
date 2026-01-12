using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Provisioning;
using System;
using System.Diagnostics;
using System.Text;

namespace Aruba.Workflow.Office365.Schedulers
{
    /// <summary>
    /// OPProcessOffice365Orders: wf/op che schedula i vari wf per attivare un primo acquisto, oppure per riattivare sottoscrizioni sospese, o per aggiornare il numero delle licenze 
    /// </summary>
    internal class OPProcessOffice365Orders : OPBaseProcessOffice365Orders
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private static readonly ClassOfService[] classOfService = new[] {
            ClassOfService.Office365,
            ClassOfService.Office365_Business,
            ClassOfService.Office365_Business_Premium,
            ClassOfService.Office365_Online_Essentials
        };

        public OPProcessOffice365Orders(ProcessOffice365OrdersRequest parameter)
            : base(parameter)
        {

        }

        public override void Run()
        {
            var traceHelper = new TraceHelper();

            using (var scope = new SingleOperationMemoryTraceScope())
            {
                var dequeueMax = 1;
                if (Parameter != null && Parameter.NumberOfElements > 0)
                {
                    dequeueMax = Parameter.NumberOfElements;
                }

                for (int i = 0; i < dequeueMax; i++)
                {
                    Business.ReadModel.ServiceOrderToProcess serviceOrderToProcess = null;

                    try
                    {
                        serviceOrderToProcess = deliveryReadModelInterface.GetAndLockServiceOrderToProcess(this.Parameter.NextDateTimeToProcessFrom, classOfService);

                        // No more results
                        if (serviceOrderToProcess == null) break;

                        var order = technoCommReadModelInterface.GetDeliveryServiceOrder(serviceOrderToProcess.OrderId);
                        if (order == null)
                        {
                            traceHelper.TraceWarning($"Service Order {serviceOrderToProcess.OrderId} not found");
                            continue;
                        }

                        //Get last service not yet preocessed among fulfilled orders
                        var service = deliveryReadModelInterface.GetOffice365ServiceByServiceID(serviceOrderToProcess.ServiceId);

                        // Check if order paid, not canceled and not processed
                        var validateOrderDataResult = new ProcessOffice365OrderResult();
                        var isValidOrderData = ValidateOrderData(validateOrderDataResult, serviceOrderToProcess, order, service);
                        if (!isValidOrderData)
                        {
                            traceHelper.TraceWarning($"ValidateOrderData for Order {serviceOrderToProcess.OrderId} error: {validateOrderDataResult.ErrorMessage}");
                            continue;
                        }

                        traceHelper.WriteLine("Processing Service {0}, Order {1} for Customer {2}...".FormatEx(
                            serviceOrderToProcess.ServiceId,
                            serviceOrderToProcess.OrderId,
                            order.RegistryCustomerId));

                        var processingStatus = Office365OrderToProcessStatus.UNDEFINED;

                        if (service.ServiceStatusID == (int)ServiceStatuses.Created)
                        {
                            if (service.CorrelationServiceID.HasValue)
                            {
                                processingStatus = Office365OrderToProcessStatus.DELEGATED;
                                deliveryModelInterface.ChangeOffice365Status(service.ServiceID, (int)ServiceStatuses.Activating, null, null, null, null, null, null, null, null);
                            }
                            else
                            {
                                processingStatus = Office365OrderToProcessStatus.SUCCESS;
                                deliveryModelInterface.ChangeOffice365Status(service.ServiceID, (int)ServiceStatuses.ToBeActivated, null, null, null, null, null, null, null, null);
                            }
                        }

                        deliveryModelInterface.ResetServiceOrderToProcess(
                            serviceOrderToProcess.ServiceId,
                            serviceOrderToProcess.OrderId);


                        base.ParentWorkflow.Message.ReferenceId = serviceOrderToProcess.ServiceId;

                        switch (service.ServiceStatusID)
                        {
                            case (int)ServiceStatuses.Created:

                                if (processingStatus == Office365OrderToProcessStatus.DELEGATED)
                                {
                                    base.ExecuteWorkflowAsync("Aruba.Workflow.Office365", "Aruba.Workflow.Office365.Schedulers.WFProcessActivatingOffice365Orders", new ProcessOffice365OrdersRequest()
                                    {
                                        ServiceID = service.ServiceID
                                    });
                                }

                                break;

                            case (int)ServiceStatuses.ToBeActivated:
                            case (int)ServiceStatuses.ActivatingError:
                            case (int)ServiceStatuses.InApproval:

                                processingStatus = Office365OrderToProcessStatus.SKIPPED;
                                break;

                            case (int)ServiceStatuses.Activating:

                                    processingStatus = Office365OrderToProcessStatus.DELEGATED;
                                base.ExecuteWorkflowAsync("Aruba.Workflow.Office365", "Aruba.Workflow.Office365.Schedulers.WFProcessActivatingOffice365Orders", new ProcessOffice365OrdersRequest()
                                {
                                    ServiceID = service.ServiceID
                                });
                                break;

                            case (int)ServiceStatuses.Active:
                            case (int)ServiceStatuses.ToBeUpgraded:
                            case (int)ServiceStatuses.Suspended:

                                processingStatus = Office365OrderToProcessStatus.DELEGATED;
                                base.ExecuteWorkflowAsync("Aruba.Workflow.Office365", "Aruba.Workflow.Office365.Schedulers.WFProcessActiveOffice365Orders", new ProcessOffice365OrdersRequest()
                                {
                                    ServiceID = service.ServiceID
                                });
                                break;

                            default:
                                throw new NotSupportedException("Status ID not supported:" + service.ServiceStatusID);
                        }

                        traceHelper.WriteLine("Service {0}, Order {1} for Customer {2} processed with status {3}.".FormatEx(
                            serviceOrderToProcess.ServiceId,
                            serviceOrderToProcess.OrderId,
                            order.RegistryCustomerId,
                            processingStatus));
                    }
                    catch (Exception ex)
                    {
                        if (serviceOrderToProcess != null)
                        {
                            string errorMessage = "Unable to process Service {0}, Order {1} error {2}".FormatEx(
                                                    serviceOrderToProcess.ServiceId,
                                                    serviceOrderToProcess.OrderId,
                                                    ex);
                            traceHelper.TraceError(errorMessage);

                            // Set service notes
                            deliveryModelInterface.TryInsertServiceNote(serviceOrderToProcess.ServiceId, ex.Message, UserContext.UserName);

                            deliveryModelInterface.ResetServiceOrderToProcess(
                                                    serviceOrderToProcess.ServiceId,
                                                    serviceOrderToProcess.OrderId,
                                                    errorMessage);
                        }
                        else
                        {
                            traceHelper.TraceError(ex.ToString());
                        }
                    }
                }

                var trace = scope.ToString();
                if (string.IsNullOrWhiteSpace(trace))
                {
                    trace = traceHelper.ToString();
                }

                this.Result = new ProcessOffice365OrderResult()
                {
                    Status = Office365OrderProcessingStatus.Succeeded,
                    Trace = trace
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        private enum Office365OrderToProcessStatus
        {
            UNDEFINED,
            SUCCESS,
            SKIPPED,
            DELEGATED
        }
    }

    public class TraceHelper
    {
        StringBuilder _trace;

        public TraceHelper()
        {
            _trace = new StringBuilder();
        }

        public void WriteLine(string message)
        {
            _trace.AppendLine(message);
            Trace.WriteLine(message);
        }

        public void TraceWarning(string message)
        {
            _trace.AppendLine(message);
            Trace.TraceWarning(message);
        }
        
        public void TraceError(string message)
        {
            _trace.AppendLine(message);
            Trace.TraceError(message);
        }

        public override string ToString()
        {
            return _trace.ToString();
        }
    }
}
