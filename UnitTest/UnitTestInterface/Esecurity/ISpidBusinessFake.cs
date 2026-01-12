using System;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.ESecurity.Response;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;

namespace UnitTestInterface.Esecurity
{
    public interface ISpidBusinessFake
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

        string GetGdprServiceCodeFromIdentityType(SubjectLegalType type);

        Aruba.Business.DTO.PhoneNumber GetPhoneNumber(string number);

        ServiceStatus ToServiceState(int state);

        ServiceStatus ToArubaDeliveryIdentityStateID(AidpIdentityStates state);

        ServiceStatus ToArubaDeliveryCredentialStateID(ServiceStatus actualState, SpidCredentialType credentialType, AidpCredentialStates newState);

        SpidDevisuType GetSpidIdentificationTypeFromParentServiceID(int serviceId);

        void UpdateSpidService(UpdateSpidService spidService);

        string GetIdentificationLabel(AidpRecognitionType identification);

        AidpRecognitionType GetIdentificationType(int idIdentification);

        AidpRecognitionType GetIdentificationType(string identification);


        SpidDevisuType GetSpidDevisuType(int idIdentification);

        #endregion Mapping

        #region Payment Interface

        int SetArubaPayment(ArubaPayment input);

        void SetOrdersBilled(IEnumerable<int> ordersToSetPaymentID, int paymentID);

        bool ExistOrderNotPayed(IEnumerable<int> orderIdList);

        #endregion

        #region Operation

        bool DeleteSpidServices(int SpidServiceID, out int errorCode, out string errorMessage);

        bool ChangeIdentificationType(int serviceId, string newIdentificationTypeCode, out int errorCode, out string errorMessage);

        #endregion Operation

        #region inherited from BusinessLayer

        CustomerResult GetCustomerByID(int idAnagraphic);

        Aruba.Business.ReadModel.Anagrafica GetAnagraphic(string fiscalCode, string vatCode);

        List<string> GetLoginsByAnagraphicID(int idAnagraphic);

        bool ExistsFiscalCode(string fiscalCode);

        bool ExistsVatNumber(string vatCode, string countryCode);

        int GetLoginID(string username);

        Aruba.Business.ReadModel.Enums.SubjectLegalType GetSubjectLegalTypeID(SubjectLegalTypeRequest request);

        Aruba.Business.ReadModel.Enums.SubjectLegalType ConvertToSubjectLegalType(int type);

        #endregion inherited from BusinessLayer

        List<UpdateSpidServiceDataRequest> CreateRequestToUpdate(UpdateSpidDataRequest request);

        List<SpidServiceData> GetSpidServiceFromCustomerId(int? idCustomer);

        RenewLockingCondition GetSpidRenewLockingConditions(int serviceId, int? articleSpid, Spid spid);

        SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> CheckRenewService(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item, RenewLockingCondition condition);

        List<SpidShipmentOrderDetails> GetRequestedSpidShipment(SpidShipmentFilterPIRequest input);

        List<SPIDOrderNotDelivered> GetSpidOrderNotDelivered();

        GetSpidServiceDetailResult GetSpidServiceDetail(int serviceId);

        string GetSpidIdentityIdFromServiceId(int serviceId);

        IEnumerable<GetSpidServiceResult> GetSpidChildServices(int parentServiceID, bool includeDeleted = false);

        List<int> GetUnpaidOrderForServiceIDs(List<int> services);

        IEnumerable<Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order.OrderToPay> GetEsecurityOrdersToPay(int technorailArticle, DateTime fromDate);

        DeliveryServiceOrder GetDeliveryServiceOrder(int orderId);

        DeliveryServiceOrder GetOrdersByMultiOrderId(string idMultiOrder);

        IEnumerable<ConventionData> GetConventionData(string ConventionCode, DateTime? ValidInDate);

        IEnumerable<Aruba.Business.ReadModel.COMM.ConventionPayerType> GetConventionPayerTypes(int conventionPayerTypeID);

        GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer);

        IEnumerable<GetSpidOtpServiceResult> GetSpidOtpServiceDetails(int idCustomer);

        IEnumerable<GetSpidL3ServiceResult> GetSpidL3ServiceDetails(int idCustomer);

        GetSpidCustomerDataByIdentityIdResult GetSpidCustomerDataByIdentityId(string identityID);

        void CheckSpidImportData(PostImportSpidServiceRequest ImportRequest);

        string GetSpidAdminPanelLink(string buildTokenLink, string adminPanelLink);

        bool IsImportedConvention(string conventionCode);

        bool IsImportedConventionForGenerateRenewOrder(string conventionCode);

        List<int> GetServicesByMultiOrderID(string MultiOrderID);

        void FinalizeServiceIdentity(int serviceId, string identityId, string encryptedIdentityId, DateTime? activateOnUtc, int durationYears, int state);
        void FinalizeServiceOTP(int serviceId, int deviceId, DateTime activationDate, int state);
        void FinalizeServiceL3(int serviceID, int deviceId, int state);

        SpidOtpType ToSpidOtpType(int id);

        SpidL3Type ToSpidL3Type(int id);

        SpidImportCheckResponse GetConditionsImport(PostImportSpidServiceRequest request);
    }
}
