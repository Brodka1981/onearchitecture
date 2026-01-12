using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.ESecurity.Response;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.Entities.Mapping.Esecurity.Spid;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.COMM;
using Aruba.Business.ReadModel.DELIVERY.ESecurity;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.ExentricaSignUpService;
using Aruba.Workflow.ESecurity.Spid;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnitTestWorkflow.ESecurity
{

    public class SPIDBLFake : ISpidBusinessLayer
    {
        public void BeginDeliveryModelTran()
        {
            throw new NotImplementedException();
        }

        public void BeginPaymentModelTran()
        {
            throw new NotImplementedException();
        }

        public void BeginTechnoModelTran()
        {
            throw new NotImplementedException();
        }

        public bool CancelOrder(int orderId, bool deleteMultiOrder = false)
        {
            throw new NotImplementedException();
        }

        public bool ChangeIdentificationType(int serviceId, string newIdentificationTypeCode, out int errorCode, out string errorMessage)
        {
            throw new NotImplementedException();
        }

        public bool CheckOrderIsNotPayed(string orderId)
        {
            throw new NotImplementedException();
        }

        public SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> CheckRenewService(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item, RenewLockingCondition condition, SpidIdentityRenewabilityData renewabilityData)
        {
            throw new NotImplementedException();
        }

        public void CommitDeliveryModelTran()
        {
            throw new NotImplementedException();
        }

        public void CommitPaymentModelTran()
        {
            throw new NotImplementedException();
        }

        public void CommitTechnoModelTran()
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.Enums.SubjectLegalType ConvertToSubjectLegalType(int type)
        {
            throw new NotImplementedException();
        }

        public List<UpdateSpidServiceDataRequest> CreateRequestToUpdate(UpdateSpidDataRequest request)
        {
            throw new NotImplementedException();
        }

        public bool DeleteSpidServices(int SpidServiceID, out int errorCode, out string errorMessage)
        {
            throw new NotImplementedException();
        }

        public bool ExistsFiscalCode(string fiscalCode)
        {
            throw new NotImplementedException();
        }

        public bool ExistsVatNumber(string vatCode, string countryCode)
        {
            throw new NotImplementedException();
        }

        public void FinalizeServiceIdentity(int serviceId, string identityId, string encryptedIdentityId, DateTime? activateOnUtc, int durationYears, int state)
        {
            throw new NotImplementedException();
        }

        public void FinalizeServiceL3(int serviceID, int deviceId, int state)
        {
            throw new NotImplementedException();
        }

        public void FinalizeServiceOTP(int serviceId, int deviceId, DateTime activationDate, int state)
        {
            throw new NotImplementedException();
        }

        public string FormatSpidCoreExternalId(AidpCustomerType aidpCustomerType, int customerId, int serviceId)
        {
            throw new NotImplementedException();
        }

        public CustomerInfoContactData GetAnagraficaDetails(int anagraficaID)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.Anagrafica GetAnagraphic(string fiscalCode, string vatCode)
        {
            throw new NotImplementedException();
        }

        public List<CityITA> GetCity(int? provinceID, bool includeCancelled)
        {
            throw new NotImplementedException();
        }

        public SpidImportCheckResponse GetConditionsImport(PostImportSpidServiceRequest request)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ConventionData> GetConventionData(string ConventionCode, DateTime? ValidInDate)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ConventionPayerType> GetConventionPayerTypes(int conventionPayerTypeID)
        {
            throw new NotImplementedException();
        }

        public SpidStatesForPAT GetCredentialPATState(AidpCredentialStates state)
        {
            throw new NotImplementedException();
        }

        public CustomerResult GetCustomerByID(int idAnagraphic)
        {
            throw new NotImplementedException();
        }

        public int GetCustomerIdFromSpidCoreExternalId(string spidCoreExternalId)
        {
            throw new NotImplementedException();
        }

        public DeliveryServiceOrder GetDeliveryServiceOrder(int orderId)
        {
            throw new NotImplementedException();
        }

        public ESecurityCancellationMailDetails GetESecurityCancellationMailDetails(int orderId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<OrderToPay> GetEsecurityOrdersToPay(int technorailArticle, DateTime fromDate)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<RevokeSpidResult> GetExpiredSpidServicesFromDate(DateTime? fromDate)
        {
            throw new NotImplementedException();
        }

        public string GetGdprServiceCodeFromIdentityType(Aruba.Business.ReadModel.Enums.SubjectLegalType type)
        {
            throw new NotImplementedException();
        }

        public string GetIdentificationLabel(AidpRecognitionType identification)
        {
            throw new NotImplementedException();
        }

        public AidpRecognitionType GetIdentificationType(int idIdentification)
        {
            throw new NotImplementedException();
        }

        public AidpRecognitionType GetIdentificationType(string identification)
        {
            throw new NotImplementedException();
        }

        public List<int> GetIdentityArticleIds()
        {
            throw new NotImplementedException();
        }

        public SpidStatesForPAT GetIdentityPATState(AidpIdentityStates state)
        {
            throw new NotImplementedException();
        }

        public List<IdentitySpidSubAccount> GetIdentitySubAccountsFromParentServiceId(int serviceId, bool includeDeleted = false)
        {
            throw new NotImplementedException();
        }

        public List<RegionITA> GetITRegions()
        {
            throw new NotImplementedException();
        }

        public int GetLoginID(string username)
        {
            throw new NotImplementedException();
        }

        public List<string> GetLoginsByAnagraphicID(int idAnagraphic)
        {
            throw new NotImplementedException();
        }

        public DeliveryServiceOrder GetOrdersByMultiOrderId(string idMultiOrder)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<int> GetOrdersToProcessIdFromServiceId(int serviceId)
        {
            throw new NotImplementedException();
        }

        public OrderTotal GetOrderTotal(string orderID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<DtoSpidOrder> GetPayedSpidOrders(int daysSpan, bool includeDeleted, bool? renew = null)
        {
            throw new NotImplementedException();
        }

        public ArubaPaymentTypes GetPaymentType(string paymentCode)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.DTO.PhoneNumber GetPhoneNumber(string number)
        {
            throw new NotImplementedException();
        }

        public List<ProvinceITA> GetProvince(int? regionID, bool includeCancelled)
        {
            throw new NotImplementedException();
        }

        public List<SpidShipmentOrderDetails> GetRequestedSpidShipment(SpidShipmentFilterPIRequest input)
        {
            throw new NotImplementedException();
        }

        public RevokeSpidConservationFile GetRevokeSpidConservationFile()
        {
            throw new NotImplementedException();
        }

        public int GetServiceIdFromSpidCoreExternalId(string spidCoreExternalId)
        {
            throw new NotImplementedException();
        }

        public List<int> GetServicesByMultiOrderID(string MultiOrderID)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<int?> GetServicesHasOrderFromDate(DateTime fromDate, bool includeDeleted = false, bool? renew = null)
        {
            throw new NotImplementedException();
        }

        public List<GetSpidStatusByOrderIdResult> GetServicesStatusByOrderIdOrMultiorder(string orderIdOrMultiorder)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.DTO.COMM.ServiziAddebitiAutomaticiConfig GetServiziAddebitiAutomaticiConfig()
        {
            throw new NotImplementedException();
        }

        public ServizioAddebitoAutomatico GetServizioAddebitoAutomatico(int serviceID)
        {
            throw new NotImplementedException();
        }

        public string GetSpidAdminPanelLink(string buildTokenLink, string adminPanelLink)
        {
            throw new NotImplementedException();
        }

        public List<SpidServiceAutoRenewItem<ServizioAddebitoAutomatico>> GetSPIDAutoRenewExpiringServices(int daysFrom, int daysTo)
        {
            throw new NotImplementedException();
        }

        public GetSpidChildAccountsResult GetSpidChildAccounts(string idSpid)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<GetSpidServiceResult> GetSpidChildServices(int parentServiceID, bool includeDeleted = false)
        {
            throw new NotImplementedException();
        }

        public GetSpidCustomerDataByIdentityIdResult GetSpidCustomerDataByIdentityId(string identityID)
        {
            throw new NotImplementedException();
        }

        public SpidDevisuType GetSpidDevisuType(int idIdentification)
        {
            throw new NotImplementedException();
        }

        public SpidDevisuType GetSpidIdentificationTypeFromParentServiceID(int serviceId)
        {
            throw new NotImplementedException();
        }

        public string GetSpidIdentificationTypeMessage(string identificationType)
        {
            throw new NotImplementedException();
        }

        public string GetSpidIdentityIdFromServiceId(int serviceId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<GetSpidIdentityServiceResult> GetSpidIdentityServiceByIdentityId(string identityID, bool includeDeleted = false)
        {
            throw new NotImplementedException();
        }

        public List<GetSpidInfoByFiscalCodeResult> GetSpidInfoByFiscalCode(string fiscalCode)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<GetSpidL3ServiceResult> GetSpidL3ServiceDetails(int idCustomer)
        {
            throw new NotImplementedException();
        }

        public List<SPIDOrderNotDelivered> GetSpidOrderNotDelivered()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Aruba.Business.ReadModel.SpidOrder> GetSpidOrdersByServiceIDList(IEnumerable<int> serviceIDs, bool includeDeleted)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<DtoSpidOrder> GetSpidOrdersInlastDays(int daysSpan, bool includeDeleted = false, bool? renew = null)
        {
            throw new NotImplementedException();
        }

        public List<SpidServiceToProcess> GetSpidOrdersToProcess(List<int> serviceIds)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<GetSpidOtpServiceResult> GetSpidOtpServiceDetails(int idCustomer)
        {
            throw new NotImplementedException();
        }

        public List<ESecurityPaymentReminder> GetSpidPaymentReminder(int daysFromOrder, bool renew)
        {
            throw new NotImplementedException();
        }

        public RenewLockingCondition GetSpidRenewLockingConditions(int serviceId, int? articleSpid, Aruba.Business.DTO.ExternalServices.Exentrica.Spid spid)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<GetSpidIdentityServiceResult> GetSpidServiceAndSubaccountFromCustomerId(int idCustomer, bool includeDeleted = false)
        {
            throw new NotImplementedException();
        }

        public GetSpidServiceDetailResult GetSpidServiceDetail(int serviceId)
        {
            throw new NotImplementedException();
        }

        public GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer)
        {
            throw new NotImplementedException();
        }

        public GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer, int serviceId)
        {
            throw new NotImplementedException();
        }

        public GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer, bool onlyPersonal = false)
        {
            throw new NotImplementedException();
        }

        public List<SpidServiceData> GetSpidServiceFromCustomerId(int? idCustomer)
        {
            return new List<SpidServiceData>()
           {
               new SpidServiceData(){
                ServiceID = 5907700,
                ParentServiceId = null,
                IdServiceState = 2,
                ServiceStateDesc = "Active" ,
                IdentificationTypeId = 3,
                IdentificationTypeDesc = "SPID Identity Signature",
                SpidId = "AIDP0120021344",
                OTPServiceTypeId = null,
                OTPServiceTypeDesc = null,
                Duration =  0,
                OTPExternalID = null,
                ActivatedDate = new DateTime(2021,11,16,13,58,36,493),
                ExpireDate = null,
                Orders = new List<CustomerSpidOrder>(){ },
                LoginID = 12371127,
                Login = "13056214@aruba.it",
                SpidIdentityTypes_Descr = "SPID Identity Individual person",
                SpidIdentityTypes_Id = 1,
                L3ServiceTypeId = null,
                L3ServiceTypeDescription = null,
                L3Duration = null,
                L3ExternalId = null,
                EncryptedIdentityId = "PLMcPLYCRXjkhXZLpsj46tcGJ0vQm7LbNdFchxotwnQ=",
               },
               new SpidServiceData(){
                ServiceID = 5907701,
                ParentServiceId = 5907700,
                IdServiceState = 1,
                ServiceStateDesc = "Active",
                IdentificationTypeId = null,
                IdentificationTypeDesc = null,
                SpidId = null,
                OTPServiceTypeId = 1,
                OTPServiceTypeDesc = "SPID OTP mobile",
                Duration = 12,
                OTPExternalID = 24293,
                ActivatedDate = new DateTime(2021,11,16,13,58,36,493),
                ExpireDate = new DateTime(2022,11,16,15,13,04,973),
                Orders = new List<CustomerSpidOrder>(){ },
                LoginID =12371127 ,
                Login = "13056214@aruba.it" ,
                SpidIdentityTypes_Descr = null,
                SpidIdentityTypes_Id = null,
                L3ServiceTypeId =null ,
                L3ServiceTypeDescription = null,
                L3Duration =null ,
                L3ExternalId = null,
                EncryptedIdentityId = null,
               }
           };
        }

        public List<SpidServicesOrderDuration> GetSpidServicesOrderDuration(List<int> services)
        {
            throw new NotImplementedException();
        }

        public int? GetSpidServicesToRevoke(DateTime expirationMinDate, int orderWindowDays, int dayFromNoteToSkip, int offset)
        {
            throw new NotImplementedException();
        }

        public int GetSpidStatusIdByOrderId(string orderId)
        {
            throw new NotImplementedException();
        }

        public List<SpidSubAccountResult> GetSpidSubAccountByServiceId(int serviceId)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.ReadModel.Enums.SubjectLegalType GetSubjectLegalTypeID(SubjectLegalTypeRequest request)
        {
            throw new NotImplementedException();
        }

        public int? GetTechnorailArticleIdByCommSysProductCode(string productCode)
        {
            throw new NotImplementedException();
        }

        public List<int> GetUnpaidOrderForServiceIDs(List<int> services)
        {
            throw new NotImplementedException();
        }

        public List<UnpayedOrderByIDArtAndIDServices> GetUnpayedOrderByIDArtAndIDServices(List<int> services, int idArticoloOrder)
        {
            throw new NotImplementedException();
        }

        public List<UnprovisionedOrdersByIDArtAndIDServices> GetUnprovisionedOrdersByIDArtAndIDServices(List<int> services, int idArticoloOrder)
        {
            throw new NotImplementedException();
        }

        public bool HasAlreadyBoughtArticle(int serviceId, string code)
        {
            throw new NotImplementedException();
        }

        public bool HasPendingOrdersToProcess(int serviceId)
        {
            throw new NotImplementedException();
        }

        public bool HasPendingServicesToProcess(int? serviceId, int? orderId)
        {
            throw new NotImplementedException();
        }

        public void InsertNotDuplicatedNote(int iDTabServizio, string noteText, string operatore)
        {
            throw new NotImplementedException();
        }

        public bool IsConversionConvention(string conventionCode)
        {
            throw new NotImplementedException();
        }

        public bool IsImportedConvention(string conventionCode)
        {
            throw new NotImplementedException();
        }

        public bool IsImportedConventionForGenerateRenewOrder(string conventionCode)
        {
            throw new NotImplementedException();
        }

        public bool IsSubAccount(SpidIdentityType type)
        {
            throw new NotImplementedException();
        }

        public bool IsSubAccount(AidpPersonType type)
        {
            throw new NotImplementedException();
        }

        public bool IsSubAccount(AidpCustomerType type)
        {
            throw new NotImplementedException();
        }

        public void RollBackDeliveryModelTran()
        {
            throw new NotImplementedException();
        }

        public void RollBackPaymentModelTran()
        {
            throw new NotImplementedException();
        }

        public void RollBackTechnoModelTran()
        {
            throw new NotImplementedException();
        }

        public int SetArubaPayment(ArubaPayment input)
        {
            throw new NotImplementedException();
        }

        public void SetOrdersBilled(IEnumerable<int> ordersToSetPaymentID, int paymentID)
        {
            throw new NotImplementedException();
        }

        public AidpCustomerType ToAidpCustomerType(string customerType)
        {
            throw new NotImplementedException();
        }

        public ServiceStatus ToArubaDeliveryCredentialStateID(ServiceStatus actualState, SpidCredentialType credentialType, AidpCredentialStates newState)
        {
            throw new NotImplementedException();
        }

        public ServiceStatus ToArubaDeliveryCredentialStateID(tipoStatoCredenzialeEnum stato)
        {
            throw new NotImplementedException();
        }

        public ServiceStatus ToArubaDeliveryIdentityStateID(AidpIdentityStates state)
        {
            throw new NotImplementedException();
        }

        public SpidIdentityType ToIdentityType(string input)
        {
            throw new NotImplementedException();
        }

        public SpidIdentityType ToIdentityType(int input)
        {
            throw new NotImplementedException();
        }

        public ServiceStatus ToServiceState(int state)
        {
            throw new NotImplementedException();
        }

        public SpidL3Type ToSpidL3Type(int id)
        {
            throw new NotImplementedException();
        }

        public SpidOtpType ToSpidOtpType(int id)
        {
            throw new NotImplementedException();
        }

        public bool UpdateAutomaticConfig(DateTime date)
        {
            throw new NotImplementedException();
        }

        public void UpdateRootSpidService(int serviceId, string identityId, string encryptedIdentityId)
        {
            throw new NotImplementedException();
        }

        public void UpdateSpidService(UpdateSpidService spidService)
        {
            throw new NotImplementedException();
        }

        ExistOrderNotPayedResult ISpidBusinessLayer.ExistOrderNotPayed(IEnumerable<int> orderIdList)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Summary description for UnitTest_Esecurity_WFUpdateSpidServiceFromProvider
    /// </summary>
    [TestClass]
    public class UnitTest_Esecurity_WFUpdateSpidServiceFromProvider : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void Test_WFUpdateSpidServiceFromProvider()
        {
            var request = new WFUpdateSpidDataFromProviderRequest()
            {
                IDAnagraficaTechnorail = 10931747
            };

            var message = GetMessageBrokerRequest(request);

            var workflow = new WFUpdateSpidServiceFromProvider(message);
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.AreEqual(processingResponse.Severity, SeverityType.INFO);
            Assert.IsTrue(!workflow.Result.Updates.Any(), "Workflow failed: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        [ExpectedException(typeof(WorkflowOperationException), AllowDerivedTypes = true)]
        public void Test_OPGetLastSpidDataFromProvider_null_injection()
        {
            new OPGetLastSpidDataFromProvider(null, null, 0, false);
        }

        [TestMethod]

        public void Test_()
        {
            var b = Aruba.Business.DTO.Enums.SeverityType.WARNING > Aruba.Business.DTO.Enums.SeverityType.NONE;
            Assert.IsTrue(b);
        }


        [TestMethod]
        public void Test_OPUpdateSpidServiceData()
        {
            var op = new OPUpdateSpidServiceData(new SPIDBLFake(), new List<UpdateSpidServiceDataRequest>()
            {
                new UpdateSpidServiceDataRequest()
                {
                    CredentialId = "AIDP0120021344",
                    LevelType = 1 ,
                    NewExpirationDateUtc =  new System.DateTime(2022,11,16,15,13,04,972),
                    NewStatusId = 2 ,
                    ServiceId= 5907700
                },
                new UpdateSpidServiceDataRequest()
                {
                    CredentialId = "24293",
                    LevelType = 2 ,
                    NewExpirationDateUtc =  new System.DateTime(2022,11,16,15,13,04,972),
                    NewStatusId = 2 ,
                    ServiceId= 5907701
                },
            });
            op.Run();

            var processingResponse = op.Result;
            Assert.IsNotNull(processingResponse);

        }


        [TestMethod]
        public void Test_OPGetLastSpidDataFromProvider_correct_injection()
        {
            var op = new OPGetLastSpidDataFromProvider(
                  new ExentricaSpidProvider(new ProviderMapper(), new BusinessMapper(), "SPA", "provisioning_spa", "prv-pwd293@tst")
                //, new SPIDBL(new ProviderMapper(), new BusinessMapper(), new Aruba.Interfaces.Common.UserContext(), new SpidBusinessConfiguration(null, null, 0))
                , null
                , 1
                , true);

            op.Run();

            var opResult = op.Result;
            Assert.IsNotNull(opResult);
            Assert.IsNotNull(opResult.SpidsFromProviderToUpdate);
        }

        [TestMethod]
        public void Test_VERIFICA_UNIVOCITA_ID()
        {

            var provider = new ExentricaSpidProvider(new ProviderMapper(), new BusinessMapper(), "SPA", "provisioning_spa", "prv-pwd293@dev");

            var listAipds = provider.GetListOfAidps("LNNSNN58B58A996W", AidpCustomerType.Individual, new List<AidpIdentityStates>(){
                AidpIdentityStates.ATTIVA,
                AidpIdentityStates.SOSPESA,
                AidpIdentityStates.RICHIESTA,
                AidpIdentityStates.RIFIUTATA
                });

            var esito = false;

            foreach (var Aipd in listAipds)
            {
                esito = provider.CheckUniquenessIdentity(Aipd.IdentityId);
                if (esito) break;
            }

            Assert.IsFalse(esito);
            
            listAipds = provider.GetListOfAidps("PNNBSS87A28L013F", AidpCustomerType.Individual, new List<AidpIdentityStates>(){
                AidpIdentityStates.ATTIVA,
                AidpIdentityStates.SOSPESA,
                AidpIdentityStates.RICHIESTA,
                AidpIdentityStates.RIFIUTATA
                });

            foreach (var Aipd in listAipds)
            {
                esito = provider.CheckUniquenessIdentity(Aipd.IdentityId);
                if (esito) break;
            }

            Assert.IsTrue(esito);
        }

        [TestMethod]
        public void Test_OPCreateRequestForUpdateSpidData()
        {

            var op = new OPCreateRequestForUpdateSpidData(
                new SPIDBLFake()
                , new MergeSpidDataRequest()
                {
                    IDAnagraficaTechnorail = 12026066,
                    SpidsFromProvider = new System.Collections.Generic.List<Aruba.Business.DTO.ExternalServices.Exentrica.Spid>()
                    {
                        new Aruba.Business.DTO.ExternalServices.Exentrica.Spid(
                            new Aruba.Business.DTO.ExternalServices.Exentrica.SpidIdentityDetails(
                                            "AIDP0120021344",
                                            1,
                                            Aruba.Business.DTO.Enums.AidpPersonType.Individual,
                                            Aruba.Business.DTO.Enums.AidpIdentityStates.ATTIVA,
                                            new System.DateTime(2022,11,16,15,13,04,972)
                                ),
                            new System.Collections.Generic.List<Aruba.Business.DTO.ExternalServices.Exentrica.SpidCredentialBase>(),
                            new System.Collections.Generic.List<Aruba.Business.DTO.ExternalServices.Exentrica.SpidOTPDetails>(){
                                new Aruba.Business.DTO.ExternalServices.Exentrica.SpidOTPDetails(
                                        24293,
                                        "A",
                                        Aruba.Business.DTO.Enums.AidpCredentialStates.ATTIVA,
                                        Aruba.Business.DTO.Enums.SpidCredentialType.OTP_MOBILE_NEW,
                                       new System.DateTime(2022,11,16,15,13,04,972),
                                       "A"
                                    )
                            },
                            new System.Collections.Generic.List<Aruba.Business.DTO.ExternalServices.Exentrica.SpidL3Details>(),
                            null,
                            new Aruba.Business.DTO.ExternalServices.Exentrica.SpidIdentityRenewabilityData(true, 1, "", "")
                            )
                }
                });

            op.Run();

            var opResult = op.Result;
            Assert.IsNotNull(opResult);
            var temp = new List<UpdateSpidServiceDataRequest>();
            if (op.Result != null && op.Result.ToUpdate != null && op.Result.ToUpdate.Any())
                foreach (var item in op.Result.ToUpdate)
                {
                    temp.Add(new UpdateSpidServiceDataRequest()
                    {
                        ServiceId = item.ServiceId,
                        CredentialId = item.CredentialId,
                        LevelType = item.LevelType,
                        NewExpirationDateUtc = item.ExpirationDateUtc,
                        NewStatusId = item.Status
                    });
                }
            Assert.IsNotNull(temp);
        }
    }
}