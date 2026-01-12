using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.Workflow.Office365.Management
{
    public class OPChangeOffice365MicrosoftData : OperationBase<ChangeOffice365MicrosoftData, ChangeOffice365MicrosoftDataResult, ChangeOffice365MicrosoftDataValidator>
    {
        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }

        public OPChangeOffice365MicrosoftData(ChangeOffice365MicrosoftData parameter) : base(parameter)
        {
        }
        
        public override void Run()
        {
            try
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                try
                {
                    var recordTXT = string.Empty;
                    var recordTXTVerified = false;
                    var currentService = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(Parameter.ServiceID);

                    if (!Parameter.ResetRecordTXT)
                    {
                        recordTXT = currentService.RecordTXT;
                        recordTXTVerified = currentService.RecordTXTVerified;
                    }

                    var notes = GetDataDifferences(currentService, Parameter);
                    delivery_ModelInterface.BeginTransaction();
                    
                    delivery_ModelInterface.ChangeDomainNames(Parameter.ServiceID, Parameter.PrimaryDomainName);
                    delivery_ModelInterface.SetOffice365MicrosoftData(Parameter.ServiceID, 
                        Parameter.PartnerCenterCustomerPrimaryDomainName,
                        Parameter.PartnerCenterCustomerId,
                        Parameter.ArubaAdminPartnerCenterCustomerUserId,
                        Parameter.ArubaAdminUserName,
                        Parameter.CustomerAdminPartnerCenterCustomerUserId,
                        Parameter.CustomerAdminUserName,
                        Parameter.SubscriptionId,
                        recordTXT,
                        recordTXTVerified,
                        Parameter.DomainConfigurationTypeId);

                    delivery_ModelInterface.ChangeOffice365Status(Parameter.ServiceID, (int)Aruba.Business.ReadModel.Enums.ServiceStatuses.Activating, null, null, null, null, null, null, null, null);
                    
                    delivery_ModelInterface.InsertServiceNote(Parameter.ServiceID, notes, Parameter.Operator);
                    delivery_ModelInterface.CommitTransaction();
                }
                catch
                {
                    delivery_ModelInterface.RollbackTransaction();
                    throw;
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_CHANGE_OFFICE365_DOMAIN_NAMES_FAILED)
                {
                    SystemException = e
                };
            }
        }

        private static string GetDataDifferences(GetOffice365ServiceByServiceIDResult currentService, ChangeOffice365MicrosoftData parameter)
        {
            var result = new System.Text.StringBuilder("Dati modificati=");

            if (!string.Equals(currentService.PrimaryDomainName, parameter.PrimaryDomainName))
                result.AppendFormat("PrimaryDomainName:{0}{1}", currentService.PrimaryDomainName, Environment.NewLine);

            if (!string.Equals(currentService.UserNameMicrosoft, parameter.PartnerCenterCustomerPrimaryDomainName))
                result.AppendFormat("UserNameMicrosoft:{0}{1}", currentService.UserNameMicrosoft, Environment.NewLine);

            if (!string.Equals(currentService.ArubaAdminPartnerCenterCustomerUserId, parameter.ArubaAdminPartnerCenterCustomerUserId))
                result.AppendFormat("ArubaAdminPartnerCenterCustomerUserId:{0}{1}", currentService.ArubaAdminPartnerCenterCustomerUserId, Environment.NewLine);

            if (!string.Equals(currentService.ArubaAdminUserName, parameter.ArubaAdminUserName))
                result.AppendFormat("ArubaAdminUserName:{0}{1}", currentService.ArubaAdminUserName, Environment.NewLine);

            if (!string.Equals(currentService.CustomerAdminUserName, parameter.CustomerAdminUserName))
                result.AppendFormat("CustomerAdminUserName:{0}{1}", currentService.CustomerAdminUserName, Environment.NewLine);
            
            if (!string.Equals(currentService.PartnerCenterCustomerId, parameter.PartnerCenterCustomerId))
                result.AppendFormat("PartnerCenterCustomerId:{0}{1}", currentService.PartnerCenterCustomerId, Environment.NewLine);

            if (!string.Equals(currentService.CustomerAdminPartnerCenterCustomerUserId, parameter.CustomerAdminPartnerCenterCustomerUserId))
                result.AppendFormat("CustomerAdminPartnerCenterCustomerUserId:{0}{1}", currentService.CustomerAdminPartnerCenterCustomerUserId, Environment.NewLine);

            if (!string.Equals(currentService.SubscriptionId, parameter.SubscriptionId))
                result.AppendFormat("SubscriptionId:{0}{1}", currentService.SubscriptionId, Environment.NewLine);

            if (!string.Equals(currentService.DomainConfigurationTypeID, parameter.SubscriptionId))
                result.AppendFormat("DomainConfigurationTypeID:{0}{1}", currentService.DomainConfigurationTypeID, Environment.NewLine);

            return result.ToString();
        }

        public override void Reverse()
        {
        }
    }
}
