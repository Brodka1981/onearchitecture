using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFetchFiberServiceRevertedSddOrders : OperationBase<DTO.FetchFiberServiceRevertedSddOrdersParameter, ReadModel.FetchFiberServiceRevertedSddOrdersResult, NullWorkflowOperationValidator<DTO.FetchFiberServiceRevertedSddOrdersParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPFetchFiberServiceRevertedSddOrders(DTO.FetchFiberServiceRevertedSddOrdersParameter parameter) : base(parameter) { }

        private static readonly int SuspensionThresholdDays = ConfigurationManager.AppSettings.Get("Fiber.RevertedSdd.SuspensionThresholdDays").ToInt(16);
        private static readonly int DeactivationThresholdDays = ConfigurationManager.AppSettings.Get("Fiber.RevertedSdd.DeactivationThresholdDays").ToInt(26);

        private CUST_ReadModelInterface custReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        private IEnumerable<ReadModel.FiberServiceTechnorailRevertedSddOrder> newRevertedSddOrders;
        private IEnumerable<ReadModel.FiberServiceRevertedSddOrder> resolvedRevertedSddOrders;

        public override void Run()
        {
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            var processingResults = new List<ProcessingResult>();
            Result = new ReadModel.FetchFiberServiceRevertedSddOrdersResult();

            try
            {
                PrepareContext();

                foreach (ReadModel.FiberServiceTechnorailRevertedSddOrder order in newRevertedSddOrders)
                {
                    processingResults.Add(ProcessInsert(order));
                }

                foreach (ReadModel.FiberServiceRevertedSddOrder order in resolvedRevertedSddOrders)
                {
                    processingResults.Add(ProcessMarkAsResolved(order.OrderId));
                }

                List<ReadModel.FiberServiceRevertedSddToResume> servicesToResume = deliveryReadModelInterface.GetFiberServiceRevertedSddToResume();
                foreach (ReadModel.FiberServiceRevertedSddToResume serviceToResume in servicesToResume)
                {
                    processingResults.Add(ProcessServiceResume(serviceToResume.ServiceId));
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REVERTEDSDD_FETCHDATA_PROCESSINGFAILURE, ex);
            }
            finally
            {
                Result.Results = processingResults.OrderBy(result => result.IsSuccess).Select(result => result.ToWorkflowResult()).ToList();
            }

            if (processingResults.Any(result => !result.IsSuccess))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_REVERTEDSDD_FETCHDATA_PROCESSINGINCOMPLETE);
            }
        }

        private void PrepareContext()
        {
            List<ReadModel.FiberServiceTechnorailRevertedSddOrder> technorailRevertedSddOrders = technoServReadModelInterface.GetFiberRevertedSddOrders();
            List<ReadModel.FiberServiceRevertedSddOrder> revertedSddOrders = deliveryReadModelInterface.GetFiberServiceRevertedSddOrders(isResolved: false);

            newRevertedSddOrders = technorailRevertedSddOrders.Where(technorailRevertedSddOrder => !revertedSddOrders.Any(revertedSddOrder => technorailRevertedSddOrder.OrderId == revertedSddOrder.OrderId));
            resolvedRevertedSddOrders = revertedSddOrders.Where(revertedSddOrder => !technorailRevertedSddOrders.Any(technorailRevertedSddOrder => revertedSddOrder.OrderId == technorailRevertedSddOrder.OrderId));
        }

        private ProcessingResult ProcessInsert(ReadModel.FiberServiceTechnorailRevertedSddOrder order)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                ReadModel.CustomerInfo customer = custReadModelInterface.GetCustomer(customerCode: order.CustomerId.ToString(), login: null, companyCode: null);
                ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(order.OrderId.ToString());

                DateTime suspensionDate = order.RejectedDate.Date.AddDays(SuspensionThresholdDays);
                DateTime deactivationDate = order.RejectedDate.Date.AddDays(DeactivationThresholdDays);

                deliveryModelInterface.AddFiberServiceRevertedSddOrder(order.OrderId, order.ServiceId, GetCustomerFullName(customer.ContactData), orderTotal.TotalWithVat, suspensionDate, deactivationDate);
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_REVERTEDSDD_FETCHDATA_INSERTPROCESSINGFAILURE;
                processingException = ex;
            }

            return new ProcessingResult
            {
                Type = ProcessingType.OrderDetected,
                OrderId = order.OrderId,
                ErrorCode = processingErrorCode,
                ProcessingException = processingException
            };
        }

        private ProcessingResult ProcessMarkAsResolved(int orderId)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                deliveryModelInterface.SetFiberServiceRevertedSddResolved(orderId);
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_REVERTEDSDD_FETCHDATA_MARKASRESOLVEDPROCESSINGFAILURE;
                processingException = ex;
            }

            return new ProcessingResult
            {
                Type = ProcessingType.OrderResolved,
                OrderId = orderId,
                ErrorCode = processingErrorCode,
                ProcessingException = processingException
            };
        }

        private ProcessingResult ProcessServiceResume(int serviceId)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                var request = new DTO.ResumeFiberServiceRequest
                {
                    ServiceId = serviceId,
                    IsAutomaticOperation = true
                };

                MessageBrokerResponse response = ExecuteWorkflow("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFResumeFiberService", request, false);
                if (!response.Success)
                {
                    processingErrorCode = response.Error.MessageCode;
                    processingException = response.Error.SystemException;
                }
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_REVERTEDSDD_FETCHDATA_MARKSERVICERESUMEPROCESSINGFAILURE;
                processingException = ex;
            }

            return new ProcessingResult
            {
                Type = ProcessingType.ServiceResumed,
                ServiceId = serviceId,
                ErrorCode = processingErrorCode,
                ProcessingException = processingException
            };
        }

        private string GetCustomerFullName(ReadModel.CustomerInfoContactData customerContactData)
        {
            string customerFullName;

            switch (customerContactData.SubjectLegalTypeID)
            {
                case (int)ReadModel.Enums.CustomerTypes.PersonaFisica:
                case (int)ReadModel.Enums.CustomerTypes.LiberoProfessionista:
                    customerFullName = $"{customerContactData.LastName ?? ""} {customerContactData.FirstName ?? ""}";
                    break;
                case (int)ReadModel.Enums.CustomerTypes.DittaIndividuale:
                    customerFullName = $"{customerContactData.BusinessName ?? ""} {customerContactData.LastName ?? ""} {customerContactData.FirstName ?? ""}";
                    break;
                default:
                    customerFullName = $"{customerContactData.BusinessName ?? ""}";
                    break;
            }

            return customerFullName.Trim();
        }

        public override void Reverse()
        {
        }

        enum ProcessingType
        {
            OrderDetected,
            OrderResolved,
            ServiceResumed
        }

        class ProcessingResult
        {
            public int? ServiceId { get; set; }
            public int? OrderId { get; set; }
            public ProcessingType Type { get; set; }
            public MessageCode ErrorCode { get; set; }
            public Exception ProcessingException { get; set; }

            public bool IsSuccess => ErrorCode == null;

            public ReadModel.FetchFiberServiceRevertedSddOrderResult ToWorkflowResult() => new ReadModel.FetchFiberServiceRevertedSddOrderResult
            {
                OrderId = OrderId,
                ServiceId = ServiceId,
                Type = Type.ToString(),
                Details = !IsSuccess ? $"ERROR: {ProcessingErrorUtility.GetDescription(ErrorCode, ProcessingException)}" : null
            };
        }
    }
}