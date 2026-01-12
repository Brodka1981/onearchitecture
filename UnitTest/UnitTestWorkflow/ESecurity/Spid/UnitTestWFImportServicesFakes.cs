using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow.ESecurity.Spid
{

    [TestClass]
    public class UnitTestWFImportServicesFakes : UnitTest_Workflow_Base
    {
        protected DateTime expireDate;
        protected DateTime? activeDate;
        protected DateTime? birthDate;
        protected int CredentialIdOTPMobile;
        protected int CredentialIdL3;
        protected string ConvCNSCNG25;
        protected string ConvIMPFORUM18;
        protected string ConvMIGINPS18;
        protected string ConvMIGAP2018;
        protected string ConvMIGIP2018;
        protected string ConvMIGIDESPID;
        protected string ConvMIGACCSPID;
        protected string ConvPRYSMIAN20;
        protected string ConvSPIDARUBAINTESA;
        protected string ConvIMPCDRL22;
        protected string AIDP;
        protected string EncryptedAIDP;
        protected int CustomerType;
        protected int CustomerID;
        protected string Name;
        protected string LastName;
        protected string BusinessName;
        protected string FiscalCode;
        protected string VATNumber;
        protected string City;
        protected string PR;
        protected string ZIPCode;
        protected string CountryCode;
        protected Aruba.Business.ReadModel.PhoneNumber CellPhoneNumber;
        protected Aruba.Business.ReadModel.PhoneNumber TelNumber;
        protected Aruba.Business.ReadModel.PhoneNumber FaxNumber;
        protected string Email;
        protected string Address;
        protected string ClientIP;
        protected int DurationYears;
        protected SpidIdentityType SpidIDENTITY;
        protected Aruba.Business.ReadModel.Enums.SubjectLegalType LegalType;
        protected SPIDBLFake blFake;

        [TestInitialize]
        public void Init()
        {
            blFake = new SPIDBLFake();
            SpidIDENTITY = SpidIdentityType.SPID_IDENTITY_INDIVIDUAL;
            LegalType = Aruba.Business.ReadModel.Enums.SubjectLegalType.Individual;
            DurationYears = 1;
            ClientIP = "::1";
            CredentialIdOTPMobile = 1;
            CredentialIdL3 = 14028;
            //activeDate = new DateTime(2020, 11, 12, 9, 18, 9, 0);
            expireDate = new DateTime(2023, 7, 1, 0, 0, 0, 0);
            birthDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            ConvCNSCNG25 = "CNSCNG25";
            ConvIMPFORUM18 = "IMPFORUM18";
            ConvMIGINPS18 = "MIGINPS18";
            ConvMIGAP2018 = "MIGAP2018";
            ConvMIGIP2018 = "MIGIP2018";
            ConvMIGIDESPID = "MIGIDESPID";
            ConvMIGACCSPID = "MIGACCSPID";
            ConvPRYSMIAN20 = "PRYSMIAN20";
            ConvSPIDARUBAINTESA = "SPIDARUBAINTESA";
            ConvIMPCDRL22 = "IMPCDRL22";
            AIDP = "AIDP_1";
            EncryptedAIDP = "TESTAIDP";
            CustomerType = 1;
            Name = "Vobizzeno";
            LastName = "Bevvu";
            BusinessName = null;
            FiscalCode = "BVVVZZ00D17B606B";
            VATNumber = null;
            Address = "Via Bibbiena, 1";
            City = "Naples";
            PR = "NA";
            ZIPCode = "80100";
            CountryCode = "IT";
            CellPhoneNumber = new Aruba.Business.ReadModel.PhoneNumber() { Prefix = "+39", Number = "333123456" };
            TelNumber = new Aruba.Business.ReadModel.PhoneNumber() { Prefix = "+39", Number = "333123456" };
            FaxNumber = new Aruba.Business.ReadModel.PhoneNumber() { Prefix = "+39", Number = "333123456" };
            Email = "g.baruzzi@fastcode.i";
            CustomerID = 10847554;
        }

        [TestMethod]
        public void TestImportSpidServiceFake()
        {
            var test = new WFImportSpidServicesFake(blFake, new WFPostImportSpidServiceRequest()
            {
                ConventionCode = ConvIMPCDRL22,
                RequestClientIp = ClientIP,
                L3Services = null,
                UseCustomTemplateForNotifications = false,
                SendMailOrderConfirm = false,
                SendMailNewCustomerCredentials = false,
                Contracts = GetBaseContracts(),
                OptServices = GetListOTP(),
                IdentityService = GetIdentity(),
                CustomerData = GetSpidImportDemographicData(),
            });

            // Test result            
            Assert.IsNotNull(test);

            test.Run();
            var result = test.GetResult();

            // Test result            
            Assert.IsNotNull(result);

            // Test result            
            Assert.IsNotNull(result.Result.ComposedKey.Equals("10848769-1"));
        }

        [TestMethod]
        public void OPCheckData_TEST()
        {
            var test = new OPCheckDataFake(new OPImportSpidCheckDataRequest()
            {
                ConventionCode = ConvIMPFORUM18,
                RequestClientIp = ClientIP,
                CustomerData = GetSpidImportDemographicData(),
                IdentityService = GetIdentity(),
                OptServices = GetListOTP(),
                Contracts = GetBaseContracts(),
                L3Services = null
            });
            test.Run();
            Assert.IsNotNull(test.Result);
            Assert.IsTrue(test.Result.Success);
        }

        [TestMethod]
        public void OPCheckData_NullInput()
        {
            var test = new OPCheckDataFake(new OPImportSpidCheckDataRequest()
            {
                ConventionCode = ConvIMPFORUM18,
                RequestClientIp = ClientIP,
                CustomerData = null,
                IdentityService = null,
                OptServices = null,
                Contracts = null,
                L3Services = null
            });
            test.Run();
            Assert.IsNotNull(test.Result);
            Assert.IsFalse(test.Result.Success);
            Assert.AreEqual(test.Result.Severity, SeverityType.WARNING );
            Assert.IsNotNull(test.Result.Message);
            Assert.AreNotEqual(test.Result.Message, string.Empty);
        }

        [TestMethod]
        public void OPCustomer_TEST()
        {
            var test = new OPCustomerFake(blFake, new OPImportSpidCustomerRequest()
            {
                SendMailNewCustomerCredentials = false,
                UseCustomTemplateForNotifications = false,
                Contracts = GetBaseContracts(),
                CustomerData = GetSpidImportDemographicData()
            });
            test.Run();

            Assert.IsNotNull(test.Result);
        }

        [TestMethod]
        public void OPOrder_TEST()
        {
            var test = new OPOrderFake(blFake, new OPImportSpidOrderRequest()
            {
                SendMailOrderConfirm = false,
                UseCustomTemplateForNotifications = false,
                ConventionCode = ConvIMPCDRL22,
                RequestClientIp = ClientIP,
                //commented for upgrade
                IdentityService = GetIdentity(),
                CustomerData = GetCustomerResult(),
                OptServices = GetListOTP(),
                Contracts = GetBaseContracts(),
                L3Services = null,
            });
            test.Run();
            Assert.IsNotNull(test.Result);
        }

        [TestMethod]
        public void OPUpdateData_TEST()
        {
            var test = new OPUpdateDataFake(blFake, new OPImportSpidUpdateDataRequest()
            {
                ConventionCode = ConvIMPCDRL22,
                OptServices = GetListOTP(),
                IdentityService = GetIdentity(),
                CustomerID = CustomerID,
                L3Services = null,
            });
            test.Run();
            Assert.IsNotNull(test.Result);
        }

        private WFPostImportSpidServiceRequest CreateFakeParameter(string conv, SpidIdentityType type, bool addOtp, bool addL3)
        {
            WFPostImportSpidServiceRequest eSecurityParam = new WFPostImportSpidServiceRequest()
            {
                ConventionCode = conv,
                RequestClientIp = ClientIP,
                UseCustomTemplateForNotifications = false,
                SendMailOrderConfirm = false,
                SendMailNewCustomerCredentials = false,
                IdentityService = GetIdentity(),
                Contracts = GetBaseContracts(),
                OptServices = GetListOTP(),
                CustomerData = GetSpidImportDemographicData(),
                L3Services = null,
            };

            if (addOtp)
                eSecurityParam.OptServices.Add(
                    new SpidOTPServices()
                    {
                        CredentialID = "2",
                        DurationYears = DurationYears,
                        OTPType = SpidOtpType.SPID_OTP_USB,
                        ActivatedDate = activeDate,
                        ExpireDate = expireDate,
                    }
                );

            if (addL3)
                eSecurityParam.L3Services = GetListL3();

            return eSecurityParam;
        }

        private List<ContractConsensus> GetBaseContracts()
        {
            return new List<ContractConsensus>()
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
                };

        }

        private IdentityService GetIdentity()
        {
            return new IdentityService()
            {
                IdentityTypeCode = SpidIDENTITY,
                IdentityID = AIDP,
                ActivatedDate = activeDate,
                ExpiresDate = expireDate,
                DurationYears = DurationYears,
                EncryptedIdentityID = EncryptedAIDP,                
            };
        }

        private SpidImportDemographicData GetSpidImportDemographicData()
        {
            return new SpidImportDemographicData()
            {
                CustomerType = CustomerType,
                FirstName = Name,
                LastName = LastName,
                BusinessName = BusinessName,
                FiscalCode = FiscalCode,
                VATNumber = VATNumber,
                Address = Address,
                City = City,
                PR = PR,
                ZIPCode = ZIPCode,
                CoutryCode = CountryCode,
                CellPhoneNumber = CellPhoneNumber.ToString(),
                TelNumber = TelNumber.ToString(),
                Email = Email,
            };
        }

        private List<SpidOTPServices> GetListOTP()
        {
            return new List<SpidOTPServices>() {
                    new SpidOTPServices()
                    {
                        CredentialID = CredentialIdOTPMobile.ToString(),
                        DurationYears = DurationYears,
                        ExpireDate = expireDate,
                        //ActivatedDate = activeDate,
                        OTPType = SpidOtpType.SPID_OTP_MOBILE,
                    }
            };
        }

        private List<SpidL3Services> GetListL3()
        {
            return new List<SpidL3Services>() {
                    new SpidL3Services()
                    {
                        CredentialID = CredentialIdL3.ToString(),
                        DurationYears = DurationYears,
                        ExpireDate = expireDate,
                        ActivatedDate = activeDate,
                        Type = SpidL3Type.SPID_L3_ASSOCIATION,
                    }
            };
        }

        private Aruba.Business.ReadModel.CustomerResult GetCustomerResult()
        {
            return new Aruba.Business.ReadModel.CustomerResult()
            {
                SubjectLegalTypeID = LegalType,
                CustomerFirstName = Name,
                CustomerLastName = LastName,
                CustomerBusinessName = null,
                FiscalCode = FiscalCode,
                VatNumber1 = VATNumber,
                VatNumber2 = null,
                Address = Address,
                Commune = City,
                ProvinceCode = PR,
                ZipCode = ZIPCode,
                StateCode = CountryCode,
                PhoneNumber = TelNumber,
                MobilePhoneNumber = CellPhoneNumber,
                FaxNumber = FaxNumber,
                BrandCode = "Aruba",
                CompanyCode = "Aruba",
                CustomerCode = CustomerID.ToString(),
                Email = Email,
                UserName = "testest",
            };
        }
    }

}
