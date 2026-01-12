using System;
using System.Linq;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;
using Aruba.Business.DTO.ESecurity;
using Aruba.Interfaces.Esecurity.Interfaces;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class OPSetPaymentOnFreeOrders : OperationBase<SetPaymentOnFreeOrdersParameters, ESecurityPaymentOrdersResult, OPSetPaymentOnFreeOrdersValidator>
    {
        private readonly ISpidBusinessLayer _spidBusinessLayer;

        public OPSetPaymentOnFreeOrders(SetPaymentOnFreeOrdersParameters parameters, ISpidBusinessLayer spidBusinessLayer) : base(parameters)
        {
            if (spidBusinessLayer == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPSetPaymentOnFreeOrders", "ISpidBusinessLayer"));

            _spidBusinessLayer = spidBusinessLayer;

        }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse() { }

        public override void Run()
        {
            Result = new ESecurityPaymentOrdersResult()
            {
                ListOrdersElaborated = new List<OrderToPay>(Parameter.ListOrdersToPay),
                Message = string.Empty
            };

            // Get All orders that has Totale = 0 and not in Conventions. ( Example : basic SPID PF )
            var ordersToSetCreditPay = Result.ListOrdersElaborated.Where(c => string.IsNullOrWhiteSpace(c.Convenzione)
                                                        && c.Totale.Equals(decimal.Zero)
                                                        && !c.Processed);

            // Se dataordine=null sto chiamando da WsSaveOrderEsecurity
            // per gli ordini gratuiti imposto un delay di 5min per non andare in conflitto con il setPayment di wfSaveOrderEsecurity
            ordersToSetCreditPay = ordersToSetCreditPay.Where(x => x.DataOrdine==null || x.DataOrdine <= DateTime.Now.AddMinutes(-5));

            int tempOrderId;
            DeliveryServiceOrder orderDelivery;

            if (ordersToSetCreditPay.Any())
            {

                foreach (var order in ordersToSetCreditPay)
                {  // start loop

                    tempOrderId = 0;
                    orderDelivery = null;

                    try
                    {

                        // If parse return true, then the value of 'orderId' is a IDOrdine
                        if (int.TryParse(order.IdOrdine, out tempOrderId))
                        {
                            orderDelivery = _spidBusinessLayer.GetDeliveryServiceOrder(tempOrderId);
                        }
                        // if return false, then the value of 'orderId' is a MultiOrder (MOnnnnn)
                        else
                        {
                            orderDelivery = _spidBusinessLayer.GetOrdersByMultiOrderId(order.IdOrdine);
                        }

                        if (orderDelivery == null)
                        {
                            order.Failed = true;
                            order.MessageError = "Ordine non trovato";
                            continue;
                        }

                        if (orderDelivery.Lines.All(c => c.IsCanceled))
                        {
                            order.Skipped = true;
                            order.MessageError = "Ordine cancellato";
                            continue;
                        }

                        if (orderDelivery.Lines.Any(c => c.IsCanceled))
                        {
                            order.Skipped = true;
                            order.MessageError = "Alcuni ordini sono cancellati";
                            continue;
                        }

                        if (orderDelivery.Lines.All(x => x.IsProcessed))
                        {
                            order.Skipped = true;
                            order.MessageError = "Ordine già evaso";
                            continue;
                        }

                        if (orderDelivery.Lines.Any(x => x.IsProcessed))
                        {
                            order.Failed = true;
                            order.MessageError = "Ordine parzialmente evaso";
                            continue;
                        }

                        // check  Not Payed, not Canceled and Not Dispatched                    
                        if (orderDelivery.Lines.All(x => x.IsPaid))
                        {
                            order.Skipped = true;
                            order.MessageError = "Ordine pagato completamente";
                            continue;
                        }

                        if (orderDelivery.Lines.Any(x => x.IsPaid))
                        {
                            order.Failed = true;
                            order.MessageError = "Ordine parzialmente pagato";
                            continue;
                        }

                        _spidBusinessLayer.BeginPaymentModelTran();


                        var distinctOrdersIds = orderDelivery.Lines.Select(o => o.OrderId).Distinct().ToList();

                        var existOrderNotPayedResult = _spidBusinessLayer.ExistOrderNotPayed(distinctOrdersIds);
                        if (!existOrderNotPayedResult.ExistOrderNotPayed)
                        {
                            order.Failed = true;

                            if (existOrderNotPayedResult.Success)
                                order.MessageError = "GestionePagamenti: pagamento effettuato";
                            else
                                order.MessageError = $"GestionePagamenti: {string.Join(",", existOrderNotPayedResult.ErrorMessages)}";
                        }
                        else
                        {
                            _spidBusinessLayer.SetOrdersBilled(distinctOrdersIds, SetPaymentAndGetID(distinctOrdersIds));
                            order.Processed = true;
                        }

                    }
                    catch (WorkflowOperationException exWf)
                    {
                        order.Failed = true;
                        order.MessageError = exWf.ToString();
                    }
                    catch (Exception ex)
                    {
                        order.Failed = true;
                        order.MessageError = ex.ToString();
                    }
                    finally
                    {
                        order.Processed = !order.Failed;

                        if (order.Failed)
                            _spidBusinessLayer.RollBackPaymentModelTran();

                        if (order.Processed)
                            _spidBusinessLayer.CommitPaymentModelTran();
                    }

                } // end loop
            }

        }

        /// <summary>
        /// Call WebService "ImpostaPagamento" to set PaymentID on orders
        /// </summary>
        /// <param name="ordersToSetCreditPayment"></param>
        /// <returns>int</returns>
        private int SetPaymentAndGetID(List<int> ordersToSetCreditPayment)
        {
            if (ordersToSetCreditPayment == null || !ordersToSetCreditPayment.Any())
                throw new ArgumentNullException(nameof(ordersToSetCreditPayment));

            var arubaPayment = new Business.DTO.ArubaPayment()
            {
                OrderIds = ordersToSetCreditPayment.Select(j => j.ToString()).ToList(),
                Price = 0,
                SendMail = false,
                PaymentType = ArubaPaymentTypes.Credito
            };

            int paymetId = 0;

            try
            {
                paymetId = _spidBusinessLayer.SetArubaPayment(arubaPayment);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_ESECURITY_PAYMENT_FAILED.AddPar(new List<string>() { ex.Message }.ToArray()));
            }

            return paymetId;
        }

    }
}
