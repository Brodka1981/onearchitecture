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
    public class OPPostPaymentFile : OperationBase<DTO.PaymentFile, int, PostPaymentFileValidator>
    {
        private Payment_ModelInterface _modelInterface;       

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPPostPaymentFile(DTO.PaymentFile parameter) : base(parameter) { }

        public override void Run()
        {
            try {

                _modelInterface = new Payment_ModelInterface(UserContext);
                int paymentFileID = _modelInterface.InsertPaymentFile(Parameter, ContextUserName);
                if (paymentFileID > 0)
                {
                    Result = paymentFileID;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTPAYMENT_FAILED)
                    {
                        SystemException = new Exception("OPPostPaymentFile failed")
                    };
                }
               
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTPAYMENTFILE_FAILED)
                {
                    SystemException = e
                };
            }

 
        }
        public override void Reverse()
        {

        }
    }
}
