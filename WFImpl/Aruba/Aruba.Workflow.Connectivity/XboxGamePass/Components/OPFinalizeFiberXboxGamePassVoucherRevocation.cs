using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFinalizeFiberXboxGamePassVoucherRevocation : OperationBase<DTO.FinalizeFiberXboxGamePassVoucherRevocationRequest, ReadModel.RevokeFiberXboxGamePassVoucherResult, NullWorkflowOperationValidator<DTO.FinalizeFiberXboxGamePassVoucherRevocationRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPFinalizeFiberXboxGamePassVoucherRevocation(DTO.FinalizeFiberXboxGamePassVoucherRevocationRequest parameter) : base(parameter) { }

        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public override void Run()
        {
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            Result = new ReadModel.RevokeFiberXboxGamePassVoucherResult
            {
                IsRevoked = true
            };

            try
            {
                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(Parameter.FiberServiceId);

                if (Parameter.VoucherOrderId != service.OrderID) // we don't want to cancel fiber activation order by mistake...
                {
                    Result.IsOrderCanceled = false;

                    ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(Parameter.VoucherOrderId);
                    Result.IsOrderCanceled = orderInfo.IsCanceled;

                    if (!orderInfo.IsCanceled && !orderInfo.IsPaymentSet && !orderInfo.IsDelivered)
                    {
                        CancelOrder(Parameter.VoucherOrderId);
                        Result.IsOrderCanceled = true;
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_REVOKE_ORDERNOTCANCELED.AddPar(Parameter.VoucherOrderId, "see SystemException"), ex);
            }
        }

        private void CancelOrder(int orderId)
        {
            DTO.TransationResult dbResult = technoCommModelInterface.CancelOrder(orderId);

            if (dbResult != null && dbResult.ReturnValue != 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_XBOXGAMEPASS_REVOKE_ORDERNOTCANCELED.AddPar(orderId, $"{dbResult.ReturnValue} - {dbResult.DescErrore}"));
            }
        }

        public override void Reverse()
        {
        }
    }
}