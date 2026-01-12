using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;

namespace Aruba.Workflow.Office365.Management.Operations
{
    public class OPChangeOffice365Domain : OperationBase<ChangeServiceDomain, bool, NullWorkflowOperationValidator<ChangeServiceDomain>>
    {
        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }

        public OPChangeOffice365Domain(ChangeServiceDomain parameter)
            : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
                var deliveryReadModel = new DELIVERY_ReadModelInterface(UserContext);
                var commReadModel = new COMM_ReadModelInterface(UserContext);
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                var domains = new GetOffice365DomainsResult();
                domains.ArubaDomains = deliveryReadModel.GetOffice365AvailableDomains(UserContext.CompanyID).Domains;
                domains.RegisteredDomains = technorailReadModel.GetActiveDomainsByLogin(UserContext.UserName);

                var office365Service = deliveryReadModel.GetOffice365ServiceByServiceID(this.Parameter.ServiceId);
                if (office365Service == null)
                    throw new WorkflowOperationException(MessageCodesOffice365.ERR_GET_OFFICE365_SERVICE_BY_ID_FAILED);

                if (this.Parameter.DomainId.HasValue && (this.Parameter.Variant == Office365DomainTypes.Second_Level_Custom_Aruba))
                {
                    var registeredDomainFound = domains.RegisteredDomains.Where(e => e.DomainID == this.Parameter.DomainId).FirstOrDefault();
                    if (registeredDomainFound != null)
                    {
                        if (commReadModel.IsDomainUseExternalDns(registeredDomainFound.DomainName))
                            office365Service.DomainConfigurationTypeID = (int)Office365DomainTypes.Second_Level_Custom_Aruba_External_Dns;
                        else
                            office365Service.DomainConfigurationTypeID = (int)Office365DomainTypes.Second_Level_Custom_Aruba;

                        office365Service.PrimaryDomainName = registeredDomainFound.DomainName;
                        office365Service.CustomerAdminUserName = string.Format("{0}@{1}", this.Parameter.AdminName, registeredDomainFound.DomainName);
                    }
                }
                else if (this.Parameter.Variant == Office365DomainTypes.Third_Level_Aruba)
                {
                    var arubaDomainFound = domains.ArubaDomains.Where(e => e.Office365AvailableDomainsID == this.Parameter.DomainId).FirstOrDefault();
                    if (arubaDomainFound != null)
                    {
                        office365Service.PrimaryDomainName = string.Format("{0}.{1}", this.Parameter.SubDomainName, arubaDomainFound.DomainName);
                        office365Service.CustomerAdminUserName = string.Format("{0}@{1}", this.Parameter.AdminName, office365Service.PrimaryDomainName);
                    }

                    office365Service.DomainConfigurationTypeID = (int)Office365DomainTypes.Third_Level_Aruba;
                }
                else if (this.Parameter.Variant == Office365DomainTypes.Second_Level_Custom_Aruba_External_Dns && !string.IsNullOrEmpty(this.Parameter.DomainName))
                {
                    office365Service.DomainConfigurationTypeID = (int)Office365DomainTypes.Second_Level_Custom_Aruba_External_Dns;
                    office365Service.PrimaryDomainName = this.Parameter.DomainName;
                    office365Service.CustomerAdminUserName = string.Format("{0}@{1}", this.Parameter.AdminName, this.Parameter.DomainName);
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesOffice365.ERR_CHANGE_OFFICE365_SERVICES_NOTFOUND_DOMAIN_VARIANT);
                }

                delivery_ModelInterface.BeginTransaction();
                delivery_ModelInterface.UpdateOffice365Service(office365Service.ServiceID,
                                                                office365Service.DomainConfigurationTypeID.Value,
                                                                office365Service.CustomerAdminUserName,
                                                                office365Service.PrimaryDomainName);

                delivery_ModelInterface.ChangeOffice365Status(office365Service.ServiceID, (int)ServiceStatuses.Activating, null, null, null, null, null, null, null, null);
                delivery_ModelInterface.InsertServiceNote(office365Service.ServiceID, string.Format("Dominio {0} configurato dal cliente", office365Service.PrimaryDomainName), UserContext.UserName);

                delivery_ModelInterface.CommitTransaction();
                this.Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_CHANGE_OFFICE365_DOMAIN_NAMES_FAILED)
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