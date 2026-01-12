using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFContract
{
    public class OPSaveGDPRContractSignatures : OperationBase<InsertContractSignaturesRequest,
        List<GdprContractsConsensusDetail>, NullWorkflowOperationValidator<InsertContractSignaturesRequest>>
    {

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSaveGDPRContractSignatures(InsertContractSignaturesRequest parameter) 
            : base(parameter)
        {
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {            
            if(Parameter != null && Parameter.SetGDPRContractsConsensusRequest != null && Parameter.SetGDPRContractsConsensusRequest.Details.Any())
            {
                Result = Parameter.SetGDPRContractsConsensusRequest.Details;

                var leglModelInterface = new LEGL_ModelInterface(UserContext);

                leglModelInterface.SetGDPRContractsConsensus(Parameter.SetGDPRContractsConsensusRequest);
            }
        }
    }
}
