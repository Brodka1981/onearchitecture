using System;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using System.Collections.Generic;
using System.Linq;


namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class OPSetOrderPaymentStatus : OperationBase<DTO.ProcessOrder, bool, NullWorkflowOperationValidator<DTO.ProcessOrder>>
    {
        private COMM_ModelInterface modelInterface;
        private COMM_ReadModelInterface readModelInterface;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSetOrderPaymentStatus(DTO.ProcessOrder parameter) : base(parameter) { }

        public override void Run()
        {

            try
            {

                if (!Parameter.Status.HasValue)
                {
                    modelInterface = new COMM_ModelInterface(UserContext);
                    readModelInterface = new COMM_ReadModelInterface(UserContext);

                    var order = readModelInterface.GetOrderDetail(Parameter.OrderCode);
                    if (order == null)
                    {
                        throw new WorkflowOperationException(MessageCodesOrder.ERR_UPDATE_CBA_CHARGE);
                    }

                    switch (order.Status)
                    {
                        case ReadModel.Enums.OrderStatus.ToBeProcessed:

                            modelInterface.UpdateOrderPaymentStatus(new DTO.UpdateOrderPaymentStatus() { OrderCode = Parameter.OrderCode, OrderPaymentStatus = DTO.Enums.PaymentStatus.Paid.ToString() }, ContextUserName);

                            break;
                        default:
                            throw new WorkflowOperationException(MessageCodesOrder.ERR_UPDATE_CBA_CHARGE);
                    }
                }
                
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOrder.ERR_UPDATE_CBA_CHARGE)
                {
                    SystemException = e
                };
            }

        }



        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
