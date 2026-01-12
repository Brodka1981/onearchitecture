using System;
using System.Collections.Generic;
using System.Configuration;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.EmptyIntervention.Operations
{
    public class OPCreateOrders : OperationBase<DTO.FiberServiceEmptyInterventionCreateOrdersParameters, ReadModel.FiberServiceEmptyInterventionCreateOrdersResult, NullWorkflowOperationValidator<DTO.FiberServiceEmptyInterventionCreateOrdersParameters>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return false; } }

        private readonly string IavOrderItemProductCode = ConfigurationManager.AppSettings["FiberService.EmptyIntervention.OrderItemProductCode"];

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private COMM_ReadModelInterface commReadModelInterface;

        private DateTime processingDateUtc;
        private ReadModel.FiberServiceEmptyInterventionCreateOrderDetail currentResultDetail;

        public OPCreateOrders(DTO.FiberServiceEmptyInterventionCreateOrdersParameters parameter) : base(parameter) {}

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);

            Result = new ReadModel.FiberServiceEmptyInterventionCreateOrdersResult();
            Result.Details = new List<ReadModel.FiberServiceEmptyInterventionCreateOrderDetail>();

            var pendingIavs = deliveryReadModelInterface.FiberServiceEmptyInterventionGetPendingOrdersCreation();
            foreach (var pendingIav in pendingIavs)
            {
                currentResultDetail = new ReadModel.FiberServiceEmptyInterventionCreateOrderDetail();
                Result.Details.Add(currentResultDetail);
                Result.Picked++;

                try
                {
                    currentResultDetail.EmptyInterventionId = pendingIav.FiberServiceEmptyInterventionId;
                    currentResultDetail.ServiceId = pendingIav.ServiceId;

                    processingDateUtc = DateTime.UtcNow;
                    ProcessIav(pendingIav);

                    if (string.IsNullOrEmpty(currentResultDetail.ProcessingError))
                    {
                        Result.Processed++;
                        currentResultDetail.IsProcessed = true;
                    }
                    else
                    {
                        Result.InError++;
                    }
                }
                catch (Exception ex)
                {
                    Result.Failed++;
                    currentResultDetail.ProcessingFail = ex.ToString();
                }
            }
        }

        private void ProcessIav(ReadModel.FiberServiceEmptyInterventionPin iavPin)
        {
            deliveryModelInterface.BeginTransaction();
            technoCommModelInterface.BeginTransaction();

            try
            {
                var fiberService = deliveryReadModelInterface.GetFiberService(iavPin.ServiceId);
                var orderId = CreateIavOrder(fiberService);

                currentResultDetail.OrderId = orderId;
                deliveryModelInterface.FiberServiceEmptyInterventionUpdateOrderInformation(iavPin.FiberServiceEmptyInterventionId, orderId, processingDateUtc);

                technoCommModelInterface.CommitTransaction();
                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                currentResultDetail.ProcessingError = ex.ToString();
                technoCommModelInterface.RollbackTransaction();
                deliveryModelInterface.RollbackTransaction();
            }
        }

        private int CreateIavOrder(ReadModel.FiberService service)
        {
            var orderFactory = FiberOrderFactory.ForService(service.ServiceID, commReadModelInterface)
                .SetSalesArea(service.FiberServiceOrderCustomerTypeId, technoCommReadModelInterface)
                .SetCustomer(service.CustomerID, technoCustReadModelInterface);

            var order = orderFactory.CreateOrderDto(orderDate: processingDateUtc.ToLocalTime(), ipAddress: ClientIP, vatRateCode: service.OrderVatRateCode);

            var orderSaveResult = technoCommModelInterface.InsertOrder(order);
            if (orderSaveResult.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ORDER.AddPar(orderSaveResult.DescErrore));
            }

            var orderId = orderSaveResult.ReturnValue;

            var catalogResolver = new CatalogResolver(commReadModelInterface);
            var orderHelper = new CatalogOrderHelper(catalogResolver.GetCatalog());
            var price = orderHelper.GetProductBasePrice(IavOrderItemProductCode, ReadModel.Enums.PricingType.Activation);

            var orderItemToInsert = orderFactory.CreateOrderItemDto(orderId, service.ServiceID, IavOrderItemProductCode, price.Value, 0, 1, false);
            var orderItemSaveResult = technoCommModelInterface.InsertItem(orderItemToInsert);
            if (orderItemSaveResult.ReturnValue <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ITEM.AddPar(orderItemSaveResult.DescErrore));
            }

            technoCommModelInterface.SetOrderEvaded(orderId, processingDateUtc, processingDateUtc, processingDateUtc);
            technoCommModelInterface.AddFiberEInvoicingOrderQueueItem(orderId);

            return orderId;
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}