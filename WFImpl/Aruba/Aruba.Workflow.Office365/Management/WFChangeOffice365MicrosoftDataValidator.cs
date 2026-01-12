using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Provisioning.Gateway.DNSLookup;
using System.Linq;

namespace Aruba.Workflow.Office365.Management
{
    public class WFChangeOffice365MicrosoftDataValidator : WorkflowOperationValidatorBase<ChangeOffice365MicrosoftData>
    {
        private readonly DELIVERY_ReadModelInterface _deliveryInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoInterface;

        public WFChangeOffice365MicrosoftDataValidator() : base()
        {
            _deliveryInterface = new DELIVERY_ReadModelInterface(UserContext);
            _technoInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
        }

        public override void Validate(ChangeOffice365MicrosoftData body)
        {
            var office365Domain = body.PrimaryDomainName;
            var office365Username = body.ArubaAdminUserName; 
            var office365DomainLevelTypeId = body.DomainConfigurationTypeId; 

            
            if (string.IsNullOrEmpty(office365Domain))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365ORDER_WRONG_OFFICE365_USERNAME.AddPar("PrimaryDomainName is empty"));

            if (office365Domain.Contains(" "))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365ORDER_WRONG_OFFICE365_USERNAME.AddPar("PrimaryDomainName contains space"));


            if (office365Username == null || office365Domain == null)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365_SAVEORDER_DATA_REQUIRED);
            }

            if (!office365Username.Contains("@"))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365ORDER_WRONG_OFFICE365_USERNAME.AddPar("Char @ not found"));

            var splitted = office365Username.Split('@');
            var selectedUsername = splitted[0].Trim();
            var selectedSubdomain = splitted[1].Trim();

            if (string.IsNullOrEmpty(selectedUsername))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365ORDER_WRONG_OFFICE365_USERNAME.AddPar("selectedUsername is empty"));

            if (string.IsNullOrEmpty(selectedSubdomain))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365ORDER_WRONG_OFFICE365_USERNAME.AddPar("selectedSubdomain is empty"));

            if (selectedUsername.Contains(" "))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365ORDER_WRONG_OFFICE365_USERNAME.AddPar("selectedUsername contains space"));

            if (selectedSubdomain.Contains(" "))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365ORDER_WRONG_OFFICE365_USERNAME.AddPar("selectedSubdomain contains space"));

            if ( !System.Enum.IsDefined(typeof(Office365DomainTypes), office365DomainLevelTypeId))
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365_WRONG_OFFICE365_DOMAINTYPE.AddPar("DomainConfigurationTypeId unknown or empty"));


            var existentDeliveryDomainName = _deliveryInterface.GetOffice365ServiceByDomainName(office365Domain);
            if (existentDeliveryDomainName.Count > 0 && existentDeliveryDomainName.Any(d => d.Value != body.ServiceID))
            {
                throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365_SAVEORDER_DATA_DOMAIN_TAKEN);
            }


            if (Equals((Office365DomainTypes)office365DomainLevelTypeId, Office365DomainTypes.Third_Level_Aruba))
            {
                body.DomainConfigurationTypeId = (int)Office365DomainTypes.Third_Level_Aruba;
            }
            else
            {
                var domain = office365Domain;

                //Check that domain exists on DNS
                string output;
                var domainDnsExists = LookupService.CheckDomainExist(domain, out output);
                if (!domainDnsExists)
                    throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365_SAVEORDER_DATA_DOMAIN_NOT_EXISTS);

                //Check that domain is an Aruba domain
                var serviceManager = new ServiceReferences.ServiceManager();
                using (var domainProvider = serviceManager.GetDomainProviderService())
                {
                    body.DomainConfigurationTypeId = (int)Office365DomainTypes.Second_Level_Custom_Aruba_External_Dns;

                    var belongsToArubaResult = domainProvider.BelongsToAruba(domain);

                    if (belongsToArubaResult.Success)
                    {
                        if (string.IsNullOrEmpty(body.Login) || !body.Login.Contains("@aruba.it"))
                            throw new WorkflowOperationException(MessageCodesOffice365.VLD_OFFICE365_WRONG_ARUBA_LOGIN.AddPar(body.Login));

                        var domainLoginMatchResult = _technoInterface.CheckDomainLoginMatch(domain, body.Login);
                        if (domainLoginMatchResult)
                        {
                            body.DomainConfigurationTypeId = (int)Office365DomainTypes.Second_Level_Custom_Aruba;
                        }
                    }
                }
            }
        }
    }
}
