using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.ESecurity.Response;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.DELIVERY.ESecurity;
using Aruba.ServiceReferences.ExentricaSignUpService;
using System;
using System.Collections.Generic;

namespace Aruba.Interfaces.Esecurity.Interfaces
{
    public interface ISpidBusinessLayer
    {
        #region Transaction 

        void BeginDeliveryModelTran();
        void CommitDeliveryModelTran();
        void RollBackDeliveryModelTran();

        void BeginTechnoModelTran();
        void CommitTechnoModelTran();
        void RollBackTechnoModelTran();

        void BeginPaymentModelTran();
        void CommitPaymentModelTran();
        void RollBackPaymentModelTran();

        #endregion Transaction

        #region Mapping 
        ArubaPaymentTypes GetPaymentType(string paymentCode);
        string GetSpidIdentificationTypeMessage(string identificationType);
        SpidOtpType ToSpidOtpType(int id);
        SpidL3Type ToSpidL3Type(int id);

        SpidStatesForPAT GetIdentityPATState(AidpIdentityStates state);
        SpidStatesForPAT GetCredentialPATState(AidpCredentialStates state);


        string GetGdprServiceCodeFromIdentityType(Business.ReadModel.Enums.SubjectLegalType type);

        Business.DTO.PhoneNumber GetPhoneNumber(string number);

        ServiceStatus ToServiceState(int state);

        ServiceStatus ToArubaDeliveryIdentityStateID(AidpIdentityStates state);

        ServiceStatus ToArubaDeliveryCredentialStateID(ServiceStatus actualState, SpidCredentialType credentialType, AidpCredentialStates newState);
        
        ServiceStatus ToArubaDeliveryCredentialStateID(tipoStatoCredenzialeEnum stato);

        SpidDevisuType GetSpidIdentificationTypeFromParentServiceID(int serviceId);

        void UpdateSpidService(UpdateSpidService spidService);

        string GetIdentificationLabel(AidpRecognitionType identification);

        AidpRecognitionType GetIdentificationType(int idIdentification);

        AidpRecognitionType GetIdentificationType(string identification);

        SpidDevisuType GetSpidDevisuType(int idIdentification);

        SpidIdentityType ToIdentityType(string input);

        SpidIdentityType ToIdentityType(int input);

        AidpCustomerType ToAidpCustomerType(string customerType);

        #endregion Mapping

        #region Payment Interface

        int SetArubaPayment(ArubaPayment input);

        void SetOrdersBilled(IEnumerable<int> ordersToSetPaymentID, int paymentID);

        ExistOrderNotPayedResult ExistOrderNotPayed(IEnumerable<int> orderIdList);

        #endregion

        #region Operation

        bool DeleteSpidServices(int SpidServiceID, out int errorCode, out string errorMessage);

        bool ChangeIdentificationType(int serviceId, string newIdentificationTypeCode, out int errorCode, out string errorMessage);

        #endregion Operation

        #region inherited from BusinessLayer

        CustomerResult GetCustomerByID(int idAnagraphic);

        Business.ReadModel.Anagrafica GetAnagraphic(string fiscalCode, string vatCode);

        List<string> GetLoginsByAnagraphicID(int idAnagraphic);

        bool ExistsFiscalCode(string fiscalCode);

        bool ExistsVatNumber(string vatCode, string countryCode);

        int GetLoginID(string username);

        Business.ReadModel.Enums.SubjectLegalType GetSubjectLegalTypeID(SubjectLegalTypeRequest request);

        Business.ReadModel.Enums.SubjectLegalType ConvertToSubjectLegalType(int type);

        #endregion inherited from BusinessLayer

        List<UpdateSpidServiceDataRequest> CreateRequestToUpdate(UpdateSpidDataRequest request);

        List<SpidServiceData> GetSpidServiceFromCustomerId(int? idCustomer);

        RenewLockingCondition GetSpidRenewLockingConditions(int serviceId, int? articleSpid, Spid spid);

        SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> CheckRenewService(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item, RenewLockingCondition condition, SpidIdentityRenewabilityData renewabilityData);

        List<SpidShipmentOrderDetails> GetRequestedSpidShipment(SpidShipmentFilterPIRequest input);

        List<SPIDOrderNotDelivered> GetSpidOrderNotDelivered();

        GetSpidServiceDetailResult GetSpidServiceDetail(int serviceId);

        string GetSpidIdentityIdFromServiceId(int serviceId);

        IEnumerable<GetSpidServiceResult> GetSpidChildServices(int parentServiceID, bool includeDeleted = false);

        List<int> GetUnpaidOrderForServiceIDs(List<int> services);

        IEnumerable<Business.ReadModel.TECHNORAIL.ESecurity.Order.OrderToPay> GetEsecurityOrdersToPay(int technorailArticle, DateTime fromDate);

        DeliveryServiceOrder GetDeliveryServiceOrder(int orderId);

        DeliveryServiceOrder GetOrdersByMultiOrderId(string idMultiOrder);

        IEnumerable<ConventionData> GetConventionData(string ConventionCode, DateTime? ValidInDate);

        IEnumerable<Business.ReadModel.COMM.ConventionPayerType> GetConventionPayerTypes(int conventionPayerTypeID);

        GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer,bool onlyPersonal=false);

        List<GetSpidStatusByOrderIdResult> GetServicesStatusByOrderIdOrMultiorder(string orderIdOrMultiorder);
        IEnumerable<GetSpidOtpServiceResult> GetSpidOtpServiceDetails(int idCustomer);

        IEnumerable<GetSpidL3ServiceResult> GetSpidL3ServiceDetails(int idCustomer);

        GetSpidCustomerDataByIdentityIdResult GetSpidCustomerDataByIdentityId(string identityID);

        string GetSpidAdminPanelLink(string buildTokenLink, string adminPanelLink);

        SpidImportCheckResponse GetConditionsImport(PostImportSpidServiceRequest request);

        bool IsConversionConvention(string conventionCode);

        bool IsImportedConvention(string conventionCode);

        bool IsImportedConventionForGenerateRenewOrder(string conventionCode);

        List<int> GetServicesByMultiOrderID(string MultiOrderID);

        void FinalizeServiceIdentity(int serviceId, string identityId, string encryptedIdentityId, DateTime? activateOnUtc, int durationYears, int state);
        void FinalizeServiceOTP(int serviceId, int deviceId, DateTime activationDate, int state);
        void FinalizeServiceL3(int serviceID, int deviceId, int state);

        string FormatSpidCoreExternalId(AidpCustomerType aidpCustomerType, int customerId, int serviceId);
        int GetCustomerIdFromSpidCoreExternalId(string spidCoreExternalId);

        List<SpidSubAccountResult> GetSpidSubAccountByServiceId(int serviceId);

        GetSpidChildAccountsResult GetSpidChildAccounts(string idSpid);

        IEnumerable<GetSpidIdentityServiceResult> GetSpidServiceAndSubaccountFromCustomerId(int idCustomer, bool includeDeleted = false);
        IEnumerable<GetSpidIdentityServiceResult> GetSpidIdentityServiceByIdentityId(string identityID, bool includeDeleted = false);
        void UpdateRootSpidService(int serviceId, string identityId, string encryptedIdentityId);
        GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer, int serviceId);
        int GetServiceIdFromSpidCoreExternalId(string spidCoreExternalId);
        bool HasAlreadyBoughtArticle(int serviceId, string code);
        IEnumerable<DtoSpidOrder> GetPayedSpidOrders(int daysSpan, bool includeDeleted = false, bool? renew = null);
        IEnumerable<DtoSpidOrder> GetSpidOrdersInlastDays(int daysSpan, bool includeDeleted = false, bool? renew = null);

        List<IdentitySpidSubAccount> GetIdentitySubAccountsFromParentServiceId(int serviceId, bool includeDeleted = false);

        #region ServiziAddebitiAutomatici

        Business.DTO.COMM.ServiziAddebitiAutomaticiConfig GetServiziAddebitiAutomaticiConfig();
        bool UpdateAutomaticConfig(DateTime date);
        ServizioAddebitoAutomatico GetServizioAddebitoAutomatico(int serviceID);

        #endregion ServiziAddebitiAutomatici

        int? GetTechnorailArticleIdByCommSysProductCode(string productCode);

        List<RegionITA> GetITRegions();
        List<ProvinceITA> GetProvince(int? regionID, bool includeCancelled);
        List<CityITA> GetCity(int? provinceID, bool includeCancelled);
        List<SpidServiceAutoRenewItem<ServizioAddebitoAutomatico>> GetSPIDAutoRenewExpiringServices(int daysFrom, int daysTo);
        List<SpidServicesOrderDuration> GetSpidServicesOrderDuration(List<int> services);
        List<UnpayedOrderByIDArtAndIDServices> GetUnpayedOrderByIDArtAndIDServices(List<int> services, int idArticoloOrder);
        List<UnprovisionedOrdersByIDArtAndIDServices> GetUnprovisionedOrdersByIDArtAndIDServices(List<int> services, int idArticoloOrder);

        bool IsSubAccount(SpidIdentityType type);
        bool IsSubAccount(AidpPersonType type);
        bool IsSubAccount(AidpCustomerType type);

        bool HasPendingOrdersToProcess(int serviceId);
        List<SpidServiceToProcess> GetSpidOrdersToProcess(List<int> serviceIds);
        List<int> GetIdentityArticleIds();
        bool HasPendingServicesToProcess(int? serviceId, int? orderId);

        IEnumerable<int?> GetServicesHasOrderFromDate(DateTime fromDate, bool includeDeleted = false, bool? renew = null);
        IEnumerable<RevokeSpidResult> GetExpiredSpidServicesFromDate(DateTime? fromDate);
        int? GetSpidServicesToRevoke(DateTime expirationMinDate, int orderWindowDays, int dayFromNoteToSkip, int offset);
        IEnumerable<int> GetOrdersToProcessIdFromServiceId(int serviceId);
        IEnumerable<Business.ReadModel.SpidOrder> GetSpidOrdersByServiceIDList(IEnumerable<int> serviceIDs, bool includeDeleted);
        RevokeSpidConservationFile GetRevokeSpidConservationFile();
        void InsertNotDuplicatedNote(int iDTabServizio, string noteText, string operatore);
        List<ESecurityPaymentReminder> GetSpidPaymentReminder(int daysFromOrder, bool renew);
        CustomerInfoContactData GetAnagraficaDetails(int anagraficaID);
        bool CheckOrderIsNotPayed(string orderId);
        bool CancelOrder(int orderId, bool deleteMultiOrder);
        ESecurityCancellationMailDetails GetESecurityCancellationMailDetails(int orderId);
        OrderTotal GetOrderTotal(string orderID);
    }
}