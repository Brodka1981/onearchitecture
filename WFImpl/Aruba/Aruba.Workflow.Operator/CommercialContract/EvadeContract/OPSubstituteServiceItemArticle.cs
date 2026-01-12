using System;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class OPSubstituteServiceItemArticle : OperationBase<DTO.ServiceItemSubstitutions, bool, NullWorkflowOperationValidator<DTO.ServiceItemSubstitutions>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPSubstituteServiceItemArticle(DTO.ServiceItemSubstitutions parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var modelInterface = new TECHNO_COMM_ModelInterface(UserContext);

                foreach (DTO.ServiceItemSubstitution item in Parameter.ServiceItemsToSubstitute)
                {
                    if (item.NewArticleId.HasValue)
                    {
                        modelInterface.SubstituteCommercialContractServiceItemArticle(item.CommContractsServicesItemsId, item.OldArticleId, item.NewArticleId.Value);
                    }
                    else
                    {
                        modelInterface.DeleteCommercialContractSubstitutionServiceItem(item.CommContractsServicesItemsId, item.OldArticleId);
                    }
                }

                Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTEVASION_SUBSTITUTION, e))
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