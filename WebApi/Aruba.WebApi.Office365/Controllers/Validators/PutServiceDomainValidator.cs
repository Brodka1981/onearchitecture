using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Provisioning.Gateway.DNSLookup;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Office365.Controllers.Domain
{
    public class PutServiceDomainValidator : ApiControllerValidatorBase<DTO.ChangeServiceDomain>
    {
        public PutServiceDomainValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.ChangeServiceDomain body)
        {
            var deliveryReadModel = new DELIVERY_ReadModelInterface(Controller.UserContext);            
            var commReadModel = new COMM_ReadModelInterface(Controller.UserContext);
            var technorailReadModel = new TECHNO_COMM_ReadModelInterface(Controller.UserContext);

            if (body == null)
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_PUT_SERVICE_DOMAIN_DATA_REQUIRED);

            int? ownerId = null;
            if (Controller.IsCustomer)
            {
                ownerId = commReadModel.GetIDLoginByLogin(Controller.UserContext.UserName);
            }

            var deliveryBody = deliveryReadModel.GetOffice365ServiceDetail(body.ServiceId, ownerId);
            if (deliveryBody == null)
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_GET_OFFICE365_SERVICE_BY_ID_FAILED);

            if (!string.IsNullOrEmpty(deliveryBody.PrimaryDomainName))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_PUT_SERVICE_DOMAIN_SERVICE_HAS_DOMAIN_ASSIGNED);

            string domainName = string.Empty;

            if (body.Variant == Office365DomainTypes.Second_Level_Custom_Aruba && body.DomainId != null)
            {
                var domains = technorailReadModel.GetActiveDomainsByLogin(Controller.UserContext.UserName);                
                if (!domains.Exists(d => d.DomainID == body.DomainId))
                    throw new WorkflowOperationException(MessageCodesOffice365.VLD_PUT_SERVICE_DOMAIN_WRONG_DOMAIN_ID);

                domainName = domains.Find(d => d.DomainID == body.DomainId).DomainName;
            }
            else if (body.Variant == Office365DomainTypes.Third_Level_Aruba)
            {
                var domains = deliveryReadModel.GetOffice365AvailableDomains(Controller.UserContext.CompanyID).Domains;
                if (!domains.Exists(d => d.Office365AvailableDomainsID == body.DomainId))
                    throw new WorkflowOperationException(MessageCodesOffice365.VLD_PUT_SERVICE_DOMAIN_WRONG_DOMAIN_ID);
                
                domainName = string.Format("{0}.{1}", body.SubDomainName, domains.Find(d => d.Office365AvailableDomainsID == body.DomainId).DomainName);                
            }
            else if (body.Variant == Office365DomainTypes.Second_Level_Custom_Aruba_External_Dns)
            {
                string output;
                if (!LookupService.CheckDomainExist(body.DomainName, out output))
                    throw new WorkflowOperationException(MessageCodesOffice365.VLD_PUT_SERVICE_DOMAIN_DOMAIN_IS_NOT_REGISTERED);

                domainName = body.DomainName;
            }

            if (deliveryReadModel.ExistsOffice365DomainName(domainName))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_PUT_SERVICE_DOMAIN_DOMAIN_NAME_EXISTS);            

        }
    }
}