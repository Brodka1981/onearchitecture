using System;
using System.Collections.Generic;
using System.Linq;
using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.ESecurity.Response;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.COMM;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Order;

namespace UnitTestInterface.Esecurity
{
    public class SPIDBLFake : ISpidBusinessFake
    {
        #region For Test

        public PostImportSpidServiceRequest CreatePostImportSpidServiceRequest(string conv, SpidIdentityType type, bool addOtp, bool addL3)
        {
            DateTime activeDate = new DateTime(2022, 07, 1, 0, 0, 0, 0);
            DateTime expire = new DateTime(2023, 07, 1, 0, 0, 0, 0);
            // Call WebAPI
            var request = new PostImportSpidServiceRequest()
            {
                Contracts = new List<ContractConsensus>()
                {
                    new ContractConsensus()
                    {
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 18,
                        ContractTypeCode = "T"
                    },
                    new ContractConsensus()
                    {
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 36,
                        ContractTypeCode = "E"
                    },
                       new ContractConsensus()
                    {
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 40,
                        ContractTypeCode = "M"
                    },
                    new ContractConsensus()
                    {
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 44,
                        ContractTypeCode = "P"
                    },
                },
                OptServices = new List<SpidOTPServices>() {
                    new SpidOTPServices()
                    {
                        CredentialID = "1",
                        DurationYears = 1,
                        ExpireDate = expire,
                        OTPType = SpidOtpType.SPID_OTP_MOBILE,
                        ActivatedDate = activeDate,
                    }
                },
                RequestClientIp = null,
                SendMailNewCustomerCredentials = true,
                SendMailOrderConfirm = true,
                UseCustomTemplateForNotifications = false,
                ConventionCode = conv, // "IMPCDRL22",
            };

            if (type.Equals(SpidIdentityType.SPID_IDENTITY_INDIVIDUAL))
            {
                request.IdentityService = new IdentityService()
                {
                    IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_INDIVIDUAL,
                    IdentityID = "",
                    ActivatedDate = activeDate,
                    ExpiresDate = expire,
                    DurationYears = 1,
                    EncryptedIdentityID = "TESTAIDP",
                };

                request.CustomerData = new SpidImportDemographicData()
                {
                    CustomerType = 1,
                    FirstName = "Fopettozo",
                    LastName = "Sosidife",
                    //BusinessName = string.Empty,
                    FiscalCode = "SSDFTT86H06L471D",
                    //VATNumber = string.Empty,
                    Address = "Address",
                    City = "Naples",
                    PR = "NA",
                    ZIPCode = "Z300",
                    CoutryCode = "IT",
                    CellPhoneNumber = "+39333123456",
                    TelNumber = "+39333123456",
                    Email = "test@test.it",
                };
            }

            if (type.Equals(SpidIdentityType.SPID_IDENTITY_LEGAL))
            {
                request.IdentityService = new IdentityService()
                {
                    IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_LEGAL,
                    IdentityID = "AIDP0000000001",
                    ActivatedDate = activeDate,
                    ExpiresDate = expire,
                    DurationYears = 1,
                    EncryptedIdentityID = "TESTAIDP",
                };

                request.CustomerData = new SpidImportDemographicData()
                {
                    CustomerType = 3,
                    BusinessName = "IT12345678901",
                    VATNumber = "IT12345678901",
                    Address = "Address",
                    City = "City",
                    PR = "NA",
                    ZIPCode = "Z300",
                    CoutryCode = "IT",
                    CellPhoneNumber = "+39333123456",
                    TelNumber = "+39333123456",
                    Email = "test@test.it",
                };
            }

            if (addOtp)
                request.OptServices.Add(
                    new SpidOTPServices()
                    {
                        CredentialID = "2",
                        DurationYears = 1,
                        OTPType = SpidOtpType.SPID_OTP_USB,
                        ActivatedDate = activeDate,
                        ExpireDate = expire,
                    }
                );

            if (addL3)
            {
                request.L3Services = new List<SpidL3Services>() {
                    new SpidL3Services()
                    {
                        CredentialID = "2",
                        DurationYears = 1,
                        Type = SpidL3Type.SPID_L3_ASSOCIATION,
                        ExpireDate = expire,
                        ActivatedDate = activeDate,
                    }
                };
            }

            return request;
        }

        #endregion For Test


        private readonly string IT_STATE_CODE = "IT";
        // inherited from BusinessLayer
        protected List<string> GetLoginsByAnagraphicID(int idAnagraphic)
        {
            // _technoCustReadmodelInterface.GetLoginsByIdAnagrafica(idAnagraphic);
            return new List<string>() { "13072090@aruba.it" };
        }


        public SpidImportCheckResponse GetConditionsImport(PostImportSpidServiceRequest request)
        {
            // check inputs
            if (request == null)
                throw new ArgumentNullException("PostImportSpidServiceRequest");

            if (string.IsNullOrWhiteSpace(request.ConventionCode))
                throw new Exception("ConventionCode is null");
            else if (!IsImportedConvention(request.ConventionCode))
                throw new Exception(string.Format("ConventionCode {0} is not accepted for this purpose", request.ConventionCode));

            if (request.OptServices == null || request.OptServices.Count().Equals(0))
                throw new Exception("OptServices is null or empty");

            if (request.CustomerData == null)
                throw new Exception("Missing CustomerData");

            //Using VatNumber                    
            string vatTrimmed = request.CustomerData.VATNumber.RemoveWhitespacesSmart()
                , CFTrimmed = request.CustomerData.FiscalCode.RemoveWhitespacesSmart()
                , countryCode = request.CustomerData.CoutryCode.RemoveWhitespacesSmart().ToUpper();

            Aruba.Business.ReadModel.Enums.SubjectLegalType custType = GetSubjectLegalTypeID(new SubjectLegalTypeRequest(
                    countryCode,
                    request.CustomerData.FirstName,
                    request.CustomerData.LastName,
                    request.CustomerData.BusinessName,
                    CFTrimmed,
                    vatTrimmed
                    ));

            // not recognized
            if (custType.Equals(Aruba.Business.ReadModel.Enums.SubjectLegalType.Other)
                || custType.Equals(Aruba.Business.ReadModel.Enums.SubjectLegalType.Unknown)
                )
                throw new Exception("Customer not recognized.");

            // check custType from request
            if (!request.CustomerData.CustomerType.Equals((int)custType))
                throw new Exception(string.Format("Customertype not recognized - Input : {0} Calc {1}", request.CustomerData.CustomerType, (int)custType));

            // search anagraphic
            Aruba.Business.ReadModel.Anagrafica anagraphic = null;

            if (!string.IsNullOrWhiteSpace(request.CustomerData.FirstName)
               && (custType.Equals(Aruba.Business.ReadModel.Enums.SubjectLegalType.Individual)
                || custType.Equals(Aruba.Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness)
                || custType.Equals(Aruba.Business.ReadModel.Enums.SubjectLegalType.Freelance))
               && !Aruba.Utils.FiscalValidator.IsFormalFiscalCodeValid(CFTrimmed, IT_STATE_CODE)
            )
                throw new Exception(string.Format("Invalid FiscalCode: '{0}'", request.CustomerData.FiscalCode));

            // if length is 13, then the first 2 chars is = "IT"
            string vatWithoutITNation = null;

            if (!string.IsNullOrWhiteSpace(vatTrimmed))
                vatWithoutITNation = vatTrimmed.Replace(IT_STATE_CODE, string.Empty);

            if (custType.Equals(Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business)
                           && (string.IsNullOrWhiteSpace(request.CustomerData.BusinessName)
                               || string.IsNullOrWhiteSpace(vatWithoutITNation)
                               || !vatWithoutITNation.Length.Equals(11)
                               )
                           )
                throw new Exception(string.Format("Invalid VatCode: {0}", request.CustomerData.VATNumber));


            // Using FiscalCode
            if (ExistsFiscalCode(CFTrimmed) || ExistsVatNumber(vatTrimmed, countryCode))
                anagraphic = GetAnagraphic(CFTrimmed, vatTrimmed);

            bool newLoginRequired = false;
            string aidpFounded = string.Empty;
            string loginFounded = string.Empty;

            //VatNumber and fiscal code must be the same

            if (anagraphic == null)
                newLoginRequired = true;
            else
            {
                if (!string.IsNullOrWhiteSpace(anagraphic.CodiceFiscale.RemoveWhitespacesSmart())
                 && !string.IsNullOrWhiteSpace(CFTrimmed)
                 && !anagraphic.CodiceFiscale.RemoveWhitespacesSmart().Equals(CFTrimmed))
                    throw new Exception("FiscalCode passed is different from current data.");

                if (anagraphic != null)
                {
                    List<string> logins = GetLoginsByAnagraphicID(anagraphic.IDAnagrafica);
                    if (logins.Any())
                    {
                        loginFounded = logins.LastOrDefault();
                        if (logins.Count() > 1)
                            newLoginRequired = true;
                    }
                }

                // Get SPID from CustomerID
                GetSpidIdentityServiceResult serviceData = GetSpidServiceDetails(anagraphic.IDAnagrafica);

                if (serviceData != null
                    // only service with AIDP
                    && !string.IsNullOrWhiteSpace(serviceData.SpidIdentityId)
                    // only service active or suspended
                    && (serviceData.ServiceStatusID.Equals((int)ServiceStatus.Active)
                        || serviceData.ServiceStatusID.Equals((int)ServiceStatus.Suspended)
                       )
                    )
                    aidpFounded = serviceData.SpidIdentityId;
            }
            bool requirePayments =
                           // is for legal 
                           custType.Equals(Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business)
                        // has L3
                        || (request.L3Services != null && request.L3Services.Any())
                        // has more then otp mobile
                        || (request.OptServices != null && request.OptServices.Any(o => !o.OTPType.Equals(SpidOtpType.SPID_OTP_MOBILE))
                        // has more then otp mobile
                        || (request.IdentityService != null && request.IdentityService.IdentityTypeCode.Equals(SpidIdentityType.SPID_IDENTITY_LEGAL))
                        );


            return new SpidImportCheckResponse(
                !string.IsNullOrWhiteSpace(loginFounded),
                !string.IsNullOrWhiteSpace(aidpFounded),
                newLoginRequired,
                requirePayments,
                aidpFounded,
                loginFounded
                );
        }

        // inherited from BusinessLayer
        /// <summary>
        /// Get Anagrafica that has fiscalCode or vatCode or both
        /// </summary>
        /// <param name="fiscalCode">string</param>
        /// <param name="vatCode">string</param>
        /// <returns>Aruba.Business.ReadModel.Anagrafica</returns>
        protected Aruba.Business.ReadModel.Anagrafica GetAnagraphic(string fiscalCode, string vatCode)
        {
            if (string.IsNullOrWhiteSpace(fiscalCode) && string.IsNullOrWhiteSpace(vatCode))
                throw new ArgumentNullException("Inputs is null or whitespace");

            Aruba.Business.ReadModel.Anagrafica anagraphics = new Aruba.Business.ReadModel.Anagrafica()
            {
                CodiceAnagrafico = 0,
                CodiceFiscale = "SSDFTT86H06L471D",
                CognomeRs = "Sosidife",
                Nome = "Fopettozo",
                IDTipoUtenteAnagrafica = 1
            };

            //if (string.IsNullOrWhiteSpace(fiscalCode))
            //    anagraphics = null;
            //else
            //    anagraphics = null;

            return anagraphics;
        }


        public bool IsImportedConvention(string conventionCode)
        {
            return true;
        }

        public ESecurityOrder CreateESecurityImportOrder(PostImportSpidServiceRequest importRequest, CustomerResult customer)
        {
            if (importRequest == null)
                throw new Exception("Invalid input: ImportRequest is null");

            if (customer == null)
                throw new Exception("Invalid input: Customer is null");

            string conventionCode = "IMPFORUM18";

            //Manage convention
            if (!string.IsNullOrWhiteSpace(importRequest.ConventionCode))
            {
                conventionCode = importRequest.ConventionCode;
                if (!IsImportedConvention(conventionCode))
                    conventionCode = "IMPFORUM18";
            }

            bool isUpgrade = importRequest.IdentityService == null;
            //TODO
            bool isRenew = conventionCode.Equals("IMPCDRL22");


            int? identityService = null;
            string identityTypeCode = string.Empty;

            //Getting active identity service
            if (isUpgrade)
            {
                //var spidService = _deliveryReadModel.GetSpidIdentityServicesForCustomer(Customer.CustomerCode.ToInt()).FirstOrDefault();
                GetSpidIdentityServiceResult spidService = null;
                if (spidService == null)
                    throw new Exception(String.Concat("Upselling order but identity product not found for customer ", customer.CustomerCode));
                else
                {
                    identityService = spidService.ServiceID;
                    identityTypeCode = spidService.SpidIdentityTypeCode;
                }
            }
            else
                identityTypeCode = importRequest.IdentityService.IdentityTypeCode.ToString();

            var x = new AnagraficaExtended()
            {
                Anagrafica = new Aruba.Business.ReadModel.Anagrafica()
                {
                    CodCliente = Convert.ToInt32(customer.CustomerCode),
                    CodiceFiscale = customer.FiscalCode,
                    CognomeRs = customer.SubjectLegalTypeID == Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business ? customer.CustomerBusinessName : customer.CustomerLastName,
                    Nome = customer.CustomerFirstName,
                    Email = customer.Email,
                    Fax = customer.FaxNumber.ToString(),
                    Telefono = customer.PhoneNumber.ToString(),
                    Cell = customer.MobilePhoneNumber.ToString(),
                    Comune = customer.Commune,
                    IDAnagrafica = Convert.ToInt32(customer.CustomerCode),
                    Provincia = customer.ProvinceCode,
                    Stato = customer.StateCode,
                    Indirizzo = customer.Address,
                    Importato = 0,
                    PartitaIva = customer.VatNumber1,
                    IDTipoUtenteAnagrafica = (int)customer.SubjectLegalTypeID,
                    UserName = customer.UserName
                }
            };

            var y = new Aruba.Business.DTO.SpidOrder()
            {
                ConventionCode = conventionCode,
                IsAutoRenew = false,
                RootProductCode = identityTypeCode,
                IdentityRecognitionSelectedCode = "SPID_IDENTIFICATION_PERSON",
                PricingType = isUpgrade ? Aruba.Business.ReadModel.Enums.PricingType.Upgrade : isRenew ? Aruba.Business.ReadModel.Enums.PricingType.Renew : Aruba.Business.ReadModel.Enums.PricingType.FirstPurchase,
                OrderItems = new List<ESecurityOrderItem>()
                    {
                        // identity
                        new ESecurityOrderItem()
                        {
                            IsRoot = true,
                            Renew_ExpMonths = null,
                            ProductCode = identityTypeCode,
                            Quantity = 1,
                            Duration = isUpgrade ? 0 : importRequest.IdentityService.DurationYears,
                            PricingType = isRenew ? Aruba.Business.ReadModel.Enums.PricingType.Renew : Aruba.Business.ReadModel.Enums.PricingType.FirstPurchase,
                            Renew_ServiceID = isUpgrade ? null : identityService,
                        }
                    },
                SpidIdentityId = isRenew ? null : identityService
            };

            ESecurityOrder order = new ESecurityOrder()
            {
                AnagraphicData = x,
                SpidOrder = y,
            };

            //Add otps
            if (importRequest.OptServices != null && importRequest.OptServices.Any())
            {
                foreach (SpidOTPServices item in importRequest.OptServices)
                {
                    order.SpidOrder.OrderItems.Add(
                        new ESecurityOrderItem()
                        {
                            IsRoot = false,
                            Renew_ExpMonths = null,
                            Renew_ServiceID = null,
                            ProductCode = Enum.GetName(typeof(SpidOtpType), item.OTPType),
                            Duration = item.DurationYears,
                            PricingType = isRenew ? Aruba.Business.ReadModel.Enums.PricingType.Renew : Aruba.Business.ReadModel.Enums.PricingType.FirstPurchase,
                            Quantity = 1
                        });
                }
            }

            //Add l3
            if (importRequest.L3Services != null && importRequest.L3Services.Any())
            {
                foreach (SpidL3Services item in importRequest.L3Services)
                {
                    order.SpidOrder.OrderItems.Add(
                        new ESecurityOrderItem()
                        {
                            IsRoot = false,
                            Renew_ExpMonths = null,
                            Renew_ServiceID = null,
                            ProductCode = Enum.GetName(typeof(SpidL3Type), item.Type),
                            Duration = item.DurationYears,
                            PricingType = isRenew ? Aruba.Business.ReadModel.Enums.PricingType.Renew : Aruba.Business.ReadModel.Enums.PricingType.FirstPurchase,
                            Quantity = 1
                        });
                }
            }

            return order;
        }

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

        public bool ChangeIdentificationType(int serviceId, string newIdentificationTypeCode, out int errorCode, out string errorMessage)
        {
            throw new NotImplementedException();
        }

        public SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> CheckRenewService(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item, RenewLockingCondition condition)
        {
            throw new NotImplementedException();
        }

        public void CheckSpidImportData(PostImportSpidServiceRequest ImportRequest)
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

        // inherited from BusinessLayer
        protected bool ExistsFiscalCode(string fiscalCode)
        {
            return false;
        }

        // inherited from BusinessLayer
        protected bool ExistsVatNumber(string vatCode, string countryCode)
        {
            return false;
        }

        // inherited from BusinessLayer
        public Aruba.Business.ReadModel.Enums.SubjectLegalType GetSubjectLegalTypeID(SubjectLegalTypeRequest request)
        {
            int IT_FISCALCODE_LENGTH = 16, IT_VAT_MIN_LENGTH = 11, IT_VAT_MAX_LENGTH = 13;

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            bool hasName = !string.IsNullOrWhiteSpace(request.Name);                 //Anagrafica.Nome
            bool hasSurname = !string.IsNullOrWhiteSpace(request.Surname);           //AnagraficaDatiAggiuntivi.Cognome
            bool hasBusinessName = !string.IsNullOrWhiteSpace(request.Businessname); //Anagrafica.CognomeRs
            bool hasCF = !string.IsNullOrWhiteSpace(request.Fiscalcode);             //Anagrafica.CodiceFiscale
            bool hasVat = !string.IsNullOrWhiteSpace(request.Vat);                   //Anagrafica.PartitaIva
            bool hasState = !string.IsNullOrWhiteSpace(request.ResidenceState);
            bool IsItalian = hasState && request.ResidenceState.ToUpperInvariant().Equals(IT_STATE_CODE);
            bool correctCF = hasCF
                            && request.Fiscalcode.Length.Equals(IT_FISCALCODE_LENGTH)
                            && Aruba.Utils.FiscalValidator.IsFormalFiscalCodeValid(request.Fiscalcode, request.ResidenceState.ToUpperInvariant(), IsItalian);

            // il valore di cf, qualora il profilo fosse una azienda, è o equivalente alla piva oppure rispetta le regole sintattiche delle piva
            bool cfIsVat = hasCF && (request.Fiscalcode.Length.Equals(IT_VAT_MIN_LENGTH) || request.Fiscalcode.Length.Equals(IT_VAT_MAX_LENGTH));

            if (IsItalian)
            {
                if (hasName && (hasSurname || hasBusinessName) && correctCF && !hasVat)
                    return Aruba.Business.ReadModel.Enums.SubjectLegalType.Individual;

                if (hasName && hasBusinessName && correctCF && hasVat)
                    return hasSurname ? Aruba.Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness : Aruba.Business.ReadModel.Enums.SubjectLegalType.Freelance;

                if (!hasName && !hasSurname && hasBusinessName && hasVat)
                {
                    if (correctCF)
                        return Aruba.Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness;

                    if (!hasCF || cfIsVat)
                        return Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business;
                }
            }
            else if (hasState)
            {
                if (!hasVat)
                    return Aruba.Business.ReadModel.Enums.SubjectLegalType.Individual;
                else if (hasCF)
                    return Aruba.Business.ReadModel.Enums.SubjectLegalType.Freelance;
                else
                    return Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business;
            }

            return Aruba.Business.ReadModel.Enums.SubjectLegalType.Unknown;

        }

        // inherited from BusinessLayer
        public Aruba.Business.ReadModel.Enums.SubjectLegalType ConvertToSubjectLegalType(int type)
        {
            switch (type)
            {
                case 0:
                    return Aruba.Business.ReadModel.Enums.SubjectLegalType.Other;
                case 1:
                    return Aruba.Business.ReadModel.Enums.SubjectLegalType.Individual;
                case 2:
                    return Aruba.Business.ReadModel.Enums.SubjectLegalType.Freelance;
                case 3:
                    return Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business;
                case 4:
                    return Aruba.Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness;
                default:
                    return Aruba.Business.ReadModel.Enums.SubjectLegalType.Unknown;
            }
        }

        public List<UpdateSpidServiceDataRequest> CreateRequestToUpdate(UpdateSpidDataRequest request)
        {
            throw new NotImplementedException();
        }

        public bool DeleteSpidServices(int SpidServiceID, out int errorCode, out string errorMessage)
        {
            throw new NotImplementedException();
        }

        public bool ExistOrderNotPayed(IEnumerable<int> orderIdList)
        {
            throw new NotImplementedException();
        }

        public SpidImportCheckResponse GetConditionsPostImport(PostImportSpidServiceRequest request)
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

        public DeliveryServiceOrder GetDeliveryServiceOrder(int orderId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<OrderToPay> GetEsecurityOrdersToPay(int technorailArticle, DateTime fromDate)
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

        public SpidStatesForPAT GetIdentityPATState(AidpIdentityStates state)
        {
            switch (state)
            {
                case AidpIdentityStates.ATTIVA: return SpidStatesForPAT.ATTIVA;
                case AidpIdentityStates.REVOCATA: return SpidStatesForPAT.REVOCATA;
                case AidpIdentityStates.RICHIESTA: return SpidStatesForPAT.RICHIESTA;
                case AidpIdentityStates.RIFIUTATA: return SpidStatesForPAT.RIFIUTATA;
                case AidpIdentityStates.SOSPESA: return SpidStatesForPAT.SOSPESA;
                case AidpIdentityStates.ALLOCATA: return SpidStatesForPAT.ALLOCATA;
                default: return SpidStatesForPAT.UNDEFINED;
            }
        }

        public SpidStatesForPAT GetCredentialPATState(AidpCredentialStates state)
        {
            switch (state)
            {
                case AidpCredentialStates.ATTIVA: return SpidStatesForPAT.ATTIVA;
                case AidpCredentialStates.DA_ATTIVARE: return SpidStatesForPAT.DA_ATTIVARE;
                case AidpCredentialStates.REVOCATA: return SpidStatesForPAT.REVOCATA;
                case AidpCredentialStates.SOSPESA: return SpidStatesForPAT.SOSPESA;
                case AidpCredentialStates.SCADUTA: return SpidStatesForPAT.SCADUTA;
                case AidpCredentialStates.DA_CONFERMARE: return SpidStatesForPAT.DA_CONFERMARE;
                case AidpCredentialStates.CANCELLATA: return SpidStatesForPAT.CANCELLATA;
                case AidpCredentialStates.DA_TESTARE_OTP: return SpidStatesForPAT.DA_TESTARE_OTP;
                case AidpCredentialStates.UNDEFINED:
                default:
                    return SpidStatesForPAT.UNDEFINED;
            }
        }

        public AidpRecognitionType GetIdentificationType(string identification)
        {
            throw new NotImplementedException();
        }

        public DeliveryServiceOrder GetOrdersByMultiOrderId(string idMultiOrder)
        {
            throw new NotImplementedException();
        }

        public List<SpidShipmentOrderDetails> GetRequestedSpidShipment(SpidShipmentFilterPIRequest input)
        {
            throw new NotImplementedException();
        }

        public string GetSpidAdminPanelLink(string buildTokenLink, string adminPanelLink)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<GetSpidServiceResult> GetSpidChildServices(int parentServiceID, bool includeDeleted)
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

        public SpidDevisuType GetSpidIdentificationTypeFromParentServiceID(int serviceid)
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

        public RenewLockingCondition GetSpidRenewLockingConditions(int serviceId, int? articleId, Spid spidProvider)
        {
            var result = new RenewLockingCondition();
            SpidOTPDetails otp = null;
            SpidL3Details l3 = null;

            // for test
            spidProvider = new Spid(
                    new SpidIdentityDetails("aaa", 12, AidpPersonType.Individual, AidpIdentityStates.ATTIVA, Convert.ToDateTime("2022-04-25 11:08:34.000")),
                    new List<SpidCredentialBase>(),
                    new List<SpidOTPDetails>(),
                    new List<SpidL3Details>(),
                    null,
                    new SpidIdentityRenewabilityData(true, 1, "", "")
                );

            //Get the service detail
            //var serviceDetails = _deliveryReadModel.GetSpidServiceDetail(serviceId);
            var serviceDetails = new GetSpidServiceDetailResult()
            {
                ServiceID = 5906774,
                ActivatedOnUtc = Convert.ToDateTime("2021-10-27 08:58:45.420"),
                ExpiresOnUtc = Convert.ToDateTime("2022-04-25 11:08:34.000"),
                CustomerID = 12020929,
                Description = "OK",
                Duration = 12,
                DurationL3 = 12,
                EncryptedIdentityId = "aaaa",
                IdentificationTypeId = 1,
                L3ServiceTypeDesc = "aaa",
                L3ServiceTypeId = 1,
                Login = "13051058@aruba.it",
                LoginID = 12365977,
                OTPServiceTypeDesc = "aaaa",
                OTPServiceTypeId = 3,
                ParentServiceID = null,
                ServiceStatusID = 2,
                SpidID = "aaaa",
                SpidIdentityTypesDescription = "aaaa",
                SpidIdentityTypesId = 1,
                Statusdesc = "aaa"
            };

            // check on ArubaDleivery
            if (serviceDetails != null)
            {
                if (spidProvider == null)
                {
                    if (serviceDetails.ServiceStatusID == 1)
                    {
                        result.StatusLock = true;
                        result.StatusLockDescription = "Il servizio è in stato 'In attesa di attivazione'";
                    }
                    else if (serviceDetails.ServiceStatusID == 10)
                    {
                        result.StatusLock = true;
                        result.StatusLockDescription = "Il servizio è in stato 'Cancellato'";
                    }
                    else
                    {
                        throw new Exception("Error reading provisioning detail.");
                    }
                }


                //Getting service expire date from spid provisioning data
                DateTime? serviceExpDate = null;
                if (spidProvider != null)
                {
                    if (spidProvider.OTPs != null && spidProvider.OTPs.Any() && serviceDetails.OTPExternatID.HasValue)
                        otp = spidProvider.OTPs.FirstOrDefault(t => t.CredentialID.Equals(serviceDetails.OTPExternatID.Value));

                    if (spidProvider.L3s != null && spidProvider.L3s.Any() && serviceDetails.L3ExternalId.HasValue)
                        l3 = spidProvider.L3s.FirstOrDefault(t => t.CredentialID.Equals(serviceDetails.L3ExternalId.Value));

                    if ((otp != null) && (otp.ExpireUtcTime != DateTime.MinValue))
                    {
                        serviceExpDate = otp.ExpireUtcTime;
                    }
                    else if ((l3 != null) && (l3.ExpireUtcTime != DateTime.MinValue))
                    {
                        serviceExpDate = l3.ExpireUtcTime;
                    }
                    else
                    {   //if no OTPExternatID and no L3ExternalId is a identity
                        if (spidProvider.Identity != null)
                        {
                            serviceExpDate = spidProvider.Identity.ExpireUtcTime.Equals(DateTime.MinValue) ? default(DateTime?) : spidProvider.Identity.ExpireUtcTime;
                        }
                    }
                }

                //SPID can be renewed 90 days from expire
                if (!serviceExpDate.HasValue || serviceExpDate > DateTime.Now.AddDays(90))
                {
                    result.ExpireDateLock = true;
                    result.ExpireDateLockValue = serviceExpDate;
                }
            }

            //Check on service status from Provider
            if (spidProvider != null)
            {
                if ((serviceDetails.OTPExternatID.HasValue) || (serviceDetails.L3ExternalId.HasValue))
                {
                    var credentialId = serviceDetails.OTPExternatID ?? serviceDetails.L3ExternalId.Value;

                    otp = spidProvider.OTPs.FirstOrDefault(t => t.CredentialID.Equals(credentialId));
                    l3 = spidProvider.L3s.FirstOrDefault(t => t.CredentialID.Equals(credentialId));

                    if (
                        (otp != null && (otp.Status.Equals(AidpCredentialStates.REVOCATA) || otp.Status.Equals(AidpCredentialStates.CANCELLATA)))
                        ||
                        (l3 != null && (l3.Status.Equals(AidpCredentialStates.REVOCATA) || l3.Status.Equals(AidpCredentialStates.CANCELLATA)))
                        )
                    {

                        result.StatusLock = true;
                        result.StatusLockDescription = otp != null ? otp.Status.ToString() : l3.Status.ToString();
                    }
                }
                else
                {   //if no OTPExternatID and no L3ExternalId is a identity
                    var pdi = spidProvider.Identity;

                    // Non ho il dettaglio di provisioning: l'identita non è ancora stata attivata
                    if (pdi == null)
                    {
                        result.StatusLock = true;
                        result.StatusLockDescription = AidpIdentityStates.ALLOCATA.ToString();
                    }
                    else
                    {
                        if (!pdi.Status.Equals(AidpIdentityStates.ATTIVA) && !pdi.Status.Equals(AidpIdentityStates.SOSPESA))
                        {
                            result.StatusLock = true;
                            result.StatusLockDescription = pdi.Status.ToString();
                        }

                    }
                }
            }

            //Get all item to be processed related to serviceID (root services and child)
            //  var ois = _technoReadOnly.GetSpidServiceToProcess(serviceId);
            var ois = new List<SpidServiceToProcess>()
                {
                    new SpidServiceToProcess(){
                    IDArticolo_Items = 3880
                    }
                };

            if ((ois != null) && (ois.Any()))
            {
                //Check for identity order to be processed
                var identityArticles = new List<int>() { 3879, 3880, 3881 };
                if (ois.Any(x => identityArticles.Contains(x.IDArticolo_Items.Value)))
                {
                    result.IdentityOrderToProcessExist = true;
                    result.IdentityLockingOrder = ois.First(x => identityArticles.Contains(x.IDArticolo_Items.Value)).IDOrdine.ToString();
                }

                if (articleId.HasValue)
                {   //If article is passed, it must check if one is present in list
                    //Check same article order item to be processed
                    if (ois.Any(x => x.IDArticolo_Items == articleId))
                    {
                        result.ArticleOrderToProcessExist = true;
                        result.ArticleLockingOrder = ois.First(x => x.IDArticolo_Items == articleId).IDOrdine.ToString();
                    }
                }
            }

            return result;
        }

        public GetSpidServiceDetailResult GetSpidServiceDetail(int serviceId)
        {
            return null;
        }

        public GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer)
        {
            return new GetSpidIdentityServiceResult()
            {
                SpidIdentityId = "AIDP0110026224",
                ServiceID = 5910518,
                ServiceStatusID = 2,
                CustomerID = 12042895,
            };
        }

        public List<SpidServiceData> GetSpidServiceFromCustomerId(int? idCustomer)
        {
            throw new NotImplementedException();
        }

        public List<GetSpidServiceDetailResult> GetSpidServicesByCustomer(int customerId)
        {
            throw new NotImplementedException();
        }

        public List<int> GetUnpaidOrderForServiceIDs(List<int> services)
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

        public ServiceStatus ToArubaDeliveryCredentialStateID(ServiceStatus actualState, SpidCredentialType credentialType, AidpCredentialStates newState)
        {

            switch (newState)
            {
                case AidpCredentialStates.ATTIVA:
                    return ServiceStatus.Active;
                // for this 3 cases
                case AidpCredentialStates.DA_ATTIVARE:
                case AidpCredentialStates.DA_CONFERMARE:
                case AidpCredentialStates.DA_TESTARE_OTP:
                    // for only OTP_DISPLAY, don't update if in delivery ( State 8 = ToBeAactivated )
                    if (!credentialType.Equals(SpidCredentialType.OTP_DISPLAY) || !actualState.Equals(ServiceStatus.ToBeActivated))
                        return ServiceStatus.Active;
                    break;
                case AidpCredentialStates.CANCELLATA:
                case AidpCredentialStates.REVOCATA:
                    return ServiceStatus.Deleted;
                case AidpCredentialStates.SCADUTA:
                case AidpCredentialStates.SOSPESA:
                    return ServiceStatus.Suspended;
            }

            return actualState;
        }

        public ServiceStatus ToArubaDeliveryIdentityStateID(AidpIdentityStates state)
        {
            throw new NotImplementedException();
        }

        public ServiceStatus ToServiceState(int state)
        {
            throw new NotImplementedException();
        }

        public void UpdateSpidService(UpdateSpidService spidService)
        {
            throw new NotImplementedException();
        }

        public int GetLoginID(string username)
        {
            throw new NotImplementedException();
        }

        public string GetGdprServiceCodeFromIdentityType(Aruba.Business.ReadModel.Enums.SubjectLegalType type)
        {
            throw new NotImplementedException();
        }

        public Aruba.Business.DTO.PhoneNumber GetPhoneNumber(string number)
        {
            throw new NotImplementedException();
        }

        public bool IsImportedConventionForGenerateRenewOrder(string conventionCode)
        {
            throw new NotImplementedException();
        }

        public List<int> GetServicesByMultiOrderID(string MultiOrderID)
        {
            throw new NotImplementedException();
        }

        public void FinalizeServiceIdentity(int serviceId, string identityId, string encryptedIdentityId, DateTime? activateOnUtc, int durationYears, int state)
        {
            throw new NotImplementedException();
        }

        public void FinalizeServiceOTP(int serviceId, int deviceId, DateTime activationDate, int state)
        {
            throw new NotImplementedException();
        }

        public void FinalizeServiceL3(int serviceID, int deviceId, int state)
        {
            throw new NotImplementedException();
        }

        public SpidOtpType ToSpidOtpType(int id)
        {
            throw new NotImplementedException();
        }

        public SpidL3Type ToSpidL3Type(int id)
        {
            throw new NotImplementedException();
        }

        public string GetGdprServiceCodeFromIdentityType(SubjectLegalType type)
        {
            throw new NotImplementedException();
        }

        public CustomerResult GetCustomerByID(int idAnagraphic)
        {
            throw new NotImplementedException();
        }

        Aruba.Business.ReadModel.Anagrafica ISpidBusinessFake.GetAnagraphic(string fiscalCode, string vatCode)
        {
            throw new NotImplementedException();
        }

        List<string> ISpidBusinessFake.GetLoginsByAnagraphicID(int idAnagraphic)
        {
            throw new NotImplementedException();
        }

        bool ISpidBusinessFake.ExistsFiscalCode(string fiscalCode)
        {
            throw new NotImplementedException();
        }

        bool ISpidBusinessFake.ExistsVatNumber(string vatCode, string countryCode)
        {
            throw new NotImplementedException();
        }
    }
}
