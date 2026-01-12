using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;

/*
 ConventionID	ConventionCode	Description							ActivatedOnUtc					   ExpiresOnUtc	ConventionTypeID
1				CNSCNG25		SPID: Convenzione Geometri			2018-01-01 00:00:00.000	2099-12-31 00:00:00.000	1
2				IMPFORUM18		SPID: Importazione Forum			2018-01-01 00:00:00.000	2099-12-31 00:00:00.000	2
4				MIGINPS18		SPID: Importazione INPS				2018-01-01 00:00:00.000	2099-12-31 00:00:00.000	2
5				MIGAP2018		SPID: MIGAP2018						2018-08-02 00:00:00.000	2099-12-31 00:00:00.000	2
6				MIGIP2018		SPID: MIGIP2018						2018-08-02 00:00:00.000	2099-12-31 00:00:00.000	2
7				MIGIDESPID		SPID: Importazione MIGIDESPID		2019-06-03 00:00:00.000	2099-12-31 00:00:00.000	2
8				MIGACCSPID		SPID: Importazione MIGACCSPID		2019-06-03 00:00:00.000	2099-12-31 00:00:00.000	2
12				PRYSMIAN20		SPID: Convenzione Prysmian			2020-07-07 00:00:00.000	2099-12-31 00:00:00.000	1
14				SPIDARUBAINTESA	SPID: Convenzione INTESA SAN PAOLO	2020-09-08 00:00:00.000	2099-12-31 00:00:00.000	1
21				IMPCDRL22		SPID: Importazione IMPCDRL22		2022-03-15 11:33:14.380	2099-12-31 00:00:00.000	2 
 */

namespace UnitTestWorkflow.ESecurity.Spid
{
    /// <summary>
    /// Summary description for UnitTestWFImportSpidServices
    /// </summary>
    [TestClass]
    public class UnitTestWFImportSpidServices : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void Test_ImportSpidService_Fake()
        {
            var impRequest = CreateParameter("Fake", SpidIdentityType.SPID_IDENTITY_LEGAL, false, false);            
            Assert.IsNotNull(impRequest);

            var request = GetMessageBrokerRequest(impRequest);         
            Assert.IsNotNull(request);

            var workflow = new Aruba.Workflow.ESecurity.Spid.WFImportSpidServices(request);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsFalse(workflow.Result.Success);

        }

        [TestMethod]
        public void test()
        {
            var impRequest = new Aruba.Business.DTO.WFPostImportSpidServiceRequest()
            {
                Contracts = new System.Collections.Generic.List<Aruba.Business.DTO.ContractConsensus>()
                {
                    new Aruba.Business.DTO.ContractConsensus()
                    {
                        ChannelType = Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 18,
                        ContractTypeCode = "T"
                    },
                    new Aruba.Business.DTO.ContractConsensus()
                    {
                        ChannelType = Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 36,
                        ContractTypeCode = "E"
                    },
                       new Aruba.Business.DTO.ContractConsensus()
                    {
                        ChannelType = Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 40,
                        ContractTypeCode = "M"
                    },
                    new Aruba.Business.DTO.ContractConsensus()
                    {
                        ChannelType = Aruba.Business.DTO.Enums.GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 44,
                        ContractTypeCode = "P"
                    },
                },
                CustomerData = new Aruba.Business.DTO.SpidImportDemographicData()
                {
                    CustomerType = 1,
                    FirstName = "Dopeleze",
                    LastName = "Lesazzoga",
                    FiscalCode = "LSZDLZ73A24C544H",
                    Address = "Address",
                    City = "Agrigento",
                    PR = "AG",
                    ZIPCode = "A089",
                    CoutryCode = "IT",
                    CellPhoneNumber = "+39333123456",
                    TelNumber = "+39333123456",
                    Email = "andrea.pisanelli@consultant.aruba.it",
                },
                IdentityService = new IdentityService()
                {
                    IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_INDIVIDUAL,
                    DurationYears = 1,
                    ActivatedDate = Convert.ToDateTime("2022-07-06T12:52:15.403+02:00"),
                    ExpiresDate = Convert.ToDateTime("2023-07-06T12:52:15.403+02:00"),
                    EncryptedIdentityID = "test_import_2",
                    IdentityID = "test_import_2"
                },
                OptServices = new List<SpidOTPServices>() {
                    new SpidOTPServices()
                    {
                        CredentialID = "1",
                        DurationYears = 1,
                        ActivatedDate = Convert.ToDateTime("2022-07-06T12:52:15.403+02:00"),
                        ExpireDate = Convert.ToDateTime("2023-07-06T12:52:15.403+02:00"),
                        OTPType = SpidOtpType.SPID_OTP_MOBILE
                    },
                     new SpidOTPServices()
                    {
                        CredentialID = "2",
                        DurationYears = 1,
                        ActivatedDate = Convert.ToDateTime("2022-07-06T12:52:15.403+02:00"),
                        ExpireDate = Convert.ToDateTime("2023-07-06T12:52:15.403+02:00"),
                        OTPType = SpidOtpType.SPID_OTP_DISPLAY
                    }
                },
                RequestClientIp = null,
                SendMailNewCustomerCredentials = true,
                SendMailOrderConfirm = true,
                UseCustomTemplateForNotifications = false,
                ConventionCode = "MIGIDESPID",
            };

            var request = GetMessageBrokerRequest(impRequest);
            Assert.IsNotNull(request);

            var workflow = new Aruba.Workflow.ESecurity.Spid.WFImportSpidServices(request);
            //workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsFalse(workflow.Result.Success);
        }

        [TestMethod]
        public void Test_ImportSpidService_JSON()
        {
            WFPostImportSpidServiceRequest impRequest = Newtonsoft.Json.JsonConvert.DeserializeObject<WFPostImportSpidServiceRequest>("{\"CustomerData\": {\"CustomerType\": 1,\"FirstName\": \"Luggezena\",\"LastName\": \"Vedufatta\",\"FiscalCode\": \"VDFLGZ50A42C735F\",\"Address\": \"viale tapuffe, 368\",\"City\": \"Naples\",\"PR\": \"NA\",\"ZIPCode\": \"Z300\",\"CoutryCode\": \"IT\",\"CellPhoneNumber\": \"+39333123456\",\"TelNumber\": \"+39333123456\",\"Email\": \"g.baruzzi@fastcode.it\",},\"IdentityService\": {\"IdentityTypeCode\": 1,\"IdentityID\": \"AIDP0000000001\",\"ActivatedDate\": \"2022-07-01T00:00:00\",\"ExpiresDate\": \"2023-07-01T00:00:00\",\"DurationYears\": 1,\"EncryptedIdentityID\": \"TESTAIDP\"},\"OptServices\": [{\"OTPType\": 1,\"ActivatedDate\": \"2022-07-01T00:00:00\",\"ExpireDate\": \"2023-07-01T00:00:00\",\"DurationYears\": 1,\"CredentialID\": \"1\"}],\"L3Services\": null,\"Contracts\": [{\"ContractId\": 18,\"ContractTypeCode\": \"T\",\"ChannelType\": 1,\"Consensus\": true},{\"ContractId\": 36,\"ContractTypeCode\": \"E\",\"ChannelType\": 1,\"Consensus\": true},{\"ContractId\": 40,\"ContractTypeCode\": \"M\",\"ChannelType\": 1,\"Consensus\": true},{\"ContractId\": 44,\"ContractTypeCode\": \"P\",\"ChannelType\": 1,\"Consensus\": true}],\"SendMailOrderConfirm\": true,\"SendMailNewCustomerCredentials\": true,\"UseCustomTemplateForNotifications\": false,\"ConventionCode\": \"IMPCDRL22\",\"RequestClientIp\": null}");
            var request = GetMessageBrokerRequest(impRequest);
            Assert.IsNotNull(request);

            var workflow = new Aruba.Workflow.ESecurity.Spid.WFImportSpidServices(request);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsFalse(workflow.Result.Success);

        }

        [TestMethod]
        public void Test_ImportSpidService_IMPCDRL22_INDIVIDUAL()
        {
            var impRequest = CreateParameter("IMPCDRL22", SpidIdentityType.SPID_IDENTITY_INDIVIDUAL, false, false);
            Assert.IsNotNull(impRequest);

            var request = GetMessageBrokerRequest(impRequest);
            Assert.IsNotNull(request);

            var workflow = new Aruba.Workflow.ESecurity.Spid.WFImportSpidServices(request);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsFalse(workflow.Result.Success);

        }

        [TestMethod]
        public void Test_ImportSpidService_IMPCDRL22_LEGAL()
        {
            var impRequest = CreateParameter("IMPCDRL22", SpidIdentityType.SPID_IDENTITY_LEGAL, false, false);
            Assert.IsNotNull(impRequest);

            var request = GetMessageBrokerRequest(impRequest);
            Assert.IsNotNull(request);

            var workflow = new Aruba.Workflow.ESecurity.Spid.WFImportSpidServices(request);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsFalse(workflow.Result.Success);

        }

        [TestMethod]
        public void Test_ImportSpidService_IMPFORUM18()
        {
            var impRequest = CreateRetryParameter_IMPFORUM18();
            Assert.IsNotNull(impRequest);

            var request = GetMessageBrokerRequest(impRequest);
            Assert.IsNotNull(request);

            var workflow = new Aruba.Workflow.ESecurity.Spid.WFImportSpidServices(request);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsFalse(workflow.Result.Success);

        }

        [TestMethod]
        public void Test_ImportSpidService_Retry()
        {
            var impRequest = CreateRetryParameter_IMPFORUM18();
            Assert.IsNotNull(impRequest);

            var request = GetMessageBrokerRequest(impRequest);
            Assert.IsNotNull(request);

            var workflow = new Aruba.Workflow.ESecurity.Spid.WFImportSpidServices(request);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsFalse(workflow.Result.Success);

        }

        [TestMethod]
        public void Test_ImportSpidService_MIGACCSPID()
        {

            var impRequest = CreateParameter("MIGACCSPID", SpidIdentityType.SPID_IDENTITY_INDIVIDUAL, false, false);
            // Test result            
            Assert.IsNotNull(impRequest);

            var request = GetMessageBrokerRequest(impRequest);
            // Test result            
            Assert.IsNotNull(request);

            var workflow = new Aruba.Workflow.ESecurity.Spid.WFImportSpidServices(request);
            //workflow.OnExecuteWorkflow = WFCreateLoginOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsFalse(workflow.Result.Success);

        }

        private WFPostImportSpidServiceRequest CreateParameter(string conv, SpidIdentityType type, bool addOtp, bool addL3)
        {
            //DateTime activeDate = new DateTime(2022, 07, 1, 0, 0, 0, 0);
            DateTime expireDate = new DateTime(2023, 07, 1, 0, 0, 0, 0);
            DateTime birthDate = new DateTime(1970, 1, 1, 0, 0, 0, 0);

            WFPostImportSpidServiceRequest eSecurityParam = new WFPostImportSpidServiceRequest()
            {
                ConventionCode = conv,
                RequestClientIp = "::1",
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
                        ExpireDate = expireDate,
                        OTPType = SpidOtpType.SPID_OTP_MOBILE,
                        //ActivatedDate = activeDate
                    }
                },
                L3Services = null,
                UseCustomTemplateForNotifications = false,
                SendMailOrderConfirm = false,
                SendMailNewCustomerCredentials = false,
            };

            if (type.Equals(SpidIdentityType.SPID_IDENTITY_INDIVIDUAL))
            {
                eSecurityParam.IdentityService = new IdentityService()
                {
                    IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_INDIVIDUAL,
                    IdentityID = "AIDP0000000001",
                   // ActivatedDate = activeDate,
                    ExpiresDate = expireDate,
                    DurationYears = 1,
                    EncryptedIdentityID = "TESTAIDP",
                };

                eSecurityParam.CustomerData = new SpidImportDemographicData()
                {
                    CustomerType = 1,
                    FirstName = "FirstName",
                    LastName = "LastName",
                    BusinessName = string.Empty,
                    FiscalCode = "TSTTST80A01L378E",
                    VATNumber = string.Empty,
                    Address = "Address",
                    City = "Naples",
                    PR = "NA",
                    ZIPCode = "Z300",
                    CoutryCode = "IT",
                    CellPhoneNumber = "+39333123456",
                    TelNumber = "+39333123456",
                    Email = "test@test.it",
                    BirthDay = birthDate,
                };
            }

            if (type.Equals(SpidIdentityType.SPID_IDENTITY_LEGAL))
            {
                eSecurityParam.IdentityService = new IdentityService()
                {
                    IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_LEGAL,
                    IdentityID = "AIDP0000000001",
                    //ActivatedDate = activeDate,
                    ExpiresDate = expireDate,
                    DurationYears = 1,
                    EncryptedIdentityID = "TESTAIDP",
                };

                eSecurityParam.CustomerData = new SpidImportDemographicData()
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
                eSecurityParam.OptServices.Add(
                    new SpidOTPServices()
                    {
                        CredentialID = "2",
                        DurationYears = 1,
                        OTPType = SpidOtpType.SPID_OTP_USB,
                        //ActivatedDate = activeDate,
                        ExpireDate = expireDate,
                    }
                );

            if (addL3)
            {
                eSecurityParam.L3Services = new List<SpidL3Services>() {
                    new SpidL3Services()
                    {
                        CredentialID = "2",
                        DurationYears = 1,
                        Type = SpidL3Type.SPID_L3_ASSOCIATION,
                        ExpireDate = expireDate,
                        //ActivatedDate = activeDate,
                    }
                };
            }

            return eSecurityParam;
        }

        private WFPostImportSpidServiceRequest CreateRetryParameter_IMPFORUM18()
        {
            DateTime expireDate = new DateTime(2020, 11, 30, 8, 1, 54, 0);
            DateTime birthDate = new DateTime(1970, 1, 1, 0, 0, 0, 0);

            WFPostImportSpidServiceRequest eSecurityParam = new WFPostImportSpidServiceRequest()
            {
                ConventionCode = "IMPFORUM18",
                RequestClientIp = "::1",
                L3Services = null,
                UseCustomTemplateForNotifications = false,
                SendMailOrderConfirm = false,
                SendMailNewCustomerCredentials = false,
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
                        CredentialID = "14027",
                        DurationYears = 1,
                        ExpireDate = expireDate,
                        OTPType = SpidOtpType.SPID_OTP_MOBILE,
                    }
                },
                IdentityService = new IdentityService()
                {
                    IdentityTypeCode = SpidIdentityType.SPID_IDENTITY_INDIVIDUAL,
                    IdentityID = "AIDP0220012213",
                    ExpiresDate = expireDate,
                    DurationYears = 1,
                    EncryptedIdentityID = "a2k/OafDgNBqtYASp6GgwjnDgxatPfKkeBT5Og6jC90=",
                },
                CustomerData = new SpidImportDemographicData()
                {
                    CustomerType = 1,
                    FirstName = "Pippo",
                    LastName = "Fisucca",
                    BusinessName = null,
                    FiscalCode = "FSCPPP85P12F718O",
                    VATNumber = null,
                    Address = "Address",
                    City = "bibbiena",
                    PR = "AR",
                    ZIPCode = "52011",
                    CoutryCode = "IT",
                    CellPhoneNumber = "+39333123456",
                    TelNumber = "+39333123456",
                    Email = "test@test.it",
                    BirthDay = birthDate
                },
            };

            return eSecurityParam;
        }

        [TestMethod]
        public void TEST_SPID_UNDERAGETOPERSONAL()
        {
            var impRequest = CreateRetryParameter_IMPFORUM18();
            impRequest.ConventionCode = "SPID-UNDERAGETOPERSONAL";
            
            var request = GetMessageBrokerRequest(impRequest);
            Assert.IsNotNull(request);

            var workflow = new Aruba.Workflow.ESecurity.Spid.WFConversionSpidServices(request);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var processingResponse = workflow.Result;
            Assert.IsNotNull(processingResponse);
            Assert.IsFalse(workflow.Result.Success);

        }
    }
}
