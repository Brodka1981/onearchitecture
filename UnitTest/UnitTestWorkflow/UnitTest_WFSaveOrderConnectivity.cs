using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSaveOrderConnectivity : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSaveOrderConnectivity_ADSL_OK()
        {
            var parameters = new ConnectivityOrder
            {
                ConnectivityType = ConnectivityType.ADSL,
                ProductCode = "ADSL_D1",
                ServiceId = null,
                Duration = 1,
                CustomerId = 1020984,
                LoginId = 1225985,
                ContactData = new ConnectivityContactData
                {
                    FirstName = "John",
                    LastName = "Smith",
                    PhoneNumber = "+3934567891",
                    PhoneCountryCode = "IT"
                },
                ActivationInfo = new ConnectivityActivationInfo
                {
                    ActivationBuildingId = "40_7_16085_160"
                },
                SelectedPayment = null,
                CustomerInvoiceIdentity = new CustomerInvoiceIdentity
                {
                    InvoicePec = null,
                    SdiCode = null,
                    CustomerType = InvoiceCustomerType.Individual
                },
                ContractSignatures = new List<LegalContractSignature>
                {
                    new LegalContractSignature
                    {
                        ContractCode = "CONN_FIBRA_VESS",
                        IsSigned = true,
                        Language = "it",
                        Version = 1
                    },
                    new LegalContractSignature
                    {
                        ContractCode = "CONN_FIBRA_CGC",
                        IsSigned = true,
                        Language = "it",
                        Version = 1
                    },

                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFSaveOrderConnectivity(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFSaveOrderConnectivity_Fiber_OK()
        {
            var parameters = new ConnectivityOrder
            {
                ConnectivityType = ConnectivityType.Fiber,
                ProductCode = "FIBER_2022",
                RouterProductCode = null,
                ServiceId = null,
                Duration = 1,
                CustomerId = 9739456,
                LoginId = 10040046,
                Provider = FiberServiceProvider.OpenFiber,
                Technology = FiberServiceTechnology.Ftth,
                ConnectionType = FiberServiceConnectionType.OpenFiberFtth,
                ContactData = new ConnectivityContactData
                {
                    FirstName = "John UT",
                    LastName = "Smith UT",
                    PhoneNumber = "+3934567891",
                    PhoneCountryCode = "IT"
                },
                ActivationInfo = new ConnectivityActivationInfo
                {
                    ActivationBuildingId = "09_050_050026_8000066574_11",
                    ActivationType = FiberServiceActivationType.NewActivation
                },
                SelectedPayment = null,
                CustomerInvoiceIdentity = new CustomerInvoiceIdentity
                {
                    InvoicePec = null,
                    SdiCode = null,
                    CustomerType = InvoiceCustomerType.Individual
                },
                AdditionalServiceProductCodes = new List<string>
                {
                    //"FIBER_ADDON_STATICIPV4"
                },
                OneTimeExtraCostProductCodes = new List<string>(),
                RecurringExtraCostProductCodes = new List<string>(),
                ContractSignatures = new List<LegalContractSignature>
                {
                    new LegalContractSignature
                    {
                        ContractCode = "CONN_FIBRA_VESS",
                        IsSigned = true,
                        Language = "it",
                        Version = 1
                    },
                    new LegalContractSignature
                    {
                        ContractCode = "CONN_FIBRA_CGC",
                        IsSigned = true,
                        Language = "it",
                        Version = 1
                    },

                },
                VoucherCode = "FIBRA1EURO"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFSaveOrderConnectivity(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFSaveOrderConnectivity_Fiber_MISE()
        {
            var parameters = new ConnectivityOrder
            {
                ConnectivityType = ConnectivityType.Fiber,
                ProductCode = "FIBER_MISE_ALL",
                RouterProductCode = "FIBER_ROUTER_FRITZ_7530",
                ServiceId = null,
                Duration = 1,
                CustomerId = 9739456,
                LoginId = 10040046,
                Provider = FiberServiceProvider.OpenFiber,
                Technology = FiberServiceTechnology.Ftth,
                ConnectionType = FiberServiceConnectionType.OpenFiberFtth,
                ContactData = new ConnectivityContactData
                {
                    FirstName = "John UT",
                    LastName = "Smith UT",
                    PhoneNumber = "+3900000000",
                    PhoneCountryCode = "IT"
                },
                ActivationInfo = new ConnectivityActivationInfo
                {
                    ActivationBuildingId = "09_050_050026_8000066574_1",
                    ActivationType = FiberServiceActivationType.NewActivation,
                    VoiceActivationType = FiberServiceVoiceActivationType.NewActivation,
                    FiberServiceVoucherType = FiberServiceVoucherType.Purilian

                },
                SelectedPayment = null,
                CustomerInvoiceIdentity = new CustomerInvoiceIdentity
                {
                    InvoicePec = null,
                    SdiCode = null,
                    CustomerType = InvoiceCustomerType.Individual
                },
                AdditionalServiceProductCodes = new List<string>
                {
                    "FIBER_ADDON_STATICIPV4",
                    "FIBER_ADDON_VOICE"
                },
                RecurringExtraCostProductCodes = new List<string>
                {
                    "FIBER_EXTRA_MISE_VAT"
                },
                ContractSignatures = new List<LegalContractSignature>
                {
                    new LegalContractSignature
                    {
                        ContractCode = "CONN_FIBRA_VESS",
                        IsSigned = true,
                        Language = "it",
                        Version = 1
                    },
                    new LegalContractSignature
                    {
                        ContractCode = "CONN_FIBRA_CGC",
                        IsSigned = true,
                        Language = "it",
                        Version = 1
                    },

                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFSaveOrderConnectivity(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFSaveOrderConnectivity_FiberMigration_OK()
        {
            var parameters = new ConnectivityOrder
            {
                ConnectivityType = ConnectivityType.Fiber,
                ProductCode = "FIBER_BASE",
                ActivationMainProductCode = "FIBER_ACTIVATION_BASE",
                SupportProductCode = "FIBER_SUPPORT_BASE",
                RouterProductCode = "FIBER_ROUTER_FRITZ_7530",
                ServiceId = null,
                Duration = 1,
                CustomerId = 9739456,
                LoginId = 10040046,
                ContactData = new ConnectivityContactData
                {
                    FirstName = "LTest",
                    LastName = "ZTest",
                    PhoneNumber = "+3900000000",
                    PhoneCountryCode = "IT"
                },
                ActivationInfo = new ConnectivityActivationInfo
                {
                    ActivationBuildingId = "09_050_050026_8000066574_1",
                    ActivationType = FiberServiceActivationType.Migration,
                    ActivationAddress = "VIA ACHILLE GRANDI",
                    ActivationAddressNumber = "1",
                    ActivationCity = "PISA",
                    ActivationProvinceCode = "PI",
                    ActivationZipCode = "56122",

                    MigrationCodeCow = "UA7",
                    MigrationCodeCor = "X1615457250X",
                    MigrationCodeCos = "OFA",
                    MigrationCodeChecksum = "I",
                    MigrationLinePhoneNumbers = new List<string>
                    {
                        "+3900000000"
                    }
                },
                SelectedPayment = null,
                CustomerInvoiceIdentity = new CustomerInvoiceIdentity
                {
                    InvoicePec = null,
                    SdiCode = null,
                    CustomerType = InvoiceCustomerType.Individual
                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFSaveOrderConnectivity(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFSaveOrderConnectivity_FiberRenewStopGo_OK()
        {
            var parameters = new ConnectivityOrder
            {
                ConnectivityType = ConnectivityType.Fiber,
                ProductCode = "FIBER_EXT",
                ActivationMainProductCode = "FIBER_ACTIVATION_BASE_EXT",
                SupportProductCode = "FIBER_SUPPORT_BASE",
                RouterProductCode = "FIBER_ROUTER_FRITZ_7530_EXT",
                ServiceId = 2213997,
                Duration = 1,
                CustomerId = 10846921,
                LoginId = 10049391,
                ContactData = new ConnectivityContactData
                {
                    FirstName = "Michael",
                    LastName = "Mancini",
                    PhoneNumber = "+393737300063",
                    PhoneCountryCode = "IT"
                },
                ActivationInfo = new ConnectivityActivationInfo
                {
                    ActivationBuildingId = "03_015_015146_8000053139_1",
                    ActivationType = FiberServiceActivationType.NewActivation
                },
                SelectedPayment = null,
                CustomerInvoiceIdentity = new CustomerInvoiceIdentity
                {
                    InvoicePec = null,
                    SdiCode = null,
                    CustomerType = InvoiceCustomerType.Individual
                },
                ContractSignatures = new List<LegalContractSignature>
                {
                    new LegalContractSignature
                    {
                        ContractCode = "CONN_FIBRA_VESS",
                        IsSigned = true,
                        Language = "it",
                        Version = 1
                    },
                    new LegalContractSignature
                    {
                        ContractCode = "CONN_FIBRA_CGC",
                        IsSigned = true,
                        Language = "it",
                        Version = 1
                    },

                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFSaveOrderConnectivity(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}
