using System;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestInterface.Esecurity
{
    /// <summary>
    /// Summary description for UnitTestInterfacesESecurity
    /// </summary>
    [TestClass]
    public class UnitTestInterfacesESecurity
    {
        public SPIDBLFake test;
        public PostImportSpidServiceRequest request;

        [TestInitialize]

        public void Init()
        {
            test = new SPIDBLFake();

            request = test.CreatePostImportSpidServiceRequest("IMPCDRL22", SpidIdentityType.SPID_IDENTITY_LEGAL, false, false);
        }

        [TestMethod]
        public void Test_ConversioneStatoPerPAT()
        {
            var patState = SpidStatesForPAT.UNDEFINED;

            #region IDENTITA'
            // ALLOCATA
            patState = test.GetIdentityPATState(AidpIdentityStates.ALLOCATA);
            Assert.AreEqual(SpidStatesForPAT.ALLOCATA, patState);
            Assert.AreEqual((int)patState, 9002);

            // ATTIVA
            patState = test.GetIdentityPATState(AidpIdentityStates.ATTIVA);
            Assert.AreEqual(SpidStatesForPAT.ATTIVA, patState);
            Assert.AreEqual((int)patState, 9007);

            // ATTIVA
            patState = test.GetIdentityPATState(AidpIdentityStates.REVOCATA);
            Assert.AreEqual(SpidStatesForPAT.REVOCATA, patState);
            Assert.AreEqual((int)patState, 9010);

            // RICHIESTA
            patState = test.GetIdentityPATState(AidpIdentityStates.RICHIESTA);
            Assert.AreEqual(SpidStatesForPAT.RICHIESTA, patState);
            Assert.AreEqual((int)patState, 9001);

            // RIFIUTATA
            patState = test.GetIdentityPATState(AidpIdentityStates.RIFIUTATA);
            Assert.AreEqual(SpidStatesForPAT.RIFIUTATA, patState);
            Assert.AreEqual((int)patState, 9005);

            // RIFIUTATA
            patState = test.GetIdentityPATState(AidpIdentityStates.SOSPESA);
            Assert.AreEqual(SpidStatesForPAT.SOSPESA, patState);
            Assert.AreEqual((int)patState, 9008);

            #endregion IDENTITA'

            #region CREDENZIALE


            // ATTIVA
            patState = test.GetCredentialPATState(AidpCredentialStates.ATTIVA);
            Assert.AreEqual(SpidStatesForPAT.ATTIVA, patState);
            Assert.AreEqual((int)patState, 9007);

            // CANCELLATA
            patState = test.GetCredentialPATState(AidpCredentialStates.CANCELLATA);
            Assert.AreEqual(SpidStatesForPAT.CANCELLATA, patState);
            Assert.AreEqual((int)patState, 9011);

            // DA_ATTIVARE
            patState = test.GetCredentialPATState(AidpCredentialStates.DA_ATTIVARE);
            Assert.AreEqual(SpidStatesForPAT.DA_ATTIVARE, patState);
            Assert.AreEqual(SpidStatesForPAT.DA_ATTIVARE.ToString().Replace("_", " "), "DA ATTIVARE");
            Assert.AreEqual((int)patState, 9003);

            // DA_CONFERMARE
            patState = test.GetCredentialPATState(AidpCredentialStates.DA_CONFERMARE);
            Assert.AreEqual(SpidStatesForPAT.DA_CONFERMARE, patState);
            Assert.AreEqual(SpidStatesForPAT.DA_CONFERMARE.ToString().Replace("_", " "), "DA CONFERMARE");
            Assert.AreEqual((int)patState, 9004);

            // DA_TESTARE_OTP
            patState = test.GetCredentialPATState(AidpCredentialStates.DA_TESTARE_OTP);
            Assert.AreEqual(SpidStatesForPAT.DA_TESTARE_OTP, patState);
            Assert.AreEqual(SpidStatesForPAT.DA_TESTARE_OTP.ToString().Replace("_", " "), "DA TESTARE OTP");
            Assert.AreEqual((int)patState, 9006);

            // REVOCATA
            patState = test.GetCredentialPATState(AidpCredentialStates.REVOCATA);
            Assert.AreEqual(SpidStatesForPAT.REVOCATA, patState);
            Assert.AreEqual((int)patState, 9010);

            // SCADUTA
            patState = test.GetCredentialPATState(AidpCredentialStates.SCADUTA);
            Assert.AreEqual(SpidStatesForPAT.SCADUTA, patState);
            Assert.AreEqual((int)patState, 9009);

            // SCADUTA
            patState = test.GetCredentialPATState(AidpCredentialStates.SOSPESA);
            Assert.AreEqual(SpidStatesForPAT.SOSPESA, patState);
            Assert.AreEqual((int)patState, 9008);

            // UNDEFINED
            patState = test.GetCredentialPATState(AidpCredentialStates.UNDEFINED);
            Assert.AreEqual(SpidStatesForPAT.UNDEFINED, patState);
            Assert.AreEqual((int)patState, 9000);


            #endregion CREDENZIALE
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void GetCondtionsBeforeImport_Input_Null()
        {
            test.GetConditionsImport(null);
        }

        [TestMethod]
        public void test_ToExcentricaIdentityState()
        {
            var mp = new Aruba.Business.Entities.Mapping.Esecurity.Spid.ProviderMapper();
            
            var res2 = mp.ToExcentricaIdentityState("CANCELLATA");

            Assert.Equals(Aruba.ServiceReferences.ExentricaSignUpService.tipoStatoIdentitaEnum.REVOCATA, res2);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_ToArubaDeliveryCredentialStateID()
        {
            var response = test.ToArubaDeliveryCredentialStateID(ServiceStatus.ToBeActivated, SpidCredentialType.OTP_DISPLAY, AidpCredentialStates.DA_ATTIVARE);
            Assert.AreEqual(ServiceStatus.ToBeActivated, response);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void GetCondtionsBeforeImport_Input_Empty()
        {
            test.GetConditionsImport(null);
        }

        [TestMethod]        
        public void GetConditionsBeforeImport()
        {
            var result = test.GetConditionsImport(request);
            Assert.IsNotNull(result);
            Assert.IsNotNull(result.ExistsLogin);
            Assert.IsNotNull(result.ExistsSPIDService);
        }

        [TestMethod]
        public void GetCondtionsBeforeImport_Input_Cf_null()
        {
            request.CustomerData.FiscalCode = "a";
            request.CustomerData.VATNumber = "1";
            var response = test.GetConditionsImport(request);
            Assert.IsNotNull(response);
        }

        [TestMethod]
        public void GetCondtionsBeforeImport_Input_Pi_Invalid()
        {
            request.CustomerData.FiscalCode = "DGORZC86P50D592A";
            request.CustomerData.VATNumber = "1";
            var response = test.GetConditionsImport(request);
            Assert.IsNotNull(response);
        }

        [TestMethod]
        public void GetCondtionsBeforeImport_Input_ok_no_AddCred()
        {
            request.CustomerData.FiscalCode = "DGORZC86P50D592A";
            request.CustomerData.VATNumber = "28989694154";
            var response = test.GetConditionsImport(request);
            Assert.IsNotNull(response);
        }

        [TestMethod]
        public void GetCondtionsBeforeImport_Input_withIT_in_pi()
        {
            request.CustomerData.FiscalCode = "DGORZC86P50D592A";
            request.CustomerData.VATNumber = "IT28989694154";
            var response = test.GetConditionsImport(request);
            Assert.IsNotNull(response);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void GetCondtionsBeforeImport_Input_ok_AddCred_cfAndPi_Null()
        {
            request.CustomerData.FiscalCode = string.Empty;
            request.CustomerData.VATNumber = string.Empty;
            var response = test.GetConditionsImport(request);
            Assert.IsNotNull(response);
        }

        [TestMethod]
        public void GetCondtionsBeforeImport_Input_ok_AddCred()
        {
            request.CustomerData.FiscalCode = "IT28989694154";
            request.CustomerData.VATNumber = "DGORZC86P50D592A";
            var response = test.GetConditionsImport(request);
            Assert.IsNotNull(response);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void CreateESecurityOrder_Input_null()
        {
            test.CreateESecurityImportOrder(null, null);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void CreateESecurityOrder_Service_NotFound()
        {
            test.CreateESecurityImportOrder(
                new PostImportSpidServiceRequest()
                {
                    ConventionCode = "IMPCDRL22",
                },
                new CustomerResult()
                {
                    CustomerCode = "1"
                }
                );
        }


        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_CreateESecurityOrder_FakeInput()
        {
            test.CreateESecurityImportOrder(
                new PostImportSpidServiceRequest()
                {
                    ConventionCode = "IMPCDRL22",
                    IdentityService = new IdentityService()
                    {
                        IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_INDIVIDUAL
                    }
                },
                new CustomerResult()
                {
                    CustomerCode = "1"
                }
                );
        }

        [TestMethod]
        public void CreateESecurityOrder_Test_EqualFunction()
        {
            var request = new PostImportSpidServiceRequest()
            {
                CustomerData = new SpidImportDemographicData()
                {
                    CustomerType = 1,
                    FirstName = "Rimmeguma",
                    LastName = "Zufozo",
                    BusinessName = null,
                    FiscalCode = "ZFZRMG51P58C691D",
                    VATNumber = null,
                    Address = "via Oberdan 10 10",
                    City = "Ragusa",
                    PR = "RG",
                    ZIPCode = "97100",
                    CoutryCode = "IT",
                    CellPhoneNumber = "+39280143440",
                    TelNumber = "+39280143440",
                    Email = "aaa@staff.aruba.it"
                },
                IdentityService = new IdentityService()
                {
                    IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_INDIVIDUAL,
                    IdentityID = "AIDP0110026337",
                    ExpiresDate = new DateTime(2023, 07, 06, 12, 52, 15, 378),
                    DurationYears = 1,
                    EncryptedIdentityID = "kZJfTikRcioUY0SMrGW+0D6afx1NkOP9fF7Ct7OWFT0="
                },
                OptServices = new List<SpidOTPServices>()
                {
                    new SpidOTPServices()
                    {
                        OTPType = SpidOtpType.SPID_OTP_MOBILE,
                        ExpireDate= new DateTime(2023, 07, 06, 12, 52, 15, 378),
                        DurationYears= 1,
                        CredentialID= "35329"
                    }
                },
                L3Services = new List<SpidL3Services>()
                {
                    new SpidL3Services()
                    {
                        Type =  SpidL3Type.SPID_L3_ASSOCIATION,
                        ExpireDate= new DateTime(2023, 07, 06, 12, 52, 15, 378),
                        DurationYears= 1,
                        CredentialID= "35330"
                    }
                },
                Contracts = new List<ContractConsensus>()
                {
                    new ContractConsensus()
                    {
                        ContractId = 18,
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractTypeCode = "T"
                    },
                    new ContractConsensus()
                    {
                        ContractId = 36,
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractTypeCode = "E"
                    },
                    new ContractConsensus()
                    {
                        ContractId = 40,
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = false,
                        ContractTypeCode = "M"
                    },
                    new ContractConsensus()
                    {
                        ContractId = 44,
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = false,
                        ContractTypeCode = "P"
                    },
                },
                ConventionCode = "IMPFORUM18",
                RequestClientIp = "::1",
                SendMailNewCustomerCredentials = false,
                SendMailOrderConfirm = false,
                UseCustomTemplateForNotifications = false,
            };

            var customer = new CustomerResult()
            {
                BrandName = null,
                CompanyName = null,
                BrandCode = null,
                CompanyCode = "ARUBA",
                CustomerCode = "1",
                SubjectLegalTypeID = Aruba.Business.ReadModel.Enums.SubjectLegalType.Individual,
                CustomerFirstName = "Rimmeguma",
                CustomerLastName = "Zufozo",
                CustomerBusinessName = "",
                UserName = "testUnit@test.org",
                CloudUserName = "",
                FiscalCode = "ZFZRMG51P58C691D",
                VatNumber1 = "",
                VatNumber2 = "",
                PhoneNumber = new Aruba.Business.ReadModel.PhoneNumber() { Number = "0", Prefix = "2" },
                MobilePhoneNumber = new Aruba.Business.ReadModel.PhoneNumber() { Number = "0", Prefix = "2" },
                FaxNumber = new Aruba.Business.ReadModel.PhoneNumber() { Number = "0", Prefix = "2" },
                Email = "aaa@staff.aruba.it",
                SecondaryEmail = "",
                HasHosting = false,
                HasSignature = false,
                HasTimeStamp = false,
                HasHousing = false,
                HasPrivateCloud = false,
                HasDefaultPriceList = false,
                PriceListCode = null,
                PriceListName = null,
                StateCode = "IT",
                ProvinceCode = "RG",
                Commune = "Ragusa",
                Address = "aaa",
                IsCloudRetailer = false,
                ZipCode = "97100",
            };

            var response = test.CreateESecurityImportOrder(request, customer);
            var response2 = new SpidImportHelper().MapImportOrderToESecurityOrder(request, customer);

            var z = Newtonsoft.Json.JsonConvert.SerializeObject(response);
            var z2 = Newtonsoft.Json.JsonConvert.SerializeObject(response2);
            Assert.IsNotNull(z);
            Assert.IsNotNull(z2);
            Assert.AreEqual(z, z2);
        }

        [TestMethod]
        public void CreateESecurityOrder_Test_Company()
        {
            var request = new PostImportSpidServiceRequest()
            {
                CustomerData = new SpidImportDemographicData()
                {
                    CustomerType = 3,
                    FirstName = null,
                    LastName = null,
                    BusinessName = "BusinessName",
                    FiscalCode = null,
                    VATNumber = "01234567891",
                    Address = "via Oberdan 10 10",
                    City = "Ragusa",
                    PR = "RG",
                    ZIPCode = "97100",
                    CoutryCode = "IT",
                    CellPhoneNumber = "+39280143440",
                    TelNumber = "+39280143440",
                    Email = "aaa@staff.aruba.it"
                },
                IdentityService = new IdentityService()
                {
                    IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_INDIVIDUAL,
                    IdentityID = "AIDP0110026337",
                    ExpiresDate = new DateTime(2023, 07, 06, 12, 52, 15, 378),
                    DurationYears = 1,
                    EncryptedIdentityID = "kZJfTikRcioUY0SMrGW+0D6afx1NkOP9fF7Ct7OWFT0="
                },
                OptServices = new List<SpidOTPServices>()
                {
                    new SpidOTPServices()
                    {
                        OTPType = SpidOtpType.SPID_OTP_MOBILE,
                        ExpireDate= new DateTime(2023, 07, 06, 12, 52, 15, 378),
                        DurationYears= 1,
                        CredentialID= "35329"
                    }
                },
                L3Services = new List<SpidL3Services>()
                {
                    new SpidL3Services()
                    {
                        Type =  SpidL3Type.SPID_L3_ASSOCIATION,
                        ExpireDate= new DateTime(2023, 07, 06, 12, 52, 15, 378),
                        DurationYears= 1,
                        CredentialID= "35330"
                    }
                },
                Contracts = new List<ContractConsensus>()
                {
                    new ContractConsensus()
                    {
                        ContractId = 18,
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractTypeCode = "T"
                    },
                    new ContractConsensus()
                    {
                        ContractId = 36,
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractTypeCode = "E"
                    },
                    new ContractConsensus()
                    {
                        ContractId = 40,
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = false,
                        ContractTypeCode = "M"
                    },
                    new ContractConsensus()
                    {
                        ContractId = 44,
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = false,
                        ContractTypeCode = "P"
                    },
                },
                ConventionCode = "IMPCDRL22",
                RequestClientIp = "::1",
                SendMailNewCustomerCredentials = false,
                SendMailOrderConfirm = false,
                UseCustomTemplateForNotifications = false,
            };

            var customer = new CustomerResult()
            {
                BrandName = null,
                CompanyName = null,
                BrandCode = null,
                CompanyCode = "ARUBA",
                CustomerCode = "1",
                SubjectLegalTypeID = Aruba.Business.ReadModel.Enums.SubjectLegalType.Company_Business,
                CustomerFirstName = null,
                CustomerLastName = null,
                CustomerBusinessName = "BusinessName",
                UserName = "testUnit@test.org",
                CloudUserName = null,
                FiscalCode = null,
                VatNumber1 = "01234567891",
                VatNumber2 = null,
                PhoneNumber = new Aruba.Business.ReadModel.PhoneNumber() { Number = "0", Prefix = "2" },
                MobilePhoneNumber = new Aruba.Business.ReadModel.PhoneNumber() { Number = "0", Prefix = "2" },
                FaxNumber = new Aruba.Business.ReadModel.PhoneNumber() { Number = "0", Prefix = "2" },
                Email = "aaa@staff.aruba.it",
                SecondaryEmail = null,
                HasHosting = false,
                HasSignature = false,
                HasTimeStamp = false,
                HasHousing = false,
                HasPrivateCloud = false,
                HasDefaultPriceList = false,
                PriceListCode = null,
                PriceListName = null,
                StateCode = "IT",
                ProvinceCode = "RG",
                Commune = "Ragusa",
                Address = "aaa",
                IsCloudRetailer = false,
                ZipCode = "97100",
            };

            var response = test.CreateESecurityImportOrder(request, customer);

            var response2 = new SpidImportHelper().MapImportOrderToESecurityOrder(request, customer);
            Assert.IsNotNull(response);
            Assert.IsNotNull(response2);

            var z = Newtonsoft.Json.JsonConvert.SerializeObject(response);
            var z2 = Newtonsoft.Json.JsonConvert.SerializeObject(response2);
            Assert.AreEqual(z, z2);
        }



        public List<GetSpidInfoByFiscalCodeResult> GetSpidInfoByFiscalCode(string fiscalCode)
        {
            throw new NotImplementedException();
        }
    }

}
