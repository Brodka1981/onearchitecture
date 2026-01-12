using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.ESecurity.Response;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.COMM;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnitTestWorkflow.ESecurity.Spid
{

    public class SPIDBLFake : ISpidBusinessFake
    {
        /* ORDINE */
        //int OrderId = 89694100;
        string CustomerCountry = "IT";
        DateTime OrderCreatedOn = Convert.ToDateTime("2022-10-17 15:01:37.937");
        //DateTime OrderExpirationDate = Convert.ToDateTime("2023-10-17 15:10:17.840");
        int OrderItemId = 3879;
        bool IsCanceled = false;
        int IdTipoPagamenti = 104;
        /* ORDINE */

        /* MULTIORDINE */
        //string MultiOrderId = null;
        /* MULTIORDINE */

        /* OTHER */
        string BrandCode = "Aruba";
        string BrandName = "Aruba";
        string CompanyCode = "Aruba";
        string CompanyName = "Aruba";
        string CloudUserName = string.Empty;
        bool IsCloudRetailer = false;
        int CompanyID = 1;
        int? BundleId = null;
        int? BundleItemId = null;
        int? ConversionTypeId = null;
        int? OrderedBundleId = null;
        bool IsPaid = true;
        bool IsProcessed = true;
        bool IsRenewal = false;
        bool IsUpgradeOrDowngrade = false;
        int SalesTypeId = 2;
        /* OTHER */

        /* IDENTITA */
        //int OrderIdIdentity = 89694100;
        //Aruba.Business.ReadModel.Enums.SubjectLegalType LegalType = Aruba.Business.ReadModel.Enums.SubjectLegalType.Individual;
        int DurationYears = 1;
        DateTime activeDate = new DateTime(2022, 12, 31);
        DateTime expireDate = new DateTime(2023, 12, 31);
        /*
        DateTime birthDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
        */
        string AIDP = "AIDP_1";
        string EncryptedAIDP = "TESTAIDP";

        int ClassOfServiceID = 25;
        int ProvisioningTypeID = 12;
        int ServiceStatusID = (int)Aruba.Business.ReadModel.Enums.ServiceStatuses.Active;
        int Quantity = 1;
        public int ServiceIdentityID = 1;

        /* IDENTITA */

        /* OTP */
        int OTPExternatID = 0;
        int OTPServiceTypeId = (int)SpidCredentialType.OTP_MOBILE;
        /*
        int OrderIdOTP = 89694100;
        int ServiceOTPID = 0;
        string OTPServiceTypeDesc = null;
        */
        /* OTP */

        /* L3 
        int OrderIdL3 = 89694100;
        int ServiceL3ID = 0;
        int L3ExternalId = 0;
        int L3ServiceTypeId = 0;
        string L3ServiceTypeDesc = null;
        int DurationL3 = 0;
         L3 */

        /* SPIDSUBACCOUNT
        int OrderIdSubAccount = 89694100;
        string SpidSubAccountParentIdentityId = null;
        string SpidIdentityTypeDescription = "SPID Identity Individual person";
        string SpidSubAccountName = null;
        SPIDSUBACCOUNT */

        /* ANAGRAFICA */
        string UserName = "10770506@aruba.it";
        int IDTipoUtenteAnagrafica = 1;
        int IDAnagrafica = 10848769;
        int LoginID = 10051300;
        string Nome = "Nunufu";
        string Cognome = "Cesimmusi";
        string RagioneSociale = string.Empty;
        string CodiceFiscale = "CSMNNF53M05L900D";
        string Indirizzo = "Via Bibbiena, 1";
        string Provincia = "PD";
        string Comune = "Vigonza";
        string Cap = "00100";
        string Email = "fuffa@fuffa.it";
        //string BusinessName = null;
        string VATNumber = null;
        int CodiceAnagrafico = 0;
        Aruba.Business.ReadModel.PhoneNumber CellPhoneNumber = new Aruba.Business.ReadModel.PhoneNumber() { Prefix = "+39", Number = "333123456" };
        Aruba.Business.ReadModel.PhoneNumber TelNumber = new Aruba.Business.ReadModel.PhoneNumber() { Prefix = "+39", Number = "333123456" };
        Aruba.Business.ReadModel.PhoneNumber FaxNumber = new Aruba.Business.ReadModel.PhoneNumber() { Prefix = "+39", Number = "333123456" };
        /* ANAGRAFICA */

        /* CONVENZIONE */
        DateTime ConventionActivatedOnUtc = new DateTime(2020, 1, 1);
        DateTime ConventionExpiresOnUtc = new DateTime(2099, 12, 31);
        string ConventionCode = "SPID-UNDERAGETOPERSONAL";
        int ConventionID = 1;
        int ConventionPayerTypeID = 1; // 1 customer, 2 company
        int ConventionTypeID = 3; // 1 standard, 2 imported, //3 Conversion
        string ConventionTypeDescription = string.Empty;
        string ConventionDescription = string.Empty;
        /* CONVENZIONE */

        public void BeginDeliveryModelTran()
        {
            return;
        }

        public void BeginPaymentModelTran()
        {
            return;
        }

        public void BeginTechnoModelTran()
        {
            return;
        }

        public bool ChangeIdentificationType(int serviceId, string newIdentificationTypeCode, out int errorCode, out string errorMessage)
        {
            throw new NotImplementedException();
        }

        public SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> CheckRenewService(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item, RenewLockingCondition condition)
        {
            throw new NotImplementedException();
        }

        public void CommitDeliveryModelTran()
        {
            return;
        }

        public void CommitPaymentModelTran()
        {
            return;
        }

        public void CommitTechnoModelTran()
        {
            return;
        }

        public Aruba.Business.ReadModel.Enums.SubjectLegalType ConvertToSubjectLegalType(int type)
        {
            switch (type)
            {
                case 0: return Aruba.Business.ReadModel.Enums.SubjectLegalType.Other;
                case 1: return Aruba.Business.ReadModel.Enums.SubjectLegalType.Individual;
                case 2: return Aruba.Business.ReadModel.Enums.SubjectLegalType.Freelance;
                case 3: return Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business;
                case 4: return Aruba.Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness;
                default: return Aruba.Business.ReadModel.Enums.SubjectLegalType.Unknown;
            }
        }

        public List<UpdateSpidServiceDataRequest> CreateRequestToUpdate(UpdateSpidDataRequest request)
        {
            throw new NotImplementedException();
        }

        public bool DeleteSpidServices(int SpidServiceID, out int errorCode, out string errorMessage)
        {
            errorCode = 0;
            errorMessage = string.Empty;
            return true;
        }

        public bool ExistOrderNotPayed(IEnumerable<int> orderIdList)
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
            return;
        }

        public void FinalizeServiceL3(int serviceID, int deviceId, int state)
        {
            return;
        }

        public void FinalizeServiceOTP(int serviceId, int deviceId, DateTime activationDate, int state)
        {
            return;
        }

        public Aruba.Business.ReadModel.Anagrafica GetAnagraphic(string fiscalCode, string vatCode)
        {
            return new Aruba.Business.ReadModel.Anagrafica()
            {
                IDTipoUtenteAnagrafica = IDTipoUtenteAnagrafica,
                IDAnagrafica = IDAnagrafica,
                Nome = Nome,
                CognomeRs = Cognome,
                CodiceFiscale = CodiceFiscale,
                Indirizzo = Indirizzo,
                Provincia = Provincia,
                Comune = Comune,
                Cap = Cap,
                Stato = CustomerCountry,
                Cell = CellPhoneNumber.ToString(),
                Telefono = TelNumber.ToString(),
                Email = Email,
                CodiceAnagrafico = CodiceAnagrafico,
            };
        }

        public SpidImportCheckResponse GetCondtionsImport(PostImportSpidServiceRequest request)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ConventionData> GetConventionData(string ConventionCode, DateTime? ValidInDate)
        {
            return new List<ConventionData>()
            {
                new ConventionData()
                {
                ActivatedOnUtc = ConventionActivatedOnUtc,
                ExpiresOnUtc = ConventionExpiresOnUtc,
                ConventionCode = ConventionCode,
                ConventionID = ConventionID,
                ConventionPayerTypeID = ConventionPayerTypeID,
                ConventionTypeDescription = ConventionTypeDescription,
                ConventionTypeID = ConventionTypeID,
                Description = ConventionDescription,
                }
            };
        }

        public IEnumerable<ConventionPayerType> GetConventionPayerTypes(int conventionPayerTypeID)
        {
            throw new NotImplementedException();
        }

        public CustomerResult GetCustomerByID(int idAnagraphic)
        {
            return new CustomerResult()
            {
                BrandCode = BrandCode,
                BrandName = BrandName,
                CompanyCode = CompanyCode,
                CompanyName = CompanyName,
                CustomerBusinessName = RagioneSociale,
                CustomerCode = IDAnagrafica.ToString(),
                CustomerFirstName = Nome,
                CustomerLastName = Cognome,
                Email = Email,
                FiscalCode = CodiceFiscale,
                FaxNumber = FaxNumber,
                MobilePhoneNumber = CellPhoneNumber,
                PhoneNumber = TelNumber,
                UserName = UserName,
                CloudUserName = CloudUserName,
                VatNumber1 = VATNumber,
                StateCode = CustomerCountry,
                ProvinceCode = Provincia,
                Commune = Comune,
                Address = Indirizzo,
                IsCloudRetailer = IsCloudRetailer,
            };
        }

        public DeliveryServiceOrder GetDeliveryServiceOrder(int orderId)
        {
            return new DeliveryServiceOrder()
            {
                MultiOrderId = null,
                Id = 89694100,
                CustomerCountry = CustomerCountry,
                CustomerEmail = Email,
                CustomerFirstName = Nome,
                CustomerLastNameOrBusinessName = Cognome,
                CustomerFiscalCode = CodiceFiscale,
                CustomerMunicipality = Comune,
                CustomerProvince = Provincia,
                CustomerVatNo = VATNumber,
                ConventionCode = ConventionCode,
                CustomerAddress = Indirizzo,
                OrderItemId = OrderItemId,
                IsCanceled = IsCanceled,
                RegistryCustomerId = IDAnagrafica,
                RegistryCustomerTypeId = Aruba.Business.ReadModel.Enums.SubjectLegalType.Individual,
                Description = "SPID",
                CreatedOn = OrderCreatedOn,
                ExpirationDate = Convert.ToDateTime("2023-10-17 15:10:17.840"),
                Lines = new List<DeliveryServiceOrderLine>() {
                    new DeliveryServiceOrderLine()
                    {
                        BundleId = BundleId,
                        BundleItemId = BundleItemId,
                        ConversionTypeId = ConversionTypeId,
                        OrderedBundleId = OrderedBundleId,
                        IsCanceled = IsCanceled,
                        IsPaid = IsPaid,
                        IsProcessed = IsProcessed,
                        IsRenewal = IsRenewal,
                        IsUpgradeOrDowngrade = IsUpgradeOrDowngrade,
                        ItemDescription = "Identità Digitale Minori",
                        PaymentId = 57660793,
                        SalesTypeId = SalesTypeId,
                        PaymentTypeId = IdTipoPagamenti,
                        Price = 0,
                        Quantity = Quantity,
                        ServiceLinkId = 2217226,
                        UniqueItemId = 75480571,
                        OrderId = 89694100,
                        ItemId = 5857,
                        Duration = DurationYears * 12,
                        SalesTypeDescription = "Attivazione Servizio Acquistato",
                        ServiceSqlTableLink = "Arubadelivery.SpidIdentityServices",
                        ProcessedOn = OrderCreatedOn,
                        ServiceEndsOn = Convert.ToDateTime("2023-10-17 15:10:17.840"),
                        ServiceStartsOn = OrderCreatedOn,
                    },
                    new DeliveryServiceOrderLine()
                    {
                        BundleId = BundleId,
                        BundleItemId = BundleItemId,
                        ConversionTypeId = ConversionTypeId,
                        OrderedBundleId = OrderedBundleId,
                        IsCanceled = IsCanceled,
                        IsPaid = IsPaid,
                        IsProcessed = IsProcessed,
                        IsRenewal = IsRenewal,
                        IsUpgradeOrDowngrade = IsUpgradeOrDowngrade,
                        PaymentTypeId = IdTipoPagamenti,
                        ItemDescription = "OTP Mobile",
                        PaymentId = 57660793,
                        SalesTypeId = SalesTypeId,
                        Price = 0,
                        Quantity = Quantity,
                        ServiceLinkId = 2217227,
                        UniqueItemId = 75480572,
                        OrderId = 89694100,
                        ItemId = 4043,
                        Duration = DurationYears * 12,
                        SalesTypeDescription = "Attivazione Servizio Acquistato",
                        ServiceSqlTableLink = "Arubadelivery.SpidOTPServices",
                        ProcessedOn = OrderCreatedOn,
                        ServiceEndsOn = Convert.ToDateTime("2023-10-17 15:10:17.840"),
                        ServiceStartsOn = OrderCreatedOn,
                    }
                }

            };
        }

        public DeliveryServiceOrder GetOrdersByMultiOrderId(string idMultiOrder)
        {
            return new DeliveryServiceOrder()
            {

            };
        }

        public IEnumerable<OrderToPay> GetEsecurityOrdersToPay(int technorailArticle, DateTime fromDate)
        {
            throw new NotImplementedException();
        }

        public string GetGdprServiceCodeFromIdentityType(Aruba.Business.ReadModel.Enums.SubjectLegalType type)
        {

            switch (type)
            {
                case Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business: return "SPIDLEG";
                default: return "SPIDFIS";
            }
        }

        public string GetIdentificationLabel(AidpRecognitionType identification)
        {

            switch (identification)
            {
                case AidpRecognitionType.InPerson: return "SPID_IDENTIFICATION_PERSON";
                case AidpRecognitionType.Cie: return "SPID_IDENTIFICATION_CIE";
                case AidpRecognitionType.TsCns: return "SPID_IDENTIFICATION_TS_CNS";
                case AidpRecognitionType.Signature: return "SPID_IDENTIFICATION_SIGNATURE";
                case AidpRecognitionType.Online: return "SPID_IDENTIFICATION_DEVISU_ONLINE";
                case AidpRecognitionType.RemoteSignature: return "SPID_IDENTIFICATION_REMOTE_SIGNATURE";
                default:
                case AidpRecognitionType.None:
                    return string.Empty;
            }
        }

        public AidpRecognitionType GetIdentificationType(int id)
        {
            switch (id)
            {
                case 0: return AidpRecognitionType.None;
                case 1: return AidpRecognitionType.InPerson;
                case 2: return AidpRecognitionType.Online;
                case 3: return AidpRecognitionType.Signature;
                case 4: return AidpRecognitionType.TsCns;
                case 5: return AidpRecognitionType.Cie;
                case 6: return AidpRecognitionType.RemoteSignature;
                default:
                    throw new Exception();
            }
        }

        public AidpRecognitionType GetIdentificationType(string identification)
        {
            switch (identification)
            {
                case "SPID_IDENTIFICATION_PERSON": return AidpRecognitionType.InPerson;
                case "SPID_IDENTIFICATION_CIE": return AidpRecognitionType.Cie;
                case "SPID_IDENTIFICATION_TS_CNS": return AidpRecognitionType.TsCns;
                case "SPID_IDENTIFICATION_SIGNATURE": return AidpRecognitionType.Signature;
                case "SPID_IDENTIFICATION_DEVISU_ONLINE": return AidpRecognitionType.Online;
                case "SPID_IDENTIFICATION_REMOTE_SIGNATURE": return AidpRecognitionType.RemoteSignature;
                default: throw new Exception();
            }
        }

        public int GetLoginID(string username)
        {
            throw new NotImplementedException();
        }

        public List<string> GetLoginsByAnagraphicID(int idAnagraphic)
        {
            return new List<string>() { UserName };
        }

        public Aruba.Business.DTO.PhoneNumber GetPhoneNumber(string number)
        {
            Aruba.Business.DTO.PhoneNumber result = new Aruba.Business.DTO.PhoneNumber();
            if (!string.IsNullOrWhiteSpace(number))
            {
                if (number.StartsWith("+") && (number.Length > 3))
                {
                    result.Prefix = number.Substring(0, 3);
                    result.Number = number.Substring(4);
                }
                else
                {
                    result.Number = number;
                }
            }

            return result;
        }

        public List<SpidShipmentOrderDetails> GetRequestedSpidShipment(SpidShipmentFilterPIRequest input)
        {
            throw new NotImplementedException();
        }

        public List<int> GetServicesByMultiOrderID(string MultiOrderID)
        {
            throw new NotImplementedException();
        }

        public string GetSpidAdminPanelLink(string buildTokenLink, string adminPanelLink)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<GetSpidServiceResult> GetSpidChildServices(int parentServiceID, bool includeDeleted = false)
        {
            return new List<GetSpidServiceResult>
            {
                new GetSpidServiceResult(){ ServiceID = 2217227 },
            };
        }

        public GetSpidCustomerDataByIdentityIdResult GetSpidCustomerDataByIdentityId(string identityID)
        {
            throw new NotImplementedException();
        }

        public SpidDevisuType GetSpidDevisuType(int id)
        {
            switch (id)
            {
                case 1: return SpidDevisuType.PERSON;
                case 2: return SpidDevisuType.TS_CNS;
                case 3: return SpidDevisuType.SIGNATURE;
                case 4: return SpidDevisuType.DEVISU_ONLINE;
                case 5: return SpidDevisuType.CIE;
                case 6: return SpidDevisuType.RemoteSignature;
                default:
                    throw new Exception();
            }

        }

        public SpidDevisuType GetSpidIdentificationTypeFromParentServiceID(int serviceId)
        {
            throw new NotImplementedException();
        }

        public string GetSpidIdentityIdFromServiceId(int serviceId)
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

        public IEnumerable<GetSpidOtpServiceResult> GetSpidOtpServiceDetails(int idCustomer)
        {
            throw new NotImplementedException();
        }

        public RenewLockingCondition GetSpidRenewLockingConditions(int serviceId, int? articleSpid, Aruba.Business.DTO.ExternalServices.Exentrica.Spid spid)
        {
            throw new NotImplementedException();
        }

        public GetSpidServiceDetailResult GetSpidServiceDetail(int serviceId)
        {
            if (serviceId.Equals(2217226))
                return new GetSpidServiceDetailResult()
                {
                    ActivatedOnUtc = activeDate,
                    CustomerID = IDAnagrafica,
                    ExpiresOnUtc = expireDate,
                    ParentServiceID = null,
                    ServiceID = 2217226,
                    ServiceStatusID = (int)Aruba.Business.ReadModel.Enums.ServiceStatuses.Active,
                    Statusdesc = "Active",
                    Description = "",
                    Duration = DurationYears * 12,
                    EncryptedIdentityId = EncryptedAIDP,
                    DurationL3 = 0,
                    IdentificationTypeId = 3,
                    LoginID = LoginID,
                    Login = UserName,
                    SpidID = null,
                    SpidIdentityTypesDescription = null,
                    SpidIdentityTypesId = null,
                    OTPExternatID = null,
                    OTPServiceTypeDesc = null,
                    OTPServiceTypeId = null,
                    L3ExternalId = null,
                    L3ServiceTypeDesc = null,
                    L3ServiceTypeId = null,
                };
            else
                return new GetSpidServiceDetailResult()
                {
                    ActivatedOnUtc = activeDate,
                    CustomerID = IDAnagrafica,
                    ExpiresOnUtc = expireDate,
                    ParentServiceID = null,
                    ServiceID = 2217227,
                    ServiceStatusID = ServiceStatusID,
                    Statusdesc = "Active",
                    Description = "",
                    Duration = DurationYears * 12,
                    EncryptedIdentityId = EncryptedAIDP,
                    DurationL3 = 0,
                    IdentificationTypeId = 3,
                    LoginID = LoginID,
                    Login = UserName,
                    SpidID = null,
                    SpidIdentityTypesDescription = null,
                    SpidIdentityTypesId = null,
                    OTPExternatID = OTPExternatID,
                    OTPServiceTypeDesc = null,
                    OTPServiceTypeId = OTPServiceTypeId,
                    L3ExternalId = null,
                    L3ServiceTypeDesc = null,
                    L3ServiceTypeId = null,
                };
        }

        public GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer)
        {

            return new GetSpidIdentityServiceResult()
            {
                ActivatedOnUtc = activeDate,
                ExpiresOnUtc = expireDate,
                ParentServiceID = null,
                ClassOfServiceID = ClassOfServiceID,
                CompanyID = CompanyID,
                CustomerID = IDAnagrafica,
                OrderID = 87555973,
                Quantity = Quantity,
                ServiceID = 2215457,
                ProvisioningTypeID = ProvisioningTypeID,
                SpidEncryptedIdentityId = EncryptedAIDP,
                SpidIdentityId = AIDP,
                ServiceStatusID = ServiceStatusID,
                SpidIdentificationTypeId = (int)SpidDevisuType.PERSON,
                SpidIdentificationTypeCode = SpidDevisuType.PERSON.ToString(),
                SpidIdentificationTypeDescription = SpidDevisuType.PERSON.ToString(),
                SpidIdentityTypeDescription = SpidIdentityType.SPID_IDENTITY_INDIVIDUAL.ToString(),
                SpidIdentityTypeCode = ((int)SpidIdentityType.SPID_IDENTITY_INDIVIDUAL).ToString(),
                OtpServices = new List<GetSpidOtpServiceResult>() {
                new GetSpidOtpServiceResult()
                {
                    Serial = string.Empty ,
                    CompanyID = CompanyID,
                    CustomerID = IDAnagrafica,
                    ProvisioningTypeID = ProvisioningTypeID,
                    ActivatedOnUtc = activeDate,
                    ExpiresOnUtc =  expireDate,
                    ClassOfServiceID = ClassOfServiceID,
                    CredentialID = 1,
                    ServiceID = 2215458,
                    ParentServiceID =  2215457,
                    Quantity = Quantity,
                    ServiceStatusID = ServiceStatusID,
                    OrderID = 87555973,
                    SpidOtpCode = SpidOtpType.SPID_OTP_MOBILE.ToString(),
                    SpidOtpDuration = 12,
                    SpidOtpQuantity = Quantity,
                    SpidOtpServiceTypeId = 1,
                    SpidOtpDescription = SpidOtpType.SPID_OTP_MOBILE.ToString(),
                }
                },
            };
        }

        public List<SpidServiceData> GetSpidServiceFromCustomerId(int? idCustomer)
        {
            return new List<SpidServiceData>()
            {
                // identity
               new SpidServiceData() {
                    Login = UserName,
                    ActivatedDate = new DateTime(2022, 03, 30, 9 , 46 , 46),
                    ExpireDate = new DateTime(2023, 7, 1, 0 , 0 , 0),
                    SpidId = AIDP,
                    EncryptedIdentityId = EncryptedAIDP,
                    SpidIdentityTypes_Descr = "SPID Identity Individual person",
                    IdentificationTypeId = 1,
                    Duration =   DurationYears * 12,
                    LoginID = LoginID,
                    ServiceID = 2217222,
                    IdServiceState = (int)Aruba.Business.ReadModel.Enums.ServiceStatuses.Active,
                    ServiceStateDesc = Aruba.Business.ReadModel.Enums.ServiceStatuses.Active.ToString(),
                    IdentificationTypeDesc = SpidDevisuType.PERSON.ToString(),
                    SpidIdentityTypes_Id = (int)SpidIdentityType.SPID_IDENTITY_INDIVIDUAL,
                    Orders = new List<CustomerSpidOrder>()
                    {
                        new CustomerSpidOrder()
                        {
                              Annullato = IsCanceled,
                              FlagEvaso = IsProcessed,
                              CodiceConvenzione = ConventionCode,
                              IdAnagrafica = IDAnagrafica,
                              IdArticolo_Ordine = OrderItemId,
                              Costo = 0,
                              Rinnovo = 0,
                              DataOrdine = new DateTime(2022, 03, 30, 11 , 46 , 0),
                              DataEvasione = new DateTime(2022, 03, 30, 11 , 46 , 0),
                              IdOrdine = 89692195,
                              IdItems = 75469578,
                              IdPagamento = 57659353,
                              ServiceId = 2217222,
                              IdArticoloItems = 3880,
                              IdTipoVendita = 2,
                              IdTipoPagamenti = IdTipoPagamenti,
                        }
                    },
               },
                // otp mobile
               new SpidServiceData()
               {
                    ServiceID = 2217223,
                    ParentServiceId = 2217222,
                    IdServiceState = (int)Aruba.Business.ReadModel.Enums.ServiceStatuses.Active,
                    ServiceStateDesc = Aruba.Business.ReadModel.Enums.ServiceStatuses.Active.ToString(),
                    OTPServiceTypeId = (int)SpidCredentialType.OTP_MOBILE,
                    OTPServiceTypeDesc = SpidCredentialType.OTP_MOBILE.ToString(),
                    Duration =  DurationYears * 12,
                    OTPExternalID = 1,
                    ActivatedDate = activeDate,
                    ExpireDate = expireDate,
                    LoginID = LoginID,
                    Login = UserName,
                    Orders = new List<CustomerSpidOrder>()
                    {
                         new CustomerSpidOrder()
                        {
                              Annullato = false,
                              IdOrdine = 89692195,
                              CodiceConvenzione = null,
                              DataOrdine = new DateTime(2022, 03, 30, 11 , 46 , 0),
                              DataEvasione = new DateTime(2022, 03, 30, 11 , 46 , 0),
                              Costo = 0,
                              FlagEvaso = true,
                              IdItems = 75469578,
                              IdPagamento = 57659353,
                              ServiceId = 2217222,
                              Rinnovo = 0,
                              IdAnagrafica = IDAnagrafica,
                              IdArticoloItems = 3880,
                              IdArticolo_Ordine = OrderItemId,
                              IdTipoVendita = 2,
                              IdTipoPagamenti = IdTipoPagamenti,
                        }
                    },
               },
                // identity under age
               new SpidServiceData() {
                    ServiceID = 2217226,
                    IdServiceState = (int)Aruba.Business.ReadModel.Enums.ServiceStatuses.Active,
                    ServiceStateDesc = Aruba.Business.ReadModel.Enums.ServiceStatuses.Active.ToString(),
                    IdentificationTypeId = 1,
                    IdentificationTypeDesc = SpidDevisuType.CIE.ToString(),
                    SpidId = "AIDP_2",
                    Duration =   DurationYears * 12,
                    ActivatedDate = activeDate,
                    ExpireDate = expireDate,
                    LoginID = LoginID,
                    Login = UserName,
                    SpidIdentityTypes_Descr = "SPID Identity Under Age",
                    SpidIdentityTypes_Id = (int)SpidIdentityType.SPID_IDENTITY_UNDERAGE,
                    EncryptedIdentityId = EncryptedAIDP,
                    Orders = new List<CustomerSpidOrder>()
                    {
                         new CustomerSpidOrder()
                         {
                              Annullato = false,
                              IdOrdine = 89694100,
                              CodiceConvenzione = "SPID-UNDERAGETOPERSONAL",
                              DataOrdine = new DateTime(2022, 03, 30, 11 , 46 , 0),
                              DataEvasione = new DateTime(2022, 03, 30, 11 , 46 , 0),
                              Costo = 0,
                              FlagEvaso = true,
                              IdItems = 75480571,
                              IdPagamento = 57660793,
                              ServiceId = 2217226,
                              Rinnovo = 0,
                              IdAnagrafica = IDAnagrafica,
                              IdArticoloItems = 5857,
                              IdArticolo_Ordine = OrderItemId,
                              IdTipoVendita = 2,
                              IdTipoPagamenti = IdTipoPagamenti,
                         }
                    },
               },
               // otp mobile under age
               new SpidServiceData()
               {
                    ServiceID = 2217227,
                    ParentServiceId = 2217226,
                    IdServiceState = (int)Aruba.Business.ReadModel.Enums.ServiceStatuses.Active,
                    ServiceStateDesc = Aruba.Business.ReadModel.Enums.ServiceStatuses.Active.ToString(),
                    OTPServiceTypeId = (int)SpidCredentialType.OTP_MOBILE,
                    OTPServiceTypeDesc = SpidCredentialType.OTP_MOBILE.ToString(),
                    Duration =  DurationYears * 12,
                    OTPExternalID = 1,
                    ActivatedDate = activeDate,
                    ExpireDate = expireDate,
                    LoginID = LoginID,
                    Login = UserName,
                    Orders = new List<CustomerSpidOrder>()
                    {
                        new CustomerSpidOrder()
                        {
                              Annullato = IsCanceled,
                              Rinnovo = IsRenewal ? 1 : 0 ,
                              IdAnagrafica = IDAnagrafica,
                              IdArticolo_Ordine = OrderItemId,
                              IdOrdine = 89694100,
                              CodiceConvenzione = "SPID-UNDERAGETOPERSONAL",
                              DataOrdine = new DateTime(2022, 03, 30, 11 , 46 , 0),
                              DataEvasione = new DateTime(2021, 11, 12, 9 , 22 , 9),
                              Costo = 0,
                              FlagEvaso = true,
                              IdItems = 75480572,
                              //IdPagamento = 55797455,
                              ServiceId = 2215458,
                              IdArticoloItems = 4043,
                              IdTipoVendita = 4,
                              IdTipoPagamenti = 101,
                        }
                    },
               }
           };
        }

        public Aruba.Business.ReadModel.Enums.SubjectLegalType GetSubjectLegalTypeID(SubjectLegalTypeRequest request)
        {
            throw new NotImplementedException();
        }

        public List<int> GetUnpaidOrderForServiceIDs(List<int> services)
        {
            throw new NotImplementedException();
        }

        public bool IsImportedConvention(string conventionCode)
        {
            if (!string.IsNullOrEmpty(conventionCode))
            {
                DateTime today = DateTime.Now;
                var conventions = GetConventionData(conventionCode, today);

                if (conventions != null && conventions.Any())
                {
                    var conv = conventions.OrderByDescending(h => h.ExpiresOnUtc).FirstOrDefault(t => t.ExpiresOnUtc > today);
                    if (conv != null)
                        return conv.ConventionTypeID.Equals(CommConventionType.Import);
                }
            }
            return false;
        }

        public bool IsImportedConventionForGenerateRenewOrder(string conventionCode)
        {
            return IsImportedConvention(conventionCode) && conventionCode.Equals("IMPCDRL22");
        }

        public void RollBackDeliveryModelTran()
        {
            return;
        }

        public void RollBackPaymentModelTran()
        {
            return;
        }

        public void RollBackTechnoModelTran()
        {
            return;
        }

        public int SetArubaPayment(ArubaPayment input)
        {
            throw new NotImplementedException();
        }

        public void SetOrdersBilled(IEnumerable<int> ordersToSetPaymentID, int paymentID)
        {
            return;
        }

        public ServiceStatus ToArubaDeliveryCredentialStateID(ServiceStatus actualState, SpidCredentialType credentialType, AidpCredentialStates newState)
        {
            throw new NotImplementedException();
        }

        public ServiceStatus ToArubaDeliveryIdentityStateID(AidpIdentityStates state)
        {
            throw new NotImplementedException();
        }

        public ServiceStatus ToServiceState(int state)
        {
            switch (state)
            {
                case 1: return ServiceStatus.Activating;
                case 2: return ServiceStatus.Active;
                case 3: return ServiceStatus.Suspending;
                case 4: return ServiceStatus.Suspended;
                case 5: return ServiceStatus.Deactivating;
                case 6: return ServiceStatus.Deactivated;
                case 7: return ServiceStatus.Created;
                case 8: return ServiceStatus.ToBeActivated;
                case 9: return ServiceStatus.ToBeUpgraded;
                case 10: return ServiceStatus.Deleted;
                case 11: return ServiceStatus.ActivatingError;
                case 12: return ServiceStatus.DeactivatingError;
                case 13: return ServiceStatus.Renewing;
                case 14: return ServiceStatus.RenewingError;
                case 15: return ServiceStatus.Renewed;
                case 16: return ServiceStatus.Importing;
                case 17: return ServiceStatus.NotActive;
                case 18: return ServiceStatus.ActivationSuspension;
                case 19: return ServiceStatus.ActivationStopping;
                case 20: return ServiceStatus.ActivationCanceled;
                case 21: return ServiceStatus.SuspendingError;
                default:
                    throw new Exception();
            }
        }

        public SpidOtpType ToSpidOtpType(int id)
        {
            switch (id)
            {
                case 1: return SpidOtpType.SPID_OTP_MOBILE;
                case 2: return SpidOtpType.SPID_OTP_DISPLAY;
                case 3: return SpidOtpType.SPID_OTP_USB;
                case 4: return SpidOtpType.SPID_OTP_DISPLAY_CARD;
                default: throw new Exception();
            }

        }

        public SpidL3Type ToSpidL3Type(int id)
        {
            switch (id)
            {
                case 1: return SpidL3Type.SPID_L3_ASSOCIATION;
                default: throw new Exception();
            }

        }

        public void UpdateSpidService(UpdateSpidService spidService)
        {
            return;
        }

        public SpidStatesForPAT GetIdentityPATState(AidpIdentityStates state)
        {
            throw new NotImplementedException();
        }

        public SpidStatesForPAT GetCredentialPATState(AidpCredentialStates state)
        {
            throw new NotImplementedException();
        }

        public SpidIdentityType ToIdentityType(string input)
        {
            switch (input)
            {
                case "SPID_IDENTITY_INDIVIDUAL": return SpidIdentityType.SPID_IDENTITY_INDIVIDUAL;
                case "SPID_IDENTITY_LEGAL": return SpidIdentityType.SPID_IDENTITY_LEGAL;
                case "SPID_IDENTITY_PROFESSIONAL": return SpidIdentityType.SPID_IDENTITY_PROFESSIONAL;
                case "SPID_IDENTITY_UNDERAGE": return SpidIdentityType.SPID_IDENTITY_UNDERAGE;
                default:
                    throw new Exception("ToAidpPersonType: " + input);
            }
        }

        ExistOrderNotPayedResult ISpidBusinessFake.ExistOrderNotPayed(IEnumerable<int> orderIdList)
        {
            throw new NotImplementedException();
        }

        public GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer, bool onlyPersonal = false)
        {
            return new GetSpidIdentityServiceResult()
            {
                ClassOfServiceID = ClassOfServiceID,
                ProvisioningTypeID = ProvisioningTypeID,
                ServiceStatusID = ServiceStatusID,
                Quantity = Quantity,
                CompanyID = CompanyID,
                SpidIdentificationTypeId = 4,
                ActivatedOnUtc = activeDate,
                ExpiresOnUtc = expireDate,
                SuspendedOnUtc = null,
                DeactivatedOnUtc = null,
                CustomerID = IDAnagrafica,
                OrderID = 89694100,
                ServiceID = 2217226,
                SpidIdentificationTypeCode = SpidDevisuType.PERSON.ToString(),
                SpidIdentificationTypeDescription = SpidDevisuType.PERSON.ToString(),
                SpidEncryptedIdentityId = EncryptedAIDP,
                SpidIdentityId = "AIDP_2",
                SpidIdentityTypeCode = SpidIdentityType.SPID_IDENTITY_UNDERAGE.ToString(),
                SpidIdentityTypeDescription = "SPID Identity Under Age",
                SpidSubAccountName = null,
                SpidSubAccountParentIdentityId = null,
                ParentServiceID = null,
                OtpServices = new List<GetSpidOtpServiceResult>{
                        new GetSpidOtpServiceResult()
                        {
                            ActivatedOnUtc = activeDate,
                            ExpiresOnUtc = expireDate,
                            SuspendedOnUtc = null,
                            DeactivatedOnUtc = null,
                            ClassOfServiceID=ClassOfServiceID,
                            ProvisioningTypeID = ProvisioningTypeID,
                            ServiceStatusID = ServiceStatusID,
                            Quantity=1,
                            CompanyID= CompanyID,
                            CustomerID=IDAnagrafica,
                            OrderID = 89694100,
                            ServiceID = 2217227,
                            ParentServiceID = 2217226,
                            SpidOtpDuration = 12,
                            SpidOtpQuantity = Quantity,
                            CredentialID = 1,
                            Serial = "Serial",
                            SpidOtpCode = SpidOtpType.SPID_OTP_MOBILE.ToString(),
                            SpidOtpDescription =SpidOtpType.SPID_OTP_MOBILE.ToString(),
                            SpidOtpServiceTypeId = 0,
                        }
                    },
                L3Services = null,
            };
        }

        public SpidImportCheckResponse GetConditionsImport(PostImportSpidServiceRequest request)
        {
            throw new NotImplementedException();
        }

        public bool IsConversionConvention(string conventionCode)
        {
            if (!string.IsNullOrEmpty(conventionCode))
            {
                DateTime today = DateTime.Now;
                var conventions = GetConventionData(conventionCode, today);

                if (conventions != null && conventions.Any())
                {
                    var conv = conventions.OrderByDescending(h => h.ExpiresOnUtc).FirstOrDefault(t => t.ExpiresOnUtc > today);
                    if (conv != null)
                        return conv.ConventionTypeID.Equals(CommConventionType.Conversion);
                }
            }
            return false;
        }

        public string FormatSpidCoreExternalId(AidpCustomerType aidpCustomerType, int customerId, int serviceId)
        {
            throw new NotImplementedException();
        }

        public int GetCustomerIdFromSpidCoreExternalId(string spidCoreExternalId)
        {
            throw new NotImplementedException();
        }

        public List<SpidSubAccountResult> GetSpidSubAccountByServiceId(int serviceId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<GetSpidIdentityServiceResult> GetSpidServiceAndSubaccountFromCustomerId(int idCustomer)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<GetSpidIdentityServiceResult> GetSpidIdentityServiceByIdentityId(string identityID, bool includeDeleted = false)
        {
            return new List<GetSpidIdentityServiceResult>()
            {
                new GetSpidIdentityServiceResult()
                {
                    ClassOfServiceID=ClassOfServiceID,
                    ProvisioningTypeID = ProvisioningTypeID,
                    ServiceStatusID = ServiceStatusID,
                    Quantity=Quantity,
                    CompanyID= CompanyID,
                    SpidIdentificationTypeId = 4,
                    ActivatedOnUtc = activeDate,
                    ExpiresOnUtc = expireDate,
                    SuspendedOnUtc = null,
                    DeactivatedOnUtc = null,
                    CustomerID=IDAnagrafica,
                    OrderID = 89692195,
                    ServiceID = 2217222,
                    SpidIdentificationTypeCode = SpidDevisuType.PERSON.ToString(),
                    SpidIdentificationTypeDescription = SpidDevisuType.PERSON.ToString(),
                    SpidEncryptedIdentityId = EncryptedAIDP,
                    SpidIdentityId = AIDP,
                    SpidIdentityTypeCode =  SpidIdentityType.SPID_IDENTITY_INDIVIDUAL.ToString(),
                    SpidIdentityTypeDescription = "SPID Identity Individual person",
                    SpidSubAccountName = null,
                    SpidSubAccountParentIdentityId = null,
                    ParentServiceID = null,
                    OtpServices = new List<GetSpidOtpServiceResult>{
                        new GetSpidOtpServiceResult()
                        {
                            ActivatedOnUtc = activeDate,
                            ExpiresOnUtc = expireDate,
                            SuspendedOnUtc = null,
                            DeactivatedOnUtc = null,
                            ClassOfServiceID=ClassOfServiceID,
                            ProvisioningTypeID = ProvisioningTypeID,
                            ServiceStatusID = ServiceStatusID,
                            Quantity=1,
                            CompanyID= CompanyID,
                            CustomerID=IDAnagrafica,
                            OrderID = 89692195,
                            ServiceID = 2217223,
                            ParentServiceID = 2217222,
                            SpidOtpDuration = 12,
                            SpidOtpQuantity = Quantity,
                            CredentialID = 1,
                            Serial = "Serial",
                            SpidOtpCode = SpidOtpType.SPID_OTP_MOBILE.ToString(),
                            SpidOtpDescription =SpidOtpType.SPID_OTP_MOBILE.ToString(),
                            SpidOtpServiceTypeId = 0,
                        }
                    },
                    L3Services = null,
                },
                new GetSpidIdentityServiceResult()
                {
                    ClassOfServiceID=ClassOfServiceID,
                    ProvisioningTypeID = ProvisioningTypeID,
                    CustomerID=IDAnagrafica,
                    CompanyID= CompanyID,
                    ServiceStatusID = ServiceStatusID,
                    Quantity=Quantity,
                    SpidIdentificationTypeId = 4,
                    ActivatedOnUtc = activeDate,
                    ExpiresOnUtc = expireDate,
                    SuspendedOnUtc = null,
                    DeactivatedOnUtc = null,
                    OrderID = 89694100,
                    ServiceID = 2217226,
                    SpidIdentificationTypeCode = SpidDevisuType.PERSON.ToString(),
                    SpidIdentificationTypeDescription = SpidDevisuType.PERSON.ToString(),
                    SpidEncryptedIdentityId = EncryptedAIDP,
                    SpidIdentityId = "AIDP_2",
                    SpidIdentityTypeCode =  SpidIdentityType.SPID_IDENTITY_UNDERAGE.ToString(),
                    SpidIdentityTypeDescription = "SPID Identity Under Age",
                    SpidSubAccountName = null,
                    SpidSubAccountParentIdentityId = null,
                    ParentServiceID = null,
                    OtpServices = new List<GetSpidOtpServiceResult>{
                        new GetSpidOtpServiceResult()
                        {
                            ActivatedOnUtc = activeDate,
                            ExpiresOnUtc = expireDate,
                            SuspendedOnUtc = null,
                            DeactivatedOnUtc = null,
                            ClassOfServiceID=ClassOfServiceID,
                            ProvisioningTypeID = ProvisioningTypeID,
                            ServiceStatusID = ServiceStatusID,
                            Quantity=1,
                            CompanyID= CompanyID,
                            CustomerID=IDAnagrafica,
                            OrderID = 89694100,
                            ServiceID = 2217227,
                            ParentServiceID = 2217226,
                            SpidOtpDuration = 12,
                            SpidOtpQuantity = Quantity,
                            CredentialID = 1,
                            Serial = "Serial",
                            SpidOtpCode = SpidOtpType.SPID_OTP_MOBILE.ToString(),
                            SpidOtpDescription =SpidOtpType.SPID_OTP_MOBILE.ToString(),
                            SpidOtpServiceTypeId = 0,
                        }
                    },
                    L3Services = null,
                }
            };
        }

        public void UpdateRootSpidService(int serviceId, string identityId, string encryptedIdentityId)
        {
            return;
        }
    }
}
