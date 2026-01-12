using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using Aruba.Business.DTO;
using DTO = Aruba.Business.DTO;
using ReadModels = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Model
{
    public partial class TECHNO_COMM_ModelInterface
    {
        public TransationResult InsertCommercialContractDedicatedServer(string serverPassword, string serverName, int? loginID, int? loginTempID, int? anagIntID, int? artBandaID, int? artSoID, bool? purchasedServer, int? articleServiceID)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_CommercialContracts_InsertDedicatedServer(serverPassword, serverName, loginID, loginTempID, anagIntID, artBandaID, artSoID, purchasedServer, articleServiceID, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public void UpdateCommercialContractOrderItemForUpgrade(int itemId, int duration, decimal price, decimal futurePrice)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateOrderItemForUpgrade(itemId, duration, price, futurePrice);
        }

        public int InsertCommercialContract(CommercialContract contract, string createdBy, DateTime createdOn)
        {
            var result = new ObjectParameter("ContractID", typeof(int));
            dal.ArubaTechnorailContext.USP_CommercialContracts_InsertContract(contract.CompanyId, contract.BrandId, contract.LoginId, contract.ContractCode,
                contract.IsDraft, contract.IsDummy, contract.ContractDate, contract.ContractDurationMonth, contract.IsAutoRenew, contract.RenewDurationMonth,
                contract.PaymentTermId, contract.OneTimePaymentTermId, contract.BillingTypeId, contract.SendMailToCustomer, contract.IsBillingBody, contract.BillingNote,
                contract.IsBillingLocked, contract.AccountingCode, contract.SalesOperatorAddressId, contract.OfferCode, contract.ContractEmail, createdBy, createdOn,
                contract.NegotiationInProgress, contract.RenewalFromCustomerArea, contract.IsBillingPostponed,contract.IsFlexible, contract.OfferCodeCurrent,contract.IdDocumento,contract.CodiceCIG, contract.IsBillingManually, result);

            return (int)result.Value;
        }

        public int SaveCommercialContractService(CommercialContractService service, int contractId, int contractVersionId, string savedBy, DateTime savedOn)
        {
            var servicesResult = new ObjectParameter("resultId", typeof(int));
            dal.ArubaTechnorailContext.USP_CommercialContracts_SaveContractService(contractId, service.ServiceId, contractVersionId, (int)service.ServiceType,
                service.ServiceArticleId, service.Description, service.PriceOneTime, service.PriceMonthly, service.Note,
                service.Quantity, service.HasPricesInItemsDetail, null, service.IdPosizioneSAP, savedOn, savedBy, servicesResult);

            return (int)servicesResult.Value;
        }

        public void SaveCommercialContractServiceItem(CommercialContractServiceItem serviceItem, int contractServiceId, string savedBy, DateTime savedOn)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SaveContractServiceItem(contractServiceId, serviceItem.ServiceItemId, serviceItem.ArticleId,
                serviceItem.Description, serviceItem.Quantity, serviceItem.ProductCode, serviceItem.IsBaseConfig,
                serviceItem.IsMasterServiceArticle, serviceItem.IsDiscountArticle, serviceItem.IsBundle, serviceItem.PriceOneTime, serviceItem.PriceMonthly, serviceItem.IdPosizioneSAP,
                serviceItem.ActivationDate,serviceItem.ExpirationDate,serviceItem.IdPosizioneSAPRif,savedOn, savedBy);
        }
        public void UpdateCommercialContractServiceItemActivationDate(int contractServiceId, int? serviceItemId, DateTime? activationDate, DateTime? expirationDate,  string savedBy, DateTime savedOn)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateContractServiceItemActivationDate(contractServiceId, serviceItemId, activationDate, expirationDate, savedOn, savedBy);
        }
        public void InsertCommercialContractNote(int contractId, string noteContent, string createdBy, DateTime createdOn)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_InsertContractNote(contractId, noteContent, createdBy, createdOn);
        }

        public void UpdateCommercialContractNote(int noteId, string noteContent, string modifiedBy, DateTime modifiedOn)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateContractNote(noteId, noteContent, modifiedBy, modifiedOn);
        }

        public void DeleteCommercialContractNote(int noteId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_DeleteContractNote(noteId);
        }

        public ReadModels.CommercialContractUpdateResult UpdateCommercialContract(CommercialContractUpdate contract, DateTime? newExpirationDate, string modifiedBy, DateTime modifiedOn)
        {
            var lastVersionId = new ObjectParameter("CurrentLastVersionID", typeof(int));
            var contractMappings = dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateContract(contract.CompanyId, contract.BrandId, contract.LoginId,
                contract.ContractId, contract.ContractCode, contract.IsDraft, contract.IsDummy, contract.ContractDate, contract.ContractDurationMonth,
                newExpirationDate, contract.IsAutoRenew, contract.RenewDurationMonth, contract.PaymentTermId, contract.OneTimePaymentTermId, contract.BillingTypeId,
                contract.SendMailToCustomer, contract.IsBillingBody, contract.BillingNote, contract.ForceNewVersion, contract.IsBillingLocked, contract.AccountingCode,
                contract.SalesOperatorAddressId, contract.OfferCode, contract.ContractEmail, modifiedBy, modifiedOn, contract.NegotiationInProgress,
                contract.RenewalFromCustomerArea, contract.IsBillingPostponed,contract.IsFlexible, contract.OfferCodeCurrent, contract.IdDocumento,contract.CodiceCIG, contract.ForcedActivationDate,contract.IsBillingManually, lastVersionId).ToList();

            return new ReadModels.CommercialContractUpdateResult
            {
                LastVersionId = (int)lastVersionId.Value,
                ContractMappings = contractMappings.Select(mapping => new ReadModels.CommercialContractUpdateMapping
                {
                    OldServiceId = mapping.OldCommContractsServicesID,
                    NewServiceId = mapping.NewCommContractsServicesID,
                    OldServiceItemId = mapping.OldCommContractsServicesItemsID,
                    NewServiceItemId = mapping.NewCommContractsServicesItemsID
                }).ToList()
            };
        }

        public void UpdateCommercialContractNoteFlags(int contractId, bool isBillingBody, string billingNote, string offerCode, string contractEmail, bool sendMailToCustomer, int? salesOperatorAddressId, bool? negotiationInProgress, bool? renewalFromCustomerArea,string idDocumento, string codiceCig,bool? isBillingManually)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateContractNoteFlags(contractId, billingNote, isBillingBody, offerCode, contractEmail, salesOperatorAddressId, sendMailToCustomer, negotiationInProgress, renewalFromCustomerArea,idDocumento,codiceCig,isBillingManually);
        }

        public void ClearCommercialContractDetails(int contractId, DateTime modificationDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_ClearContractDetails(contractId, modificationDate);
        }

        public void UpdateCommercialContractStatus(int contractId, int statusId, int? versionId = null, bool? isAutoRenew = null, DateTime? changeStatusDate= null)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateContractStatus(contractId, statusId, versionId, isAutoRenew, changeStatusDate);
        }

        public void DeleteCommercialContract(int contractId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_DeleteContract(contractId);
        }

        public void DeleteRichiestaSAP(int richiestaId)
        {
           dal.ArubaTechnorailContext.USP_CommContractsSAP_DeleteRichiesta(richiestaId);
        }

        public void InsertCommercialContractAttachment(int contractId, string filename, string internalFilename, DateTime? uploadDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_InsertContractAttachment(contractId, filename, internalFilename, uploadDate);
        }

        public void ClearCommercialContractAttachments(int contractId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_ClearContractAttachments(contractId);
        }

        public void InsertCommercialContractMultiorder(string contractCode, int commContractsVersionID, string multiOrderId, DTO.Enums.CommContractsRequestSavingType savingType)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_InsertMultiOrder(contractCode, commContractsVersionID, multiOrderId, (int)savingType);
        }

        public void UpdateCommercialContractNextRenewServiceDate(string contractCode, DateTime? NextRenewServiceDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateNextRenewServiceDate(contractCode, NextRenewServiceDate);
        }

        public bool PickCommercialContract(string commContractsCode)
        {
            var successValue = new ObjectParameter("Success", typeof(int));
            dal.ArubaTechnorailContext.USP_CommercialContracts_PickContract(commContractsCode, successValue);
            return Convert.ToBoolean(successValue.Value);
        }

        public void UnpickCommercialContract(string commContractsCode)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UnpickContract(commContractsCode);
        }

        public void SetCommercialContractHasPendingUpgrade(string contractCode, int versionId, bool flag)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SetHasPendingUpgrade(contractCode, versionId, flag);
        }

        public void SetCommercialContractEvasionStatus(string contractCode, int versionId, DTO.Enums.CommContractsEvasionStatus? evasionStatus)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SetEvasionStatus(contractCode, versionId, (int?)evasionStatus);
        }

        public void InsertCommercialContractOrderItem(int serviceItemId, int itemId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_AddOrderItem(serviceItemId, itemId);
        }

        public void DeleteCommercialContractOrderItem(int serviceItemId, int itemId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_DeleteOrderItem(serviceItemId, itemId);
        }

        public void UpdateCommercialContractServiceItemResource(int serviceItemId, string resourceCode, DateTime? assignDate, bool? isCustomProduct)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateServiceItemResources(serviceItemId, resourceCode, assignDate, isCustomProduct);
        }

        public void SaveCommercialContractServiceItemEvasion(int contractId, int contractVersionId, int? currentServiceItemId, int? previousServiceItemId, bool isEvaded, bool isUpgraded, bool isDowngraded)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_InsertServiceItemEvasion(contractId, contractVersionId, currentServiceItemId, previousServiceItemId, isEvaded, isUpgraded, isDowngraded);
        }

        public void SetCommercialContractServiceItemEvasion(int contractId, int contractVersionId, int? currentServiceItemId, int? previousServiceItemId, DateTime evasionDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SetServiceItemEvasion(contractId, contractVersionId, currentServiceItemId, previousServiceItemId, evasionDate);
        }

        public void UpdateCommercialContractServiceEvadedQuantity(int contractServiceId, int quantityChange)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateServiceEvadedQuantity(contractServiceId, quantityChange);
        }

        public void UpdateCommercialContractServiceItemEvadedQuantity(int contractItemId, int quantityChange)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateServiceItemEvadedQuantity(contractItemId, quantityChange);
        }

        public void UpdateCommercialContractEvasionActivationDates(int orderItemId, DateTime evasionDate, DateTime startDate, DateTime endDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateEvasionActivationDates(orderItemId, evasionDate, startDate, endDate);
        }

        public void UpdateCommercialContractEvasionDedicatedServerBandwidth(int serverId, int? articleId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateEvasionDedicatedServerBandwidth(serverId, articleId);
        }

        public void UpdateCommercialContractEvasionDedicatedServerOperatingSystem(int serverId, int? articleId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateEvasionDedicatedServerOperatingSystem(serverId, articleId);
        }

        public void InsertCommercialContractEvasionDedicatedServerItem(int serverId, int orderItemId, int? articleId, int? serviceArticleId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_InsertEvasionDedicatedServerItem(serverId, orderItemId, articleId, serviceArticleId);
        }

        public void DeleteCommercialContractEvasionDedicatedServerItem(int serverId, int? articleId, int quantityToDelete)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_DeleteEvasionDedicatedServerItem(serverId, articleId, quantityToDelete);
        }

        public void UpdateCommercialContractEvasionDedicatedServerActivation(int serverId, DateTime activationDate, DateTime expirationDate, string serverName)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateEvasionDedicatedServerActivation(serverId, activationDate, expirationDate, serverName);
        }

        public void UpdateCommercialContractEvasionAssignedServiceActivationDate(int contractServiceId, int serviceId, DateTime activationDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateEvasionAssignedServiceActivationDate(contractServiceId, serviceId, activationDate);
        }

        public void UpdateCommercialContractEvasionAssignedServiceExpirationDate(int contractId, int serviceId, DateTime expirationDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateEvasionAssignedServiceExpirationDate(contractId, serviceId, expirationDate);
        }

        public void UpdateCommercialContractPaymentPrice(int paymentId, decimal totalPrice)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdatePricePagamenti(paymentId, totalPrice);
        }

        public void UpdateCommercialContractEffectiveDate(int contractId, int versionId, DateTime effectiveDate, DateTime? expirationDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateEvasionContractEffectiveDate(contractId, versionId, effectiveDate, expirationDate);
        }

        public void UpdateCommercialContractEvasionStatus(string contractCode, int versionId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateContractEvasionStatus(contractCode, versionId);
        }

        public int RenewCommercialContract(string contractCode, int? newDuration, DateTime newExpirationDate, string createdBy, DateTime createdOn)
        {
            var currentLastVersionID = new ObjectParameter("currentLastVersionID", typeof(int));
            dal.ArubaTechnorailContext.USP_CommercialContracts_ContractRenew(contractCode, newDuration, newExpirationDate, createdBy, createdOn, currentLastVersionID);

            return (int)currentLastVersionID.Value;
        }

        public void SetCommercialContractAutoRenew(int? contractId, bool isAutomaticRenewalEnabled, string modifiedBy)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SetAutoRenew(contractId, isAutomaticRenewalEnabled, modifiedBy, DateTime.UtcNow);
        }

        public void SetCommercialContractInvoicingDepartmentState(int contractId, int versionId, bool isInvoicingDepartmentOk, string modifiedBy)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SetContractInvoicingDepartmentState(contractId, versionId, isInvoicingDepartmentOk, modifiedBy, DateTime.UtcNow);
        }

        public void SetCommercialContractMultiorderCancelled(string multiorderId, bool cancelled)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SetMultiOrderCancelled(multiorderId, cancelled);
        }

        public void DeleteCommercialContractAssignedService(string contractCode, int versionId, int serviceId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_DeleteAssignedService(contractCode, versionId, serviceId);
        }

        public int DuplicateCommercialContract(int contractId, string newContractCode, DateTime newContractDate, string createdBy, DateTime createdOn, bool includeNotes)
        {
            var result = new ObjectParameter("NewContractId", typeof(int));
            dal.ArubaTechnorailContext.USP_CommercialContracts_DuplicateContract(contractId, newContractCode, newContractDate, createdBy, createdOn, includeNotes, result);

            return (int)result.Value;
        }

        public void EvasionDedicatedServerItem(int serviceId, DateTime dataScadenza)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_EvasionDedicatedServerItem(serviceId, dataScadenza);
        }

        public void InsertCommercialContractServiceMetadata(int contractServiceId, string key, string value)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_InsertContractServiceMetadata(contractServiceId, key, value);
        }

        public void SetCommercialContractMetadataForServiceAsReady(int contractServiceId, bool isMetadataReady)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_MarkMetadataForServiceAsReady(contractServiceId, isMetadataReady);
        }

        public void UpdateCommercialContractServiceMetadata(int serviceId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateServiceMetadata(serviceId);
        }

        public void InsertCommercialContractOperatorAddress(string email, bool isAccounting, bool isCustomerCare, bool isOperator, bool isSeller)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_InsertCommContractsOperatorsAddresses(email, isAccounting, isCustomerCare, isOperator, isSeller);
        }

        public void UpdateCommercialContractOperatorAddress(int operatorAddressId, string email, bool isAccounting, bool isCustomerCare, bool isOperator, bool isSeller)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateCommContractsOperatorsAddresses(operatorAddressId, email, isAccounting, isCustomerCare, isOperator, isSeller);
        }

        public void DeleteCommercialContractOperatorAddress(int operatorAddressId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_DeleteCommContractsOperatorsAddresses(operatorAddressId);
        }

        public void SubstituteCommercialContractServiceItemArticle(int serviceItemId, int oldArticleId, int newArticleId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SubstituteServiceItemArticle(serviceItemId, oldArticleId, newArticleId);
        }

        public void DeleteCommercialContractSubstitutionServiceItem(int serviceItemId, int oldArticleId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_DeleteServiceItem(serviceItemId, oldArticleId);
        }

        public void SaveCommercialContractResourceCodeStatus(string resourceCode, ReadModels.Enums.CommercialContractServiceStatus serviceStatus)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SaveResourceCodeStatus(resourceCode, (int)serviceStatus);
        }

        public List<CommercialContractUpdatedResource> UpdateCommercialContractResourceStatusByServiceId(int serviceId, ReadModels.Enums.CommercialContractServiceStatus serviceStatus)
        {
            return dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateResourceStatusByServiceId(serviceId, (int)serviceStatus)
                .Select(resource => new CommercialContractUpdatedResource
                {
                    ResourceCode = resource.ResourceCode,
                    LoginID = resource.LoginID.Value,
                    ArticleID = resource.ArticleID.Value
                }).ToList();
        }

        public CommercialContractUpdatedResource UpdateCommercialContractResourceStatusByServiceItemId(int serviceItemId, ReadModels.Enums.CommercialContractServiceStatus serviceStatus)
        {
            CommercialContractUpdatedResource result = null;
            var resource = dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateResourceStatusByServiceItemId(serviceItemId, (int)serviceStatus).SingleOrDefault();

            if (resource != null)
            {
                result = new CommercialContractUpdatedResource
                {
                    ResourceCode = resource.ResourceCode,
                    LoginID = resource.LoginID.Value,
                    ArticleID = resource.ArticleID.Value
                };
            }

            return result;
        }

        public void UpdateCommercialContractsDeprovisioningStatus()
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateContractsDeprovisioningStatus();
        }

        public void FixCommercialContractInvalidData(string contractCode)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_FixInvalidData(contractCode);
        }

        public void InsertCommercialContractAssignedServiceOrder(int contractServiceId, int orderId, string multiOrder)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_AddOrderToService(contractServiceId, orderId, multiOrder);
        }

        public void InsertOrUpdateCommercialContractAssignedService(int contractServiceId, int serviceId, DateTime? expirationDate, int statusId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_AddOrUpdateAssignedService(contractServiceId, serviceId, expirationDate, statusId);
        }

        public void UpdateCommercialContractDuration(int contractId, int versionId, int newDuration, DateTime? newExpirationDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateContractDuration(contractId, versionId, newDuration, newExpirationDate);
        }

        public void ClearCommercialContractMultiorderNewResources(string multiorderId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_ClearMultiOrderNewResources(multiorderId);
        }

        public void SetCommercialContractItemInvoicingClosed(int itemId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SetItemInvoicingClosed(itemId);
        }

        public void SetCommercialContractOrderItemBillingLocked(int itemId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SetOrderItemBillingLocked(itemId);
        }

        public void SetCommercialContractServiceItemActive(int itemId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SetServiceItemActive(itemId);
        }

        public int MigrateCommercialContract(int contractId, string newContractCode, DateTime newContractDate, int newDuration, DateTime newEffectiveDate, DateTime newExpirationDate, DateTime newNextRenewServiceDate, int newLoginId, string createdBy, DateTime createdOn)
        {
            var result = new ObjectParameter("NewContractId", typeof(int));
            dal.ArubaTechnorailContext.USP_CommercialContracts_MigrateContract(contractId, newContractCode, newContractDate, newDuration, newEffectiveDate, newExpirationDate, newNextRenewServiceDate, newLoginId, createdBy, createdOn, result);
            return (int)result.Value;
        }

        public void SetCommercialContractCloudComputingOwner(int cloudComputingId, int loginId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SetCloudComputingOwner(cloudComputingId, loginId);
        }

        public void SetCommercialContractServicesOwner(int contractId, int loginId)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SetContractServicesOwner(contractId, loginId);
        }

        public void SaveCommercialContractMigrationInfo(int contractId, string newContractCode, int? newLoginId, int? cloudComputingId,DateTime? migrationDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_SaveContractMigrationInfo(contractId, newContractCode, newLoginId, cloudComputingId,migrationDate);
        }
        public void InsertOrUpdateCommContractsSAPSubentriPosizioniSAP(int? iDContratto=null, int? iDVersione=null, bool? isChild=null, int? correlationID=null, int? idPosizioneSAP=null)
        {
            dal.ArubaTechnorailContext.USP_CommContractsSAP_AddOrUpdateSubentriPosizioniSAP(iDContratto, iDVersione, isChild, correlationID, idPosizioneSAP);

        }
        public void DeleteCommContractsSAPSubentriPosizioniSAP(int? idContratto=null, int? idVersione=null, bool? isChild=null, int? CorrelationID=null)
        {
            dal.ArubaTechnorailContext.USP_CommContractsSAP_DeleteSubentriPosizioniSAP(idContratto, idVersione, isChild, CorrelationID);
        }
        public void UpdateCommercialContractItemsDataFineCompetenza(int? idOrdine, DateTime? expirationDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateItemsDataFineCompetenza(idOrdine, expirationDate);
        }

        public void UpdateCommercialContractDedicatedServerExpirationDate(int? idServerDedicato, DateTime? expirationDate)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateDedicatedServerExpirationDate(idServerDedicato, expirationDate);
        }

        public int InsertCommContractsCommunications(int? commContractsId, int? customerId, int? loginId, string languageISOCode, string serviceTypeCode, string notificationTypeCode, string recipient, string subject, string content, DateTime? communicationDataOnUtc, string uniqueContextCode, int? commContractsVersionID, string multiOrdersID, int? recipientType)
        {

            var result = new ObjectParameter("CommunicationID", typeof(int));
            var resource = dal.ArubaTechnorailContext.USP_CommercialContracts_InsertCommunication(commContractsId, customerId, loginId, languageISOCode, serviceTypeCode, notificationTypeCode, recipient, subject, content, communicationDataOnUtc, uniqueContextCode, commContractsVersionID, multiOrdersID, recipientType, result);
            return (int)result.Value;
            
        }
        public void UpdateCommContractsCommunication(int communicationId, string subject, string content, DateTime? communicationDataOnUtc, bool? deliveryFailed, string deliveryError, int? commContractsVersionID, string multiOrdersID, int? recipientType)
        {
            dal.ArubaTechnorailContext.USP_CommercialContracts_UpdateCommunication(communicationId, subject, content, communicationDataOnUtc, deliveryFailed, deliveryError, commContractsVersionID, multiOrdersID, recipientType);
        }
        #region SysIntConnector
        public int InsertCommContractsSAPRichieste(DTO.CommercialContractFromSAP_Request richiesta, string parametriRichiesta,int? idVersione = null)
        {
            var result = new ObjectParameter("iDRichiesta", typeof(int));
            dal.ArubaTechnorailContext.USP_CommContractsSAP_InsertRichieste(richiesta.xCorrelationId,richiesta.modalita,  richiesta.idContratto, idVersione, richiesta.codiceContratto, richiesta.idLogin, richiesta.idAnagrafica, parametriRichiesta, result);
            return (int)result.Value;
        }
        public void UpdateCommContractsSAPRichieste(int? idRichiesta, int? idContratto = null, int? idVersione=null,string codiceContratto = null, int? idLogin = null, int? idAnagrafica = null, string parametriRichiesta = null, int? idStatoRichiesta = null, string erroreRichiesta = null, DateTime? dataInizioElaborazione = null, DateTime? dataAggiornamentoElaborazione = null)
        {
            dal.ArubaTechnorailContext.USP_CommContractsSAP_UpdateRichieste(idRichiesta, idContratto, idVersione, codiceContratto, idLogin, idAnagrafica, parametriRichiesta, idStatoRichiesta, erroreRichiesta, dataInizioElaborazione, dataAggiornamentoElaborazione);

        }
        public int InsertCommContractsSAPSequenzaEsecuzione(int idRichiesta,int idSequenza,string nomeSequenza, string parametriRisposta)
        {
            var result = new ObjectParameter("iDEsecuzione", typeof(int));
           
            dal.ArubaTechnorailContext.USP_CommContractsSAP_InsertSequenzaEsecuzione(idRichiesta, idSequenza, nomeSequenza, parametriRisposta, result);

            return (int)result.Value;
        }
        public void UpdateCommContractsSAPSequenzaEsecuzione(int idRichiesta, int idSequenza, int eseguita, int numeroTentativi, string nomeSequenza=null, string parametriRisposta=null, string messaggioElaborazione=null)
        {
            dal.ArubaTechnorailContext.USP_CommContractsSAP_UpdateSequenzaEsecuzione(idRichiesta, idSequenza, nomeSequenza, parametriRisposta, messaggioElaborazione, eseguita, numeroTentativi);
        }

        public void ResetExecutionStatus(int idRichiesta)
        {
            dal.ArubaTechnorailContext.USP_CommContractsSAP_ResetExecutionStatus(idRichiesta);
        }

        public void SetCommContractsSAPTentativiEsecuzione(int idRichiesta, int idSequenza, string nomeSequenza = null, string messaggioElaborazione = null)
        {

            dal.ArubaTechnorailContext.USP_CommContractsSAP_SetTentativiEsecuzione(idRichiesta, idSequenza, nomeSequenza, messaggioElaborazione);
        }
        public int InsertCommContractsSAPInvioEsitoLog(int idRichiesta, string erroreInvioEsito, string parametriEsito)
        {
            var result = new ObjectParameter("iDLog", typeof(int));
           
            dal.ArubaTechnorailContext.USP_CommContractsSAP_InsertInvioEsitoLog(idRichiesta, erroreInvioEsito, parametriEsito, result);

            return (int)result.Value;
        }

        public int InsertOrUpdateCommContractsSAPExportContracts(int? iDContratto = null, int? iDVersione = null, int? iDCloudComputing = null, bool? IsCloudServices = false,bool? isToPrepare = null, bool? isToExport = null,  int? iDStatoOperazione = null, string erroreOperazione = null)
        {
            var result = new ObjectParameter("iDExport", typeof(int));
            dal.ArubaTechnorailContext.USP_CommContractsSAP_AddOrUpdateExportContracts(iDContratto, iDVersione,iDCloudComputing,IsCloudServices, isToPrepare, isToExport, iDStatoOperazione, erroreOperazione, result);
            return (int)result.Value;
        }
        public int InsertOrUpdateCommContractsSAPExportContractsPrepareAction(int? idExport=null, int? idSequenza=null, string nomeSequenza=null, string parametriRisposta=null, int? eseguita=null, string erroreOperazione=null)
        {
            var result = new ObjectParameter("iDAction", typeof(int));
            dal.ArubaTechnorailContext.USP_CommContractsSAP_AddOrUpdateExportContractsPrepareAction(idExport, idSequenza, nomeSequenza, parametriRisposta, eseguita, erroreOperazione, result);
            return (int)result.Value;
        }
        public TransationResult CommContractsSAPPropagateIdPosizioneSAP(int? contractID=null, int? contractVersionID=null, int? serviceID=null, int? serviceItemID = null, int? idPosizioneSAP= null, DateTime? activationDate=null, DateTime? expirationDate=null, int? idPosizioneSAPRif= null, bool? autoSetDate = false, string savedBy=null, DateTime? savedOn=null)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_CommContractsSAP_PropagateIdPosizioneSAP(contractID, contractVersionID, serviceID, serviceItemID, idPosizioneSAP, activationDate, expirationDate, idPosizioneSAPRif, autoSetDate, savedOn, savedBy,descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
        public void SaveCommContractsSAPServiceItem(CommercialContractServiceItem serviceItem, int contractServiceId, string savedBy, DateTime savedOn, int? originalServiceItemID = null)
        {
            dal.ArubaTechnorailContext.USP_CommContractsSAP_SaveContractServiceItem(contractServiceId, serviceItem.ServiceItemId, originalServiceItemID, serviceItem.ArticleId,
                serviceItem.Description, serviceItem.Quantity, serviceItem.ProductCode, serviceItem.IsBaseConfig,
                serviceItem.IsMasterServiceArticle, serviceItem.IsDiscountArticle, serviceItem.IsBundle, serviceItem.PriceOneTime, serviceItem.PriceMonthly, serviceItem.IdPosizioneSAP,
                serviceItem.ActivationDate, serviceItem.ExpirationDate, serviceItem.IdPosizioneSAPRif, savedOn, savedBy);
        }
        public void InsertCommContractsSAPServiceItemToEvade(int idContratto, int idVersione, int serviceID, int serviceItemID, int? originalServiceItemID=null, int? idPosizioneSAP=null, int? idPosizioneSAPRif=null, DateTime? evasionDate=null)
        {
            dal.ArubaTechnorailContext.USP_CommContractsSAP_InsertServiceItemToEvade(idContratto, idVersione, serviceID, serviceItemID, originalServiceItemID, idPosizioneSAP, idPosizioneSAPRif, evasionDate);
        }
        
        public TransationResult CommContractsSAPSetServerExpirationDate(int? idContratto = null, int? idVersione = null)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_CommContractsSAP_SetServerExpirationDate(idContratto, idVersione, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
        public TransationResult CommContractsSAPSetDataToPreventOrder(int? idContratto = null, int? idVersione = null)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_CommContractsSAP_SetDataToPreventOrder(idContratto, idVersione, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
        public TransationResult CommContractsSAPDeleteServiceItemToEvade(int? idContratto = null, int? idVersione = null, int? servicesID=null, bool? evadedItems=null)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_CommContractsSAP_DeleteServiceItemToEvade(idContratto, idVersione, servicesID, evadedItems, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
        public TransationResult CommContractSAPFixContractDate(int? idContratto = null, int? idVersione = null, DateTime? contractDate=null, int? contractDurationMonth=null, DateTime? contractEffectiveDate = null, DateTime? contractExpirationDate = null, DateTime? forcedActivationDate=null, bool? forceNewVersion = false, string modifiedBy=null, DateTime? modifiedOn=null)
        {
        
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_CommContractSAP_FixContractDate(idContratto, idVersione, contractDate, contractDurationMonth, contractEffectiveDate, contractExpirationDate, forcedActivationDate, forceNewVersion, modifiedBy, modifiedOn, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
        
        #endregion
    }
}