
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
using Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.WFServiceContract
{
    public class OPPutServiceContractElementStatusAdmin : OperationBase<DTO.ServiceContractElementStatus, bool, NullWorkflowOperationValidator<DTO.ServiceContractElementStatus>>
    {
        private COMM_ModelInterface _modelInterface;
        private COMM_ReadModelInterface _readModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPutServiceContractElementStatusAdmin(DTO.ServiceContractElementStatus parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                _modelInterface = new COMM_ModelInterface(UserContext);
                _readModelInterface = new COMM_ReadModelInterface(UserContext);

                var contractElement = _readModelInterface.GetServiceContractElement(Parameter.ContractElementID);

                SetObjectState<ServiceContractElementAdmin>(contractElement);

                if ((contractElement.ContractElementStatusID == 1 || contractElement.ContractElementStatusID == 5) && contractElement.IsProcessing == true && Parameter.ContractElementStatusID == 2)
                {
                    Parameter.IsProcessing = false;
                    _modelInterface.UpdateServiceContractElementStatusAdmin(Parameter);
                }
                else if (contractElement.ContractElementStatusID == 1 && contractElement.IsProcessing == true && Parameter.ContractElementStatusID == 1)
                {
                    Parameter.IsProcessing = true;
                    _modelInterface.UpdateServiceContractElementStatusAdmin(Parameter);
                }
                else if (contractElement.ContractElementStatusID == 3 && contractElement.IsProcessing == true && Parameter.ContractElementStatusID == 4)
                {
                    Parameter.IsProcessing = false;
                    _modelInterface.UpdateServiceContractElementStatusAdmin(Parameter);
                }
                else if (contractElement.ContractElementStatusID == 3 && contractElement.IsProcessing == true && Parameter.ContractElementStatusID == 3)
                {
                    Parameter.IsProcessing = true;
                    _modelInterface.UpdateServiceContractElementStatusAdmin(Parameter);
                }
                else if (contractElement.ContractElementStatusID == 8 && contractElement.IsProcessing == true && Parameter.ContractElementStatusID == 9)
                {
                    Parameter.IsProcessing = false;
                    _modelInterface.UpdateServiceContractElementStatusAdmin(Parameter);
                }
                else if (contractElement.ContractElementStatusID == 8 && contractElement.IsProcessing == true && Parameter.ContractElementStatusID == 8)
                {
                    Parameter.IsProcessing = true;
                    _modelInterface.UpdateServiceContractElementStatusAdmin(Parameter);
                }
                else if (contractElement.ContractElementStatusID == 2 && contractElement.IsProcessing == false && Parameter.ContractElementStatusID == 4)
                {
                    var contract = _readModelInterface.GetServiceContractsAdmin(companyCode: Parameter.CompanyCode, contractCode: Parameter.ContractCode).ServiceContracts.FirstOrDefault();
                    if (contract.ContractStatusID != 3)
                    {
                        _modelInterface.HistoricizeContract(Parameter.CompanyCode, Parameter.ContractCode);
                    }

                    Parameter.IsProcessing = false;
                    _modelInterface.UpdateServiceContractElementStatusAdmin(Parameter);
                }
                else if (contractElement.ContractElementStatusID == 2 && contractElement.IsProcessing == false && Parameter.ContractElementStatusID == 9)
                {
                    var contract = _readModelInterface.GetServiceContractsAdmin(companyCode: Parameter.CompanyCode, contractCode: Parameter.ContractCode).ServiceContracts.FirstOrDefault();
                    if (contract.ContractStatusID != 8)
                    {
                        _modelInterface.HistoricizeContract(Parameter.CompanyCode, Parameter.ContractCode);
                    }

                    Parameter.IsProcessing = false;
                    _modelInterface.UpdateServiceContractElementStatusAdmin(Parameter);
                }

                Result = true;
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
            var contractElement = GetObjectState<ServiceContractElementAdmin>();
            _modelInterface.UpdateServiceContractElementStatusAdmin(new DTO.ServiceContractElementStatus()
            {
                ContractElementID = contractElement.ContractElementID,
                ContractElementStatusID = contractElement.ContractElementStatusID.GetValueOrDefault(),
                IsProcessing = contractElement.IsProcessing.GetValueOrDefault()
            });
        }



    }
}
