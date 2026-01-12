using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using CBA = Aruba.ServiceReferences.CBA_ServiceReference;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    internal class OPCancelPaymentOrderSdd : OperationBase<Business.DTO.CancelPaymentOrderSDDRequest, CancelPaymentOrderSDDResponse, NullWorkflowOperationValidator<Business.DTO.CancelPaymentOrderSDDRequest>>
    {
        public override bool CanReverse => true;
        public override bool CanRetry => true;

        public OPCancelPaymentOrderSdd(Business.DTO.CancelPaymentOrderSDDRequest parameter) : base(parameter) { }

        private CUST_ReadModelInterface custReadModelInterface;

        public override void Run()
        {
            try
            {
                custReadModelInterface = new CUST_ReadModelInterface(UserContext);

                CBA.CBA_ServiceClient cbaClient = ServiceManager.Get_CBA_ServiceClient();

                CBA.CancelPaymentOrder_Request request = CancelPaymentOrder_Request();
                CBA.CancelPaymentOrder_Response cancelPayment = cbaClient.CancelPaymentOrder(request);

                if (!cancelPayment.Success)
                {
                    var errorType = (CancelPaymentOrderSDDErrorType)cancelPayment.Result_Data.Code;
                    var errorString = errorType.ToString() + " (" + (int) errorType +")";
                    throw new Exception(errorString);
                }

                Result = new CancelPaymentOrderSDDResponse()
                {
                    Result_Data = new CancelPaymentOrderSDDResponse.ResultData()
                    {
                        Code = CancelPaymentOrderSDDErrorType.Succes,
                        Success = cancelPayment.Result_Data.Success
                    }
                };

            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_CBA_CANCELPAYMENTORDERSDD.AddPar(e.Message))
                {
                    SystemException = e
                };
            }
        }

        private CBA.CancelPaymentOrder_Request CancelPaymentOrder_Request()
        {
            return new CBA.CancelPaymentOrder_Request()
            {
                Order_ID = Parameter.OrderId.ToString(),
                Company_ID = UserContext.CompanyID,
                User_Login = UserContext.UserName
            };
        }

        public override void Reverse()
        {
        }
    }
}
