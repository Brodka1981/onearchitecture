using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFLegalContract
{
    public class OPSetLegalContract : OperationBase<DTO.CustomerLegalContractSignature, bool, NullWorkflowOperationValidator<DTO.CustomerLegalContractSignature>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private LEGL_ModelInterface leglModelInterface;
        private CUST_ReadModelInterface custReadModel;
        
        public OPSetLegalContract(DTO.CustomerLegalContractSignature parameter) : base(parameter) { }

        public override void Run()
        {
            custReadModel = new CUST_ReadModelInterface(UserContext);
            leglModelInterface = new LEGL_ModelInterface(UserContext);

            var anagrafica = custReadModel.GetAnagraficaByIDAnagrafica(Parameter.IdAnagrafica);

            try
            {
                leglModelInterface.BeginTransaction();

                foreach (var contract in Parameter.ContractSignatures)
                {
                    var leglModelInterface = new LEGL_ModelInterface(UserContext);

                    var contractSignatureToInsert = new DTO.LegalContractSignatureInternal()
                    {
                        CompanyCode = Parameter.CompanyCode,
                        ContractCode = contract.ContractCode,
                        IdAnagraficaTechnorail = anagrafica.IDAnagrafica,
                        IdLoginTechnorail = Parameter.IdLogin,
                        IsSigned = contract.IsSigned,
                        Language = contract.Language,
                        Version = contract.Version,
                        SignatureEmail = anagrafica.Email,
                        SignatureName = GetSignatureName(anagrafica),
                        SignatureIPAddress = ClientIP
                    };

                    leglModelInterface.AddLegalContractSignature(contractSignatureToInsert);
                }

                leglModelInterface.CommitTransaction();
                Result = true;
            }
            catch (Exception e)
            {
                leglModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_LEGAL_CONTRACTS_SET_FAILED)
                {
                    SystemException = e
                };
            }
        }
        
        private string GetSignatureName(ReadModel.Anagrafica anagrafica)
        {
            if (anagrafica.IDTipoUtenteAnagrafica == (int)DTO.Enums.SubjectLegalType.Company_Business ||
               anagrafica.IDTipoUtenteAnagrafica == (int)DTO.Enums.SubjectLegalType.IndividualBusiness)
            {
                return anagrafica.CognomeRs;
            }
            else
            {
                return string.Format("{0} {1}", anagrafica.Nome, anagrafica.CognomeRs);
            }
        }

        public override void Reverse()
        {

        }
    }
}