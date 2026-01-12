using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System.Configuration;
using Aruba.ServiceReferences;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFContract
{
    public class OPInsertContractSignatures : OperationBase<List<DTO.LegalContractSignatureInternal>,
        List<ReadModel.LegalContractSignature>, NullWorkflowOperationValidator<List<DTO.LegalContractSignatureInternal>>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPInsertContractSignatures(List<DTO.LegalContractSignatureInternal> parameter) : base(parameter) { }

        public override void Validate()
        {
        }

        public override void Run()
        {
            if (Parameter != null && Parameter.Any())
            {
                var leglModelInterface = new LEGL_ModelInterface(UserContext);
                var contractSignaturesToInsert = Parameter.Where(cs => cs.ContractCode == "PRV-INFO").ToList();
                foreach (var contractSignatureToInsert in contractSignaturesToInsert)
                {
                    leglModelInterface.AddLegalContractSignature(contractSignatureToInsert);
                }
            }
            
            //if (UserContext.CompanyCompatibilityLevel == Interfaces.Common.enCompatibilityLevel.OldArch)
            //    return;

            //LEGL_ModelInterface leglInterface = new LEGL_ModelInterface(UserContext);
            //LEGL_ReadModelInterface leglReadInterface = new LEGL_ReadModelInterface(UserContext);
            //Result = new List<ReadModel.LegalContractSignature>();
            //try
            //{
            //    List<int> contractSignatureIDs = new List<int>();

            //    Result = leglInterface.AddContractSignatures(Parameter, out contractSignatureIDs);

            //    SetObjectState<List<int>>(contractSignatureIDs);
            //}
            //catch (Exception e)
            //{
            //    throw new WorkflowOperationException(MessageCodesContract.ERR_CONTRACT_SIGNATURE_CREATE_FAILED)
            //    {
            //        SystemException = e
            //    };
            //}
        }



        public override void Reverse()
        {
            if (Result != null)
            {
                try
                {
                    var contractModel = new LEGL_ModelInterface(UserContext);

                    foreach (var item in GetObjectState<List<int>>())
                    {
                        contractModel.DeleteContractSignature(item);
                    }
                }
                catch (Exception e)
                {
                    throw new WorkflowOperationException(MessageCodesContract.ERR_CONTRACT_SIGNATURE_DELETE_FAILED)
                    {
                        SystemException = e
                    };
                }
            }
        }
    }
}