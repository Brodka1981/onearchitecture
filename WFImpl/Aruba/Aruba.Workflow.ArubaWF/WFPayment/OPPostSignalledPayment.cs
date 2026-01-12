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
using Aruba.Interfaces.Common;


namespace Aruba.Workflow.ArubaWF.WFPayment
{
    class OPPostSignalledPayment : OperationBase<DTO.SignalledPayment, int, PostSignalledPaymentValidator>
    {
        private Payment_ModelInterface _modelInterface;       

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPPostSignalledPayment(DTO.SignalledPayment parameter) : base(parameter) { }
       

        public override void Run()
        {
            try
            {
                _modelInterface = new Payment_ModelInterface(UserContext);
                int signalledPaymentID = _modelInterface.InsertSignalledPayment(Parameter, UserContext.UserName);
                if (signalledPaymentID > 0)
                {
                    Result = signalledPaymentID;
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_SIGNALLEDPAYMENT_POSTSIGNALLEDPAYMENT_FAILED)
                    {
                        SystemException = new Exception("OPPostSignalledPayment failed")
                    };
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_SIGNALLEDPAYMENT_POSTSIGNALLEDPAYMENT_FAILED)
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
