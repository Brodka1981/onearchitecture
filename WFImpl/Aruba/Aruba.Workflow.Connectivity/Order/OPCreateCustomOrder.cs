using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Enums = Aruba.Business.ReadModel.Enums;
using System.Runtime.InteropServices.WindowsRuntime;
using Aruba.Workflow.Services.Payment;

namespace Aruba.Workflow.Connectivity.Order
{
    public class OPCreateCustomOrder : OperationBase<DTO.FiberServiceCreateCustomOrderRequest,
                                                         ReadModel.FiberServiceCreateCustomOrderResponse,
                                                         NullWorkflowOperationValidator<DTO.FiberServiceCreateCustomOrderRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateCustomOrder(DTO.FiberServiceCreateCustomOrderRequest parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;

        private DateTime processingDateUtc;
        private ReadModel.FiberService fiberService;
        private int? orderId;

        public override void Run()
        {
            Result = new ReadModel.FiberServiceCreateCustomOrderResponse();

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            processingDateUtc = DateTime.UtcNow;
            fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
            if (fiberService == null)
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);

            Result.IsSuccess = false;
            Result.IsAutoPaySucceeded = false;

            try
            {
                CreateCustomOrder();
                Result.OrderId = orderId.Value;

                if (Parameter.AutoPay)
                {
                    TryPayOrder();
                }

                deliveryModelInterface.InsertServiceNote(Parameter.ServiceId, $"Custom order {orderId.Value} created", Parameter.OperatorName);
            }
            catch (WorkflowOperationException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_CREATE_CUSTOMORDER_FAILURE, ex);
            }
        }

        private void CreateCustomOrder()
        {
            try
            {
                var orderFactory = FiberOrderFactory.ForService(Parameter.ServiceId, new COMM_ReadModelInterface(UserContext))
                    .SetSalesArea(fiberService.FiberServiceOrderCustomerTypeId, technoCommReadModelInterface)
                    .SetCustomer(fiberService.CustomerID, technoCustReadModelInterface);

                technoCommModelInterface.BeginTransaction();

                var order = orderFactory.CreateOrderDto(orderDate: processingDateUtc.ToLocalTime(), ipAddress: ClientIP, vatRateCode: fiberService.OrderVatRateCode);

                var orderSaveResult = technoCommModelInterface.InsertOrder(order);
                if (orderSaveResult.ReturnValue <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ORDER.AddPar(orderSaveResult.DescErrore));
                }
                orderId = orderSaveResult.ReturnValue;

                foreach (var product in Parameter.Products)
                {
                    var article = technoCommReadModelInterface.GetArticleInfoByCode(product.ProductCode);
                    var orderItem = orderFactory.CreateOrderItemDto(orderId.Value, article.ArticleId, product.Price, duration: 0, quantity: 1, isRenew: false);

                    var orderItemSaveResult = technoCommModelInterface.InsertItem(orderItem);
                    if (orderItemSaveResult.ReturnValue <= 0)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ITEM.AddPar(orderItemSaveResult.DescErrore));
                    }
                }

                technoCommModelInterface.SetOrderEvaded(orderId.Value, processingDateUtc, processingDateUtc, processingDateUtc);
                technoCommModelInterface.AddFiberEInvoicingOrderQueueItem(orderId.Value);

                technoCommModelInterface.CommitTransaction();

                Result.IsSuccess = true;
            }
            catch
            {
                technoCommModelInterface.RollbackTransaction();
                throw;
            }
        }

        private void TryPayOrder()
        {
            //MessageCode processingErrorCode = null;
            //Exception processingError = null;

            try
            {
                EnqueueAutoPayment();
                Result.IsAutoPaySucceeded = true;
            }
            catch (WorkflowOperationException ex)
            {
                //processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_CUSTOMEORDERPAYFAILURE.AddPar(orderId.Value, ex.Message);
                //processingError = ex;

                Result.AutoPayErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                //processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_CUSTOMEORDERPAYFAILURE.AddPar(orderId.Value, "see SystemException");
                //processingError = ex;

                Result.AutoPayErrorMessage = ex.Message;
            }
        }

        private void EnqueueAutoPayment()
        {
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            DTO.TECHNORAIL.ServizioAddebitoAutomatico autoPayDevice = technoServReadModelInterface.GetServizioAddebitoAutomatico((int)DTO.Enums.ServiceType.Fiber, Parameter.ServiceId);
            if (autoPayDevice == null || !autoPayDevice.Enabled)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_CUSTOMEORDER_AUTOPAYNOTACTIVE.AddPar(orderId.Value));
            }

            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(orderId.Value.ToString());
            ReadModel.CustomerInfo customerInfo = custReadModelInterface.GetCustomer(fiberService.Login, fiberService.CustomerID.ToString());
            int? daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(fiberService.Login);

            var item = new ReadModel.ServiceAutoRenewItem
            {
                CompanyId = autoPayDevice.Company,
                DeviceID = autoPayDevice.DeviceID,
                DeviceType = autoPayDevice.DeviceType,
                IDAnagrafica = fiberService.CustomerID,
                Duration = 0,
                IDCollegamento = Parameter.ServiceId,
                IDOrdine = orderId.Value,
                IDService = Parameter.ServiceId,
                TotalGrossAmount = orderTotal.TotalWithVat,
                Login = fiberService.Login,
                ProductType = autoPayDevice.ProductType,
                RetryUntilDate = DateTime.Now.AddHours(3),
                CustomerInfo = customerInfo,
                DaysOfSeniority = daysOfSeniority
            };

            var cbaService = new CbaServiceHelper();

            try
            {
                cbaService.Validate(item);
            }
            catch (CBAException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTOPAY_CBAVALIDATIONFAILURE.AddPar(item.IDOrdine, ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTOPAY_CBAVALIDATIONFAILURE.AddPar(item.IDOrdine, "see SystemException"), ex);
            }

            try
            {
                cbaService.EnqueueAutopay(item);
            }
            catch (CBAException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTOPAY_CBAENQUEUEFAILURE.AddPar(item.IDOrdine, ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_AUTOPAY_CBAENQUEUEFAILURE.AddPar(item.IDOrdine, "see SystemException"), ex);
            }
        }


        public override void Reverse()
        { }

    }
}
