
using System;
using System.Linq;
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
using Aruba.Business.ReadModel;



namespace Aruba.Workflow.ArubaWF.WFServiceContract
{
    public class OPProcessOrder : OperationBase<DTO.ServiceContractStatus, bool, NullWorkflowOperationValidator<DTO.ServiceContractStatus>>
    {
        private COMM_ModelInterface _modelInterface;
        private COMM_ReadModelInterface _readModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPProcessOrder(DTO.ServiceContractStatus parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                _modelInterface = new COMM_ModelInterface(UserContext);
                _readModelInterface = new COMM_ReadModelInterface(UserContext);

                if (!String.IsNullOrEmpty(Parameter.ContractCode))
                {
                    var orderCodes = _readModelInterface.GetProcessingOrdersForContract(Parameter.ContractCode);

                    foreach (var item in orderCodes)
                    {
                        _modelInterface.UpdateOrderStatus(new DTO.ModifiedOrderStatus()
                            {
                                OrderCode = item,
                                OrderStatusID = OrderStatus.Processed
                            },
                            UserContext.UserName);
                    }
                }
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesServiceContract.ERR_PUT_SERVICECONTRACTELEMENTSTATUS_FAILED)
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

