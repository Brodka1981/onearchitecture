using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFLegalContract
{
    public class WFSetLegalContractValidator : WorkflowOperationValidatorBase<DTO.CustomerLegalContractSignature>
    {
        public override void Validate(DTO.CustomerLegalContractSignature request)
        {
            var legalReadModelInterface = new LEGL_ReadModelInterface(UserContext);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_INVALID_REQUEST);
            }

            if (request.IdAnagrafica < 0)
            { 
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_DATA_REQUIRED.AddPar(nameof(request.IdAnagrafica)));
            }

            if (request.IdLogin < 0)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_DATA_REQUIRED.AddPar(nameof(request.IdLogin)));
            }

            if (string.IsNullOrEmpty(request.CompanyCode))
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_DATA_REQUIRED.AddPar(nameof(request.CompanyCode)));
            }

            if (request.ContractSignatures == null || request.ContractSignatures.Count < 1)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_DATA_REQUIRED.AddPar(nameof(request.ContractSignatures)));
            }

            var codes = request.ContractSignatures.Select(s => s.ContractCode).ToList();

            var legalContracts = legalReadModelInterface.GetLegalContractsByContractCodes(request.CompanyCode, codes);
            
            foreach(var contract in request.ContractSignatures)
            {
                var legalContract = legalContracts.FirstOrDefault(c => c.ContractCode == contract.ContractCode);
                if (legalContract == null)
                   throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_DATA_INVALID.AddPar(nameof(contract.ContractCode)));

                if (legalContract.Version != contract.Version)
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_DATA_INVALID.AddPar(nameof(contract.Version)));
                 
                if (!legalContract.Content.Exists(cc => cc.Language == contract.Language))
                    throw new WorkflowOperationException(MessageCodesCustomer.VLD_CUSTOMER_LEGAL_CONTRACTS_GENERIC_DATA_INVALID.AddPar(nameof(contract.Language)));
            }            

        }
    }
}
