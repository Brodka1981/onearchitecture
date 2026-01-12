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

namespace Aruba.Workflow.ArubaWF.WFOrder
{
    public class OPCancelUnpaidOrder : OperationBase<DTO.CancelUnpaidOrder, CancelUnpaidOrderResult, CancelUnpaidOrderValidator>
    {
        private COMM_ModelInterface _modelInterface;
        private COMM_ReadModelInterface _readModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCancelUnpaidOrder(DTO.CancelUnpaidOrder parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                _readModelInterface = new COMM_ReadModelInterface(UserContext);
                _modelInterface = new COMM_ModelInterface(UserContext);                

                CancelUnpaidOrderResult oResult = new CancelUnpaidOrderResult();
                List<CancelUnpaidOrderMessage> lstCancelUnpaidOrderMessage = new List<CancelUnpaidOrderMessage>();

                List<string> lstOrders = _readModelInterface.GetUnPaidOrders(Parameter.BrandID, Parameter.UnpaidDays);
                
                foreach (string ordercode in lstOrders)
                {
                    CancelUnpaidOrderMessage objResult = new CancelUnpaidOrderMessage();
                    try
                    {
                       
                        DTO.ModifiedOrderStatus objModOrd = new DTO.ModifiedOrderStatus();
                        objModOrd.OrderCode = ordercode;
                        objModOrd.OrderStatusID = Aruba.Business.DTO.Enums.OrderStatus.Cancelled;

                        objResult.orderCode = ordercode;

                         //we need to pass the orderid and the status id = 5 to below method using the ModifiedOrderStatus
                    

                        _modelInterface.UpdateOrderStatus(objModOrd, ContextUserName);
                        objResult.Error = "";
                        objResult.Success = true;

                    }
                    catch (Exception ex)
                    {
                        objResult.Error = "KO - " + ex.Message;
                        objResult.Success = false;

                    }
                    lstCancelUnpaidOrderMessage.Add(objResult);                  
                    
                }
                oResult.ResultList = lstCancelUnpaidOrderMessage;
                Result = oResult;
            }
            catch (WorkflowOperationException wex)
            {   
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOrder.ERR_CANCEL_UNPAID_ORDER_FAILED)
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
