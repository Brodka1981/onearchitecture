using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.ReadModel.GDPR;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFContract
{
    public class OPDeleteMarketingConsensus : OperationBase<DTO.DeleteMarketingConsensusRequest, bool, NullWorkflowOperationValidator<DTO.DeleteMarketingConsensusRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPDeleteMarketingConsensus(DTO.DeleteMarketingConsensusRequest parameter) : base(parameter)
        {
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            var lglModelInterface = new LEGL_ModelInterface(UserContext);
            var custReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);

            var customer = custReadModel.GetCustomerByID(Parameter.CustomerId);

            var customerIdsWithSameEmail = custReadModel.GetCustomerIdsByEmail(customer.Email);

            lglModelInterface.RemoveMarketingConsensus(
                referencesId: customerIdsWithSameEmail,
                removeMagNewsConsensus: Parameter.UnsubscribeFromMagnews,
                magNewsContactId: Parameter.CustomerId.ToString(),
                magnewsMailHash: Parameter.CustomerEmailSha256,
                referenceTypeCode: ServiceReferences.GDPRService.ContractsConsensusReferenceType.CustomerId,
                userName: customer.UserName,
                ipAddress: ClientIP);
        }
    }
}
