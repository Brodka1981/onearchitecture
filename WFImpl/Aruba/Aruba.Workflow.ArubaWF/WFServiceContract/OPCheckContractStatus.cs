using System.Linq;
using System;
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
using Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.WFServiceContract
{
    public class OPCheckContractStatus : OperationBase<DTO.ServiceContractStatus, bool, NullWorkflowOperationValidator<DTO.ServiceContractStatus>>
    {
        private COMM_ModelInterface _modelInterface;
        private COMM_ReadModelInterface _readModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCheckContractStatus(DTO.ServiceContractStatus parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                Result = false;
                _modelInterface = new COMM_ModelInterface(UserContext);
                _readModelInterface = new COMM_ReadModelInterface(UserContext);

                if (Parameter.ContractStatusID == 2 || Parameter.ContractStatusID == 4 || Parameter.ContractStatusID == 9)
                {
                    var contract = _readModelInterface.GetServiceContractDetailsAdmin(Parameter.ContractCode);

                    SetObjectState<ServiceContractDetailAdmin>(contract);

                    if (contract.ContractElements != null && contract.ContractElements.Count != 0 && !contract.ContractElements.Any(e => e.ContractElementStatusID != Parameter.ContractStatusID))
                    {
                        Parameter.IsProcessing = false;
                        _modelInterface.UpdateServiceContractStatusAdmin(Parameter);
                        // Only set result to true if first activation, so in the following step the order status will be changed
                        if (contract.ContractStatusID == 1)
                        {
                            Result = true;
                        }
                    }
                    else if (Parameter.ContractStatusID == 2)
                    {
                        Parameter.IsProcessing = true;
                        _modelInterface.UpdateServiceContractStatusAdmin(Parameter);
                    }
                    else if ((Parameter.ContractStatusID == 9 && contract.ContractStatusID != 8)
                        || (Parameter.ContractStatusID == 4 && contract.ContractStatusID != 3))
                    {
                        Parameter.IsProcessing = false;
                        Parameter.ContractStatusID = contract.ContractStatusID;
                        _modelInterface.UpdateServiceContractStatusAdmin(Parameter);
                    }
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesServiceContract.ERR_PUT_SERVICECONTRACTSTATUS_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            var contract = GetObjectState<ServiceContractDetailAdmin>();
            Parameter.ContractStatusID = contract.ContractStatusID;
            Parameter.IsProcessing = contract.IsProcessing.GetValueOrDefault();
            _modelInterface.UpdateServiceContractStatusAdmin(Parameter);
        }



    }
}
