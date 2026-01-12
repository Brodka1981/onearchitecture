using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Common.Validators;
using DTO = Aruba.Business.DTO;
using System.Configuration;
using System.Linq;

namespace Aruba.WebApi.Office365.Controllers.Order
{
    public class PostOrderOffice365Validator : PostOrderValidator
    {
        public PostOrderOffice365Validator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(DTO.OrderInternal order)
        {
            base.Validate(order);
            
            if (order.IsRenewal)
            {
                if (order.IdToRenew.HasValue)
                {
                    var comm_ReadModelInterface = new COMM_ReadModelInterface(Controller.UserContext);
                    if (!comm_ReadModelInterface.IsRenewAllowedForService(order.IdToRenew.Value))
                        throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_RENEW_NOT_ALLOWED);

                    //Check if the MSCUST is not signed
                    var contractCodeMsCust = ConfigurationManager.AppSettings["OfficeMSCUST_ContractCode"];
                    if (order.ContractSignatures == null || !order.ContractSignatures.Any(c => c.ContractCode == contractCodeMsCust))
                    {
                        var leglModelInterface = new LEGL_ReadModelInterface(Controller.UserContext);
                        var signedContracts = leglModelInterface.GetLegalContractSignaturesByIdLogin(Controller.UserContext.IDLoginTechnorail.Value);
                        if (signedContracts == null || !signedContracts.Any(c => c.ContractCode == contractCodeMsCust))
                        {
                            throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365_CONTRACT_NOT_SIGNED.AddPar(contractCodeMsCust));
                        }
                    }
                }
            }
        }        
    }
}