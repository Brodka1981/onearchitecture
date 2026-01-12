using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.Office365.Models;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Provisioning;
using System;

namespace Aruba.Workflow.Office365.Management
{
    public class OPSyncOffice365MicrosoftData : OperationBase<SyncOffice365MicrosoftData, SyncOffice365MicrosoftDataResult, OPSyncOffice365MicrosoftDataValidator>
    {
        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }

        public OPSyncOffice365MicrosoftData(SyncOffice365MicrosoftData parameter) : base(parameter)
        {
        }
        
        public override void Run()
        {
            var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
            var tecno = new TECHNO_SERV_ReadModelInterface(null);


            try
            {
                using (var office365ProvisioningHelper = new Office365ProvisioningHelper(this.UserContext, this.ClientIP, this.ParentWorkflow.IsAsync))
                {

                    // 1) get current service data
                    var currentService = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(Parameter.ServiceID);

                    // 2) search for microsoft service Provisioning Data
                    var provisioningData = office365ProvisioningHelper.Map(currentService);

                    Office365InternalCerberoTenantsResult office365InternalCerberoTenantResult = delivery_ReadModelInterface.GetOffice365InternalCerberoTenant(provisioningData.PartnerCenterCustomerId);
                    string refreshTokenGraph = office365InternalCerberoTenantResult != null ? tecno.GetServicePasswordCerberoConcatenation(CerberoServiceType.Office365, office365InternalCerberoTenantResult.InternalCerberoTenantID) : null;
                    provisioningData.Office365RefreshTokenGraph = refreshTokenGraph;
                    provisioningData.Office365InternalCerberoTenantID = office365InternalCerberoTenantResult.InternalCerberoTenantID;

                    provisioningData = office365ProvisioningHelper.GetProvisioningDataFromMicrosoft(provisioningData);

                    if (provisioningData == null || provisioningData.PartnerCenterCustomerId == null)
                        throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365_NO_MICROSOFT_ID_FOUND);

                    // 3) Map Provisioning Data from Microsoft
                    var updatedProvisioningData = new ProvisioningData()
                    {
                        ServiceID = currentService.ServiceID,
                        PartnerCenterCustomerPrimaryDomainName = provisioningData.PartnerCenterCustomerPrimaryDomainName ?? currentService.UserNameMicrosoft,
                        PartnerCenterCustomerId = provisioningData.PartnerCenterCustomerId ?? currentService.PartnerCenterCustomerId,
                        ArubaAdminPartnerCenterCustomerUserId = provisioningData.ArubaAdminPartnerCenterCustomerUserId ?? currentService.ArubaAdminPartnerCenterCustomerUserId,
                        ArubaAdminUserName = provisioningData.ArubaAdminUserName ?? currentService.ArubaAdminUserName,
                        CustomerAdminPartnerCenterCustomerUserId = provisioningData.CustomerAdminPartnerCenterCustomerUserId ?? currentService.CustomerAdminPartnerCenterCustomerUserId,
                        CustomerAdminUserName = provisioningData.CustomerAdminUserName ?? currentService.CustomerAdminUserName,
                        SubscriptionId = provisioningData.SubscriptionId ?? currentService.SubscriptionId,
                        Office365DomainName = provisioningData.Office365DomainName ?? currentService.PrimaryDomainName,
                        Office365DomainNameVerificationLabel = provisioningData.Office365DomainNameVerificationLabel ?? currentService.RecordTXT,
                        Office365DomainNameVerified = !string.IsNullOrWhiteSpace(provisioningData.Office365DomainNameVerificationLabel) ? provisioningData.Office365DomainNameVerified : currentService.RecordTXTVerified,
                        DomainConfigurationTypeID = currentService.DomainConfigurationTypeID.Value
                    };

                    var notes = GetDataDifferences(currentService, updatedProvisioningData);

                    // 4) update current data
                    try
                    {
                        delivery_ModelInterface.BeginTransaction();
                        delivery_ModelInterface.ChangeDomainNames(Parameter.ServiceID, updatedProvisioningData.Office365DomainName);
                        delivery_ModelInterface.SetOffice365MicrosoftData(updatedProvisioningData.ServiceID,
                                updatedProvisioningData.PartnerCenterCustomerPrimaryDomainName,
                                updatedProvisioningData.PartnerCenterCustomerId,
                                updatedProvisioningData.ArubaAdminPartnerCenterCustomerUserId,
                                updatedProvisioningData.ArubaAdminUserName,
                                updatedProvisioningData.CustomerAdminPartnerCenterCustomerUserId,
                                updatedProvisioningData.CustomerAdminUserName,
                                updatedProvisioningData.SubscriptionId,
                                updatedProvisioningData.Office365DomainNameVerificationLabel,
                                updatedProvisioningData.Office365DomainNameVerified,
                                updatedProvisioningData.DomainConfigurationTypeID);

                        // 5) Save NOTE
                        delivery_ModelInterface.InsertServiceNote(Parameter.ServiceID, notes, Parameter.Operator);
                        delivery_ModelInterface.CommitTransaction();

                        // 6) Set WF Result
                        this.Result = new SyncOffice365MicrosoftDataResult()
                        {
                            ArubaAdminPartnerCenterCustomerUserId = updatedProvisioningData.ArubaAdminPartnerCenterCustomerUserId,
                            ArubaAdminUserName = updatedProvisioningData.ArubaAdminUserName,
                            CustomerAdminPartnerCenterCustomerUserId = updatedProvisioningData.CustomerAdminPartnerCenterCustomerUserId,
                            CustomerAdminUserName = updatedProvisioningData.CustomerAdminUserName,
                            DomainConfigurationTypeId = updatedProvisioningData.DomainConfigurationTypeID,
                            PartnerCenterCustomerId = updatedProvisioningData.PartnerCenterCustomerId,
                            PartnerCenterCustomerPrimaryDomainName = updatedProvisioningData.PartnerCenterCustomerPrimaryDomainName,
                            PrimaryDomainName = updatedProvisioningData.Office365DomainName,
                            SubscriptionId = updatedProvisioningData.SubscriptionId
                        };
                    }
                    catch
                    {
                        delivery_ModelInterface.RollbackTransaction();
                        throw;
                    }
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_SYNC_OFFICE365_DATA_FAILED.AddPar(e.Message))
                {
                    SystemException = e
                };
            }
            
        }

        private static string GetDataDifferences(GetOffice365ServiceByServiceIDResult currentService, ProvisioningData msData)
        {
            var result = new System.Text.StringBuilder();
            
            if (!string.Equals(currentService.PrimaryDomainName, msData.Office365DomainName))
                result.AppendFormat("PrimaryDomainName:{0}{1}", currentService.PrimaryDomainName, Environment.NewLine);

            if (!string.Equals(currentService.UserNameMicrosoft, msData.PartnerCenterCustomerPrimaryDomainName))
                result.AppendFormat("UserNameMicrosoft:{0}{1}", currentService.UserNameMicrosoft, Environment.NewLine);

            if (!string.Equals(currentService.ArubaAdminPartnerCenterCustomerUserId, msData.ArubaAdminPartnerCenterCustomerUserId))
                result.AppendFormat("ArubaAdminPartnerCenterCustomerUserId:{0}{1}", currentService.ArubaAdminPartnerCenterCustomerUserId, Environment.NewLine);

            if (!string.Equals(currentService.ArubaAdminUserName, msData.ArubaAdminUserName))
                result.AppendFormat("ArubaAdminUserName:{0}{1}", currentService.ArubaAdminUserName, Environment.NewLine);

            if (!string.Equals(currentService.CustomerAdminUserName, msData.CustomerAdminUserName))
                result.AppendFormat("CustomerAdminUserName:{0}{1}", currentService.CustomerAdminUserName, Environment.NewLine);

            if (!string.Equals(currentService.PartnerCenterCustomerId, msData.PartnerCenterCustomerId))
                result.AppendFormat("PartnerCenterCustomerId:{0}{1}", currentService.PartnerCenterCustomerId, Environment.NewLine);

            if (!string.Equals(currentService.CustomerAdminPartnerCenterCustomerUserId, msData.CustomerAdminPartnerCenterCustomerUserId))
                result.AppendFormat("CustomerAdminPartnerCenterCustomerUserId:{0}{1}", currentService.CustomerAdminPartnerCenterCustomerUserId, Environment.NewLine);

            if (!string.Equals(currentService.RecordTXT, msData.Office365DomainNameVerificationLabel))
                result.AppendFormat("RecordTXT:{0}{1}", currentService.RecordTXT, Environment.NewLine);

            if (!string.Equals(currentService.RecordTXTVerified, msData.Office365DomainNameVerified))
                result.AppendFormat("RecordTXTVerified:{0}{1}", currentService.RecordTXTVerified, Environment.NewLine);

            if (!string.Equals(currentService.SubscriptionId, msData.SubscriptionId))
                result.AppendFormat("SubscriptionId:{0}{1}", currentService.SubscriptionId, Environment.NewLine);

            if (!string.Equals(currentService.DomainConfigurationTypeID, msData.DomainConfigurationTypeID))
                result.AppendFormat("DomainConfigurationTypeID:{0}{1}", currentService.DomainConfigurationTypeID, Environment.NewLine);

            return !string.IsNullOrWhiteSpace(result.ToString()) 
                    ? "Sincronizzazione Microsoft : Dati modificati=" + result.ToString() 
                    : "Sincronizzazione Microsoft : Dati NON modificati";
        }

        public override void Reverse()
        {
        }
    }
}
