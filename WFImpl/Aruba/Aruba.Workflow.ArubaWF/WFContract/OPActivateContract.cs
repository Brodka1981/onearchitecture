using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFContract
{
    public class OPActivateContract : OperationBase<DTO.ContractToActivation, List<int>, NullWorkflowOperationValidator<DTO.ContractToActivation>>
    {
        private List<int> contractsID;

        public override bool CanReverse
        {
            get { return true; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public OPActivateContract(DTO.ContractToActivation parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var readModelInterface = new COMM_ReadModelInterface(UserContext);
                var modelInterface = new COMM_ModelInterface(UserContext);

                var orderElementsNumber = readModelInterface.GetOrderElementsCorrelationByOrderID(Parameter.OrderCode);

                contractsID = modelInterface.InsertContractAsActive(Parameter.OrderCode, orderElementsNumber);

                Result = contractsID;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesContract.ERR_CONTRACT_ACTIVATE_CONTRACT_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            if (contractsID != null)
            {
                try
                {
                    var modelInterface = new COMM_ModelInterface(UserContext);

                    modelInterface.ReverseActivateContract(contractsID);
                }
                catch (Exception e)
                {
                    throw new WorkflowOperationException(MessageCodesContract.ERR_CONTRACT_REVERSE_ACTIVATE_CONTRACT_FAILED)
                    {
                        SystemException = e
                    };
                }
            }
        }
    }
}
