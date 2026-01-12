using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Services.Payment;
using System;
using System.Collections.Generic;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberCustomInstallationOrder : OperationBase<DTO.ProcessFiberCustomInstallationOrderParameter, ReadModel.ProcessFiberCustomInstallationOrderResult, NullWorkflowOperationValidator<DTO.ProcessFiberCustomInstallationOrderParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly string _customInstallProductCode = ConfigurationManager.AppSettings["Fiber.CustomInstallProductCode"];

        DELIVERY_ReadModelInterface deliveryReadModelInterface = null;
        DELIVERY_ModelInterface deliveryModelInterface = null;
        TECHNO_CUST_ReadModelInterface technoCustReadModelInterface = null;
        TECHNO_COMM_ModelInterface technoCommModelInterface = null;
        TECHNO_COMM_ReadModelInterface technoCommReadModelInterface = null;
        COMM_ReadModelInterface commReadModelInterface = null;
        TECHNO_SERV_ReadModelInterface technoServReadModelInterface = null;
        CUST_ReadModelInterface custReadModelInterface = null;

        public OPProcessFiberCustomInstallationOrder(DTO.ProcessFiberCustomInstallationOrderParameter parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new ReadModel.ProcessFiberCustomInstallationOrderResult() { Details = new List<ReadModel.ProcessFiberCustomInstallationOrderDetail>() };

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var cbaService = new CbaServiceHelper();

            var servicesToCreateOrder = deliveryReadModelInterface.GetFiberServicesToCreateOrderCustomInstallation();
            Result.NumServicesFound = servicesToCreateOrder.Count;
            if (servicesToCreateOrder.Count==0)
            {
                return;
            }

            var orderFactory = FiberOrderFactory.Create(commReadModelInterface);
            var catalogResolver = new CatalogResolver(commReadModelInterface);
            var orderHelper = new CatalogOrderHelper(catalogResolver.GetCatalog());
            decimal? price = orderHelper.GetProductBasePrice(_customInstallProductCode, ReadModel.Enums.PricingType.Activation);

            foreach (var serviceId in servicesToCreateOrder)
            {
                var currentResult = new ReadModel.ProcessFiberCustomInstallationOrderDetail() { ServiceId = serviceId };
                int orderId = 0;
                bool? isAutoPayEnqueued = null;

                try
                {
                    var fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
                    if (fiberService == null)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_SERVICE_NOT_FOUND.AddPar(serviceId));
                    }

                    DateTime activationDate = fiberService.ActivatedOnUtc.Value.Date;

                    orderFactory.SetSalesArea(fiberService.FiberServiceOrderCustomerTypeId, technoCommReadModelInterface);
                    orderFactory.SetCustomer(fiberService.CustomerID, technoCustReadModelInterface);

                    technoCommModelInterface.BeginTransaction();
                    deliveryModelInterface.BeginTransaction();

                    //Create Order
                    DTO.ArubaOrder order = orderFactory.CreateOrderDto(orderDate: DateTime.Now, ipAddress: ClientIP, vatRateCode: fiberService.OrderVatRateCode);

                    DTO.TransationResult orderInsertedResult = technoCommModelInterface.InsertOrder(order);
                    if (orderInsertedResult.ReturnValue <= 0)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ORDER.AddPar(orderInsertedResult.DescErrore));
                    }

                    orderId = orderInsertedResult.ReturnValue;

                    //Insert items
                    DTO.ArubaOrderItem itemToInsert = orderFactory.CreateOrderItemDto(orderId, _customInstallProductCode, price.Value, duration: 0, quantity: 1, isRenew: false, serviceId: fiberService.ServiceID);

                    DTO.TransationResult itemInserted = technoCommModelInterface.InsertItem(itemToInsert);
                    if (itemInserted.ReturnValue < 0)
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ITEM.AddPar(itemInserted.DescErrore));

                    // mark order as delivered since the installation was already performed
                    technoCommModelInterface.SetOrderEvaded(orderId, activationDate, activationDate, activationDate);
                    technoCommModelInterface.AddFiberEInvoicingOrderQueueItem(orderId);

                    //Insert OrderId In delivery
                    deliveryModelInterface.SetFiberServiceCustomInstallationOrderId(serviceId, orderId);

                    technoCommModelInterface.CommitTransaction();
                    currentResult.OrderId = orderId;
                    deliveryModelInterface.CommitTransaction();

                    if (fiberService.FiberServiceOrderCustomerTypeId == ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra)
                    {
                        continue; // no need to enqueue auto payment
                    }

                    //Pay Order                    
                    isAutoPayEnqueued = false;
                    var orderTotal = technoCommReadModelInterface.GetOrderTotal(orderId.ToString());
                    var customerInfo = custReadModelInterface.GetCustomer(fiberService.Login, orderTotal.CustomerId.ToString());
                    var daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(fiberService.Login);

                    var saa = technoServReadModelInterface.GetServizioAddebitoAutomatico((int)ServiceType.Fiber, serviceId);
                    if (saa == null || !saa.Enabled)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ADDEBITIAUTOMATICI_NOT_FOUND.AddPar(serviceId));
                    }

                    var item = new ReadModel.ServiceAutoRenewItem()
                    {
                        CompanyId = saa.Company,
                        DeviceID = saa.DeviceID,
                        DeviceType = saa.DeviceType,
                        IDAnagrafica = fiberService.CustomerID,
                        Duration = 0,
                        IDCollegamento = serviceId,
                        IDOrdine = orderId,
                        IDService = serviceId,
                        TotalGrossAmount = orderTotal.TotalWithVat,
                        Login = fiberService.Login,
                        ProductType = saa.ProductType,
                        RetryUntilDate = DateTime.Now.AddHours(3),
                        CustomerInfo = customerInfo,
                        DaysOfSeniority = daysOfSeniority
                    };

                    try
                    {
                        cbaService.Validate(item);
                    }
                    catch (CBAException ex)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTOPAY_CBAVALIDATIONFAILURE.AddPar(item.IDOrdine, ex));
                    }

                    //Enqueue CBA auto payment
                    cbaService.EnqueueAutopay(item);
                    isAutoPayEnqueued = true;
                }
                catch (Exception ex)
                {
                    technoCommModelInterface.RollbackTransaction();
                    deliveryModelInterface.RollbackTransaction();

                    currentResult.Errors = ex.Message;
                }
                finally
                {
                    if (isAutoPayEnqueued == false)
                    {
                        try
                        {
                            NotifyAutoPayFailed(orderId);
                        }
                        catch (Exception ex)
                        {
                            currentResult.Errors += $" ; Unable to send notification to customer: {ex.Message}";
                        }
                    }

                    Result.Details.Add(currentResult);
                }
            }

            if (Result.NumErrors > 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERCUSTOMINSTALLORDERPROCESSING_PROCESSINGINCOMPLETE);
            }
        }

        private void NotifyAutoPayFailed(int orderId)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyConnectivityOrderAutoPay", new DTO.ConnectivityOrderAutoPayNotification
            {
                OrderId = orderId,
                IsSuccess = false
            });
        }

        public override void Reverse()
        {

        }
    }
}