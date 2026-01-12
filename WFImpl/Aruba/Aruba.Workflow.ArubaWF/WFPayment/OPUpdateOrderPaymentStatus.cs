using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
   public class OPUpdateOrderPaymentStatus : OperationBase<DTO.UpdateOrderPaymentStatus, bool, NullWorkflowOperationValidator<DTO.UpdateOrderPaymentStatus>>
    {
        private Payment_ModelInterface _modelInterface;
       

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateOrderPaymentStatus(DTO.UpdateOrderPaymentStatus parameter) : base(parameter) { }
       

        public override void Run()
        {
            try
            {
                _modelInterface = new Payment_ModelInterface(UserContext);
              
                if (_modelInterface.UpdateOrderPaymentStatus(Parameter.OrderCode,Parameter.OrderPaymentStatus))
                {
                    Result = true;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_ORDER_PAYMENT_STATUS_NOT_UPDATED)
                    {
                        SystemException = new Exception("OPUpdateOrderPaymentStatus failed")
                         
                    };
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception ex)
            {
                Result = false;
                throw new WorkflowOperationException(MessageCodesPayment.ERR_ORDER_PAYMENT_STATUS_NOT_UPDATED)
                {
                    SystemException = ex
                };
            }
        }

        public override void Reverse()
        {

        }
    }
}
