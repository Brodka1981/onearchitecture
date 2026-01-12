using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Connectivity
{
    public class OPFinalizeOrder : OperationBase<DTO.ConnectivityOrderOperationResult, ConnectivityOrderResult, NullWorkflowOperationValidator<DTO.ConnectivityOrderOperationResult>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        TECHNO_COMM_ModelInterface _technoCommModelInterface;
        DELIVERY_ModelInterface _deliveryModelInterface;        

        public OPFinalizeOrder(DTO.ConnectivityOrderOperationResult parameter, TECHNO_COMM_ModelInterface technoCommModelInterface, DELIVERY_ModelInterface deliveryModelInterface) : base(parameter)
        {
            _technoCommModelInterface = technoCommModelInterface;
            _deliveryModelInterface = deliveryModelInterface;            
        }

        public override void Run()
        {
            
            if (Parameter.ServiceOrdersToProcess != null)
            {
                //Add orders in delivery order queue
                if(Parameter.ServiceOrdersToProcess != null)
                {
                    if(Parameter.ConnectivityType == DTO.Enums.ConnectivityType.Fiber)
                    {
                        _deliveryModelInterface.AddServiceOrdersToProcess(Parameter.ServiceOrdersToProcess);
                    }

                    Result = new ConnectivityOrderResult()
                    {
                        ConnectivityType = (ConnectivityType)Parameter.ConnectivityType,
                        ServiceId = Parameter.ServiceOrdersToProcess.ServiceId,
                        OrderId = Parameter.ServiceOrdersToProcess.OrderId
                    };                                                            
                }                                           
            }
            else
            {
                Result = null;
            }

            _technoCommModelInterface.CommitTransaction();
            _deliveryModelInterface.CommitTransaction();

        }

        public override void Reverse()
        {            
            _technoCommModelInterface.RollbackTransaction();
            _deliveryModelInterface.RollbackTransaction();                            
        }
    }
}