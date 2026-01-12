using System;
using System.Linq;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;
using Aruba.Interfaces.Esecurity.Interfaces;

namespace Aruba.Workflow.ESecurity.WFOrder
{

    public class OPSetPaymentOnOrdersInConvention : OperationBase<SetPaymentOnOrdersInConventionParameters, ESecurityPaymentOrdersResult, OPSetPaymentOnOrdersInConventionValidator>
    {
        private readonly ISpidBusinessLayer _spidBusinessLayer;

        public OPSetPaymentOnOrdersInConvention(SetPaymentOnOrdersInConventionParameters parameters, ISpidBusinessLayer spidBusinessLayer) : base(parameters)
        {
            if (spidBusinessLayer == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar("OPSetPaymentOnOrdersInConvention", "ISpidBusinessLayer"));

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
            var ordersToSetPayment = Result.ListOrdersElaborated.Where(c => !string.IsNullOrWhiteSpace(c.Convenzione) && !c.Processed);

            if (ordersToSetPayment.Any())
            {
                int tempOrderId;
                DeliveryServiceOrder orderDelivery;

                foreach (var order in ordersToSetPayment)
                {   //start loop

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

                        ArubaPaymentTypes? arubaPaymentTypes = null;

                        // convention's orders where the company is real payer.                     
                        if (IsPostponedPayment(order.Convenzione))
                        {
                            arubaPaymentTypes = ArubaPaymentTypes.PagamentoPosticipato30ggFineMese;
                        }
                        // convention's orders free or is conversion
                        else if (order.Totale.Equals(decimal.Zero) || IsConversion(order.Convenzione))
                        {
                            arubaPaymentTypes = ArubaPaymentTypes.Credito;
                        }
                        // if not, the order's customer is payer, then skip
                        else
                        {
                            order.Skipped = true;
                            order.MessageError = $"La convenzione {order.Convenzione} non prevede di impostare il pagamento.";
                            continue;
                        }

                        _spidBusinessLayer.BeginPaymentModelTran();

                        var distinctOrdersIds = orderDelivery.Lines.Select(o => o.OrderId).Distinct().ToList();

                        var existOrderNotPayedResult = _spidBusinessLayer.ExistOrderNotPayed(distinctOrdersIds);

                        if (!existOrderNotPayedResult.ExistOrderNotPayed)
                        {
                            order.Failed = true;

                            if(existOrderNotPayedResult.Success)
                                order.MessageError = "GestionePagamenti: pagamento effettuato";
                            else
                                order.MessageError = $"GestionePagamenti: {string.Join(",", existOrderNotPayedResult.ErrorMessages)}";
                        }
                        else
                        {

                            var paymentID = SetPaymentAndGetID(distinctOrdersIds, arubaPaymentTypes.Value, order.Totale);

                            switch (arubaPaymentTypes)
                            {
                                case ArubaPaymentTypes.Credito:
                                    _spidBusinessLayer.SetOrdersBilled(distinctOrdersIds, paymentID);
                                    break;
                            }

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

                }//end loop
            }
        }

        /// <summary>
        /// Check Convention permit payment from ThirdParty
        /// </summary>
        /// <param name="conventionCode"></param>
        /// <returns>bool</returns>
        private bool IsConversion(string conventionCode)
        {
 
            var conventionData = _spidBusinessLayer.GetConventionData(conventionCode, DateTime.Now.Date);

            if (conventionData == null || !conventionData.Any())
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_ESECURITY_PAYMENT_FAILED.AddPar(
                        $"Convention '{conventionCode}' not exists or expired"));

            var conv = conventionData.FirstOrDefault();

            if (conv == null)
                return false;

            return conv.ConventionTypeID.Equals(CommConventionType.Conversion);
        }


        /// <summary>
        /// Check Convention permit payment from ThirdParty
        /// </summary>
        /// <param name="conventionCode"></param>
        /// <returns>bool</returns>
        private bool IsPostponedPayment(string conventionCode)
        {
            bool result = false;

            var conventionData = _spidBusinessLayer.GetConventionData(conventionCode, DateTime.Now.Date);

            if (conventionData == null || !conventionData.Any())
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_ESECURITY_PAYMENT_FAILED.AddPar(
                        $"Convention '{conventionCode}' not exists or expired"));

            var conv = conventionData.First();

            if (conv.ConventionPayerTypeID.HasValue)
            {
                var typePayment = _spidBusinessLayer.GetConventionPayerTypes(conv.ConventionPayerTypeID.Value);

                if (typePayment == null || !typePayment.Any())
                    throw new WorkflowOperationException(
                        MessageCodesESecurity.ERR_ESECURITY_PAYMENT_FAILED.AddPar(
                            $"Problem on Convention '{conventionCode}' - typePayment : {conv.ConventionPayerTypeID.Value} not exists"));

                result = typePayment.Any() && !conv.ConventionPayerTypeID.Value.Equals(ConventionPayerTypes.Customer);
            }

            return result;
        }

        /// <summary>
        /// Call WebService "ImpostaPagamento" to set PaymentID on orders and return it
        /// </summary>
        /// <param name="ordersToSetPayment"></param>
        /// <returns>int</returns>
        private int SetPaymentAndGetID(List<int> ordersToSetPayment, ArubaPaymentTypes payType, decimal totalPrice)
        {
            if (ordersToSetPayment == null || !ordersToSetPayment.Any())
                throw new ArgumentNullException(nameof(ordersToSetPayment));

            var arubaPayment = new Business.DTO.ArubaPayment()
            {
                OrderIds = ordersToSetPayment.Select(j => j.ToString()).ToList(),
                Price = Utilities.VatValuePrice(totalPrice),
                SendMail = false,
                PaymentType = payType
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
