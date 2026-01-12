using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.Workflow.Services.Payment;

namespace Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common
{
    public class FiberVoiceOrderHelper
    {
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly COMM_ReadModelInterface commReadModelInterface;
        private readonly TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private readonly TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private readonly CUST_ReadModelInterface custReadModelInterface;
        private readonly TECHNO_COMM_ModelInterface technoCommModelInterface;

        public FiberVoiceOrderHelper(DELIVERY_ReadModelInterface deliveryReadModelInterface, COMM_ReadModelInterface commReadModelInterface, TECHNO_COMM_ReadModelInterface technoCommReadModelInterface,
                                       TECHNO_CUST_ReadModelInterface technoCustReadModelInterface, TECHNO_COMM_ModelInterface technoCommModelInterface, TECHNO_SERV_ReadModelInterface technoServReadModelInterface,
                                       CUST_ReadModelInterface custReadModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;
            this.commReadModelInterface = commReadModelInterface;
            this.technoCommReadModelInterface = technoCommReadModelInterface;
            this.technoCustReadModelInterface = technoCustReadModelInterface;
            this.technoCommModelInterface = technoCommModelInterface;
            this.technoServReadModelInterface = technoServReadModelInterface;
            this.custReadModelInterface = custReadModelInterface;
        }

        public bool ShouldCreateOrder(ReadModel.FiberService fiberService, ReadModel.FiberServiceVoice fiberServiceVoice)
        {
            return fiberServiceVoice.RequestedFrom == ReadModel.Enums.TypologyRequestedFrom.CustomerArea
                && !fiberService.VoiceIncluded;
        }

        public OrderResult CreateOrder(ReadModel.FiberService fiberService, FiberOrderFactory fiberOrderFactory, string clientIp)
        {
            OrderParams orderParams;

            try
            {
                orderParams = CalculateOrderParams(fiberService);
            }
            catch (WorkflowOperationException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERPREPAREFAILURE.AddPar("Fonia", ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERPREPAREFAILURE.AddPar("Fonia", "see SystemException"), ex);
            }

            try
            {
                return SaveOrder(fiberOrderFactory, orderParams, clientIp);
            }
            catch (WorkflowOperationException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERSAVEFAILURE.AddPar("Fonia", ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERSAVEFAILURE.AddPar("Fonia", "see SystemException"), ex);
            }
        }

        private OrderParams CalculateOrderParams(ReadModel.FiberService fiberService)
        {
            var catalogResolver = new CatalogResolver(commReadModelInterface);
            var catalogOrderHelper = new CatalogOrderHelper(catalogResolver.GetCatalog());

            string voiceProductCode = deliveryReadModelInterface.GetFiberServiceAdditionalServiceTypes()
                .Single(typeInfo => typeInfo.Type == ReadModel.Enums.FiberServiceAdditionalServiceType.Voice).ProductCode;

            decimal monthlyPrice = catalogOrderHelper.GetProductPrice(voiceProductCode, fiberService.FiberServiceTypeCode, ReadModel.Enums.PricingType.FirstPurchase);

            DateTime adjustmentStartDate = DateTime.Today.AddDays(1); // first partial day is free
            DateTime adjustmentEndDate = fiberService.GetNextBillingCycleDate().Date;
            DateTime endCompetenceDate = adjustmentEndDate;
            decimal adjustmentPrice = 0;

            int monthsToAdjust = FiberServiceBillingCycleUtility.GetFullBillingMonths(adjustmentStartDate, adjustmentEndDate);
            if (monthsToAdjust > 0)
            {
                adjustmentPrice += monthlyPrice * monthsToAdjust;
                adjustmentEndDate = adjustmentEndDate.AddMonths(-monthsToAdjust);
            }

            int daysToAdjust = (int)(adjustmentEndDate - adjustmentStartDate).TotalDays;
            if (daysToAdjust > 0)
            {
                decimal dailyPrice = monthlyPrice / 30m;

                adjustmentPrice += Math.Round(dailyPrice * daysToAdjust, 2);
                monthsToAdjust++; // include the partial month
            }

            int billingCycleDuration = fiberService.Duration;
            decimal nextBillingCyclePrice = monthlyPrice * billingCycleDuration;
            endCompetenceDate = endCompetenceDate.AddMonths(monthsToAdjust);

            return new OrderParams
            {
                ProductCode = voiceProductCode,
                Price = adjustmentPrice + nextBillingCyclePrice,
                Duration = monthsToAdjust + billingCycleDuration,
                StartDate = adjustmentStartDate,
                AdjustementEndDate = adjustmentEndDate,
                EndDate = endCompetenceDate,
                VatRateCode = fiberService.OrderVatRateCode
            };
        }

        private OrderResult SaveOrder(FiberOrderFactory fiberOrderFactory, OrderParams orderParams, string clientIp)
        {
            try
            {
                technoCommModelInterface.BeginTransaction();

                DTO.ArubaOrder order = fiberOrderFactory.CreateOrderDto(orderDate: DateTime.Now, ipAddress: clientIp, vatRateCode: orderParams.VatRateCode);

                DTO.TransationResult orderSaveResult = technoCommModelInterface.InsertOrder(order);
                if (orderSaveResult.ReturnValue <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ORDER.AddPar(orderSaveResult.DescErrore));
                }
                var savedOrderId = orderSaveResult.ReturnValue;

                DTO.ArubaOrderItem orderItem = fiberOrderFactory.CreateOrderItemDto(savedOrderId, orderParams.ProductCode, orderParams.Price, orderParams.Duration, 1, false);
                DTO.TransationResult orderItemSaveResult = technoCommModelInterface.InsertItem(orderItem);
                if (orderItemSaveResult.ReturnValue <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_INSERT_ITEM.AddPar(orderItemSaveResult.DescErrore));
                }
                var savedOrderItemId = orderItemSaveResult.ReturnValue;

                technoCommModelInterface.SetOrderEvaded(savedOrderId, DateTime.UtcNow, orderParams.StartDate, orderParams.EndDate);
                technoCommModelInterface.AddFiberEInvoicingOrderQueueItem(savedOrderId);

                technoCommModelInterface.CommitTransaction();

                return new OrderResult(savedOrderId, savedOrderItemId);
            }
            catch
            {
                technoCommModelInterface.RollbackTransaction();
                throw;
            }
        }

        public void TryPayOrder(ReadModel.FiberService fiberService, int savedOrderId)
        {
            try
            {
                EnqueueAutoPayment(fiberService, savedOrderId);
            }
            catch (WorkflowOperationException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERPAYFAILURE.AddPar("Fonia", savedOrderId, ex.Message), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_ORDERPAYFAILURE.AddPar("Fonia", savedOrderId, "see SystemException"), ex);
            }
        }

        private void EnqueueAutoPayment(ReadModel.FiberService fiberService, int savedOrderId)
        {
            DTO.TECHNORAIL.ServizioAddebitoAutomatico autoPayDevice = technoServReadModelInterface.GetServizioAddebitoAutomatico((int)DTO.Enums.ServiceType.Fiber, fiberService.ServiceID);
            if (autoPayDevice == null || !autoPayDevice.Enabled)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_ACTIVATION_AUTOPAYNOTACTIVE.AddPar("Fonia", savedOrderId));
            }

            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(savedOrderId.ToString());
            ReadModel.CustomerInfo customerInfo = custReadModelInterface.GetCustomer(fiberService.Login, fiberService.CustomerID.ToString());
            int? daysOfSeniority = technoCustReadModelInterface.GetUserDaysOfSeniority(fiberService.Login);

            var item = new ReadModel.ServiceAutoRenewItem
            {
                CompanyId = autoPayDevice.Company,
                DeviceID = autoPayDevice.DeviceID,
                DeviceType = autoPayDevice.DeviceType,
                IDAnagrafica = fiberService.CustomerID,
                Duration = 0,
                IDCollegamento = fiberService.ServiceID,
                IDOrdine = savedOrderId,
                IDService = fiberService.ServiceID,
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
    }
}
