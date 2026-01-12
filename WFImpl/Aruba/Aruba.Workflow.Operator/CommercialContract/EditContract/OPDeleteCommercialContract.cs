using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.EditContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Collections.Generic;

namespace Aruba.Workflow.Operator
{
    public class OPDeleteCommercialContract : OperationBase<DTO.DeleteContractRequest, ReadModel.CommercialContractNullWorkflowResult, DeleteCommercialContractValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPDeleteCommercialContract(DTO.DeleteContractRequest parameter) : base(parameter) { }

        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface modelInterface;
        public override void Run()
        {
            Result = new ReadModel.CommercialContractNullWorkflowResult();

            try
            {
                modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                List<ReadModel.CommercialContractService> contractServices = readModelInterface.GetCommercialContractServices(Parameter.ContractId);
                var isMetadataPwdDeleted = ClearCommercialContractMetadataPassword(contractServices);
                if (isMetadataPwdDeleted)
                {
                    modelInterface.DeleteCommercialContract(Parameter.ContractId);
                }
               
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_DELETECONTRACT_FAILED, e))
                {
                    SystemException = e
                };
            }
        }
        private bool ClearCommercialContractMetadataPassword(List<ReadModel.CommercialContractService> contractServices)
        {
            bool result = true;
            foreach (ReadModel.CommercialContractService service in contractServices)
            {
                if ((service.ServiceType == ReadModel.CommercialContractServiceType.Cloud || service.ServiceType == ReadModel.CommercialContractServiceType.ManagedServices))
                {
                    try
                    {
                        ReadModel.CommercialContractServiceMetadata serviceMetadataItem = service.ServiceMetadataCollection.Where(p => p.Type.ToLower().Equals("password")).SingleOrDefault();
                        string trimmedValue = serviceMetadataItem != null ? serviceMetadataItem.Value.Trim(new[] { '\t', '\n', '\r', ' ' }) : "";
                        string metaDataKey = serviceMetadataItem != null ? serviceMetadataItem.Key.Trim() : "";
                        if (!string.IsNullOrWhiteSpace(trimmedValue) && !trimmedValue.Equals("deleted"))
                        {
                            var delCerbero = CommercialContractUtilities.DeleteMetadataPassword(service.ServiceId, UserContext.CompanyID);
                            if (delCerbero.Success == false)
                            {
                                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CERBERO_DELETE_EXCEPTION);
                            }
                        }

                    }
                    catch (WorkflowOperationException)
                    {
                        result = false;

                        throw;
                    }
                    catch (Exception e)
                    {
                        result = false;
                        
                        throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_METADATADELETE_EXCEPTION, e))
                        {
                            SystemException = e
                        };                        
                    }
                }
            }
            return result;
        }
        public override void Reverse()
        {

        }
    }
}