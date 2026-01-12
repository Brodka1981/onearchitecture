using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity.Result;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPGetUnpaidOrders : OperationBase<List<int>, UnpaidSpidOrdersResult, NullWorkflowOperationValidator<List<int>>>
    {
        private readonly ISpidBusinessLayer _spidBl;

        public OPGetUnpaidOrders(ISpidBusinessLayer spidBl, List<int> services) : base(services)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(this.GetType().Name, "ISpidBusinessLayer"));

            _spidBl = spidBl;
        }

        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return false; } }
        public override void Reverse()
        {
            if (Result != null)
            {
                Result.Severity = SeverityType.ERROR;
                Result.Message = "Reversed";
                Result.OrdersToDelete = null;
            }
        }

        public override void Run()
        {
            Result = new UnpaidSpidOrdersResult()
            {
                Severity = SeverityType.NONE,
                Message = string.Empty,
                StepName = this.GetType().Name,
                StepOrder = this.StepNumber,
                OrdersToDelete = null,
            };

            if (Parameter == null || !Parameter.Any())
            {
                Result.Message = new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(this.GetType().Name, nameof(Parameter))).Message;
                Result.Severity = SeverityType.ERROR;
                return;
            }

            try
            {
                Result.OrdersToDelete = new List<OrderToDelete>();

                //Check for payed orders
                var orders = _spidBl.GetSpidOrdersByServiceIDList(Parameter, false).ToList();

                if (orders == null || !orders.Any())
                {
                    Result.Message = "No unpayed orders to delete";
                    Result.Severity = SeverityType.INFO;
                    return;
                }

                // remove orders not to be modified
                orders.RemoveAll(r => (r.Annullato.HasValue && r.Annullato.Value) // not canceled
                                     || r.FlagEvaso // not provisioned 
                                     || r.IDPagamento.HasValue // not payed
                                );

                // add single orders
                //orders.Where(m => string.IsNullOrWhiteSpace(m.IdMultiOrdine)).Select(o => o.IDOrdine).Distinct().ToList().ForEach(a =>
                orders.Select(o => o.IDOrdine).Distinct().ToList().ForEach(a =>
                {
                    if (!Result.OrdersToDelete.Exists(s => s.OrderID.Equals(a)))
                        Result.OrdersToDelete.Add(new OrderToDelete()
                        {
                            IsMultiOrder = false,
                            OrderID = a
                        });
                });

                //DeliveryServiceOrder multiOrders = null;

                //orders.Where(m => !string.IsNullOrWhiteSpace(m.IdMultiOrdine)).ToList().ForEach(b =>
                //{
                //    if (!Result.OrdersToDelete.Exists(s => s.OrderID.Equals(b.IDOrdine)))
                //    {
                //        multiOrders = _spidBl.GetOrdersByMultiOrderId(b.IdMultiOrdine);

                //        // check if is necessary delete entire multiorder or not
                //        if (multiOrders != null
                //            && multiOrders.Lines != null
                //            && multiOrders.Lines.Exists(p => p.OrderId.Equals(b.IDOrdine))
                //            && !Result.OrdersToDelete.Exists(s => s.OrderID.Equals(b.IDOrdine))
                //            )
                //            Result.OrdersToDelete.Add(
                //                new OrderToDelete()
                //                {
                //                    IsMultiOrder = !multiOrders.Lines.Where(d => !d.IsCanceled).ToList().Exists(p => p.IsPaid),
                //                    OrderID = b.IDOrdine
                //                });
                //    }
                //});
            }
            catch (System.Exception ex)
            {
                Result.OrdersToDelete = null;
                Result.Message = string.Concat("Error: ", ex.Message, " StackTrace: ", ex.StackTrace);
                Result.Severity = SeverityType.ERROR;
            }

        }

    }
}
