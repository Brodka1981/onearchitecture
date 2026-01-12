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
using System.Linq;


namespace Aruba.Workflow.ArubaWF.WFServiceContract
{
    public class OPPutServiceContractStatusAdmin : OperationBase<DTO.ServiceContractStatus, bool, NullWorkflowOperationValidator<DTO.ServiceContractStatus>>
    {
        private COMM_ModelInterface _modelInterface;
        private COMM_ReadModelInterface _readModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPutServiceContractStatusAdmin(DTO.ServiceContractStatus parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                _modelInterface = new COMM_ModelInterface(UserContext);
                _readModelInterface = new COMM_ReadModelInterface(UserContext);

                var contract = _readModelInterface.GetServiceContractDetailsAdmin(Parameter.ContractCode);


                if ((Parameter.ContractStatusID == 3 && contract.ContractStatusID == 2 && contract.IsProcessing == false)
                    || (Parameter.ContractStatusID == 8 && contract.ContractStatusID == 2 && contract.IsProcessing == false))
                {
                    Parameter.IsProcessing = true;
                    _modelInterface.UpdateServiceContractAndElements(Parameter, contract);
                }
                else if (Parameter.ContractStatusID == 5 && contract.ContractStatusID == 4 && contract.IsProcessing == false)
                {
                    _modelInterface.HistoricizeContract(Parameter.CompanyCode, Parameter.ContractCode);

                    Parameter.IsProcessing = true;
                    _modelInterface.UpdateServiceContractAndElements(Parameter, contract);
                }
                Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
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

        }



    }
}
