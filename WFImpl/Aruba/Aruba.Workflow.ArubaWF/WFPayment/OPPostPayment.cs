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
    class OPPostPayment : OperationBase<DTO.Payment, InsertPaymentResult, PostPaymentValidator>
    {
        private Payment_ModelInterface _modelInterface;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPPostPayment(DTO.Payment parameter) : base(parameter) { }
       

        public override void Run()
        {
            try
            {
                _modelInterface = new Payment_ModelInterface(UserContext);
                var insertPaymentResult = _modelInterface.InsertPayment(Parameter, UserContext.UserName);
                if (insertPaymentResult.PaymentInfo == null)
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTPAYMENT_FAILED)
                    {
                        SystemException = new Exception("OPPostPayment failed")
                    };
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTPAYMENT_FAILED)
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
