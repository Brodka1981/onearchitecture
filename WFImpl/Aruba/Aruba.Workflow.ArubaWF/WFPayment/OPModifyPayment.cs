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
    public class OPModifyPayment : OperationBase<DTO.Payment, bool, NullWorkflowOperationValidator<DTO.Payment>>
    {
        private Payment_ModelInterface _modelInterface;
       

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPModifyPayment(DTO.Payment parameter) : base(parameter) { }
       

        public override void Run()
        {
            try
            {
                _modelInterface = new Payment_ModelInterface(UserContext);
               // _modelInterface.ModifyPayment(Parameter, ContextUserName);
                if (_modelInterface.ModifyPayment(Parameter, ContextUserName))
                {
                    Result = true;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_PUTPAYMENT_FAILED)
                    {
                        SystemException = new Exception("OPModifyPayment failed")
                         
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
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_PUTPAYMENT_FAILED)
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
