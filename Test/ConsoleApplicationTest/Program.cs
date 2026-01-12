using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.DTO.CONNECTIVITY;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.Infrastructure.Model.DTO.Notification;
using Aruba.Business.Notifications.Model.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.SDN;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.Bundle;
using Aruba.DNS.DAL;
using Aruba.DNS.DAL.Entities;
using Aruba.Interfaces.Common;
using Aruba.WebApi.Client;
using Aruba.Workflow.WebApi.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using UnitTest.Common;
//using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace ConsoleApplicationTest
{
    partial class Program
    {
        static void Main(string[] args)
        {
            string contractFilePath = "ciao\\{lang}";
            string contractFilePathWithLanguage = contractFilePath.Replace("{lang}", null);

            //PostMigrateAccount();
            //GetCustomerHasModules(ReadModel.Enums.MyDatacenterModuleType.BoxStorage);
            //PostServerDedicatiCreateLicensePlesk();
            //TrySecurityCheck();
            //SendMyDatacenterServiceOfflineNotification();

            PostMyDatacenterOrder();

            #region CloudDcs
            //CloudDcsGetAvailableModels(MyDatacenterModuleType.Firewall);
            // CloudDcsGetReverseDns(MyDatacenterModuleType.Firewall, 366);
            //CloudDcsSetReverseDns();
            //CloudDcsDeletePleskLicense();
            //CloudDcsPostReboot();
            //CloudDcsPostSetCustomName();
            //CloudDcsMigrateAccounts();
            //CloudDcsGetLookupList();
            //CloudDcsPostGetLookupList();
            //DeleteCloudDcsSmartStorageSnapshot("base/SSU99281711/test@manual_2025_06_20_10_46_07");

            //PostSetAutoRenew();
            #endregion

            #region CloudDcsBundles
            //GetCloudDcsBundleList();
            //GetCloudDcsBundleDetails();
            //RemoveFirewallPassword();
            //RenameBundle();
            //AutomaticRenewBundle();
            //GetServerInBundle();
            //GetFirewallVlanid();
            //GetAvailableModelsMCI();
            //GetConfigurationContent();
            #endregion CloudDcsBundles

            #region OperatorAPI

            //Operator_GetExpiredServices("LST01");
            //Operator_GetServiceDetails("admin90607062");
            //Operator_GetMultiorderServices("MO14932549");
            //Operator_GetServicesToEnable();
            #endregion

            #region BoxStorage

            //BoxStorageClassidraCallbacks_FirstOrderFulfillment();
            //CreateBoxStorageSnapshot("");
            //GetBoxStorageSnapshots();
            //CreateBoxStorageSnapshotTask("");
            //GetBoxStorageStats();
            //GetBoxStorageSnapshotsInfo();
            //RestoreBoxStorageSnapshot("base/BXU94928718/TestDataset3@manual_2024_03_08_09_49_36"); 
            //GetBoxStorageDatasets();
            //GetBoxStorageDetail();
            //SetBoxStoragePassword();
            //GetBoxStorageServicesConfiguration();
            //GetBoxStorageConfigurationAdmin();
            //CreateBoxStorageDataset("Created_from_test");
            //DeleteBoxStorageSnapshot();
            //DeleteBoxStorageSnapshot("base/SSU117832839/testdataset@manual_2024_05_29_12_51_07");
            //DeleteBoxStorageSnapshotTask(1);
            //DisableBoxStorageSnapshotTask(2);
            //GetBoxStorageSnapshotTasks();
            //EnableBoxStorageService(203, DedicatedServerBoxStorageServiceType.WebDav, true);
            //EnableBoxStorageService(203, DedicatedServerBoxStorageServiceType.WebDav, false);
            //DisableBoxStorageService();
            //RevokeSmartStorage();
            #endregion

            #region SWAAS

            //GetSWAASVirtualNetworks();
            //GetSWAASVirtualNetworksDetails();
            //GetDedicatedServersWithRegions();
            //DeleteSWAASVirtualNetworkResource();
            //PutSwaasVirtualNetworkResponse();
            //DeleteSWAASVirtualNetworks();
            //PostSwaasVirtualNetworkResponse();
            //PostSwaasNewVirtualNetworkResource();
            //GetSwaasVirtualNetworksAdmin();
            //GetSwaasVirtualNetworksResourcesAdmin();
            //RetrySwaasVirtualNetworkResourceAdmin();
            //RetrySwaasVirtualNetworkResource();
            //RetrySwaasVirtualNetworkAdmin();

            #endregion

            //SendMyDatacenterNotificationMultiOrderActivation();
            //SendMyDatacenterOrderUpgradeNotification();
            //VDSOpenStack_StartServer();
            //VDSOpenStack_StopServer();
            //VDSOpenStack_PowerOffServer();
            //VDSOpenStack_GetServerNetMetrics();
            //VDSOpenStack_GetServerRemoteAccessUrl();
            //VDSOpenStack_GetServerStatus();
            //IsCustomerMyDatacenterMigrated();

            //GetCustomerStateByMultiOrderId();
            //GetCustomerModules();
            //GetOrdersAruba();
            //GetCustomerSummary();
            //GetCustomerDataCenters();

            //GetCustomerByLogin();
            //PostMyDatacenterOrder(); //<----
            //PostMyDatacenterOrderAsIs(); //<----
            //PostAllineamentoInvoicingAllServicies();//<----
            //PostSetMyDatacenterProject();
            //SetMyDatacenterAutoRenew_Disable();
            //SetMyDatacenterAutoRenew();


            //GetCustomerMyDataCenterProjectsLite();
            //GetCustomerMyDataCenterProjects();
            //GetDataCenterProjectDetail();
            //GetMyDatacenterFastRenewModulesDetailsByProjectId();
            //GetCustomerMyDataCenterModulesLite();
            //GetCustomerMyDataCenterModules();
            //GetMyDatacenterProjects();
            //DeleteMyDatacenterProject();
            //DeleteMyDatacenterProjectModule();
            //GetMyDatacenterFastRenewModulesDetailsByModuleId();
            //GetSwitchDetail();
            //GetFirewallDetail();
            //GetCloudBackupDetail();
            //GetCloudBackupAccount();
            //GetDataCenterDetail();
            //ImportOffer();

            //GetDedicatedServerInfoOperator();
            //PostOrderDedicatedServer();
            //PostOrderDedicatedServerAsIs();
            //ChangeDataNoAuth_SubmitRequest();
            //SendOtp();
            //CheckOtp();
            //ChangeDataNoAuth_TakeOverRequest();
            //ChangeDataNoAuth_TakeOverRequestForced();
            //ChangeDataNoAuth_AcceptRequestManual();
            //ChangeDataNoAuth_GetRequests();
            //ChangeDataNoAuth_TakeOverRequest();
            //ChangeDataNoAuth_AcceptRequestAuto();            
            //ChangeDataNoAuth_GetRequestDetail();
            //ChangeDataNoAuth_GetRequestAttachment();
            //GetHash();
            //PostFormContact();
            //PostCustomer();
            //GetCustomerContractConsensus();
            //PostSetCustomerContractConsensus();
            //Ping();
            //PingVolatile();
            //PostVolatile();

            //ImportConnectivityAddresses_ADSL();

            //SetConnectivityAutoRenew_Fiber();
            //PostOrderConnectivity_ADSL();
            //GetAddressNumberAvailability();
            //PostOrderRenewConnectivity_ADSL();
            //GetConnectivityServiceDetail_ADSL();
            //PostOrderUpgradeRenewConnectivity_ADSL();
            //SetConnectivityAutoRenew_Fiber();
            //PostOrderConnectivity_Fiber();
            //PostChangePassword();
            //PostOrderESecurity();
            //GetCustomer();
            //SetCreditThresholdReached();
            //CreateHostedCheckout();
            //SetDcServiceAutoRenew();
            //PostOrderESecuritySpidVoucher();
            //GetCustomerInvoiceIdentity();
            //PostOrderCloudRechargeCredit();

            //PostOrderESecuritySpidVoucher();
            //GetAllowedPaymentTypes();
            //GetAllowedPaymentTypes();
            //GetFraudRiskAssessment();
            //GetAllowedPaymentTypes();
            //GetPrecompiledPaymentSlipForOrder();
            //PostSpidOrder();
            //WFCloudCreditNotification();
            //PostSsoPec();            
            //PostOrderDedicatedServerAsIs();
            //GetTransactionInfo();
            //PostDevicePayment();
            //GetCreditCards();
            //SetCloudAutoRecharge();
            //MakeCloudAutoRecharge();            //PostCity();
            //UpdateCity();
            //GetCertificateStored();
            //PostArubaOrderPayment();
            //PostOrderOffice365();
            //PutCustomer();
            //PostCustomer();
            //GetGdprContracts();
            //IsValidVatNumberVIES();

            //PostOrderCloudRechargeCreditAdmin();
            //PostSendNotificationEvent();
            //GetVatRateForCustomer();
            //PostCustomer();
            //GetCatalog();
            //PostOrderESecurity();
            //PostCustomer();
            //TestLogins();

            //GetDedicatedServerToActivateOperator();
            //PostOrderCloudRechargeCredit();
            //PostOrderCloudRechargeCreditCoupon();
            //GetCloudCoupon();
            //PostOrderCommercialContract();
            //UpdateCommercialContract();
            //GetServerDetails();
            //PecTest();
            //PostCustomer();
            //TestNewEmail();
            //PostSsoRequest();
            //PostSsoRequestSMS();
            //CheckNewMailBoxAvailability();
            //PostSsoRequestSMS();
            //CheckNewMailBoxAvailability();
            //PostNewMailBoxPassword();
            //PostNewLogin();
            //var pwd = "123aruba";
            //var pwdEnc = pwd.Encrypt("123456Ab.!");
            //var pwdDec = pwdEnc.Decrypt("123456Ab.!");

            //SecureString secureString = new SecureString(pwd);
            //pwdEnc = secureString.SecureData;

            //SecureString secureString2 = new SecureString();
            //secureString2.SecureData = pwdEnc;
            //pwdDec = secureString.GetClearTextValue();

            //SecureString secureString = new SecureString("123aruba");
            //var json = JsonSerializer.ObjectToString(secureString);
            //var obj = JsonSerializer.StringToObject<SecureString>(json);
            //var xx = obj.GetClearTextValue();


            //PostReset();
            //PostSetReverseDns();
            //TestArubaDnsDAL();
            //GetReverseDnsByIps();
            //GetCustomerReversDNS();
            //GetCustomerSummary();
            //GetCatalog();
            //GetDnsLookup();
            //PostSsoRequestPayment();
            //PostCustomer();
            //GetServerDetails();
            //GetServerDetailsHousing();
            //testInserimentoCitta();
            //PostOrderDedicatedServer();
            //PostOrderDedicatedServerRenew();
            //PostOrderDedicatedServer();
            //PostOrderDedicatedServerRenew();
            //PostOrderOffice365();
            //GetOffice365LicenseTypes();
            //GetOffice365Details();
            //PostOrderOffice365Renew();
            //PutOrderOffice365Renew();
            //GetServerDetails();
            //PostCustomDummy();
            //PostOrderOffice365();
            //PostOrderManagedServer();
            //GetOffice365Details();
            //GetOffice365LicenseTypes();
            //PostOrderOffice365RenewOnlyUpgrade();
            //GetCatalog();
            //ImportOffer();
            //Ping();

            //TestBadRequestInjection();

            //PostCustomDummy();

            //TestInvalidRequest();

            //GetCountries();

            //GetCustomers();

            //PostCustomer();




            //GetCustomer();

            //GetOrder();

            //GetOrders();

            //GetOrdersAruba();


            //PostOrderWebSol();

            //PutWebSolOrder();

            //GetDomains();

            //GetPayments();

            //GetPaymentDetails();

            //GetPECMailboxAvailability();

            //TestSendEvent();

            //PostSsoRequest();
            //PostSsoRequestWebMail();
            //PostSsoRequestInvoice();
            //PostSsoRequestCustomerCare();

            //PutCustomer();

            //GetContractDetails();

            //PostAuthorizeFromToken();

            //PostAuthorizeFromTokenString();

            //GetContracts();

            //GetCustomerByLogin();

            //////////////////
            //////////////////
            //////////////////
            //////////////////

            //GetCompanies();

            //PostCustomer();

            //TestMultiThread();
            //CallWebApiAuth();
            //CallWebApi();
            //CallWebApiGet();

            //GetCustomerById();


            //PostRegisterCustomer();

            //PostCustomer(); 

            //PutPasswordReset();

            //PostCustomerNewArch();

            //PostImportedCustomer();

            //PutPasswordReset();
            //PutWebSolOrder();
            //PutWebSolOrder();
            //PutCustomerNewArch();


            //PostCustomerEx();

            //PostCustomer_FormalValidation_KO();

            //GetCustomerByLogin();



            //PrivateWebApiPostNotificationEvent();


            //GetLegalContractsForOperations();
            //GetLegalContractsForProducts();
            //GetContractDetail();

            //PutWebSolOrder();

            //PostContractSignature();

            //GetContractsByFlow();
            //TestExternalTokenLogin();

            //PostCustomDummy();

            //TestBadRequests();

            //PostOrder();

            //PutReadNotification();

            //GetPaymentTypes();

            //GetCustomers();
            //GetCompanies();


            //PostAndPutPasswordReset();

            //PostAndPutPasswordReset();
            //GetProvisioningParametersByProduct();


            //UsernameRemindRequest();

            //PostPriceList();

            //PutPriceListElement();

            //GenericRequest();

            //GetServiceContractsAdmin();
            //GetServiceContractDetailAdmin();
            //GetDomainAvailability();
            //GetContractDetails();
            //GetLegalContractSignaturesAdmin();
            //PostCustomerBirthDataAdmin();

            //SendNotificationV2();
            // SendNotificationV2_2();
            //PostNotificationTemplate();
            //PutNotificationTemplate();
            //SendDraftTemplate();
            //UpdateReferentData();

            //GetServiceUserReferentHistory();

            //ProgramStopAndGo();

            //PostSimpleCustomer();

            //GetVoucherDiscounts();
        }

        #region VDSOpenStack web api
        static void VDSOpenStack_StartServer()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.VDSOpenStackStartServerParameter>("10769335@aruba.it", "Password1_", "Aruba", null, null, null);

            apiRequest.Body = new DTO.VDSOpenStackStartServerParameter { ServerId = 51309 };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiPost<DTO.VDSOpenStackStartServerParameter, ReadModel.VDSOpenStackStartServerResult>(apiRequest, "VDSOpenStack", "StartServer");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void VDSOpenStack_StopServer()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.VDSOpenStackStopServerParameter>("10769335@aruba.it", "Password1_", "Aruba", null, null, null);

            apiRequest.Body = new DTO.VDSOpenStackStopServerParameter { ServerId = 51284 };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiPost<DTO.VDSOpenStackStopServerParameter, ReadModel.VDSOpenStackStopServerResult>(apiRequest, "VDSOpenStack", "StopServer");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void VDSOpenStack_PowerOffServer()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.VDSOpenStackPowerOffServerParameter>("10769335@aruba.it", "Password1_", "Aruba", null, null, null);

            apiRequest.Body = new DTO.VDSOpenStackPowerOffServerParameter { ServerId = 51284 };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiPost<DTO.VDSOpenStackPowerOffServerParameter, ReadModel.VDSOpenStackPowerOffServerResult>(apiRequest, "VDSOpenStack", "PowerOffServer");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void VDSOpenStack_GetServerNetMetrics()
        {
            var apiRequest = LoginAndGetApiRequest("10769335@aruba.it", "Password1_", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiGet<ReadModel.VDSOpenStackGetServerNetMetricsResult>(apiRequest, "VDSOpenStack", "GetServerNetMetrics",
                    new QueryParameter("serverId", 51309),
                    //new QueryParameter("startDate", DateTime.Now.AddDays(-4)),
                    new QueryParameter("startDate", DateTime.Now.AddHours(-30)),
                    new QueryParameter("endDate", DateTime.Now.AddDays(-1))
                );

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void VDSOpenStack_GetServerRemoteAccessUrl()
        {
            var apiRequest = LoginAndGetApiRequest("10769335@aruba.it", "Password1_", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiGet<ReadModel.VDSOpenStackGetRemoteAccessUrlResult>(apiRequest, "VDSOpenStack", "GetRemoteAccessUrl",
                    new QueryParameter("serverId", 51284)
                );

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void VDSOpenStack_GetServerStatus()
        {
            var apiRequest = LoginAndGetApiRequest("10769335@aruba.it", "Password1_", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiGet<ReadModel.VDSOpenStackGetServerStatusResult>(apiRequest, "VDSOpenStack", "GetServerStatus",
                    new QueryParameter("serverId", 51284)
                );

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }
        #endregion VDSOpenStack web api

        #region Box Storage Classidra Callbacks
        static void BoxStorageClassidraCallbacks_FirstOrderFulfillment()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.BoxStorageCBCallbackFirstOrderFulfillment>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.VDSOpenStackStartServerParameter>("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null);

            #region prove datetime
            //var a = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
            //var b = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ");
            //var c = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss");
            //var d = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
            //var e = DateTime.Parse(a);
            //var f = DateTime.Parse(b);
            //var g = DateTime.Parse(c);
            //var h = DateTime.Parse(d);
            //var i = e.ToLocalTime();
            //var l = f.ToLocalTime();
            //var m = g.ToLocalTime();
            //var n = h.ToLocalTime();
            //var o = i.ToString("yyyy-MM-ddTHH:mm:ssZ");
            //var p = l.ToString("yyyy-MM-ddTHH:mm:ssZ");
            //var q = m.ToString("yyyy-MM-ddTHH:mm:ssZ");
            //var r = n.ToString("yyyy-MM-ddTHH:mm:ssZ");
            #endregion prove datetime

            var dateUtcNow = DateTime.UtcNow;
            var dateUtcUpToSeconds = new DateTime(dateUtcNow.Year, dateUtcNow.Month, dateUtcNow.Day, dateUtcNow.Hour, dateUtcNow.Minute, dateUtcNow.Second, DateTimeKind.Utc);

            apiRequest.Body = new DTO.BoxStorageCBCallbackFirstOrderFulfillment {
                Success = true,
                ErrorCode = "",
                ErrorMessage = "",
                RequestId = "",
                ServiceCode = "",
                ActivationDateUtc = dateUtcUpToSeconds,
                ExpirationDateUtc = dateUtcUpToSeconds.AddYears(1),
                //ActivationDateUtc = DateTime.Parse(DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")),
                //ExpirationDateUtc = DateTime.Parse(DateTime.UtcNow.AddYears(1).ToString("yyyy-MM-ddTHH:mm:ss.000Z")),
                ClassidraKey = "",
                SizeCode = "",
                SizeList = "[1,5,10,15]" //new List<int> { 1, 5, 10, 15 }
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiPost<DTO.BoxStorageCBCallbackFirstOrderFulfillment, bool>(apiRequest, "DedicatedServerBoxStorageClassidraCallbacks", "FirstOrderFulfillment");

            if (!result.Success) {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }
        #endregion Box Storage Classidra Callbacks

        #region CloudDcsFunctions

        static void CloudDcsPostSetCustomName()
        {
            var apiRequest = LoginAndGetApiRequest<CloudDcsSetCustomName>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2

            apiRequest.Body = new CloudDcsSetCustomName()
            {
                CustomName = "APIT",
                Id = 52586
            };
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<CloudDcsSetCustomName, bool>(apiRequest, "CloudDcsServers", "PostSetCustomName");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void CloudDcsGetAvailableModels(MyDatacenterModuleType serviceType)
        {
            string controller = "";
            switch (serviceType)
            {
                case MyDatacenterModuleType.Server:
                    controller = "CloudDcsServers";
                    break;

                case MyDatacenterModuleType.Firewall:
                    controller = "CloudDcsFirewalls";
                    break;

                case MyDatacenterModuleType.Switch:
                    controller = "CloudDcsSwitches";
                    break;

                default:
                    controller = "";
                    break;
            }

            if (string.IsNullOrEmpty(controller))
            {
                throw new Exception("Service not supported");
            }

            var apiRequest = LoginAndGetApiRequest<List<ReadModel.CloudDcsCatalogCategory>>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<ReadModel.CloudDcsCatalogCategory>>(apiRequest, controller, "GetAvailableModels");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
            else
            {
                var test = JsonConvert.SerializeObject(result.Body);
            }
        }


        static void GetCustomerStateByMultiOrderId()
        {
            var apiRequest = LoginAndGetApiRequest<ReadModel.MyDatacenterCustomerStateInfo>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null); //login Dario Fraschini 2
            string multiOrderID = "MO14939831";
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.MyDatacenterCustomerStateInfo>(apiRequest, "MyDatacenter", $"GetCustomerStateByMultiOrderId?multiOrderId={multiOrderID}");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
            else
            {
                var test = JsonConvert.SerializeObject(result.Body);
            }
        }

        static void CloudDcsGetReverseDns(MyDatacenterModuleType serviceType, int serviceID, string searchString = "")
        {
            string controller = "";
            switch (serviceType)
            {
                case MyDatacenterModuleType.Server:
                    controller = "CloudDcsServers";
                    break;

                case MyDatacenterModuleType.Firewall:
                    controller = "CloudDcsFirewalls";
                    break;

                default:
                    controller = "";
                    break;
            }

            if (string.IsNullOrEmpty(controller))
            {
                throw new Exception("Service not supported");
            }

            var apiRequest = LoginAndGetApiRequest<ReadModel.CloudDcsPaginatedList<ReadModel.CloudDcsReverseDns>>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.CloudDcsPaginatedList<ReadModel.CloudDcsReverseDns>>(apiRequest, controller, "GetReverseDNS", $"id={serviceID}&searchString={searchString}");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostSetAutoRenew() {
            // ServiceId = 376, ServiceType = CloudDcsServiceType.Firewall  }ARU-25542
            CloudDcsServicesSetAutoRenewParameter param = new CloudDcsServicesSetAutoRenewParameter()
            {
                DeviceId = 1912469,
                DeviceType = DeviceType.CreditCard,
                EnableAutoRenew = true,
                FrequencyDuration = 1,
                Services = new List<CloudDcsServiceRenew>() { new CloudDcsServiceRenew() { Id = 376, ServiceType = CloudDcsServiceType.Firewall } }
            };
            //ARU-25542 10850787@aruba.it
            var apiRequest = LoginAndGetApiRequest<CloudDcsServicesSetAutoRenewParameter>("10850787@aruba.it", "1234Aruba!", "Aruba", null, null, null); //login test CMP
            apiRequest.Body = param;

            var apiCaller = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices);
            var result = apiCaller.CallWebApiPost<CloudDcsServicesSetAutoRenewParameter, bool>(apiRequest, "CloudDcsServices", "PostSetAutoRenew");


        }


        static void CloudDcsPostGetLookupList()
        {
            // ServiceId = 376, ServiceType = CloudDcsServiceType.Firewall  }
            List<DTO.CloudDcsServiceIdentifier> param = new List<DTO.CloudDcsServiceIdentifier>() { new DTO.CloudDcsServiceIdentifier() { Id = 376, ServiceType = CloudDcsServiceType.Firewall } };
            var apiRequest = LoginAndGetApiRequest<List<DTO.CloudDcsServiceIdentifier>>("10850787@aruba.it", "1234Aruba!", "Aruba", null, null, null); //login test CMP
            apiRequest.Body = param;

            var apiCaller = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices);
            var result = apiCaller.CallWebApiPost<List<DTO.CloudDcsServiceIdentifier>, List<CloudDcsServiceInfo>>(apiRequest, "CloudDcsServices", "PostGetLookupList");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void CloudDcsGetLookupList()
        {
            // ServiceId = 376, ServiceType = CloudDcsServiceType.Firewall  }
            List<DTO.CloudDcsServiceIdentifier> param = new List<DTO.CloudDcsServiceIdentifier>() { new DTO.CloudDcsServiceIdentifier() { Id = 376, ServiceType = CloudDcsServiceType.Firewall } };
            var apiRequest = LoginAndGetApiRequest<List<DTO.CloudDcsServiceIdentifier>>("10850787@aruba.it", "1234Aruba!", "Aruba", null, null, null); //login test CMP

            var apiCaller = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices);
            var result = apiCaller.CallWebApiGet<List<CloudDcsServiceInfo>>(apiRequest, "CloudDcsServices", "GetLookupList");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void CloudDcsMigrateAccounts()
        {
            CloudDcsMigrationParameter migrationParams = new CloudDcsMigrationParameter()
            {
                IsAsync = false,
                 Logins = new List<string>() { "10853472@aruba.it" }
            };

            // var apiRequest = LoginAndGetApiRequest<ReadModel.CloudDcsPaginatedList<ReadModel.CloudDcsReverseDns>>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2
            var apiRequest = LoginAndGetApiRequest<CloudDcsMigrationParameter>("10850787@aruba.it", "1234Aruba!", "Aruba", null, null, null); //login test CMP
            apiRequest.Body = migrationParams;

            var apiCaller = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices);

            var result = apiCaller.CallWebApiPost<CloudDcsMigrationParameter, ReadModel.CloudDcsMigrationResult>(apiRequest, "CloudDcsMigration", "MigrateAccounts");

        }

        static void CloudDcsSetReverseDns()
        {
            CloudDcsSetReverseDns reverseDns = new CloudDcsSetReverseDns()
            {
                CustomName = "Sandro",
                Hosts = new List<string>() { "nome.com" },
                IPAddressID = 11202
            };

            // var apiRequest = LoginAndGetApiRequest<ReadModel.CloudDcsPaginatedList<ReadModel.CloudDcsReverseDns>>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2
            var apiRequest = LoginAndGetApiRequest<CloudDcsSetReverseDns>("10851083@aruba.it", "1234Aruba!", "Aruba", null, null, null); //login test CMP
            apiRequest.Body = reverseDns;

            var apiCaller = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices);

            var result = apiCaller.CallWebApiPost<CloudDcsSetReverseDns, bool>(apiRequest, "CloudDcsServers", "PostReverseDNS");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void CloudDcsPostReboot()
        {
            var apiRequest = LoginAndGetApiRequest<CloudDcsServerPostReboot>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2

            apiRequest.Body = new CloudDcsServerPostReboot()
            {
                Id = 52586,
                CheckOnly = false
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<CloudDcsServerPostReboot, bool>(apiRequest, "CloudDcsServers", "PostReboot");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void CloudDcsDeletePleskLicense()
        {
            var apiRequest = LoginAndGetApiRequest<CloudDcsDeletePleskLicense>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2

            apiRequest.Body = new CloudDcsDeletePleskLicense()
            {
                Id = 52614,
                LicenseCode = "A01R00-7GPY12-F45Y26-MN6J61-JNG56"
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<CloudDcsDeletePleskLicense, bool>(apiRequest, "CloudDcsServers", "PostDeletePleskLicense");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        #endregion

        static void PostMigrateAccount()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CloudDcsMigrationParameter>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null);

            apiRequest.Body = new DTO.CloudDcsMigrationParameter()
            {
                //Logins = new List<string>() { "10764102@aruba.it","10768104@aruba.it","10768117@aruba.it","10768118@aruba.it",
                //                                "10769323@aruba.it","10770207@aruba.it","10770503@aruba.it","10770965@aruba.it",
                //                                "10772000@aruba.it","10772727@aruba.it","10773045@aruba.it","10773527@aruba.it",
                //                                "10773661@aruba.it","10773708@aruba.it","10773711@aruba.it","10773714@aruba.it",
                //                                "10773789@aruba.it","10777755@aruba.it","10777948@aruba.it","10778114@aruba.it",
                //                                "10779544@aruba.it","10850740@aruba.it","10851083@aruba.it","10851315@aruba.it",
                //                                "10852259@aruba.it","10852551@aruba.it","10852567@aruba.it","10852635@aruba.it",
                //                                "10852682@aruba.it","10852745@aruba.it","10852887@aruba.it","10852991@aruba.it",
                //                                "10853033@aruba.it","2229373@aruba.it" }, //CloudBackup + VDS: 10852887@aruba.it //"10853033@aruba.it"
                Logins = new List<string>() { "10853639@aruba.it" },
                IsAsync = false
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallWebApiPost<DTO.CloudDcsMigrationParameter, bool>(apiRequest, "CloudDcsMigration", "MigrateAccounts");

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void GetCustomerHasModules(ReadModel.Enums.MyDatacenterModuleType moduleType)
        {
            var apiRequest = LoginAndGetApiRequest<bool>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<bool>(apiRequest, "MyDatacenter", "GetCustomerHasModules", $"moduleType={moduleType}");
            
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void TrySecurityCheck()
        {
            var lib = new Aruba.Interfaces.ReadModel.TECHNO_SERV_ReadModelInterface(null);
            List<ReadModel.MyDatacenterModuleIdentifier> moduleList = new List<ReadModel.MyDatacenterModuleIdentifier>();

            moduleList.Add(new ReadModel.MyDatacenterModuleIdentifier(51992, ReadModel.Enums.MyDatacenterModuleType.Server));
            moduleList.Add(new ReadModel.MyDatacenterModuleIdentifier(214, ReadModel.Enums.MyDatacenterModuleType.Switch));
            moduleList.Add(new ReadModel.MyDatacenterModuleIdentifier(110, ReadModel.Enums.MyDatacenterModuleType.Firewall));
            moduleList.Add(new ReadModel.MyDatacenterModuleIdentifier(176, ReadModel.Enums.MyDatacenterModuleType.CloudBackup));
            moduleList.Add(new ReadModel.MyDatacenterModuleIdentifier(10, ReadModel.Enums.MyDatacenterModuleType.Project));

            var result = lib.CheckMyDatacenterServicesOwner(moduleList, 10052675);
        }

        static void GetHash()
        {
            var sha256 = HashProvider.GenerateSHA256Hash(File.ReadAllBytes(@"c:\tmp\docfly\4bc2bf0a-a712-4b3c-9170-34c21d3cc76b.jpg"));
        }

        static void GetCustomerContractConsensus()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("9221312@aruba.it", "YMu70d4t8Q", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.CustArea)
                .CallWebApiGet<List<ReadModel.CustomerAreaContractConsensus>>(apiRequest, "CustomerContracts", "GetCustomerContractConsensus",
                    string.Format("languageIsoCode={0}", "en-GB"));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostFormContact()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.PostFormContactRequest>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null);

            apiRequest.Body = new DTO.PostFormContactRequest()
            {
                FormContact = new DTO.FormContact()
                {
                    FirstName = "Manuele",
                    LastName = "Pagliarani",
                    Email = "m.pagliarani@fastcode.it",
                    ExtraData = "123456789",
                    FormTypeCode = "FIBERFRM",
                    IPAddress = "127.0.0.1"
                },
                GdprParameters = new DTO.GdprParameters()
                {
                    GdprContractsRequestParameters = new DTO.GdprContractsRequestParameters()
                    {
                        CountryCode = "it",
                        LanguageIsoCode = "it-IT",
                        ServiceCode = "FIBERFRM"                        
                    },
                    GdprContractSignatures = new List<DTO.GdprContractSignature>()
                    {
                        new DTO.GdprContractSignature()
                        {
                            ChannelType = GdprContractsConsensusChannelType.All,
                            ContractId = 377,
                            ContractTypeCode = "T",
                            IsSigned = true
                        }
                    }
                }
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallEncodedWebApiPost<DTO.PostFormContactRequest, bool>(apiRequest, "FormContacts", "PostFormContact");

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostSetCustomerContractConsensus()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.SetCustomerAreaGDPRContractsConsensusRequest>("9221312@aruba.it", "YMu70d4t8Q", "Aruba", null, null, null);

            apiRequest.Body = new DTO.SetCustomerAreaGDPRContractsConsensusRequest()
            {
                IPAddress = "127.0.0.1",
                Details = new List<DTO.SetCustomerAreaGDPRContractsConsensusRequestDetail>()
                {
                    new DTO.SetCustomerAreaGDPRContractsConsensusRequestDetail()
                    {
                        ChannelType = GdprContractsConsensusChannelType.All,
                        Consensus = true,
                        ContractId = 18,
                        ServiceCode = "PEC"
                    }
                }
            };            

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.CustArea)
                .CallEncodedWebApiPost<DTO.SetCustomerAreaGDPRContractsConsensusRequest, bool>(apiRequest, "CustomerContracts", "PostSetCustomerContractConsensus");

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetAddressNumberAvailability()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            var addressNumberId = 380100019663453;
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity)
                .CallWebApiGet<ReadModel.GetAddressNumberAvailabilityResult>(apiRequest, "Connectivity", "GetAddressNumberAvailability",
                    string.Format("addressNumberId={0}", addressNumberId));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void ImportConnectivityAddresses_ADSL()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.ImportConnectivityAddressesRequest>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null);
            apiRequest.Body = new DTO.ImportConnectivityAddressesRequest()
            {
                ConnectivityType = ConnectivityType.ADSL,
                MaxCuncurrency = 5
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity).CallWebApiPost<DTO.ImportConnectivityAddressesRequest, ReadModel.ImportConnectivityAddressesResult>(apiRequest, "Connectivity", "ImportConnectivityAddresses");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void SetConnectivityAutoRenew_Fiber()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.SetConnectivityAutoRenewParameter>("9222619@aruba.it", "123aruba", "Aruba", null, null, null);
            apiRequest.Body = new DTO.SetConnectivityAutoRenewParameter()
            {
                ConnectivityType = ConnectivityType.ADSL,
                EnableAutoRenew = true,
                ServiceId = 44660,
                DeviceId = 606953,
                DeviceType = DeviceType.PayPal,
                Frequency = 12
            };
            
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity).CallWebApiPost<DTO.SetConnectivityAutoRenewParameter, ReadModel.SetConnectivityAutoRenewResult>(apiRequest, "AutoRenew", "SetConnectivityAutoRenew");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostOrderConnectivity_Fiber()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("9222568@aruba.it", "M5G02YSGdU", "Aruba", null, null, null);                        
            var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":{\"SubjectLegalTypeID\":1,\"Email\":\"matteo.fioriti@staff.aruba.it\",\"SecondaryEmail\":null,\"Gender\":null,\"FirstName\":null,\"LastName\":\"Luttogu\",\"BusinessName\":null,\"StreetAddress\":\"aaaaa\",\"StreetNumber\":\"123\",\"ZipCode\":null,\"CityCode\":null,\"City\":\"Berlingo\",\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"3312312\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"312312312\"},\"FaxNumber\":null,\"BirthDate\":\"0001-01-01T00:00:00\",\"FiscalCode\":\"LTTDLL49L55E934C\",\"VatNumber1\":\"\",\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":null,\"IdentificationDocumentValidFromDate\":null,\"IdentificationDocumentValidToDate\":null,\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":0,\"IdentificationDocumentNumber\":null,\"BirthCity\":null,\"BirthCityCode\":null,\"BirthProvince\":null,\"BirthProvinceCode\":null,\"BirthCountryCode\":null,\"IdentityType\":0,\"Notes\":null,\"Skype\":null,\"Facebook\":null,\"Twitter\":null,\"DataExtension\":null},\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"9426025\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"FIBER_BASE\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationLocationCodeId\",\"ParameterValue\":\"09_050_050026_8000066173_10\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationLineAddressNumberSecondary\",\"ParameterValue\":\"123\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationTimeSlotAppointment\",\"ParameterValue\":\"3\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"MigrationCode\",\"ParameterValue\":\"dsad34\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationLineDay\",\"ParameterValue\":\"5/6/2019\"}],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":true,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":null}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity).CallWebApiPost<DTO.CustomerOrder, ReadModel.ConnectivityOrderResult>(apiRequest, "Order", "PostOrderConnectivity");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostOrderConnectivity_ADSL()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("24884@aruba.it", "123aruba", "Aruba", null, null, null);
            var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":{\"SubjectLegalTypeID\":1,\"Email\":\"teststaging@staff.aruba.it\",\"SecondaryEmail\":null,\"Gender\":null,\"FirstName\":\"ilaria\",\"LastName\":\"borgnoli\",\"BusinessName\":null,\"StreetAddress\":\"via dell'argine dell'argine\",\"StreetNumber\":\"4444\",\"ZipCode\":null,\"CityCode\":null,\"City\":\"Anghiari\",\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"3331234567\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"3331234567\"},\"FaxNumber\":null,\"BirthDate\":\"0001-01-01T00:00:00\",\"FiscalCode\":\"BRGLRI84M65A851N\",\"VatNumber1\":null,\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":null,\"IdentificationDocumentValidFromDate\":null,\"IdentificationDocumentValidToDate\":null,\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":0,\"IdentificationDocumentNumber\":null,\"BirthCity\":null,\"BirthCityCode\":null,\"BirthProvince\":null,\"BirthProvinceCode\":null,\"BirthCountryCode\":null,\"IdentityType\":0,\"Notes\":null,\"Skype\":null,\"Facebook\":null,\"Twitter\":null,\"DataExtension\":null},\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":{\"SubjectLegalTypeID\":1,\"Email\":\"teststaging@staff.aruba.it\",\"SecondaryEmail\":null,\"Gender\":null,\"FirstName\":\"ilaria\",\"LastName\":\"borgnoli\",\"BusinessName\":null,\"StreetAddress\":\"via dell'argine dell'argine\",\"StreetNumber\":\"4444\",\"ZipCode\":null,\"CityCode\":null,\"City\":\"Anghiari\",\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"3331234567\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"3331234567\"},\"FaxNumber\":null,\"BirthDate\":\"0001-01-01T00:00:00\",\"FiscalCode\":\"BRGLRI84M65A851N\",\"VatNumber1\":null,\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":null,\"IdentificationDocumentValidFromDate\":null,\"IdentificationDocumentValidToDate\":null,\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":0,\"IdentificationDocumentNumber\":null,\"BirthCity\":null,\"BirthCityCode\":null,\"BirthProvince\":null,\"BirthProvinceCode\":null,\"BirthCountryCode\":null,\"IdentityType\":0,\"Notes\":null,\"Skype\":null,\"Facebook\":null,\"Twitter\":null,\"DataExtension\":null},\"Order\":{\"CustomerCode\":\"1020984\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"ADSL_F1_8\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationBuildingId\",\"ParameterValue\":\"50_26_1198_2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationTimeSlotAppointment\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationLineDay\",\"ParameterValue\":\"27/5/2019\"}],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":true,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":null}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity).CallWebApiPost<DTO.CustomerOrder, ReadModel.ConnectivityOrderResult>(apiRequest, "Order", "PostOrderConnectivity");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostOrderRenewConnectivity_ADSL()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("9222693@aruba.it", "r7DGeo2T70", "Aruba", null, null, null);
            var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"9426143\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"ADSL_F1_8\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationBuildingId\",\"ParameterValue\":\"50_26_1198_2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationTimeSlotAppointment\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationLineDay\",\"ParameterValue\":\"27/5/2019\"}],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":true,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":null}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity).CallWebApiPost<DTO.CustomerOrder, ReadModel.ConnectivityOrderResult>(apiRequest, "Order", "PostOrderConnectivity?serviceId=44683");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostOrderUpgradeRenewConnectivity_ADSL()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("9222693@aruba.it", "r7DGeo2T70", "Aruba", null, null, null);
            var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"9426143\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"ADSL_F1_16\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationBuildingId\",\"ParameterValue\":\"50_26_1198_2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationTimeSlotAppointment\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"ActivationLineDay\",\"ParameterValue\":\"27/5/2019\"}],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":true,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":null}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity).CallWebApiPost<DTO.CustomerOrder, ReadModel.ConnectivityOrderResult>(apiRequest, "Order", "PostOrderConnectivity?serviceId=44683");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetConnectivityServiceDetail_ADSL()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("9221312@aruba.it", "YMu70d4t8Q", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity)
                .CallWebApiGet<ReadModel.ConnectivityService>(apiRequest, "Connectivity", "GetConnectivityServiceDetail",
                    string.Format("connectivityType={0}", ConnectivityType.ADSL),
                    string.Format("serviceId={0}", 44678));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostChangePassword()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.ChangePasswordRequest>("10766036@aruba.it", "test12345", "Aruba", null, null, null);

            apiRequest.Body = new DTO.ChangePasswordRequest() { NewPassword = new SecureString() };
            apiRequest.Body.NewPassword.SetClearTextValue("test12345");

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallEncodedWebApiPost<DTO.ChangePasswordRequest, ReadModel.ChangePasswordResponse>(apiRequest, "Authentication", "PostChangePassword");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void SetCreditThresholdReached()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CloudCreditNotificationRequest>(GetUserAuthData("admin-cart@aruba.it", "aruba123", "ARUBA", null, null, null));
            apiRequest.Body = new DTO.CloudCreditNotificationRequest
            {
                CreditNotificationType = "", // was 0
                EventDateTime = DateTime.Now,
                EventGuid = Guid.NewGuid().ToString(),
                ThresholdCredit = 1000,
                Username = "ARU-124112"
            };
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud).CallWebApiPost<DTO.CloudCreditNotificationRequest, ReadModel.CloudCreditNotificationResponse>(apiRequest, "CloudComputing", "SetCreditThresholdReached");

            if (!apiResponse.Success)
            {
                throw new Exception("Error while call web api");
            }
        }

        static void CreateHostedCheckout()
        {
            var apiRequest = LoginAndGetApiRequest<ReadModel.GetPaymentTypeRedirectUrlResult>(GetUserAuthData("24884@aruba.it", "123aruba", "ARUBA", null, null, null));
            
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.GetPaymentTypeRedirectUrlResult>(apiRequest, "Payment", "CreateHostedCheckout?paymentTypeCode=PAYPAL&orderCode=73330224&register=True&use3DSecure=False&callbackUrl=https://cart.aruba.it/PaymentCallback/ProcessPayment?l=it-IT&w=1157c76b-0179-4ddd-97b7-b980e31a2160&a=OneCart.DedicatedServer&p=PayPal&o=73330224&language=it-IT&cancelUrl=https://cart.aruba.it/PaymentCallback/PaymentCanceled?l=it-IT&w=1157c76b-0179-4ddd-97b7-b980e31a2160&a=OneCart.DedicatedServer&p=PayPal&o=73330224&customInfo=CbaAddCard=yes|ServiceTypeNames=ServerDedicati|EnableDcServiceAutoRenew=true|DcServiceId=43811|DcServiceType=1|FrequencyAutoRenewDuration=1");

            if (!apiResponse.Success)
            {
                throw new Exception("Error while call web api");
            }
        }

        static void SetDcServiceAutoRenew()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.SetDcServiceAutoRenewParameter>(GetUserAuthData("24884@aruba.it", "123aruba", "ARUBA", null, null, null));
            apiRequest.Body = new DTO.SetDcServiceAutoRenewParameter
            {
                ServiceId = 43648,
                ServiceType = DcServiceType.DedicatedServer,
                DeviceId = 3868030,
                DeviceType = DeviceType.CreditCard,
                EnableAutoRenew = true,
                FrequencyDuration = 6
            };
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.SetDcServiceAutoRenewParameter, ReadModel.SetDcServiceAutoRenewResult>(apiRequest, "AutoRenew", "SetDcServiceAutoRenew");
            
            if (!apiResponse.Success)
            {
                throw new Exception("Error while call web api");
            }
        }
                
        static void GetCustomerInvoiceIdentity()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("9221312@aruba.it", "YMu70d4t8Q", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallWebApiGet<ReadModel.CustomerInvoiceIdentity>(apiRequest, "Invoice", "GetCustomerInvoiceIdentity",
                    string.Format("serviceType={0}", InvoiceServiceType.CloudComputing),
                    string.Format("serviceId={0}", 206756));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetFraudRiskAssessment()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("24884@aruba.it", "123aruba", "Aruba", null, null, null));
            
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallWebApiGet<bool>(apiRequest, "Payment", "GetFraudRiskAssessment",
                    string.Format("OrderId={0}", 73324474),
                    string.Format("OrderAmount={0}", 1.22),
                    string.Format("ProductTypeId={0}", 3),
                    string.Format("OrderType={0}", 1));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void TestLogin()
        {
            var apiRequest = LoginAndGetApiRequest<ReadModel.Contract>("24884@ARUBA.it", "123aruba", "ARUBA", null, null, null);

        }

        static void GetPrecompiledPaymentSlipForOrder()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("1510392@aruba.it", "123aruba", "Aruba", null, null, null));

            var orderId = "73340155";
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallWebApiGet<byte[]>(apiRequest, "Payment", "GetPrecompiledPaymentSlipForOrder",
                    string.Format("orderId={0}", orderId));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostDevicePayment()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.DevicePayment>(GetUserAuthData("24884@aruba.it", "123aruba", "ARUBA", null, null, null));
            var json = "{\"OrderId\":\"MO14941186\",\"DeviceID\":1910469,\"ServiceType\":36,\"DeviceType\":1,\"CustomInfo\":[],\"RiskAssessmentOperationId\":null,\"ReturnURL\":\"https://cart.aruba.it/PaymentCallback/ProcessPayment?l=it-IT&w=8a89ae37-6924-4855-a986-85be4450b91d&ar=OneCart.MyDatacenter&p=SellaCreditCard&o=MO14941186&f=\",\"PARes\":null,\"ReferenceTransaction\":null}";
                apiRequest.Body = JsonConvert.DeserializeObject<DTO.DevicePayment>(json);
            //apiRequest.Body = new DTO.DevicePayment
            //{
            //    DeviceID = 1905104,
            //    OrderId = "53804801",
            //    DeviceType = DeviceType.CreditCard,
            //    ServiceType = ServiceType.CloudComputing,                
            //};
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.DevicePayment, ReadModel.DevicePaymentResult>(apiRequest, "Payment", "PostDevicePayment");

            /*apiRequest.Body = new DTO.SetCloudAutoRechargeParameter
            {
                CloudComputingId = 1564,
                CreditThreshold = 0,
                CreditToRecharge = 0,
                DeviceId = 1905061,
                DeviceType = DeviceType.CreditCard,
                EnableAutoRecharge = false
            };
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud).CallWebApiPost<DTO.SetCloudAutoRechargeParameter, ReadModel.SetCloudAutoRechargeResult>(apiRequest, "AutoRecharge", "SetCloudAutoRecharge");
            */

            if (!apiResponse.Success)
            {
                throw new Exception("Error while call web api");
            }
        }

        static void PostCloudSafeDebit()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CloudSafeDebitRequest>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "ARUBA", null, null, null));
            apiRequest.Body = new DTO.CloudSafeDebitRequest
            {
                UserID = 20614,
                IsRefund = 0,
                Amount = new decimal(10),
                Notes = "Unit test try (forced debit (IsRefund=1): trying to debit 50 euro)"
            };
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud).CallWebApiPost<DTO.CloudSafeDebitRequest, ReadModel.CloudSafeDebitResult>(apiRequest, "CloudComputing", "CloudSafeDebit");

            /*apiRequest.Body = new DTO.SetCloudAutoRechargeParameter
            {
                CloudComputingId = 1564,
                CreditThreshold = 0,
                CreditToRecharge = 0,
                DeviceId = 1905061,
                DeviceType = DeviceType.CreditCard,
                EnableAutoRecharge = false
            };
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud).CallWebApiPost<DTO.SetCloudAutoRechargeParameter, ReadModel.SetCloudAutoRechargeResult>(apiRequest, "AutoRecharge", "SetCloudAutoRecharge");
            */

            if (!apiResponse.Success)
            {
                throw new Exception("Error while call web api");
            }
        }

        static void GetTransactionInfo()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            var paymentTransactionID = "72ca2fcf-c4e1-4fcd-9f82-e5e29c1d8025";
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallWebApiGet<ReadModel.GetTransactionInfoResult>(apiRequest, "Payment", "GetTransactionInfo",
                    string.Format("paymentTransactionID={0}", paymentTransactionID));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void SetCloudAutoRecharge()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.SetCloudAutoRechargeParameter>(GetUserAuthData("24884@aruba.it", "123aruba", "ARUBA", null, null, null));
            apiRequest.Body = new DTO.SetCloudAutoRechargeParameter
            {
                CloudComputingId = 1564,
                CreditThreshold = 7,
                CreditToRecharge = 10,
                DeviceId = 1905061,
                DeviceType = DeviceType.CreditCard,
                EnableAutoRecharge = true
            };
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud).CallWebApiPost<DTO.SetCloudAutoRechargeParameter, ReadModel.SetCloudAutoRechargeResult>(apiRequest, "AutoRecharge", "SetCloudAutoRecharge");

            /*apiRequest.Body = new DTO.SetCloudAutoRechargeParameter
            {
                CloudComputingId = 1564,
                CreditThreshold = 0,
                CreditToRecharge = 0,
                DeviceId = 1905061,
                DeviceType = DeviceType.CreditCard,
                EnableAutoRecharge = false
            };
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud).CallWebApiPost<DTO.SetCloudAutoRechargeParameter, ReadModel.SetCloudAutoRechargeResult>(apiRequest, "AutoRecharge", "SetCloudAutoRecharge");
            */

            if (!apiResponse.Success)
            {
                throw new Exception("Error while call web api");
            }
        }

        static void MakeCloudAutoRecharge()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.MakeCloudAutoRechargeParameter>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "ARUBA", null, null, null));
            apiRequest.Body = new DTO.MakeCloudAutoRechargeParameter
            {
                CloudComputingId = 1564,
                SendMail = false,
                //OrderId = 53802611
            };
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud).CallWebApiPost<DTO.MakeCloudAutoRechargeParameter, ReadModel.MakeCloudAutoRechargeResult>(apiRequest, "AutoRecharge", "MakeCloudAutoRecharge");

            if (!apiResponse.Success)
            {
                throw new Exception("Error while call web api");
            }
        }

        static void WFCloudCreditNotification()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CloudCreditNotificationRequest>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "ARUBA", null, null, null));

            apiRequest.Body = new DTO.CloudCreditNotificationRequest
            {
                EventDateTime = DateTime.Now,
                EventGuid = Guid.NewGuid().ToString(),
                ThresholdCredit = 1,
                Username = "ARU-2513"
            };

            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud).CallWebApiPost<DTO.CloudCreditNotificationRequest, ReadModel.CloudCreditNotificationResponse>(apiRequest, "CloudComputing", "SetCreditExhausted");

            if (!apiResponse.Success)
            {
                throw new Exception("Error while call web api");
            }
        }

        static void GetCreditCards()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("7422084@aruba.it", "O3P65v3df2", "Aruba", null, null, null));
            //
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallEncodedWebApiGet<List<ReadModel.CustomerPaymentDevice>>(apiRequest, "Payment", "GetCustomerDevices");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }




        static void GetAllowedPaymentTypes()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("24884@aruba.it", "123aruba", "Aruba", null, null, null));
            //
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallEncodedWebApiGet<List<ReadModel.CustomerPaymentDevice>>(apiRequest, "Payment", "GetAllowedPaymentTypes?countryCode=IR&currency=EURO&paymentProvider=INGENICO&tokenize=False");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        private static void UpdateCommercialContract()
        {

            var apiRequest = LoginAndGetApiRequest<DTO.CommercialContractUpdate>("op-admin@aruba.it", "123aruba", "Aruba", null, null, null);

            var json = "{\"ForceNewVersion\":false,\"ContractId\":55,\"ContractVersionId\":2,\"CompanyId\":1,\"BrandId\":2,\"LoginId\":2810423,\"ContractCode\":\"A5_MP\",\"IsDraft\":false,\"IsDummy\":false,\"ContractDate\":\"2016-03-21T00:00:00\",\"ContractDurationMonth\":2,\"IsAutoRenew\":false,\"RenewDurationMonth\":null,\"PaymentTermId\":2,\"BillingTypeId\":7,\"Note\":\"\",\"SendMailToCustomer\":true,\"ContractServices\":[{\"ServiceId\":254,\"ServiceArticleId\":3094,\"Description\":\"Basic 2.3\",\"PriceOneTime\":null,\"PriceMonthly\":5.0,\"Note\":null,\"Quantity\":1,\"HasPricesInItemsDetail\":false,\"ServiceType\":1,\"Items\":[{\"ServiceItemId\":1720,\"ArticleId\":2583,\"Description\":\"100 Mb/s flat\",\"Quantity\":1,\"ProductCode\":null,\"IsBaseConfig\":false,\"IsBundle\":true,\"IsMasterServiceArticle\":false,\"IsDiscountArticle\":false,\"PriceOneTime\":null,\"PriceMonthly\":null},{\"ServiceItemId\":1721,\"ArticleId\":3093,\"Description\":\"Basic 2.3 - Hardware\",\"Quantity\":1,\"ProductCode\":null,\"IsBaseConfig\":false,\"IsBundle\":true,\"IsMasterServiceArticle\":true,\"IsDiscountArticle\":false,\"PriceOneTime\":null,\"PriceMonthly\":5.0},{\"ServiceItemId\":1722,\"ArticleId\":null,\"Description\":\"Assemblato\",\"Quantity\":1,\"ProductCode\":\"assemblato_15A\",\"IsBaseConfig\":true,\"IsBundle\":false,\"IsMasterServiceArticle\":false,\"IsDiscountArticle\":false,\"PriceOneTime\":null,\"PriceMonthly\":null},{\"ServiceItemId\":1723,\"ArticleId\":null,\"Description\":\"1 Alimentatore\",\"Quantity\":1,\"ProductCode\":\"POWNV1_15A\",\"IsBaseConfig\":true,\"IsBundle\":false,\"IsMasterServiceArticle\":false,\"IsDiscountArticle\":false,\"PriceOneTime\":null,\"PriceMonthly\":null},{\"ServiceItemId\":1724,\"ArticleId\":null,\"Description\":\"Hard Disk 1 TB SATA 7.2k rpm\",\"Quantity\":1,\"ProductCode\":\"DINV2_15B\",\"IsBaseConfig\":true,\"IsBundle\":false,\"IsMasterServiceArticle\":false,\"IsDiscountArticle\":false,\"PriceOneTime\":null,\"PriceMonthly\":null},{\"ServiceItemId\":1725,\"ArticleId\":null,\"Description\":\"Intel Quad Core\",\"Quantity\":1,\"ProductCode\":\"CPNV12_15B\",\"IsBaseConfig\":true,\"IsBundle\":false,\"IsMasterServiceArticle\":false,\"IsDiscountArticle\":false,\"PriceOneTime\":null,\"PriceMonthly\":null},{\"ServiceItemId\":1726,\"ArticleId\":null,\"Description\":\"8GB RAM\",\"Quantity\":1,\"ProductCode\":\"RAMNV5_15B\",\"IsBaseConfig\":true,\"IsBundle\":false,\"IsMasterServiceArticle\":false,\"IsDiscountArticle\":false,\"PriceOneTime\":null,\"PriceMonthly\":null},{\"ServiceItemId\":1728,\"ArticleId\":272,\"Description\":\"Linux CentOS 32bit\",\"Quantity\":1,\"ProductCode\":null,\"IsBaseConfig\":false,\"IsBundle\":false,\"IsMasterServiceArticle\":false,\"IsDiscountArticle\":false,\"PriceOneTime\":null,\"PriceMonthly\":null}]}],\"Attachments\":[]}";
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator).CallWebApiPut<DTO.CommercialContractUpdate, ReadModel.CommercialContract>(apiRequest, "CommercialContract", "PutCommercialContract", "");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void PecTest()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-infrastructure@aruba.it", "123456Ab", "Aruba", null, null, null));

            string[] param = { "idCustomer=6479869" };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<List<ReadModel.SubConservationServiceData>>(apiRequest, "SubConservation", "GetPecCustomerOrder", param);

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetDedicatedServerInfoOperator()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("op-admin@aruba.it", "123aruba", "Aruba", null, null, null));
            //
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator)
                .CallEncodedWebApiGet<List<Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo.DedicatedServerInfo>>(apiRequest, "OperatorServiceInfo", "GetDedicatedServerInfo",
                    new QueryParameter("orderId", "87744148"),
                    new QueryParameter("serverName", ""),
                    new QueryParameter("serverIp", ""));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }
        

        static void PostOrderCommercialContract()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CommercialContractToProcess>("op-admin@aruba.it", "123aruba", "Aruba", null, null, null);

            var json = "{\"ContractCode\":\"offcommprovatq7457_5\",\"VersionId\":2,\"SavingType\":4}";
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator).CallWebApiPost<DTO.CommercialContractToProcess, ReadModel.CommercialContractOrdersResult>(apiRequest, "CommercialContract", "PostGenerateCommercialContractOrders", null);

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetDedicatedServerToActivateOperator()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("op-admin@aruba.it", "123aruba", "Aruba", null, null, null));
            //
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator)
                .CallEncodedWebApiGet<List<Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo.DedicatedServerToActivate>>(apiRequest, "OperatorServiceInfo", "GetDedicatedServerToActivate");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void CheckNewMailBoxAvailability()
        {
            var apiRequest = LoginAndGetApiRequest<string>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallEncodedWebApiGet<bool>(apiRequest, "Customer", "CheckNewMailBoxAvailability",
                new QueryParameter("mailboxName", "nlucchi@aruba.it"));

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostNewLogin()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CreateLogin>("5219757@aruba.it", "123aruba", "Aruba", null, null, null);

            apiRequest.Body = new Aruba.Business.DTO.CreateLogin() { Password = new SecureString("123aruba"), GeneratePassword = false };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.CreateLogin, string>(apiRequest, "Customer", "PostNewLogin");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

            //"Customer", "PostNewLogin"
        }

        static void PostNewMailBoxPassword()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.MailBoxNewPasswordRequest>("5219757@aruba.it", "123aruba", "Aruba", null, null, null);

            apiRequest.Body = new Aruba.Business.DTO.MailBoxNewPasswordRequest()
            {
                NewPassword = new SecureString("123aruba"),
                MailBoxName = "claudio.gremoli@aruba.it",
                SessionId = "3945748345"
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.MailBoxNewPasswordRequest, string>(apiRequest, "Customer", "PostNewMailBoxPassword");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

            //"Customer", "PostNewLogin"
        }

        static void PostReset()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.SpidCreateIdentity>("5219757@aruba.it", "123aruba", "Aruba", null, null, null);
            var apiRequest = LoginAndGetApiRequest<bool>("5220160@aruba.it", "u1m4wdxn7a", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DNS)
                .CallEncodedWebApiPost<bool, bool?>(apiRequest, "ReverseDNS", "PostReset",
                    new QueryParameter("addresses", "192.168.0.1,192.168.0.2,192.168.0.3"));

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostSetReverseDns()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.SpidCreateIdentity>("5219757@aruba.it", "123aruba", "Aruba", null, null, null);
            var apiRequest = LoginAndGetApiRequest<bool>("5220160@aruba.it", "u1m4wdxn7a", "Aruba", null, null, null);

            //var json = "{\"Addresses\":[\"192.168.0.1\", \"192.168.0.2\", \"192.168.0.3\"], \"HostNames\":[\"host1\", \"host2\", \"host3\"]}";
            //string json = null;

            //WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DNS)
                .CallEncodedWebApiPost<bool, bool?>(apiRequest, "ReverseDNS", "PostSetReverseDNS",
                    new QueryParameter("address", "192.168.0.1"),
                    new QueryParameter("hostNames", "host1,host2,host3"));

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void TestArubaDnsDAL()
        {
            ArubaDnsDAL arubaDnsDAL = new ArubaDnsDAL();

            Aruba.DNS.DAL.Entities.Domain domain = arubaDnsDAL.GetDomain(3798659);
            domain = arubaDnsDAL.GetDomain(9); // last_modify null
            domain = arubaDnsDAL.GetDomain(267881); // serial null
            domain = arubaDnsDAL.GetDomain(1); // last_pid null
            domain = arubaDnsDAL.GetDomain(2); // terzoliv_id null

            Record record = arubaDnsDAL.GetRecord(96224031);
            record = arubaDnsDAL.GetRecord(5919402); // type null
            record = arubaDnsDAL.GetRecord(52569256); // val null
        }

        static void GetReverseDnsByIps()
        {
            //var apiRequest = LoginAndGetApiRequest<ReadModel.GetSpidIdentitiesResult>("5219757@aruba.it", "123aruba", "Aruba", null, null, null);
            var apiRequest = LoginAndGetApiRequest<bool>("10765174@aruba.it", "123456Aruba", "Aruba", null, null, null);

            // Recupera tutte le identità spid dell'utente loggato
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DNS)
                .CallEncodedWebApiGet<Aruba.Business.ReadModel.ReverseDNS.ReverseDNSResult>(apiRequest, "ReverseDNS", "GetReverseDnsByIps",
                new QueryParameter("ipaddresses", "185.33.144.121"));

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetCustomerReversDNS()
        {
            //var apiRequest = LoginAndGetApiRequest<ReadModel.GetSpidIdentitiesResult>("5219757@aruba.it", "123aruba", "Aruba", null, null, null);
            var apiRequest = LoginAndGetApiRequest<bool>("10772314@aruba.it", "Password1_", "Aruba", null, null, null);

            // Recupera tutte le identità spid dell'utente loggato
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.CustArea)
                .CallEncodedWebApiGet<ReadModel.IPAddressInfoResult>(apiRequest, "CustomerDns", "GetReversDNS",
                new QueryParameter("serverID", "51495"));

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetOffice365Details()
        {
            var apiRequest = LoginAndGetApiRequest<ReadModel.GetOffice365ServiceByServiceIDResult>("5219763@aruba.it", "123aruba", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Delivery)
                .CallEncodedWebApiGet<ReadModel.GetOffice365ServiceByServiceIDResult>(apiRequest, "Office365", "GetOffice365ServiceByServiceID",
                new QueryParameter("companyCode", "ARUBA"),
                new QueryParameter("serviceID", "3831"));

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetOffice365LicenseTypes()
        {
            var apiRequest = LoginAndGetApiRequest<List<ReadModel.Office365License>>("5220122@aruba.it", "2044h435rw", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Delivery)
                .CallEncodedWebApiGet<List<ReadModel.Office365License>>(apiRequest, "Office365", "GetLicenseTypesByUser",
                new QueryParameter("login", "5220122@aruba.it")
                );

            if (!result.Success)
            {

            }
        }

        //static void TestSendEvent()
        //{
        //    //var order = MockupFactory.GetFakeFrontEndCustomerOrder();

        //    var eventTest = new EventBase();
        //    eventTest.EventName = "evt.Dummy";
        //    eventTest.CompanyCode = "9NET";
        //    eventTest.UserName = "9netoperator";
        //    eventTest.EventData = new DTO.Dummy() { DummyID = 1, Name = "Test", PrefixCode = "x" };

        //    var result = SendEventViaRabbit(eventTest);
        //}

        static void PostOrderDedicatedServerAsIs()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("3558770@aruba.it", "123aruba", "Aruba", null, null, null);

            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("4728862@aruba.it", "k70fUs4S45", "Aruba", null, null, null);

            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("10769335@aruba.it", "Password1_", "Aruba", null, null, null);

            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("1367405@aruba.it", "?+hC{*8Wtw", "Aruba", null, null, null);

            //var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"2748340\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO4_7_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"MR6_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"DI25_15A\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}]}}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4344807\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"OF-43-SRV\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}]}}";
            //var json = "{\"IsAsync\":false,\"MessageId\":null,\"ParentMessageId\":null,\"WorkflowClassAssembly\":\"Aruba.Workflow.ArubaWF.DcServices\",\"WorkflowClassName\":\"Aruba.Workflow.ArubaWF.DcServices.WFOrder.WFSaveOrderDedicatedServers\",\"QueueConfigName\":\"DcServicesFast\",\"WorkflowParameters\":[{\"Name\":\"DedicatedServerOrder\",\"Value\":{\"$type\":\"Aruba.Business.DTO.DedicatedServerOrder, Aruba.Business.DTO\",\"CustomerID\":7298570,\"Duration\":1,\"PaymentID\":null,\"IsRenewal\":false,\"ServerName\":null,\"ServerID\":null,\"ListOfProducts\":[{\"Articles\":{\"ListOfArticles\":[{\"Attributes\":[],\"Description\":\"STANDARD 2.6 – Hardware\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":44.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":4263,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"OS\"}],\"Description\":\"Windows Server 2016 Standard 64bit\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":2.2500,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":4278,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[],\"Description\":\"SQL Server Express Edition\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":2927,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[],\"Description\":\"Plesk 12 Web Admin Edition (10 domini)\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":2862,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"ACCESSORI\"}],\"Description\":\"Hard Disk SATA 3.5\\\" 7.2k rpm 4 TB\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":9.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":2901,\"Quantity\":2,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"BANDA\"},{\"Key\":\"ElementType\",\"Value\":\"SIBandaDefault\"},{\"Key\":\"ElementType\",\"Value\":\"PACKAGE_ARTICLE\"}],\"Description\":\"100 Mb/s flat\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":2583,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false}]},\"Attributes\":[{\"Key\":\"Bundle_PackageID\",\"Value\":\"418\"},{\"Key\":\"Order_ProductID\",\"Value\":\"35\"}],\"ParentProductDescription\":null,\"ParentProductID\":2967,\"Selected\":false,\"Price\":55.2500,\"PriceFormatValue\":\"55\",\"PriceFormatDecimalValue\":\".25\",\"PaymentType\":\"Monthly\",\"Quantity\":0,\"OrderProductID\":35,\"BundlePackageID\":418}],\"LoginAttributes\":null,\"OrderAttributes\":[{\"Key\":\"AliquotaIVA\",\"Value\":\"22\"}],\"Signatures\":null,\"AdditionalCost\":null,\"AdditionalCostDuration\":0,\"SendMail\":true,\"OrderVatValue\":22}}],\"ReferenceId\":null,\"ReferenceValue\":null,\"ClientIP\":\"10.0.0.114\",\"AppName\":\"OneCartV2.DedicatedServer\",\"SessionID\":\"d81d8575-a661-4840-acfb-9b2e206650d2\",\"RequestID\":\"94f122c2-226a-4b34-b9a5-8f7f17e16ee5\",\"Controller\":\"Order\",\"Action\":\"PostOrderDedicatedServers\",\"Version\":\"1\",\"UserContext\":{\"UserID\":null,\"UserName\":\"7421852@aruba.it\",\"UserStatus\":1,\"Provider\":null,\"ProviderLogin\":null,\"SubjectID\":null,\"SubjectCode\":\"7298570\",\"SubjectTypeID\":4,\"SubjectType\":4,\"SubjectStatusID\":1,\"CompanyID\":1,\"CompanyCode\":\"ARUBA\",\"CompanyTypeID\":2,\"CompanyType\":2,\"CompanyStatusID\":1,\"CompanyCompatibilityLevelId\":2,\"CompanyCompatibilityLevel\":2,\"CompanyCerberoCompanyId\":1,\"ParentCompanyBrandID\":null,\"ParentCompanyBrandCode\":null,\"IDAnagraficaTechnorail\":7298570,\"IDLoginTechnorail\":7526178,\"UseCache\":true},\"Login\":\"7421852@aruba.it\",\"CompanyID\":1}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"6486485\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"STD1_5_16B\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN1\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DI30_16B\",\"Quantity\":2,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}]},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null}";

            //WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            //var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers", null);
            var qs = "periods=1&sendMail=True&serverID=13762&serviceTypeId=1";

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers", qs);

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostOrderDedicatedServer()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("3558770@aruba.it", "123aruba", "Aruba", null, null, null);

            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("10769048@aruba.it", "ciao456trE!", "Aruba", null, null, null);

            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("10770207@aruba.it", "Arubakatz.1985", "Aruba", null, null, null);

            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("7422839@aruba.it", "7jv5nT258G", "Aruba", null, null, null);


            //first purchase
            //var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"2748340\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO4_7_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"MR6_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"DI25_15A\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}]}}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10847352\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"STD2_8_20A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR4_20A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OS1_19A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DI33_20A\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1}}";
            //var json = "{\"IsAsync\":false,\"MessageId\":null,\"ParentMessageId\":null,\"WorkflowClassAssembly\":\"Aruba.Workflow.ArubaWF.DcServices\",\"WorkflowClassName\":\"Aruba.Workflow.ArubaWF.DcServices.WFOrder.WFSaveOrderDedicatedServers\",\"QueueConfigName\":\"DcServicesFast\",\"WorkflowParameters\":[{\"Name\":\"DedicatedServerOrder\",\"Value\":{\"$type\":\"Aruba.Business.DTO.DedicatedServerOrder, Aruba.Business.DTO\",\"CustomerID\":7298570,\"Duration\":1,\"PaymentID\":null,\"IsRenewal\":false,\"ServerName\":null,\"ServerID\":null,\"ListOfProducts\":[{\"Articles\":{\"ListOfArticles\":[{\"Attributes\":[],\"Description\":\"STANDARD 2.6 – Hardware\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":44.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":4263,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"OS\"}],\"Description\":\"Windows Server 2016 Standard 64bit\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":2.2500,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":4278,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[],\"Description\":\"SQL Server Express Edition\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":2927,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[],\"Description\":\"Plesk 12 Web Admin Edition (10 domini)\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":2862,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"ACCESSORI\"}],\"Description\":\"Hard Disk SATA 3.5\\\" 7.2k rpm 4 TB\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":9.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":2901,\"Quantity\":2,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"BANDA\"},{\"Key\":\"ElementType\",\"Value\":\"SIBandaDefault\"},{\"Key\":\"ElementType\",\"Value\":\"PACKAGE_ARTICLE\"}],\"Description\":\"100 Mb/s flat\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":2583,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":null,\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false}]},\"Attributes\":[{\"Key\":\"Bundle_PackageID\",\"Value\":\"418\"},{\"Key\":\"Order_ProductID\",\"Value\":\"35\"}],\"ParentProductDescription\":null,\"ParentProductID\":2967,\"Selected\":false,\"Price\":55.2500,\"PriceFormatValue\":\"55\",\"PriceFormatDecimalValue\":\".25\",\"PaymentType\":\"Monthly\",\"Quantity\":0,\"OrderProductID\":35,\"BundlePackageID\":418}],\"LoginAttributes\":null,\"OrderAttributes\":[{\"Key\":\"AliquotaIVA\",\"Value\":\"22\"}],\"Signatures\":null,\"AdditionalCost\":null,\"AdditionalCostDuration\":0,\"SendMail\":true,\"OrderVatValue\":22}}],\"ReferenceId\":null,\"ReferenceValue\":null,\"ClientIP\":\"10.0.0.114\",\"AppName\":\"OneCartV2.DedicatedServer\",\"SessionID\":\"d81d8575-a661-4840-acfb-9b2e206650d2\",\"RequestID\":\"94f122c2-226a-4b34-b9a5-8f7f17e16ee5\",\"Controller\":\"Order\",\"Action\":\"PostOrderDedicatedServers\",\"Version\":\"1\",\"UserContext\":{\"UserID\":null,\"UserName\":\"7421852@aruba.it\",\"UserStatus\":1,\"Provider\":null,\"ProviderLogin\":null,\"SubjectID\":null,\"SubjectCode\":\"7298570\",\"SubjectTypeID\":4,\"SubjectType\":4,\"SubjectStatusID\":1,\"CompanyID\":1,\"CompanyCode\":\"ARUBA\",\"CompanyTypeID\":2,\"CompanyType\":2,\"CompanyStatusID\":1,\"CompanyCompatibilityLevelId\":2,\"CompanyCompatibilityLevel\":2,\"CompanyCerberoCompanyId\":1,\"ParentCompanyBrandID\":null,\"ParentCompanyBrandCode\":null,\"IDAnagraficaTechnorail\":7298570,\"IDLoginTechnorail\":7526178,\"UseCache\":true},\"Login\":\"7421852@aruba.it\",\"CompanyID\":1}";
            //var json = "{\"Code\":\"ec737351-494b-4665-ba32-7c9459bdd246\",\"CompanyCode\":\"Aruba\",\"Username\":\"737087@aruba.it\",\"SalesAreaCode\":\"6\",\"Items\":[{\"Code\":\"46d68784-9579-4acb-a7e5-0fd8a606bb0d\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"STD1_5_16B\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":162.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6},{\"Code\":\"333a863b-8763-43f3-874e-e5317022209a\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"HWNV1\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":0.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6},{\"Code\":\"644d4eea-7270-41fa-9eb9-46de021f98d4\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"POWNV1_15A\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":0.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6},{\"Code\":\"714ebc81-2245-4f4c-9685-d0054440b8f8\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"TS1\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":0.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6},{\"Code\":\"61fb7673-52fd-4e9f-934a-a2786c51146b\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"IP_3\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":180.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6},{\"Code\":\"47deac15-691f-44de-b153-507a5a00b76d\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"CPNV2\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":0.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6},{\"Code\":\"ed8179e1-417f-4060-8a1f-70644ce30da8\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"RAMNV3_15A\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":0.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6},{\"Code\":\"e1919f04-6b65-4694-9674-466c3f0fcc45\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"CO7_16B\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":0.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6},{\"Code\":\"f66402e4-e194-4915-a256-baf8b7d14cb5\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"OS3\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":50.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":0},{\"Code\":\"c2006094-fe79-4cba-9ba0-53c53fdbbc25\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"PSKN1\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":0.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6},{\"Code\":\"e2774d30-6cc4-4e3d-8cdd-115e96b6e464\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"DE4_15A\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":36.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6},{\"Code\":\"0e1e27bd-f6b8-4174-bec3-ec8860511dce\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"DI30_16B\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":54.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6},{\"Code\":\"e7d1c9ab-c741-4ddd-981c-33f8e358d430\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":\"BF2bis\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":0.0,\"VAT\":0.0,\"MetadataItems\":[{\"Item\":\"STANDARD\"}],\"Duration\":6}],\"VoucherCode\":\"TESTSDDEV01\"}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10847625\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"HOUSING22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis_H\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"HO2_22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"HO3_22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1}}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10847625\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"HOUSING22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis_H\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"HO2_22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"HO3_22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1}}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{ \"CustomerCode\":\"10847625\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{ \"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"STD2_9_22B\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{ \"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{ \"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR4_20A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{ \"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OS1_22B\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{ \"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DI2_19A\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[{ \"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{ \"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{ \"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{ \"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"SETUPFEE_ACTIVATION_COST\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{ \"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{ \"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":{ \"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"SubAccount\":null}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{ \"CustomerCode\":\"10847625\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{ \"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"STD2_9_22B\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{ \"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{ \"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR4_20A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{ \"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OS1_22B\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{ \"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DI2_19A\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[{ \"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{ \"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{ \"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{ \"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{ \"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":{ \"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"SubAccount\":null}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10847625\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"OF-35-SRV\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"OSW1_19A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"SubAccount\":null}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10847625\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"HOUSING22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"IP_22D_1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis_H\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"SubAccount\":null}";
            //var json = "{\"ServiceId\":null,\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10848469\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVI101_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR5_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OS1_22B\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DI43_22D\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":\"SERVER30BLACK_N\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"SubAccount\":null}";
            //OLD var json = "{\"ServiceId\":null,\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10848469\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVI101_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR5_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OS1_22B\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DI43_22D\",\"Quantity\":2,\"Periods\":12,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":\"SERVER30BLACK_N\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"SubAccount\":null}";
            var json = "{\"ServiceId\":null,\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10849960\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"VDS1_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"VDS_Terces\",\"ParameterValue\":\"0CLnaLBJ+YUoszkHh9Yf/g==\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"VDS101_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"VDSOS1_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"SubAccount\":null}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            //apiRequest.Body.Order.VoucherCode = "VOUCHERSDDEV"; 
            //apiRequest.Body.Order.VoucherCode = "SERVER30BLACK";



            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers", null);

            //renew
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10847625\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"HOUSING22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis_H\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"HO2_22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"HO3_22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":null,\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":null}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10847627\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"HOUSING\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"BC10bis_H\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"HO2_19A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"HO3_19A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":null,\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":null}";

            //WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            //var qs = "?periods=1&sendMail=True&serviceTypeId=2&serverID=4156";
            //var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers", qs);

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void SendMyDatacenterNotificationMultiOrderActivation()
        {
            //var apiRequest = LoginAndGetApiRequest<string>("admin-", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini
            var apiRequest = LoginAndGetApiRequest<string>("admin-intranet@aruba.it", "123aruba", "ARUBA", null, null, null);                   //test VLD_NOTIFICATION_NOT_ALLOWED_SERVICETYPE
            //var apiRequest = LoginAndGetApiRequest<string>("10772000@aruba.it", "123456Abc!", "ARUBA", null, null, null);                   //test VLD_NOTIFICATION_NOT_ALLOWED_SERVICETYPE
            //string multiOrderID = "MO11723394"; //EVASO
            //string multiOrderID = "MO11717815"; //NON EVASO
            //string multiOrderID = "MO11724688"; //SERVER READY
            //string multiOrderID = "MO14942286"; //EVASO con licenza plesk
            string multiOrderID = "MO14943081";

            //var json = $"{{\"multiOrderID\": \"{multiOrderID}\"}}";
            //WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<bool>(apiRequest, "MyDatacenter", "SendMyDatacenterNotificationMultiOrderActivation",$"multiOrderID={multiOrderID}");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void SendMyDatacenterOrderUpgradeNotification()
        {
            //var apiRequest = LoginAndGetApiRequest<string>("admin-", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini
            var apiRequest = LoginAndGetApiRequest<string>("admin-intranet@aruba.it", "123aruba", "ARUBA", null, null, null);                   //test VLD_NOTIFICATION_NOT_ALLOWED_SERVICETYPE
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2

            int orderID = 95628331; //94758525; //EVASO con licenza plesk

            //var json = $"{{\"multiOrderID\": \"{multiOrderID}\"}}";
            //WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<bool>(apiRequest, "MyDatacenter", "SendMyDatacenterNotificationOrderUpgradeActivation", $"orderID={orderID}");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void SendMyDatacenterServiceOfflineNotification()
        {
            //var apiRequest = LoginAndGetApiRequest<string>("admin-", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini
            var apiRequest = LoginAndGetApiRequest<string>("admin-intranet@aruba.it", "123aruba", "ARUBA", null, null, null);                   //test VLD_NOTIFICATION_NOT_ALLOWED_SERVICETYPE
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2

            int serviceID = 4247; //94758525; //EVASO con licenza plesk
            //MyDatacenterModuleType serviceType = MyDatacenterModuleType.Switch;
            string serviceType = "Housing";

            //var json = $"{{\"multiOrderID\": \"{multiOrderID}\"}}";
            //WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<bool>(apiRequest, "MyDatacenter", "SendMyDatacenterServiceOfflineNotification", $"serviceID={serviceID}&serviceType={serviceType}");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void PostMyDatacenterOrderAsIs()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("1367405@aruba.it", "?+hC{*8Wtw", "Aruba", null, null, null); //login Dario Clementi
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10769335@aruba.it", "Password1_", "Aruba", null, null, null); //login Ciro Corvino
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2

            //var serverModuleID = 13762;
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":" + Convert.ToString(serverModuleID) + ",\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null}]}";

            //switch
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":266,\"CustomName\":null,\"Duration\":1,\"ModuleType\":2,\"OrderElements\":null}]}";

            //SWAAS Renew (ute: 10769335@aruba.it)
            var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":297,\"CustomName\":null,\"Duration\":1,\"ModuleType\":2,\"OrderElements\":null}]}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.MyDatacenterOrder, ReadModel.PostOrderMyDatacenterResult>(apiRequest, "MyDatacenter", "PostOrderMyDatacenter", null);
            
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void PostAllineamentoInvoicingAllServicies()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("1367405@aruba.it", "?+hC{*8Wtw", "Aruba", null, null, null); //login Dario Clementi


            var json = "{\"updateAnagrafica\":\"true\",\"oldFiscalCode\":\"RBASLI80A41A390D\",\"oldVATNumber\":null,\"CustomerCode\":\"9740928\"}";
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.MyDatacenterOrder, ReadModel.PostOrderMyDatacenterResult>(apiRequest, "Customer", "AllineamentoInvoicingAllServicies", null);

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void GetAvailableModelsMCI()
        {
            var apiRequest = LoginAndGetApiRequest<List<CloudDcsBundleConfiguration>>("ARU-25198", "Prova3007.", "Aruba", null, null, null, "Cloud");

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<CloudDcsBundleConfiguration>>(apiRequest, "CloudDcsBundles", "GetAvailableModels", "bundleType=MCI");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
            else
            {
                var test = JsonConvert.SerializeObject(result.Body);
            }
        }

        static void GetConfigurationContent()
        {
            var apiRequest = LoginAndGetApiRequest<CloudDcsBundleConfigurationContent>("ARU-25198", "Prova3007.", "Aruba", null, null, null, "Cloud");

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<CloudDcsBundleConfigurationContent>(apiRequest, "CloudDcsBundles", "GetBundleConfiguration", "configurationCode=MCI_CONF_01");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
            else
            {
                var test = JsonConvert.SerializeObject(result.Body);
                test = "";
            }
        }

        static void PostMyDatacenterOrder()
        {

            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("1367405@aruba.it", "?+hC{*8Wtw", "Aruba", null, null, null); //
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10770942@aruba.it", "123456Ab@@", "Aruba", null, null, null); //login Dario Clementi
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10774590@aruba.it", "123456Ab.!", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10769335@aruba.it", "Password1_", "Aruba", null, null, null); //login Ciro Corvino
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10851022@aruba.it", "1234Aruba!", "Aruba", null, null, null); //login Ale Andreoli 2
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null); //login Lorenzo            
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login test Dario Fraschini
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10770945@aruba.it", @"K\2!+4\vt]ih", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10769335@aruba.it", "Password1_", "Aruba", null, null, null); //login Dario Clementi/Ciro Corvino
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("1367405@aruba.it", "?+hC{*8Wtw", "Aruba", null, null, null); //login Dario Clementi
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10769335@aruba.it", "Password1_", "Aruba", null, null, null); //login Ciro Corvino
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10776216@aruba.it", "ArubaAruba1!", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10854790@aruba.it", "12345678Ab.", "Aruba", null, null, null); //login test Dario Fraschini
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("ARU-25198", "Prova3007.", "Aruba", null, null, null, "CLOUD");
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10851083@aruba.it", "1234Aruba!", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10852244@aruba.it", "Password1_", "Aruba", null, null, null); //login Ciro Corvino

            //test client di reseller (la pwd (GUID) va riestratta da key-cloack ogni 20 minuti circa: si tratta del campo TOken contenuto all'interno del campo LegacyToken dell'access_token restituito da KeyCloack)
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("PRSLSD-25460", "f8c8c3fe-a9f3-4e67-bee9-7adc7c56284d", "Aruba", null, null, null, "CLOUD_RSCST");


            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":52018,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVA105_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"OS8_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"DI54_22D\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";
            //apiRequest.Body.VoucherCode = "VOUCHERSDDEV";

            //test server solo upgrade (ute 10769335@aruba.it)
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51652,\"CustomName\":null,\"Duration\":0,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVI101_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR5_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OS1_22B\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"LOC2\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"DI43_22D\",\"Quantity\":2,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"DI47_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"0\"}],\"ProductVariantCode\":\"\"}]}]}";

            //test nuovo ordine
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":\"testperc\",\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"AV-A105\",\"Duration\":12,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVA105_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"DI54_22D\",\"Quantity\":2,\"Periods\":12,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //test rinnovo
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51970,\"CustomName\":null,\"Duration\":12,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVA106_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"OS8_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"DI53_22D\",\"Quantity\":2,\"Periods\":12,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //test rinnovo progetto con servizi non rinnovati
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":158,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51124,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null}]}";

            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":13762,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null}]}";
            //two servers:
            //var json = "{\"CustomerCode\":\"10849162\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}],\"ModuleOrders\":[{\"CustomerInvoiceIdentity\":null,\"ServiceID\":null,\"Duration\":12,\"ModuleType\":\"Server\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRI102_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR6_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OSW3_19A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"DI48_22D\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]},{\"CustomerInvoiceIdentity\":null,\"ServiceID\":null,\"Duration\":12,\"ModuleType\":\"Server\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVI103_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR6_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OS5_22B\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN2\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"PSKNA5\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"DI47_22D\",\"Quantity\":2,\"Periods\":12,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"PSKNA1\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"PSKNA2\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //4 modules: one of each type:
            //var json = "{\"CustomerCode\":\"10849162\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}],\"ModuleOrders\":[{\"CustomerInvoiceIdentity\":null,\"ServiceID\":null,\"Duration\":10,\"CustomName\":\"MyServer\",\"ModuleType\":\"Server\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRI102_22D\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR6_22D\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OSW3_19A\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN2\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"DI48_22D\",\"Quantity\":2,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]},{\"CustomerInvoiceIdentity\":null,\"ServiceID\":null,\"CustomName\":\"MySwitch\",\"Duration\":10,\"ModuleType\":\"Switch\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SW10_22D\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]},{\"CustomerInvoiceIdentity\":null,\"ServiceID\":null,\"Duration\":10,\"CustomName\":\"MyFirewall\",\"ModuleType\":\"Firewall\",\"ModeSetting\":\"NAT\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"FW1_22B\",\"Quantity\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"ModeSetting\",\"ParameterValue\":\"NAT\"}],\"ProductVariantCode\":\"\"}]},{\"CustomerInvoiceIdentity\":null,\"ServiceID\":null,\"Duration\":10,\"CustomName\":\"MyBackup\",\"ModuleType\":\"CloudBackup\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"CLDBK-SD-100\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //voucher test
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":\"TESTMYDC\",\"PaymentID\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"SP0022:DellPowerEdgeT100\",\"Duration\":1,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"OF-23-SRV\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"OS1_22B\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"BC20\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]},{\"ServiceID\":null,\"CustomName\":\"SwitchdibaseDellPowerconnect2816(16porte10/100/1000)\",\"Duration\":1,\"ModuleType\":2,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SW10_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":\"testperc\",\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"AV - A105\",\"Duration\":12,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVA105_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"OS8_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"DI54_22D\",\"Quantity\":2,\"Periods\":12,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";


            //Housing test:
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"ContractSignatures\":[{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":null,\"Duration\":3,\"ModuleType\":99,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"HOUSING22C\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"IP_22D_1\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"BF4_H\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"HO2_22C\",\"Quantity\":2,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"HO3_22C\",\"Quantity\":3,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";
            //3 modules: one of each type except firewall:
            //var json = "{\"CustomerCode\":\"10849162\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}],\"ModuleOrders\":[{\"CustomerInvoiceIdentity\":null,\"ServiceID\":null,\"Duration\":10,\"CustomName\":\"MyServer\",\"ModuleType\":\"Server\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRI102_22D\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR6_22D\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OSW3_19A\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN2\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"DI48_22D\",\"Quantity\":2,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]},{\"CustomerInvoiceIdentity\":null,\"ServiceID\":null,\"CustomName\":\"MySwitch\",\"Duration\":10,\"ModuleType\":\"Switch\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SW10_22D\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]},{\"CustomerInvoiceIdentity\":null,\"ServiceID\":null,\"Duration\":10,\"CustomName\":\"MyBackup\",\"ModuleType\":\"CloudBackup\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"CLDBK-SD-100\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //server + switch
            //var json =  "{\"CustomerCode\":\"10849162\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}],\"ModuleOrders\":[{\"CustomerInvoiceIdentity\":null,\"ServiceID\":null,\"Duration\":10,\"CustomName\":\"MyServer\",\"ModuleType\":\"Server\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRI102_22D\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR6_22D\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OSW3_19A\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN2\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"DI48_22D\",\"Quantity\":2,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]},{\"CustomerInvoiceIdentity\":null,\"ServiceID\":null,\"CustomName\":\"MySwitch\",\"Duration\":10,\"ModuleType\":\"Switch\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SW10_22D\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]},]}";
            //1 Module: CloudBackup:
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":\"DARI1\",\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":52644,\"CustomName\":null,\"Duration\":0,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVI1021_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR6_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"CP61_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"OS14_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"LOC1\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"DI47_22D\",\"Quantity\":2,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"DI44_22D\",\"Quantity\":2,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"DE5_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"CloudBackup50\",\"Duration\":1,\"ModuleType\":4,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"CLDBK-SD-50\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //renew of modules except server hardware:
            //var json = "{\"CustomerCode\":\"10849162\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}],\"ModuleOrders\":[{\"CustomerInvoiceIdentity\":null,\"ServiceID\":49,\"CustomName\":\"MySwitch\",\"Duration\":10,\"ModuleType\":\"Switch\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SW10_22D\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]},{\"CustomerInvoiceIdentity\":null,\"ServiceID\":14,\"Duration\":10,\"CustomName\":\"MyFirewall\",\"ModuleType\":\"Firewall\",\"ModeSetting\":\"NAT\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"FW1_22B\",\"Quantity\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"ModeSetting\",\"ParameterValue\":\"NAT\"}],\"ProductVariantCode\":\"\"}]},{\"CustomerInvoiceIdentity\":null,\"ServiceID\":20,\"Duration\":10,\"CustomName\":\"MyBackup\",\"ModuleType\":\"CloudBackup\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"CLDBK-SD-100\",\"Quantity\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //renew modules, but not all of them, di un progetto
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51124,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":165,\"CustomName\":null,\"Duration\":1,\"ModuleType\":2,\"OrderElements\":null}]}";
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"ProjectID\":null,\"RenewProjectId\":7,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51124,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":165,\"CustomName\":null,\"Duration\":1,\"ModuleType\":2,\"OrderElements\":null}]}";
            //var json = "{\"BrandCode\": \"Aruba\",\"VoucherCode\": null,\"PaymentID\": null,\"RenewProjectId\": 1,\"ProjectID\": null,\"ProjectName\": null,\"ContractSignatures\": null,\"CustomerInvoiceIdentity\": null,\"ModuleOrders\": [{\"ServiceID\": 51320,\"CustomName\": null,\"Duration\": 1,\"ModuleType\": 1,\"OrderElements\": null},{\"ServiceID\": 15,\"CustomName\": null,\"Duration\": 1,\"ModuleType\": 3,\"OrderElements\": null},{\"ServiceID\": 40,\"CustomName\": null,\"Duration\": 1,\"ModuleType\": 4,\"OrderElements\": null}]}";
            //renew con conguaglio senza progetto
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51241,\"CustomName\":null,\"Duration\":11,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVI101_22D\",\"Quantity\":1,\"Periods\":11,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":11,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR5_22D\",\"Quantity\":1,\"Periods\":11,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OS1_22B\",\"Quantity\":1,\"Periods\":11,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DI43_22D\",\"Quantity\":2,\"Periods\":11,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":11,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"MR23_22D\",\"Quantity\":1,\"Periods\":11,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"DI47_22D\",\"Quantity\":1,\"Periods\":11,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"0\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"DI40_22D\",\"Quantity\":1,\"Periods\":11,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"0\"}],\"ProductVariantCode\":\"\"}]}]}";
            //renew con conguaglio con progetto
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":35,\"ProjectName\":\"\",\"ContractSignatures\":[{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"AV-A106\",\"Duration\":12,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVA106_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"OS8_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"DI53_22D\",\"Quantity\":2,\"Periods\":12,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]},{\"ServiceID\":null,\"CustomName\":\"SwitchdibaseDellPowerconnect2816(16porte10/100/1000)\",\"Duration\":12,\"ModuleType\":2,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SW10_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";


            //renew 1 modulo server no progetto
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51193,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null}]}";
            //renewAsIs modulo server:
            //var serverModuleID = 51322;
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":" + Convert.ToString(serverModuleID) + ",\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null}]}";

            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51651,\"CustomName\":null,\"Duration\":0,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVA105_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"OS3\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"DI54_22D\",\"Quantity\":2,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"DE5_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //TEST RINNOVO:
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51846,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null}]}";
            // var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51885,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"AVI101_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"OS8_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"CR5_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"LOC1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"DI43_22D\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";
            //TEST RINNOVO + UPGRADE BKU
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":13762,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null}]}";


            //TEST VDS
            //primo acquisto vds
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"VDS-A102\",\"Duration\":1,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"VDS1_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"VDS_Terces\",\"ParameterValue\":\"0CLnaLBJ+YUoszkHh9Yf/g==\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"VDS102_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"VDSOSW2_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"VDSDB1_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //TEST SWITCH SWAAS
            //solo upgrade
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":282,\"CustomName\":\"Switch as a Service - 5 VS L2\",\"Duration\":1,\"ModuleType\":2,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SW15_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SSL_CON\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SSL_VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"PR - I101\",\"Duration\":12,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRI101_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"LOC1\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"CR6_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"OS1_22B\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"SSL2_22D\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"DI47_22D\",\"Quantity\":2,\"Periods\":12,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            //var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.MyDatacenterOrder, ReadModel.PostOrderMyDatacenterResult>(apiRequest, "MyDatacenter", "PostOrderMyDatacenter", null);

            //renew
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10847625\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"HOUSING22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis_H\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"HO2_22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"HO3_22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":null,\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":null}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10847627\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"HOUSING\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"BC10bis_H\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"HO2_19A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"HO3_19A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":null,\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":null}";
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"InvoiceData\":null,\"Order\":{\"CustomerCode\":\"10849139\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"HOUSING22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis_H\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"HO2_22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"HO3_22C\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":null,\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":null}";

            //box storage:
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"BoxStorage_ProjectTest\",\"ContractSignatures\":[{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"BoxStorage1TB-10snapshots\",\"Duration\":3,\"ModuleType\":5,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"BS2_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"Smart Storage 1 TB - 20 snapshots\",\"Duration\":1,\"ModuleType\":5,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"BS1_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":\"TESTMYDC\",\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"SmartStorage1TB-20snapshots\",\"Duration\":1,\"ModuleType\":5,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"BS1_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //primo acq multiordine con voucher sconto
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":\"testperc\",\"PaymentID\":null,\"RenewProjectId\":105,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51438,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":51651,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":51652,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":52147,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":169,\"CustomName\":null,\"Duration\":1,\"ModuleType\":5,\"OrderElements\":null}]}";

            //rinnovo progetto con più ordini senza voucher sconto
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":105,\"ProjectID\":null,\"ProjectName\":null,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":51438,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":51651,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":51652,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":52147,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":169,\"CustomName\":null,\"Duration\":1,\"ModuleType\":5,\"OrderElements\":null}]}";

            //upgrade server con servizi di restore
            //Listino normale
            var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"EnableAutoRenew\":null,\"BundleCode\":\"\",\"IsFirstMultiOrder\":false,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":255328,\"CustomName\":null,\"Duration\":0,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRA1041_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR8_22D\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"LOC4\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DI47_22D\",\"Quantity\":2,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"RCI1\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";
            //Listino CONSIP
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":null,\"EnableAutoRenew\":null,\"BundleCode\":\"\",\"IsFirstMultiOrder\":false,\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":255314,\"CustomName\":null,\"Duration\":0,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SR13H_C25\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"IP_C25\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"CR1_C25\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"OSW5_C25\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"LOC2_C25\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"DI6_C25\",\"Quantity\":2,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"BF1_C25\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"RCI1\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN1_C25\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":11,\"ParentElementNumber\":1,\"ProductCode\":\"PSKNA1_C25\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":12,\"ParentElementNumber\":1,\"ProductCode\":\"PSKNA4_C25\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            //string json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":251,\"ProjectID\":null,\"ProjectName\":null,\"EnableAutoRenew\":null,\"BundleCode\":\"MCI\",\"ContractSignatures\":null,\"CustomerInvoiceIdentity\":null,\"ModuleOrders\":[{\"ServiceID\":255240,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":255241,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":255242,\"CustomName\":null,\"Duration\":1,\"ModuleType\":1,\"OrderElements\":null},{\"ServiceID\":528,\"CustomName\":null,\"Duration\":1,\"ModuleType\":3,\"OrderElements\":null}]}";
            //primo acq server non a listino corrente ma custom con utente associato a listino custom (10852244@aruba.it)
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"EnableAutoRenew\":false,\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":3},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"Black Friday 21\",\"Duration\":3,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"OF-53-SRV\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"OSW3_19A\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"BC20\",\"Quantity\":1,\"Periods\":3,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";
            //sconto percentuale
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"EnableAutoRenew\":false,\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":\"teststaging@staff.aruba.it\",\"SdiCode\":null,\"CustomerType\":3},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"Storage 2.9\",\"Duration\":12,\"ModuleType\":1,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"STO2_9_22B\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CR1_19A\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OS1_19A\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DI43_22D\",\"Quantity\":2,\"Periods\":12,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RAID_CONFIG\",\"ParameterValue\":\"2\"},{\"ProvisioningTypeID\":0,\"ParameterName\":\"HDD_INSTALL_SO\",\"ParameterValue\":\"true\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"BF20\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";
            
            //primo acq switch
            //var json = "{\"BrandCode\":\"Aruba\",\"VoucherCode\":null,\"PaymentID\":null,\"RenewProjectId\":null,\"ProjectID\":null,\"ProjectName\":\"\",\"EnableAutoRenew\":false,\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"ModuleOrders\":[{\"ServiceID\":null,\"CustomName\":\"Switch as a Service - Size 1 VS L2\",\"Duration\":1,\"ModuleType\":2,\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SW14_22D\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}]}]}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.MyDatacenterOrder, ReadModel.PostOrderMyDatacenterResult>(apiRequest, "MyDatacenter", "PostOrderMyDatacenter", null);

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void SetMyDatacenterAutoRenew()
        {
            //string user = "10772000@aruba.it";
            //string password = "123456Abc!";
            //string user = "admin-cart@aruba.it";
            //string password = "123aruba";
            var moduleList = new List<DTO.MyDatacenterAutoRenewModule>();

            //adding modules:
            moduleList.Add(new DTO.MyDatacenterAutoRenewModule() { ModuleID = 3, ModuleType = MyDatacenterAutoRenewModuleType.BoxStorage, FrequencyDuration = 1 });
            //moduleList.Add(new DTO.MyDatacenterAutoRenewModule() { ModuleID = 59, MyDcRenewType = MyDatacenterAutoRenewType.Switch, FrequencyDuration = 1 });

            //adding main data:
            //DTO.SetMyDatacenterAutoRenewParameter data = new DTO.SetMyDatacenterAutoRenewParameter()
            //{
            //    EnableAutoRenew = true,
            //    DeviceId = 1910350,
            //    DeviceType = DeviceType.CreditCard,
            //    FrequencyDuration = 3,
            //    Modules = moduleList,
            //    MultiOrderID = string.Empty //"MO11721835"
            //};

            DTO.SetMyDatacenterAutoRenewParameter data = new DTO.SetMyDatacenterAutoRenewParameter()
            {
                EnableAutoRenew = false,
                DeviceId = 1910350,
                DeviceType = DeviceType.CreditCard,
                Modules = moduleList,
            };


            //Sending request...
            //var apiRequest = LoginAndGetApiRequest<DTO.SetMyDatacenterAutoRenewParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini
            var apiRequest = LoginAndGetApiRequest<DTO.SetMyDatacenterAutoRenewParameter>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2

            var json = JsonConvert.SerializeObject(data);
            //DEBUG: Modulo con tipo progetto:
            //var json = "{\"Modules\":[{\"ModuleType\":101,\"ModuleID\":17,\"FrequencyDuration\":3}],\"EnableAutoRenew\":true,\"DeviceId\":1910313,\"DeviceType\":1,\"MultiOrderID\":null}";
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.SetMyDatacenterAutoRenewParameter, ReadModel.SetMyDatacenterAutoRenewResult>(apiRequest, "AutoRenew", "SetMyDatacenterAutoRenew");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void SetMyDatacenterAutoRenew_Disable()
        {
            var moduleList = new List<DTO.MyDatacenterAutoRenewModule>();

            //adding single module:
            //moduleList.Add(new DTO.MyDatacenterAutoRenewModule() { ModuleID = 1, ModuleType = MyDatacenterAutoRenewModuleType.Project, FrequencyDuration = 1 });
            moduleList.Add(new DTO.MyDatacenterAutoRenewModule() { ModuleID = 59, ModuleType = MyDatacenterAutoRenewModuleType.Switch});

            DTO.SetMyDatacenterAutoRenewParameter data;
            
            //remove service from projects:
            //data = new DTO.SetMyDatacenterAutoRenewParameter()
            //{
            //    EnableAutoRenew = false,
            //    DeviceId = null,
            //    DeviceType = null,
            //    Modules = moduleList,
            //    DisableAction = MyDatacenterDisableAutoRenewProjectAction.RemoveServiceFromProjects
            //    //MultiOrderID = string.Empty //"MO11721835"
            //};

            //disable autorenew on service and all projects:
            data = new DTO.SetMyDatacenterAutoRenewParameter()
            {
                EnableAutoRenew = false,
                DeviceId = null,
                DeviceType = null,
                Modules = moduleList,
                DisableAction = MyDatacenterDisableAutoRenewProjectAction.DisableAutoRenewFromProjectsAndService
                //MultiOrderID = string.Empty //"MO11721835"
            };


            //Getting Login
            var apiRequest = LoginAndGetApiRequest<DTO.SetMyDatacenterAutoRenewParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null); //login Dario Fraschini 2

            var json = JsonConvert.SerializeObject(data);
            //DEBUG: Modulo con tipo progetto:
            //var json = "{\"Modules\":[{\"ModuleType\":101,\"ModuleID\":17,\"FrequencyDuration\":3}],\"EnableAutoRenew\":true,\"DeviceId\":1910313,\"DeviceType\":1,\"MultiOrderID\":null}";
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.SetMyDatacenterAutoRenewParameter, ReadModel.SetMyDatacenterAutoRenewResult>(apiRequest, "AutoRenew", "SetMyDatacenterAutoRenew");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void GetMyDatacenterProjects()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<ReadModel.MyDatacenterProjectLite>>(apiRequest, "MyDatacenter", "GetMyDataCenterProjects");
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetCustomerMyDataCenterProjectsLite()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10770942@aruba.it", "123456Ab@@", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<ReadModel.MyDatacenterProjectLite>>(apiRequest, "MyDatacenter", "GetCustomerMyDataCenterProjectsLite");
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetCustomerMyDataCenterProjects()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("13257046@aruba.it", "12345678Ab.", "Aruba", null, null, null); //TEST5
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<PaginatedResult<ReadModel.MyDataCenterProject>>(apiRequest, "MyDatacenter", "GetCustomerMyDataCenterProjects");
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetDataCenterProjectDetail()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10769335@aruba.it", "Password1_", "Aruba", null, null, null);

            int projectID = 122;
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<PaginatedResult<ReadModel.MyDataCenterProject>>(apiRequest, "MyDatacenter", "GetDataCenterProjectDetail", $"dataCenterProjectId={projectID}");
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetMyDatacenterFastRenewModulesDetailsByProjectId()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.MyDatacenterFastRenewModulesDetails>(apiRequest, "MyDatacenter", "GetMyDatacenterFastRenewModulesDetailsByProjectId", "projectId=1");
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetCustomerMyDataCenterModules()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<ReadModel.MyDatacenterProjectLite>>(apiRequest, "MyDatacenter", "GetCustomerModules");
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetCustomerMyDataCenterModulesLite()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<ReadModel.MyDatacenterProjectLite>>(apiRequest, "MyDatacenter", "GetCustomerMyDataCenterModulesLite");
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void DeleteMyDatacenterProject()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterDeleteProjectParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);

            var requestPar = new QueryParameter("myDatacenterProjectID", 1);

            //var data = new DTO.MyDatacenterDeleteProjectParameter()
            //{
            //    MyDatacenterProjectID = 1
            //};

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallEncodedWebApiDelete<DTO.MyDatacenterDeleteProjectParameter, bool>(apiRequest, "MyDatacenter", "DeleteMyDataCenterProject", requestPar);
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void DeleteMyDatacenterProjectModule()
        {
            var apiRequest = LoginAndGetApiRequest<bool>("10770945@aruba.it", @"K\2!+4\vt]ih", "Aruba", null, null, null);

            var parameters = new List<string>()
                {
                    new QueryParameter("myDatacenterProjectID", 1).ToString(),
                    new QueryParameter("moduleID", 3).ToString(),
                    new QueryParameter("moduleTypeID", MyDatacenterModuleType.Switch).ToString()
                };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiDelete<bool, bool>(apiRequest, "MyDatacenter", "DeleteMyDatacenterProjectModule", parameters.ToArray());
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void PostSetMyDatacenterProject()
        {
            ApiResponse<ReadModel.PostSetMyDatacenterProjectResult> result = null;
            var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.PostSetMyDatacenterProjectParameter>("10770207@aruba.it", "Arubakatz.1985", "Aruba", null, null, null);

            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("10770945@aruba.it", @"K\2!+4\vt]ih", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("3558770@aruba.it", "123aruba", "Aruba", null, null, null);

            //-- create project --
            //2 modules: server + switch:
            //var modules = new List<DTO.MyDatacenterModuleIdentifier>() {
            //    new DTO.MyDatacenterModuleIdentifier(50882,MyDatacenterModuleType.Server),
            //    new DTO.MyDatacenterModuleIdentifier(49,MyDatacenterModuleType.Switch)
            //};

            //DTO.PostSetMyDatacenterProjectParameter myProject = new DTO.PostSetMyDatacenterProjectParameter()
            //{
            //    ProjectName = "MyProject",
            //    ModuleList = modules
            //};

            //-- create new:
            //var json = JsonConvert.SerializeObject(myProject);
            //WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            //result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.PostSetMyDatacenterProjectParameter, ReadModel.PostSetMyDatacenterProjectResult>(apiRequest, "MyDatacenter", "PostSetMyDatacenterProject", null);

            //--Edit existant:
            //myProject.ProjectId = 2;
            //myProject.ProjectName = "My Project edited 2";
            //Removing previous modules
            //myProject.ModuleList.Clear();

            //Adding modules:
            //myProject.ModuleList.Add(new DTO.MyDatacenterModuleIdentifier(20, MyDatacenterModuleType.CloudBackup));
            //myProject.ModuleList.Add(new DTO.MyDatacenterModuleIdentifier(14, MyDatacenterModuleType.Firewall));
            //myProject.ModuleList.Add(new DTO.MyDatacenterModuleIdentifier(50984, MyDatacenterModuleType.Server));

            //var json = JsonConvert.SerializeObject(myProject);

            var json = "{\"ProjectId\":null,\"ProjectName\":\"Test123\",\"ModuleList\":[{\"ModuleId\":51076,\"ModuleType\":1}]}";
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.PostSetMyDatacenterProjectParameter, ReadModel.PostSetMyDatacenterProjectResult>(apiRequest, "MyDatacenter", "PostSetMyDatacenterProject", null);

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void PostSsoPec()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.SsoRequest>("5221918@aruba.it", "cj406twn2g", "Aruba", null, null, null);
            var ssoRequestParameter = new DTO.SsoRequestParameter();
            ssoRequestParameter.Name = "email";
            ssoRequestParameter.Value = "e.buccelli@fastcode.it";
            apiRequest.Body = new DTO.SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = "5221918@aruba.it",
                SsoType = "client_area_pec",
                AdditionalParameters = new List<DTO.SsoRequestParameter>() {
                    ssoRequestParameter
                }
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.SsoRequest, ReadModel.SsoResponse>(apiRequest, "SSO", "PostSsoRequest");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostOrderESecurity()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("9221646@aruba.it", "7jv5nT258G", "Aruba", null, null, null);

            //Primo ordine
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"6486044\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTIFICATION_TYPE\",\"ParameterValue\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_USB\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_DISPLAY_CARD\",\"Quantity\":3,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_SHIPPING_COST\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true},{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true}]},\"ShipmentDetail\":{\"UseResidenceAddress\":true,\"IdDeliveryPointType\":null,\"Place\":null,\"Name\":\"Fuzzudica\",\"LastName\":\"Zuddubini\",\"CoutryCode\":\"IT\",\"ProvinceCode\":\"BZ\",\"CityName\":\"Appiano\",\"Address\":\"sfasdfasdf\",\"ZipCode\":\"31452\",\"ShipmentPhone\":null,\"ShipmentEmail\":null,\"DeliveryPointWeekTime\":null,\"DeliveryPointSaturdayTime\":null}}";

            //Upselling OTP
            var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"8368017\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTITY_ID\",\"ParameterValue\":\"606477\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_L3_ASSOCIATION\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"RENEW_SERVICE_ID\",\"ParameterValue\":\"606479\"}],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}],\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":\"\",\"CanExtendIdentity\":true,\"SelectedPayment\":{\"PaymentTypeCode\":\"PayPal\",\"PaymentTypeSubCode\":\"PAYP\",\"UseAutoRenew\":true},\"CustomerInvoiceIdentity\":null}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.ESecurity).CallWebApiPost<DTO.CustomerOrder, ReadModel.ESecurityOrderResult>(apiRequest, "Order", "PostOrderESecurity");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void PostOrderESecuritySpidVoucher()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("7422839@aruba.it", "G71yX71zll", "Aruba", null, null, null);

            //Primo ordine
            var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"7665714\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTIFICATION_TYPE\",\"ParameterValue\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_USB\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_DISPLAY_CARD\",\"Quantity\":3,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_SHIPPING_COST\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true},{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true}]},\"ShipmentDetail\":{\"UseResidenceAddress\":true,\"IdDeliveryPointType\":null,\"Place\":null,\"Name\":\"Fuzzudica\",\"LastName\":\"Zuddubini\",\"CoutryCode\":\"IT\",\"ProvinceCode\":\"BZ\",\"CityName\":\"Appiano\",\"Address\":\"sfasdfasdf\",\"ZipCode\":\"31452\",\"ShipmentPhone\":null,\"ShipmentEmail\":null,\"DeliveryPointWeekTime\":null,\"DeliveryPointSaturdayTime\":null}}";

            //Upselling OTP
            //var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"6486044\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_INDIVIDUAL\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTIFICATION_TYPE\",\"ParameterValue\":\"SPID_IDENTIFICATION_DEVISU_ONLINE\"},{\"ProvisioningTypeID\":2,\"ParameterName\":\"SPID_IDENTITY_ID\",\"ParameterValue\":\"1988\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_USB\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_DISPLAY_CARD\",\"Quantity\":3,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_SHIPPING_COST\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true},{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true}]},\"ShipmentDetail\":{\"UseResidenceAddress\":true,\"IdDeliveryPointType\":null,\"Place\":null,\"Name\":\"Fuzzudica\",\"LastName\":\"Zuddubini\",\"CoutryCode\":\"IT\",\"ProvinceCode\":\"BZ\",\"CityName\":\"Appiano\",\"Address\":\"sfasdfasdf\",\"ZipCode\":\"31452\",\"ShipmentPhone\":null,\"ShipmentEmail\":null,\"DeliveryPointWeekTime\":null,\"DeliveryPointSaturdayTime\":null}}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            apiRequest.Body.Order.VoucherCode = "ESECVOUCHER";
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.ESecurity).CallWebApiPost<DTO.CustomerOrder, ReadModel.ESecurityOrderResult>(apiRequest, "Order", "PostOrderESecurity");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        //static void PostOrderDedicatedServerRenew()
        //{
        //    var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("5219291@aruba.it", "123aruba", "Aruba", null, null, null);

        //    var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4342391\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO1_5\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"IPI\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"BK\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL5\",\"Quantity\":5,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL3\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL6\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"DI3\",\"Quantity\":2,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":11,\"ParentElementNumber\":1,\"ProductCode\":\"BF5\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":12,\"ParentElementNumber\":1,\"ProductCode\":\"PSKL1\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[]}}";
        //    WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers?serverID=26549&serviceTypeID=1", null);

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        static void PostOrderOffice365()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("7420388@aruba.it", "v5X5672IrO", "Aruba", null, null, null);

            //var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4342391\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO1_5\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"IPI\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"BK\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL5\",\"Quantity\":5,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL3\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL6\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"DI3\",\"Quantity\":2,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":11,\"ParentElementNumber\":1,\"ProductCode\":\"BF5\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":12,\"ParentElementNumber\":1,\"ProductCode\":\"PSKL1\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[]}}";
            var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"6485988\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"MSO365-ESS\",\"Quantity\":3,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":null}}";
            //var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4342694\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO2_5\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CP1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"MR3\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DX1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"NE2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"SW1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"FW1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"BK\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"CR1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":11,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":12,\"ParentElementNumber\":1,\"ProductCode\":\"DI15\",\"Quantity\":4,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":13,\"ParentElementNumber\":1,\"ProductCode\":\"DE4_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":14,\"ParentElementNumber\":1,\"ProductCode\":\"IP_4\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":15,\"ParentElementNumber\":1,\"ProductCode\":\"BK_9\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":16,\"ParentElementNumber\":1,\"ProductCode\":\"RCI1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":17,\"ParentElementNumber\":1,\"ProductCode\":\"BF3bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":18,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[]}}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            //apiRequest.Body.Order.OrderElements[0].ProvisioningParameters = new List<DTO.OrderElementProvisioningParameter>()
            //{
            //    new DTO.OrderElementProvisioningParameter(){
            //        ParameterName ="Office365Username",
            //        ParameterValue = "fastcode2.onmicrosoft.com",
            //        ProvisioningTypeID = 0
            //    }
            //};
            //var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers?serverID=17945&serviceTypeID=1", null);            

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Office365)
                .CallEncodedWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderOffice365?idOffice365=1864");


            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostOrderOffice365RenewOnlyUpgrade()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("5219757@aruba.it", "123aruba", "Aruba", null, null, null);

            //var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4342391\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO1_5\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"IPI\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"BK\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL5\",\"Quantity\":5,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL3\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL6\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"DI3\",\"Quantity\":2,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":11,\"ParentElementNumber\":1,\"ProductCode\":\"BF5\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":12,\"ParentElementNumber\":1,\"ProductCode\":\"PSKL1\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[]}}";
            var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"1020984\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"MSO365-ESS\",\"Quantity\":30,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[{\"ContractCode\":\"MSO365-GENR\",\"IsSigned\":true},{\"ContractCode\":\"MSO365-VESS\",\"IsSigned\":true}]}}";
            //var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4342694\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO2_5\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CP1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"MR3\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DX1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"NE2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"SW1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"FW1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"BK\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"CR1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":11,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":12,\"ParentElementNumber\":1,\"ProductCode\":\"DI15\",\"Quantity\":4,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":13,\"ParentElementNumber\":1,\"ProductCode\":\"DE4_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":14,\"ParentElementNumber\":1,\"ProductCode\":\"IP_4\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":15,\"ParentElementNumber\":1,\"ProductCode\":\"BK_9\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":16,\"ParentElementNumber\":1,\"ProductCode\":\"RCI1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":17,\"ParentElementNumber\":1,\"ProductCode\":\"BF3bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":18,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[]}}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            apiRequest.Body.Order.OrderElements[0].ProvisioningParameters = new List<DTO.OrderElementProvisioningParameter>()
            {
                new DTO.OrderElementProvisioningParameter(){
                    ParameterName ="Office365Username",
                    ParameterValue = "Office365test.onmicrosoft.com",
                    ProvisioningTypeID = 0
                }
            };
            //var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers?serverID=17945&serviceTypeID=1", null);            

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.CommonServices)
                .CallEncodedWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderOffice365",
                new QueryParameter("idOffice365", "3527"));

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostOrderOffice365Renew()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("3558770@aruba.it", "123aruba", "Aruba", null, null, null);

            //var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4342391\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO1_5\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"IPI\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"BK\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL5\",\"Quantity\":5,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL3\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL6\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"PSKAL2\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"DI3\",\"Quantity\":2,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":11,\"ParentElementNumber\":1,\"ProductCode\":\"BF5\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":12,\"ParentElementNumber\":1,\"ProductCode\":\"PSKL1\",\"Quantity\":1,\"Periods\":2,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[]}}";
            var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"2748340\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"MSO365-ESS\",\"Quantity\":3,\"Periods\":12,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":0,\"ParameterName\":\"Office365Username\",\"ParameterValue\":\"666.arubaoffice.it\"}],\"ProductVariantCode\":null}],\"ContractSignatures\":[]}}";
            //var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4342694\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO2_5\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CP1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"MR3\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DX1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"NE2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"SW1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"FW1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"BK\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"CR1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":11,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":12,\"ParentElementNumber\":1,\"ProductCode\":\"DI15\",\"Quantity\":4,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":13,\"ParentElementNumber\":1,\"ProductCode\":\"DE4_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":14,\"ParentElementNumber\":1,\"ProductCode\":\"IP_4\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":15,\"ParentElementNumber\":1,\"ProductCode\":\"BK_9\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":16,\"ParentElementNumber\":1,\"ProductCode\":\"RCI1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":17,\"ParentElementNumber\":1,\"ProductCode\":\"BF3bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":18,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[]}}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            //apiRequest.Body.Order.OrderElements[0].ProvisioningParameters = new List<DTO.OrderElementProvisioningParameter>()
            //{
            //    new DTO.OrderElementProvisioningParameter(){
            //        ParameterName ="Office365Username",
            //        ParameterValue = "Office365test.onmicrosoft.com",
            //        ProvisioningTypeID = 0
            //    }
            //};
            //var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers?serverID=17945&serviceTypeID=1", null);            

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.CommonServices)
                .CallEncodedWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderOffice365",
                new QueryParameter("idOffice365", "3889"));

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PutOrderOffice365Renew()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.ModifiedOrderStatus>("5220130@aruba.it", "7rp78ql0nc", "Aruba", null, null, null);
            apiRequest.Body = new DTO.ModifiedOrderStatus()
            {
                OrderCode = "34183503",
                OrderStatusID = OrderStatus.Cancelled
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.CommonServices)
                .CallEncodedWebApiPut<DTO.ModifiedOrderStatus, string>(apiRequest, "Order", "PutOrderOffice365");

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostOrderDedicatedServerRenew()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("10153647@aruba.it", "FNPE5Gn5at", "Aruba", null, null, null);

            var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"9428955\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"BASIC1_5_19A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"OS1_19A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"DE2_19A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"IP_3\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN3\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"PSKNA6\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"PSKNA1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"PSKNA2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":null,\"ConventionCode\":null,\"SelectedPayment\":null},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null,\"ConventionCode\":null,\"CanExtendIdentity\":null,\"SelectedPayment\":null,\"CustomerInvoiceIdentity\":null}";
            //var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"2748340\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO4_7_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"MR6_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"DI25_15A\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}]}}";
            //var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4342694\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO2_5\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"CP1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"MR3\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"DX1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"NE2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"SW1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":8,\"ParentElementNumber\":1,\"ProductCode\":\"FW1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":9,\"ParentElementNumber\":1,\"ProductCode\":\"BK\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":10,\"ParentElementNumber\":1,\"ProductCode\":\"CR1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":11,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":12,\"ParentElementNumber\":1,\"ProductCode\":\"DI15\",\"Quantity\":4,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":13,\"ParentElementNumber\":1,\"ProductCode\":\"DE4_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":14,\"ParentElementNumber\":1,\"ProductCode\":\"IP_4\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":15,\"ParentElementNumber\":1,\"ProductCode\":\"BK_9\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":16,\"ParentElementNumber\":1,\"ProductCode\":\"RCI1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":17,\"ParentElementNumber\":1,\"ProductCode\":\"BF3bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":18,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[]}}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            //var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers?serverID=17945&serviceTypeID=1", null);            
            //?periods=1&sendMail=True&serverID=27536&serviceTypeId=1 ?periods=1&sendMail=True&serverID=39276&serviceTypeId=1
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers",
                new QueryParameter("serverID", "61223"),
                new QueryParameter("periods", "1"),
                new QueryParameter("serviceTypeID", "1"));


            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetServerDetails()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("10770942@aruba.it", "123456Ab@@", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("10769335@aruba.it", "Password1_", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("10771773@aruba.it", "ciao456trE!", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("10776216@aruba.it", "ArubaAruba1!", "Aruba", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("10776216@aruba.it", "ArubaAruba1!", "Aruba", null, null, null);
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterOrder>("PRSLSD-25460", "123456Ab!", "Aruba", null, null, null, "CLOUD_RSCST");


            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiGet<ReadModel.DedicatedServerDetailsInfo>(apiRequest, "DedicatedServer", "GetServerDetails",
                //new QueryParameter("serverID", "26579"),
                //new QueryParameter("serverId", "50021"));
                new QueryParameter("serverId", "53838"));
            
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetServerDetailsHousing()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("10769335@aruba.it", "Password1_", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiGet<ReadModel.HousingDetailsInfo>(apiRequest, "Housing", "GetServerDetails",
                new QueryParameter("serverId", "4185"));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetLoggedUserInfo()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("2115896@aruba.it", "123aruba", "Aruba", null, null, null);


            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices)
                .CallEncodedWebApiGet<ReadModel.DedicatedServerDetailsInfo>(apiRequest, "DedicatedServer", "GetServerDetails",
                //new QueryParameter("serverID", "26579"),
                new QueryParameter("serverId", "33469"));


            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void PostOrderManagedServer()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("5219291@aruba.it", "123aruba", "Aruba", null, null, null);

            var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4342628\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO1_5\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"DI3\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"OS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"PSKL1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}]}}";
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers", null);

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void Ping()
        {
            var apiRequest = LoginAndGetApiRequest<string>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null);
            apiRequest.Body = "Test";

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<string, bool>(apiRequest, "Monitor", "Ping");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PingVolatile()
        {
            var apiRequest = LoginAndGetApiRequest<string>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null);
            apiRequest.Body = "TestVolatile";

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<string, bool>(apiRequest, "Monitor", "Ping");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostVolatile()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.Dummy>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null);

            apiRequest.IsAsync = true;

            var dummy = new DTO.Dummy();
            dummy.DummyID = 1;
            dummy.Name = "Test";
            dummy.PrefixCode = "X";
            dummy.WaitForSeconds = 5;
            dummy.GenerateTestError = true;
            dummy.StopGenerateTestErrorAtAttemp = 2;
            
            apiRequest.Body = dummy;

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.Dummy, bool?>(apiRequest, "Dummy", "PostVolatile");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostCustomerBirthDataAdmin()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerContactDataBirth>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null);

            var birthData = new DTO.CustomerContactDataBirth()
            {
                CustomerCode = "210",
                BirthCityCode = "A001",
                BirthCountryCode = "IT",
                BirthProvince = "FC",
                BirthDate = new DateTime(1990, 1, 1)
            };

            apiRequest.Body = birthData;

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.CustomerContactDataBirth, bool>(apiRequest, "Customer", "PostCustomerBirthDataAdmin");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetDomainAvailability()
        {
            var apiRequest = LoginAndGetApiRequest("9netoperator", "123aruba", "9NET", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Hosting)
                .CallEncodedWebApiGet<ReadModel.DomainAvailabilityInfo>(apiRequest, "Domain", "GetDomainAvailability",
                new QueryParameter("domainName", "dasrjiwejfdkwejdwekjdwed.it"));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void TestBadRequestInjection()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.SsoRequest>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null);

            var ssoRequestParameter = new DTO.SsoRequestParameter();
            ssoRequestParameter.Name = "domain";
            ssoRequestParameter.Value = "<sciprt>alert();</script>";
            apiRequest.Body = new DTO.SsoRequest()
            {
                CompanyCode = "Aruba",
                BrandCode = "Aruba",
                UserName = "admin-cart@aruba.it",
                SsoType = "carthosting",
                AdditionalParameters = new List<DTO.SsoRequestParameter>() { ssoRequestParameter }
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.SsoRequest, ReadModel.SsoResponse>(apiRequest, "SSO", "PostSsoRequest");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetServiceContractsAdmin()
        {
            var apiRequest = LoginAndGetApiRequest("9netoperator", "123aruba", "9NET", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallEncodedWebApiGet<ReadModel.GetServiceContractsAdminResult>(apiRequest, "ServiceContract", "GetServiceContractsAdmin",
                new QueryParameter("CompanyCode", "9NET"));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetServiceContractDetailAdmin()
        {
            var apiRequest = LoginAndGetApiRequest("9netoperator", "123aruba", "9NET", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallEncodedWebApiGet<ReadModel.ServiceContractDetailAdmin>(apiRequest, "ServiceContract", "GetServiceContractDetailsAdmin",
                new QueryParameter("contractCode", "C00003"),
                new QueryParameter("includeCancelledContractElements", "True"));

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetLegalContractsForOperations()
        {
            var apiRequest = LoginAndGetApiRequest("9netoperator", "123aruba", "9NET", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallEncodedWebApiGet<ReadModel.LegalContract>(apiRequest, "Contract", "GetLegalContractsForOperations",
                new QueryParameter("CompanyCode", "9NET"), new QueryParameter("Operations", ""));


            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetDomains()
        {
            var apiRequest = LoginAndGetApiRequest("9netoperator", "123aruba", "9NET", null, null, null);

            // http://api.aruba.it/e-security/api/Pec/GetDomains?customerCode=&certifiedOnly=false&currentPage=1&pageSize=10
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.ESecurity)
                .CallEncodedWebApiGet<ReadModel.CertifiedDomainInfoResult>(apiRequest, "Pec", "GetDomains",
                new QueryParameter("customerCode", ""),
                new QueryParameter("certifiedOnly", false),
                new QueryParameter("currentPage", 1),
                new QueryParameter("pageSize", 10)
                );

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetLegalContractsForProducts()
        {
            //var apiRequest = LoginAndGetApiRequest("9netoperator", "123aruba", "9NET", null, null, null);
            var apiRequest = LoginAndGetApiRequest("5219291@aruba.it", "123aruba", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallWebApiGet<List<ReadModel.LegalContract>>(apiRequest, "Contract", "GetLegalContractsForProducts", "CompanyCode=Aruba&ProductCodes=PRO1_5,HWNV2,CPNV4,RAMNV3,RAIDNV2,POWNV2,TS1,DI3,BF2bis,OS1");


            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetLegalContractSignaturesAdmin()
        {
            //var apiRequest = LoginAndGetApiRequest("9netoperator", "123aruba", "9NET", null, null, null);

            var apiRequest = LoginAndGetApiRequest("5219291@aruba.it", "123aruba", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallEncodedWebApiGet<List<ReadModel.LegalContract>>(apiRequest, "Contract", "GetLegalContractSignaturesAdmin",
                new QueryParameter("CompanyCode", "Aruba"), new QueryParameter("signatureEmail", "test.dev@staff.aruba.it"));


            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostOrderWebSol()
        {
            /*
            var json = "{	\"OrderCustomerIdentities\": [{		\"ExistingCustomerIdentityID\": 56,		\"Contacts\": null	}],	\"OwnerData\": {		\"Email\": \"mm@mm.mm\",		\"SecondaryEmail\": null,		\"Gender\": \"\u0000\",		\"FirstName\": \"adsadsasdsd\",		\"LastName\": \"fsdsafdsafd\",		\"BusinessName\": null,		\"StreetAddress\": \"dsdfsfds\",		\"StreetNumber\": null,		\"ZipCode\": \"12345\",		\"CityCode\": null,		\"City\": \"saasasd\",		\"CoutryCode\": \"AR\",		\"PhoneNumber\": {			\"Prefix\": \"+93\",			\"Number\": \"1234567890\"		},		\"MobilePhoneNumber\": {			\"Prefix\": \"+39\",			\"Number\": \"1234567890\"		},		\"FaxNumber\": {			\"Prefix\": \"+93\",			\"Number\": \"1234567890\"		},		\"BirthDate\": \"1990-01-01T00:00:00\",		\"FiscalCode\": \"SFASASASA\",		\"VatNumber1\": null,		\"VatNumber2\": null,		\"Province\": null,		\"ProvinceCode\": null,		\"IdentificationDocumentValidFromDate\": null,		\"IdentificationDocumentValidToDate\": null,		\"CertifiedEmail\": null,		\"IdentificationDocumentCertificationAuthority\": null,		\"DocumentTypeID\": 0,		\"IdentificationDocumentNumber\": null,		\"BirthCity\": null,		\"BirthCityCode\": null,		\"BirthProvince\": null,		\"BirthProvinceCode\": null,		\"BirthCountryCode\": null,		\"IdentityType\": 5,		\"Notes\": null,		\"Skype\": null,		\"Facebook\": null,		\"Twitter\": null,		\"DataExtension\": {			\"OwnerTypeID\": 1,			\"EmailTransferProc\": \"mailDiTrasferimento@mail.com\",			\"PreferenceLanguage\": \"IT\"		}	},	\"OwnerDataLegalRepresentative\": null,	\"Order\": {		\"CustomerID\": 2694739,		\"CustomerIdentityIDs\": null,		\"CompanyID\": 4,		\"BrandID\": 1,		\"PriceListCode\": \"Default\",		\"OrderStatusID\": 1,		\"BillingStatusID\": 1,		\"ProcessedOnUtc\": \"2014-09-26T15:33:47.3179338Z\",		\"CurrencyID\": 2,		\"TotalPriceBeforeVat\": 48.85,		\"TotalPriceWithVat\": 48.85,		\"OrderElements\": [{			\"ElementNumber\": 1,			\"ParentElementNumber\": null,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"DOM-REDIRECT\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 12.0,			\"TotalPriceWithVat\": 12.0,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 3,				\"ParameterName\": \"URL\",				\"ParameterValue\": \"www.mioREdirect.com\"			}],			\"ProductVariantCode\": null		},		{			\"ElementNumber\": 2,			\"ParentElementNumber\": 1,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"WS-REG-NAME\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 0.0,			\"TotalPriceWithVat\": 0.0,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 1,				\"ParameterName\": \"DomainName\",				\"ParameterValue\": \"dsadaasdasd.name\"			}],			\"ProductVariantCode\": \"NAME\"		},		{			\"ElementNumber\": 3,			\"ParentElementNumber\": null,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"DOM-ALIAS\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 0.0,			\"TotalPriceWithVat\": 0.0,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 14,				\"ParameterName\": \"Host\",				\"ParameterValue\": \"www.dsadaasdasd.name\"			}],			\"ProductVariantCode\": null		},		{			\"ElementNumber\": 4,			\"ParentElementNumber\": 3,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"WS-REG-COM\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 7.37,			\"TotalPriceWithVat\": 7.37,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 1,				\"ParameterName\": \"DomainName\",				\"ParameterValue\": \"dsadaasdasd.name\"			}],			\"ProductVariantCode\": null		},		{			\"ElementNumber\": 5,			\"ParentElementNumber\": null,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"DOM-ALIAS\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 0.0,			\"TotalPriceWithVat\": 0.0,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 14,				\"ParameterName\": \"Host\",				\"ParameterValue\": \"www.dsadaasdasd.name\"			}],			\"ProductVariantCode\": null		},		{			\"ElementNumber\": 6,			\"ParentElementNumber\": 5,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"WS-REG-NET\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 7.37,			\"TotalPriceWithVat\": 7.37,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 1,				\"ParameterName\": \"DomainName\",				\"ParameterValue\": \"dsadaasdasd.name\"			}],			\"ProductVariantCode\": null		},		{			\"ElementNumber\": 7,			\"ParentElementNumber\": null,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"DOM-ALIAS\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 0.0,			\"TotalPriceWithVat\": 0.0,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 14,				\"ParameterName\": \"Host\",				\"ParameterValue\": \"www.dsadaasdasd.name\"			}],			\"ProductVariantCode\": null		},		{			\"ElementNumber\": 8,			\"ParentElementNumber\": 7,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"WS-REG-ORG\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 7.37,			\"TotalPriceWithVat\": 7.37,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 1,				\"ParameterName\": \"DomainName\",				\"ParameterValue\": \"dsadaasdasd.name\"			}],			\"ProductVariantCode\": null		},		{			\"ElementNumber\": 9,			\"ParentElementNumber\": null,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"DOM-ALIAS\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 0.0,			\"TotalPriceWithVat\": 0.0,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 14,				\"ParameterName\": \"Host\",				\"ParameterValue\": \"www.dsadaasdasd.name\"			}],			\"ProductVariantCode\": null		},		{			\"ElementNumber\": 10,			\"ParentElementNumber\": 9,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"WS-REG-BIZ\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 7.37,			\"TotalPriceWithVat\": 7.37,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 1,				\"ParameterName\": \"DomainName\",				\"ParameterValue\": \"dsadaasdasd.name\"			}],			\"ProductVariantCode\": null		},		{			\"ElementNumber\": 11,			\"ParentElementNumber\": null,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"DOM-ALIAS\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 0.0,			\"TotalPriceWithVat\": 0.0,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 14,				\"ParameterName\": \"Host\",				\"ParameterValue\": \"www.dsadaasdasd.name\"			}],			\"ProductVariantCode\": null		},		{			\"ElementNumber\": 12,			\"ParentElementNumber\": 11,			\"ContractID\": null,			\"ContractElementID\": null,			\"ProductCode\": \"WS-REG-INFO\",			\"PriceListElementID\": 96,			\"Quantity\": 1,			\"Periods\": 12,			\"TotalPriceBeforeVat\": 7.37,			\"TotalPriceWithVat\": 7.37,			\"VatRateID\": 2,			\"ProvisioningParameters\": [{				\"ProvisioningTypeID\": 1,				\"ParameterName\": \"DomainName\",				\"ParameterValue\": \"dsadaasdasd.name\"			}],			\"ProductVariantCode\": null		}],		\"ContractSignatures\": []	}}";
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("9netoperator", "123aruba", "9NET", null, null, null);
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            apiRequest.Body.Order.CustomerCode = "SC-0000000001";
            */

            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("N20017", "123aruba", "9NET", null, null, null);
            apiRequest.Body = MockupFactory.GetFakeFrontEndCustomerOrder();
            var json = "{\"OrderCustomerIdentities\":[{\"ExistingCustomerIdentityID\":null,\"Contacts\":{\"SubjectLegalTypeID\":1,\"Email\":\"test.dev@staff.aruba.it\",\"SecondaryEmail\":null,\"Gender\":\"M\",\"FirstName\":\"massimiliano\",\"LastName\":\"rossi\",\"BusinessName\":null,\"StreetAddress\":\"VIA TONNARA 200\",\"StreetNumber\":\"12\",\"ZipCode\":null,\"CityCode\":\"G224\",\"City\":\"Padova\",\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+48\",\"Number\":\"0575/1939531\"},\"MobilePhoneNumber\":{\"Prefix\":\"+48\",\"Number\":\"0575/1939531\"},\"FaxNumber\":{\"Prefix\":\"+48\",\"Number\":\"425422994\"},\"BirthDate\":\"1947-09-12T00:00:00\",\"FiscalCode\":\"RGZDVD74T16C621T\",\"VatNumber1\":null,\"VatNumber2\":\"\",\"Province\":\"Alessandria\",\"ProvinceCode\":\"AL\",\"IdentificationDocumentValidFromDate\":null,\"IdentificationDocumentValidToDate\":null,\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":0,\"IdentificationDocumentNumber\":null,\"BirthCity\":\"Tagliolo-Belforte\",\"BirthCityCode\":\"L028\",\"BirthProvince\":\"Alessandria\",\"BirthProvinceCode\":\"AL\",\"BirthCountryCode\":\"IT\",\"IdentityType\":5,\"Notes\":null,\"Skype\":\"skype_login\",\"Facebook\":\"fb.login\",\"Twitter\":\"twitter_login\",\"DataExtension\":{\"OwnerTypeID\":1,\"EmailTransferProc\":\"\",\"PreferenceLanguage\":\"\"}}}],\"OwnerData\":{\"SubjectLegalTypeID\":1,\"Email\":\"d@mail.com\",\"SecondaryEmail\":null,\"Gender\":\"\u0000\",\"FirstName\":\"Marco\",\"LastName\":\"dsadsad\",\"BusinessName\":null,\"StreetAddress\":\"3434234234\",\"StreetNumber\":null,\"ZipCode\":\"00007\",\"CityCode\":\"I119\",\"City\":null,\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"123456\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"1234567890\"},\"FaxNumber\":{\"Prefix\":\"+39\",\"Number\":\"123456\"},\"BirthDate\":\"1990-01-01T00:00:00\",\"FiscalCode\":\"NNCTMS96R23D6666\",\"VatNumber1\":null,\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":\"BR\",\"IdentificationDocumentValidFromDate\":null,\"IdentificationDocumentValidToDate\":null,\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":0,\"IdentificationDocumentNumber\":null,\"BirthCity\":null,\"BirthCityCode\":null,\"BirthProvince\":null,\"BirthProvinceCode\":null,\"BirthCountryCode\":null,\"IdentityType\":5,\"Notes\":null,\"Skype\":null,\"Facebook\":null,\"Twitter\":null,\"DataExtension\":{\"OwnerTypeID\":1,\"EmailTransferProc\":\"mailDiTrasferimento@mail.com\",\"PreferenceLanguage\":\"IT\"}},\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"SC-0000000025\",\"CompanyCode\":\"9NET\",\"BrandCode\":\"WebSolutions\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"DOM-REDIRECT\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":3,\"ParameterName\":\"URL\",\"ParameterValue\":\"wewdw.com\"}],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"WS-REG-COM\",\"Quantity\":1,\"Periods\":12,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"DomainName\",\"ParameterValue\":\"test.com\"}],\"ProductVariantCode\":\"COM\"}],\"ContractSignatures\":[{\"ContractCode\":\"PEC-CON\",\"IsSigned\":true},{\"ContractCode\":\"HST-OPEN\",\"IsSigned\":true}]}}";
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);


            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "order", "PostOrder");

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void PutWebSolOrder()
        {

            var apiRequest = LoginAndGetApiRequest<DTO.ModifiedOrderStatus>("N20017", "123aruba", "9NET", null, null, null);

            apiRequest.Body = new DTO.ModifiedOrderStatus()
            {
                OrderCode = "01/2014/00001",
                OrderStatusID = OrderStatus.Cancelled
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPut<DTO.ModifiedOrderStatus, bool>(apiRequest, "order", "PutOrder", "validateOnly=false");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        private static void TestLogins()
        {
            {
                var userAuthData = new DTO.UserAuthData();
                userAuthData.Login = "ARU-21887";
                userAuthData.Password = "123456Ab";
                userAuthData.CompanyCode = "ARUBA";
                userAuthData.Provider = ReadModel.AUTH.AuthProviders.AuthProvider_Cloud;

                var apiRequest = LoginAndGetApiRequest(userAuthData);

                var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.DummyInfo>(apiRequest, "Dummy", "Get");

            }

            {
                var userAuthData = new DTO.UserAuthData();
                userAuthData.Login = "891296@aruba.it";
                userAuthData.Password = "123456Ab";
                userAuthData.CompanyCode = "ARUBA";

                var apiRequest = LoginAndGetApiRequest(userAuthData);

                var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.DummyInfo>(apiRequest, "Dummy", "Get");

            }



            //var aru1 = LoginAndGetApiRequest(GetUserAuthData("admin-cart@aruba.it", "123aruba", "ARUBA", null, null, null));

            //var aru2 = LoginAndGetApiRequest(GetUserAuthData("5219291@aruba.it", "123aruba", "ARUBA", null, null, null));

            //var aru3 = LoginAndGetApiRequest(GetUserAuthData("-2860687@aruba.it", "123aruba", "ARUBA", null, null, null));


            //var x = LoginAndGetApiRequest(GetUserAuthData("anonymous@9net.it", "123aruba", "9NET", null, null, null));

            //var x2 = LoginAndGetApiRequest(GetUserAuthData("9netoperator", "123aruba", "9NET", null, null, null));

            ////var x3 = LoginAndGetApiRequest(GetUserAuthData("gianni.mancini@aruba.it", "123aruba", "9NET", null, null, null));



            //var x6 = LoginAndGetApiRequest(GetUserAuthData("N20014", "123aruba", "9NET", null, null, null));

        }

        static void PostCustomDummy()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.Dummy>("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null);

            apiRequest.Body = new DTO.Dummy() { DummyID = 1, Name = "Test", PrefixCode = "x" };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Delivery).CallWebApiPost<DTO.Dummy, ReadModel.DummyInfo>(apiRequest, "dummy", "PostCustom");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetCustomers()
        {
            var apiRequest = LoginAndGetApiRequest("9netoperator", "123aruba", "9NET", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallWebApiGet<ReadModel.GetCustomersResult>(apiRequest, "Customer", "GetCustomers", "currentPage=2&pageSize=10&firstName=&lastName=&userName=N20017&fiscalCode=&vatNumber=&zipCode=&streetAddress=&phoneNumber=&mobilePhoneNumber=&email=&brandCode=&customerTypeID=&registerDateMin=&registerDateMax=&countryID=&provinceID=&cityID=&cityName=&companyCode=&priceListCode=&sortBy=&sortMode=");


            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void TestNewEmail()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("5219291@aruba.it", "123aruba", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.MailboxData, string>
                (new ApiRequest<DTO.MailboxData>(apiRequest, new DTO.MailboxData() { CreateMailbox = false, OrderId = 4733851 }), "Customer", "PostNewEmail");

        }

        static void PostSpidOrder()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>(GetUserAuthData("7422565@aruba.it", "4n0Aw76LBt", "Aruba", null, null, null));
            var json = "{\"OrderCustomerIdentities\":null,\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"7664474\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"SPID_IDENTITY_LEGAL\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[{\"ProvisioningTypeID\":1,\"ParameterName\":\"SPID_IDENTIFICATION_TYPE\",\"ParameterValue\":\"SPID_IDENTIFICATION_SIGNATURE\"}],\"ProductVariantCode\":\"\"},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_OTP_MOBILE\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"SPID_L3_ASSOCIATION\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":\"\"}],\"VoucherCode\":null,\"ContractSignatures\":[{\"ContractCode\":\"ESEC_SPID_VESS\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1},{\"ContractCode\":\"ESEC_SPID_CGC\",\"IsSigned\":true,\"Language\":\"it\",\"Version\":1}]},\"ShipmentDetail\":null,\"ForceDefaultVatRate\":null}";
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.ESecurity)
                .CallWebApiPost<Aruba.Business.DTO.CustomerOrder, Aruba.Business.ReadModel.ESecurityOrderResult>(apiRequest, "Order", "PostOrderESecurity", "validateOnly=false");
        }

        static void GetGdprContracts()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("3496429@aruba.it", "123aruba", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallWebApiGet<List<ReadModel.GdprContractSignature>>(apiRequest, "Contract", "GetGdprLegalContracts", "serviceCode=SD", "subjectTypeId=1", "languageIsoCode=it-IT");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostCustomer()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("anonymous@9net.it", "123aruba", "9NET", null, null, null));

            var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            //apiRequest.Body = MockupFactory.GetFakeIndividualCustomerRandomEx();
            //apiRequest.Body.CompanyCode = "9NET";
            //apiRequest.Body.BrandCode = "WebSOlutions";

            //apiRequest.Body.ContactData.FirstName = "";
            //apiRequest.Body.ContactData.LastName = "";
            //apiRequest.Body.ContactData.BusinessName = "";


            //var json = "{\"ContactData\":{\"SubjectLegalTypeID\":3,\"Email\":\"tommaso.innocenti@staff.aruba.it\",\"SecondaryEmail\":null,\"Gender\":\"m\",\"FirstName\":null,\"LastName\":null,\"BusinessName\":null,\"StreetAddress\":\"gnsfgnfgnd\",\"StreetNumber\":null,\"ZipCode\":\"52100\",\"CityCode\":\"A390\",\"City\":\"Arezzo\",\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"123456789\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"987654321\"},\"FaxNumber\":{\"Prefix\":\"+39\",\"Number\":null},\"BirthDate\":\"2000-01-01T00:00:00\",\"FiscalCode\":\"02233570130\",\"VatNumber1\":\"02233570130\",\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":\"AR\",\"IdentificationDocumentValidFromDate\":\"2000-01-01T00:00:00\",\"IdentificationDocumentValidToDate\":null,\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":1,\"IdentificationDocumentNumber\":\"\",\"BirthCity\":null,\"BirthCityCode\":null,\"BirthProvince\":null,\"BirthProvinceCode\":null,\"BirthCountryCode\":null,\"IdentityType\":0,\"Notes\":null,\"Skype\":null,\"Facebook\":null,\"Twitter\":null,\"DataExtension\":null},\"LegaleRepresentative\":{\"SubjectLegalTypeID\":0,\"Email\":\"tommaso.innocenti@staff.aruba.it\",\"SecondaryEmail\":null,\"Gender\":\"m\",\"FirstName\":\"Tommaso\",\"LastName\":\"Innocenti\",\"BusinessName\":null,\"StreetAddress\":\"via puppa 62\",\"StreetNumber\":null,\"ZipCode\":\"52100\",\"CityCode\":\"A390\",\"City\":\"Arezzo\",\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"12345678\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"12345678\"},\"FaxNumber\":{\"Prefix\":\"+39\",\"Number\":null},\"BirthDate\":\"1980-03-03T00:00:00\",\"FiscalCode\":\"NNCTMS80C03D612S\",\"VatNumber1\":null,\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":\"AR\",\"IdentificationDocumentValidFromDate\":\"1900-01-01T00:00:00\",\"IdentificationDocumentValidToDate\":null,\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":0,\"IdentificationDocumentNumber\":null,\"BirthCity\":\"Firenze\",\"BirthCityCode\":\"D612\",\"BirthProvince\":null,\"BirthProvinceCode\":\"FI\",\"BirthCountryCode\":\"IT\",\"IdentityType\":0,\"Notes\":null,\"Skype\":null,\"Facebook\":null,\"Twitter\":null,\"DataExtension\":null},\"BrandCode\":\"WebSolutions\",\"CompanyCode\":\"9NET\",\"PaymentTypeId\":null,\"AutomaticRenew\":false,\"FullFillmentAutomaticRenew\":false,\"ContractSignatures\":null}";

            var json = "{\"ContactData\":{\"SubjectLegalTypeID\":1,\"Email\":\"a.caselli@fastcode.it\",\"SecondaryEmail\":null,\"Gender\":null,\"FirstName\":\"Cattavasa\",\"LastName\":\"Lissu\",\"BusinessName\":null,\"StreetAddress\":\"strada putamusa, 701\",\"StreetNumber\":null,\"ZipCode\":\"11111\",\"CityCode\":\"L280\",\"City\":\"Torre Santa Susanna\",\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"1111111111\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"1111111111\"},\"FaxNumber\":{\"Prefix\":\"+39\",\"Number\":\"\"},\"BirthDate\":\"1900-01-01T00:00:00\",\"FiscalCode\":\"LSSCTV37E70F496K\",\"VatNumber1\":null,\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":\"BR\",\"IdentificationDocumentValidFromDate\":null,\"IdentificationDocumentValidToDate\":null,\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":0,\"IdentificationDocumentNumber\":null,\"BirthCity\":null,\"BirthCityCode\":null,\"BirthProvince\":null,\"BirthProvinceCode\":null,\"BirthCountryCode\":null,\"IdentityType\":0,\"Notes\":null,\"Skype\":null,\"Facebook\":null,\"Twitter\":null,\"DataExtension\":null},\"LegaleRepresentative\":null,\"SecretAnswer\":null,\"BrandCode\":\"Aruba\",\"CompanyCode\":\"Aruba\",\"PaymentTypeId\":null,\"AutomaticRenew\":false,\"FullFillmentAutomaticRenew\":false,\"ProvenienceType\":1,\"GdprParameters\":{\"GdprContractsRequestParameters\":{\"LanguageIsoCode\":\"it-IT\",\"SubjectLegalType\":1,\"ServiceCode\":\"ACCOUNT\",\"CoutryCode\":\"IT\"},\"GdprContractSignatures\":[{\"ChannelType\":1,\"ContractTypeCode\":\"T\",\"ContractId\":377,\"IsSigned\":true},{\"ChannelType\":1,\"ContractTypeCode\":\"PRGUIDES\",\"ContractId\":382,\"IsSigned\":true},{\"ChannelType\":1,\"ContractTypeCode\":\"PRSURV\",\"ContractId\":383,\"IsSigned\":true},{\"ChannelType\":1,\"ContractTypeCode\":\"OFSOC\",\"ContractId\":381,\"IsSigned\":false}]},\"NewMailbox\":null,\"CreateNewMailbox\":false,\"CommLanguage\":\"it\",\"IsVatFree\":null,\"IsVatNumberNotAvailable\":null,\"RequestDevice\":\"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/94.0.4606.71 Safari/537.36 Edg/94.0.992.38\"}";
            
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            apiRequest.Body.ProvenienceType = null;
            apiRequest.Body.ProvenienceType = (int)DTO.Enums.ProvenienceType.Default;
            apiRequest.Body.ProvenienceType = (int)DTO.Enums.ProvenienceType.Account;
            apiRequest.Body.ProvenienceType = (int)DTO.Enums.ProvenienceType.Cart;
            apiRequest.Body.ContactData.FirstName = "Tozzora";
            apiRequest.Body.ContactData.LastName = "Sillelele";
            apiRequest.Body.ContactData.Email = "m.pagliarani@fastcode.it";
            apiRequest.Body.ContactData.FiscalCode = "SLLTZR59R61G932B";
            //apiRequest.Body.ProvenienceType = (int)DTO.Enums.ProvenienceType.CartSMS;

            //apiRequest.Body.ContactData.Email = "teststaging@staff.aruba.it";
            //apiRequest.Body.CreateNewMailbox = true;
            //apiRequest.Body.NewMailbox = new DTO.CustomerNewMailboxData()
            //{
            //    MailboxName = "ciccio57",
            //    Password = new SecureString("miaosdff2344")
            //};

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallWebApiPost<Aruba.Business.DTO.Customer, ReadModel.CustomerInfo>(apiRequest, "customer", "PostCustomer", "validateOnly=false");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetCustomer()
        {

            //var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("5219291@aruba.it", "3ila6t21f8", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("5219291@aruba.it", "123aruba", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("24884@aruba.it", "123aruba", "Aruba", null, null, null));


            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.CustomerInfo>(apiRequest, "customer", "Get", "customerCode=1020984&companyCode=");

        }

        static void SendOtp()
        {
            
            var apiRequest = LoginAndGetApiRequest<DTO.SendOtpRequest>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            apiRequest.Body = new DTO.SendOtpRequest()
            {
                Channel = "m.pagliarani@fastcode.it",
                ChannelType = OtpChannelType.Email,
                Username = null
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.SendOtpRequest, ReadModel.SendOtpResponse>(apiRequest, "Otp", "PostSendOtp");
        }

        static void CheckOtp()
        {
            var authRequestId = "5f3fd508-9805-4dde-a527-87a746d00ff0";
            var verificationCode = "653550";
            var apiRequest = LoginAndGetApiRequest<DTO.CheckOtpRequest>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            apiRequest.Body = new DTO.CheckOtpRequest()
            {
                AuthRequestId = authRequestId,
                Username = null,
                VerificationCode = verificationCode
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.CheckOtpRequest, ReadModel.CheckOtpResponse>(apiRequest, "Otp", "PostCheckOtp");
        }

        static void ChangeDataNoAuth_GetRequests()
        {

            //var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("5219291@aruba.it", "3ila6t21f8", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("5219291@aruba.it", "123aruba", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));


            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator).CallWebApiGet<PaginatedResult<ReadModel.RequestChangeDataNoAuth>>(apiRequest, "ChangeDataNoAuth", "GetRequests?pageSize=50&sortBy=dateIns&sortType=desc&pageNum=1&practiceId=PCS1117");

        }

        static void GetCustomerModules()
        {
            //string username = "10769333@aruba.it";
            //string password = "123456Ab$$";

            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770945@aruba.it", "K\\2!+4\\vt]ih", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<PaginatedResult<ReadModel.MyDatacenterModule>>(apiRequest, "MyDatacenter", "GetCustomerModules", "sortBy=Id&sortMode=&currentPage=1&pageSize=200&pageNum=1");
        }

        static void IsCustomerMyDatacenterMigrated()
        {
            //string username = "10769333@aruba.it";
            //string password = "123456Ab$$";

            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770945@aruba.it", "K\\2!+4\\vt]ih", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<bool>(apiRequest, "MyDatacenter", "IsCustomerMyDatacenterMigrated", "loginid=10050142");
        }


        static void GetCustomerSummary()
        {
            //string username = "10769333@aruba.it";
            //string password = "123456Ab$$";

            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770945@aruba.it", "K\\2!+4\\vt]ih", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10765174@aruba.it", "123456Aruba", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.CustomerSummaryResult>(apiRequest, "Customer", "GetCustomerSummary", "customerCode=9741334&serviceTypes=7,61,11,1,2,6,20,21,22,13,14,15,5,9,91");
        }


        //public ApiResponse<PaginatedResult<DataCenter>> GetCustomerDataCenters(string moduleName, string sortBy, string sortMode, Nullable<int> currentPage, Nullable<int> pageSize, Nullable<int> pageNum)
        static void GetCustomerDataCenters()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770945@aruba.it", "K\\2!+4\\vt]ih", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<PaginatedResult<ReadModel.MyDataCenterProject>>(apiRequest, "MyDatacenter", "GetCustomerModules", "sortBy=Id&sortMode=&currentPage=1&pageSize=5&pageNum=1");
        }

        //        public ApiResponse<SwitchDetailsInfo> GetSwitchDetail(int idSwitch)
        static void GetSwitchDetail()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770945@aruba.it", "K\\2!+4\\vt]ih", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.DedicatedServerSwitchDetailsInfo>(apiRequest, "DedicatedServerSwitch", "GetSwitchDetail", "idSwitch=10");
        }

        //        public ApiResponse<DedicatedServerBoxStorageDetailsInfo> GetBoxStorageDetail(int idBoxStorage)
        static void GetBoxStorageDetail()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("13391311@aruba.it", "Testprova1234!", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.DedicatedServerBoxStorageDetailsInfo>(apiRequest, "DedicatedServerBoxStorage", "GetBoxStorageDetail", "idBoxStorage=266");
        }
        static void RevokeSmartStorage()
        {

            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageSetServiceDisposedParameter>(GetUserAuthData("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("13391311@aruba.it", "Testprova1234!", "Aruba", null, null, null));
            apiRequest.Body = new MyDatacenterBoxStorageSetServiceDisposedParameter() { ServiceType =  MyDatacenterModuleType.BoxStorage, ServiceID = 208 };
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPut<MyDatacenterBoxStorageSetServiceDisposedParameter, bool>(apiRequest, "DedicatedServerBoxStorage","SpianaBoxStorageServiceAdmin");
        }
        static void GetBoxStorageDatasets()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<ReadModel.DedicatedServerBoxStorageDataset>>(apiRequest, "DedicatedServerBoxStorage", "GetBoxStorageDatasets", "idBoxStorage=3");
        }

        static void GetBoxStorageServicesConfiguration()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<ReadModel.DedicatedServerBoxStorageService>>(apiRequest, "DedicatedServerBoxStorage", "GetBoxStorageServicesConfiguration", "idBoxStorage=186");
        }

        
        static void GetBoxStorageConfigurationAdmin()
        {
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.DedicatedServerBoxStorageConfiguration>(apiRequest, "DedicatedServerBoxStorage", "GetBoxStorageConfigurationAdmin", "idBoxStorage=203");
        }

        static void SetBoxStoragePassword()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageSetPasswordParameter>(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));
            apiRequest.Body = new DTO.MyDatacenterBoxStorageSetPasswordParameter()
            {
                IdBoxStorage = 3,
                Password = new SecureString("123456Ab", false)
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.MyDatacenterBoxStorageSetPasswordParameter, bool>(apiRequest, "DedicatedServerBoxStorage", "SetBoxStoragePassword");
        }


        static void EnableBoxStorageService(int idBoxStorage, DedicatedServerBoxStorageServiceType service, bool enable)
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageEnableServiceParameter>(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageEnableServiceParameter>(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));

            apiRequest.Body = new DTO.MyDatacenterBoxStorageEnableServiceParameter()
            {
                Enable = enable,
                IdBoxStorage = idBoxStorage,
                ServiceType = service
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.MyDatacenterBoxStorageEnableServiceParameter, bool>(apiRequest, "DedicatedServerBoxStorage", "EnableBoxStorageService");
        }

        static void DeleteBoxStorageSnapshot()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CloudDcsDeleteSmartStorageSnapshot>(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));
            apiRequest.Body = new DTO.CloudDcsDeleteSmartStorageSnapshot()
            {
                 Id = 111, SnapshotId = "1111"
                //Enable = false,
                //IdBoxStorage = 169,
                //ServiceType = DedicatedServerBoxStorageServiceType.WebDav
            };

            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CloudDcsDeleteSmartStorageSnapshot, bool>(apiRequest, "CloudDcsSmartStorages", "PostDeleteSnapshot");

        }

        static void DisableBoxStorageService()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageEnableServiceParameter>(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));
            apiRequest.Body = new DTO.MyDatacenterBoxStorageEnableServiceParameter()
            {
                Enable = false,
                IdBoxStorage = 169,
                ServiceType = DedicatedServerBoxStorageServiceType.WebDav
            };

            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.MyDatacenterBoxStorageEnableServiceParameter, bool>(apiRequest, "DedicatedServerBoxStorage", "EnableBoxStorageService");
        }
        static void CreateBoxStorageDataset(string name)
        {
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageCreateDatasetParameter>(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageCreateDatasetParameter>(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));

            apiRequest.Body = new DTO.MyDatacenterBoxStorageCreateDatasetParameter()
            {
                IdBoxStorage = 3,
                DatasetName = name
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.MyDatacenterBoxStorageCreateDatasetParameter, bool>(apiRequest, "DedicatedServerBoxStorage", "CreateBoxStorageDataset");
        }

        static void DeleteBoxStorageDataset(string name)
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageDeleteDatasetParameter>(GetUserAuthData("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageDeleteDatasetParameter>(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageDeleteDatasetParameter>(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            apiRequest.Body = new DTO.MyDatacenterBoxStorageDeleteDatasetParameter()
            {
                IdBoxStorage = 203,
                DatasetId = name
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPut<DTO.MyDatacenterBoxStorageDeleteDatasetParameter, bool>(apiRequest, "DedicatedServerBoxStorage", "DeleteBoxStorageDataset");
        }


        static void GetBoxStorageSnapshots()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<ReadModel.DedicatedServerBoxStorageSnapshot>>(apiRequest, "DedicatedServerBoxStorage", "GetBoxStorageSnapshots", "idBoxStorage=3");
        }

        static void GetBoxStorageSnapshotTasks()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<ReadModel.DedicatedServerBoxStorageSnapshotTask>>(apiRequest, "DedicatedServerBoxStorage", "GetBoxStorageSnapshotTasks", "idBoxStorage=3");
        }

        static void GetBoxStorageSnapshotsInfo()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageCreateSnapshotParameter>(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.DedicatedServerBoxStorageSnapshotsInfo>(apiRequest, "DedicatedServerBoxStorage", "GetBoxStorageSnapshotsInfo", "idBoxStorage=203");
        }

        static void GetBoxStorageStats()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageCreateSnapshotParameter>(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.DedicatedServerBoxStorageStats>(apiRequest, "DedicatedServerBoxStorage", "GetBoxStorageStats", "idBoxStorage=3");
            var test = JsonConvert.SerializeObject(result.Body);
        }

        static void CreateBoxStorageSnapshot(string datasetName)
        {
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageCreateSnapshotParameter>(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageCreateSnapshotParameter>(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));
            apiRequest.Body = new DTO.MyDatacenterBoxStorageCreateSnapshotParameter()
            {
                IdBoxStorage = 186,
                DatasetName = datasetName
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.MyDatacenterBoxStorageCreateSnapshotParameter, bool>(apiRequest, "DedicatedServerBoxStorage", "CreateBoxStorageSnapshot");
        }

        static void CreateBoxStorageSnapshotTask(string datasetName)
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageCreateSnapshotTaskParameter>(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageCreateSnapshotTaskParameter>(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));

            apiRequest.Body = new DTO.MyDatacenterBoxStorageCreateSnapshotTaskParameter()
            {
                IdBoxStorage = 169,
                Enabled = false,
                DatasetName = datasetName,
                LifeTimeValue = 5,
                LifeTimeUnit = DTO.Enums.LifeTimeUnits.DAY,
                SnapshotSchedule = new DTO.MyDatacenterBoxStorageSnapshotTaskSchedule()
                {
                    Hours = 10,
                    Minutes = 0,
                    DayOfMonth = null,
                    DayOfWeek = null,
                    Month = null,
                }
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.MyDatacenterBoxStorageCreateSnapshotTaskParameter, bool>(apiRequest, "DedicatedServerBoxStorage", "CreateBoxStorageSnapshotTask");
        }

        static void RestoreBoxStorageSnapshot(string snapshotId)
        {
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageRestoreSnapshotParameter>(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            apiRequest.Body = new DTO.MyDatacenterBoxStorageRestoreSnapshotParameter()
            {
                IdBoxStorage = 3,
                SnapshotId = snapshotId
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPut<DTO.MyDatacenterBoxStorageRestoreSnapshotParameter, bool>(apiRequest, "DedicatedServerBoxStorage", "RestoreBoxStorageSnapshot");
        }

        static void DeleteBoxStorageSnapshot(string snapshotId)
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageDeleteSnapshotParameter>(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageDeleteSnapshotParameter>(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            apiRequest.Body = new DTO.MyDatacenterBoxStorageDeleteSnapshotParameter()
            {
                IdBoxStorage = 186,
                SnapshotId = snapshotId
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPut<DTO.MyDatacenterBoxStorageDeleteSnapshotParameter, bool>(apiRequest, "DedicatedServerBoxStorage", "DeleteBoxStorageSnapshot");
        }

        static void DeleteCloudDcsSmartStorageSnapshot(string snapshotId)
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageDeleteSnapshotParameter>(GetUserAuthData("10769335@aruba.it", "Password1_", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest<DTO.CloudDcsDeleteSmartStorageSnapshot>(GetUserAuthData("10850740@aruba.it", "12345$Dev$", "Aruba", null, null, null));
            apiRequest.Body = new DTO.CloudDcsDeleteSmartStorageSnapshot()
            {
                Id = 245,
                SnapshotId = snapshotId
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CloudDcsDeleteSmartStorageSnapshot, bool>(apiRequest, "CloudDcsSmartStorages", "PostDeleteSnapshot");
            if (!result.Success)
            {
                throw new Exception("Error on result");
            }
        }

        static void DeleteBoxStorageSnapshotTask(int snapshotTaskId)
        {
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageDeleteSnapshotTaskParameter>(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            apiRequest.Body = new DTO.MyDatacenterBoxStorageDeleteSnapshotTaskParameter()
            {
                IdBoxStorage = 3,
                SnapshotTaskId = snapshotTaskId
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPut<DTO.MyDatacenterBoxStorageDeleteSnapshotTaskParameter, bool>(apiRequest, "DedicatedServerBoxStorage", "DeleteBoxStorageSnapshotTask");
        }

        static void DisableBoxStorageSnapshotTask(int snapshotTaskId)
        {
            var apiRequest = LoginAndGetApiRequest<DTO.MyDatacenterBoxStorageEnableSnapshotTaskParameter>(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            apiRequest.Body = new DTO.MyDatacenterBoxStorageEnableSnapshotTaskParameter()
            {
                IdBoxStorage = 3,
                SnapshotTaskId = snapshotTaskId,
                Enable = true
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPut<DTO.MyDatacenterBoxStorageEnableSnapshotTaskParameter, bool>(apiRequest, "DedicatedServerBoxStorage", "EnableBoxStorageSnapshotTask");
        }


        static void GetMyDatacenterFastRenewModulesDetailsByModuleId()
        {
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10769333@aruba.it", "123456Ab$$", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.DedicatedServerBoxStorageDetailsInfo>(apiRequest, "MyDatacenter", "GetMyDatacenterFastRenewModulesDetailsByModuleId", "moduleTypeId=5&moduleId=125");
        }

        //        public ApiResponse<FirewallDetailsInfo> GetFirewallDetail(int idFirewall)
        static void GetFirewallDetail()
        {
            int idFirewall = 49;
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.DedicatedServerFirewallDetailsInfo>(apiRequest, "DedicatedServerFirewall", "GetFirewallDetail", $"idFirewall={idFirewall}");
        }

        //        public ApiResponse<CloudBackupDetailsInfo> GetCloudBackupDetail(int idCloudBackup)
        static void GetCloudBackupDetail()
        {
            int idCloudBackup = 66;
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770945@aruba.it", "K\\2!+4\\vt]ih", "Aruba", null, null, null));
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.DedicatedServerCloudBackupDetailsInfo>(apiRequest, "DedicatedServerCloudBackup", "GetCloudBackupDetail", $"idCloudBackup={idCloudBackup}");
        }

        static void GetCloudBackupAccount()
        {
            int idCloudBackup = 66;
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770945@aruba.it", "K\\2!+4\\vt]ih", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.BackupAccount>(apiRequest, "DedicatedServerCloudBackup", "GetCloudBackupAccountById", $"serviceId={idCloudBackup}");
        }
        //        public ApiResponse<DataCenterDetailsInfo> GetDataCenterDetail(int idDataCenter)
        static void GetDataCenterDetail()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("10770945@aruba.it", "K\\2!+4\\vt]ih", "Aruba", null, null, null));
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.MyDataCenterProjectDetails>(apiRequest, "MyDatacenter", "GetDataCenterDetail", "idDataCenter=38");

        }

        static void ChangeDataNoAuth_GetRequestAttachment()
        {
            Guid requestId = new Guid("F7F6AD9A-23D1-40AE-989C-46D7E645DF9A");
            string name = "Clipboard1.jpg";
            
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));
            
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator).CallWebApiGet<ReadModel.RequestChangeDataNoAuthAttachmentFile>(apiRequest, "ChangeDataNoAuth", "GetRequestAttachment", "requestId="+requestId+ "&name="+name);

        }

        static void ChangeDataNoAuth_GetRequestDetail()
        {
            Guid requestId = new Guid("2FA8B9DD-9F54-4BFA-9351-AAB83441042F");

            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator).CallWebApiGet<ReadModel.RequestChangeDataNoAuthDetail>(apiRequest, "ChangeDataNoAuth", "GetRequestDetails", "requestId=" + requestId);

        }

        static void ChangeDataNoAuth_SubmitRequest()
        {
            Guid requestId = new Guid("FFAA9802-11E2-457C-84FE-9FD658830D28");
            var apiRequest = LoginAndGetApiRequest<DTO.RequestChangeDataNoAuthSubmitRequest>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            apiRequest.Body = new DTO.RequestChangeDataNoAuthSubmitRequest()
            {
                RequestId = requestId,
                InsOTPSMSValidDate = DateTime.Now,
                InsOTPSMSValidIP = "127.0.0.1"
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator).CallWebApiPost<DTO.RequestChangeDataNoAuthSubmitRequest, bool>(apiRequest, "ChangeDataNoAuth", "SubmitRequest");
        }

        static void ChangeDataNoAuth_AcceptRequestAuto()
        {
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            Guid requestId = new Guid("C6BE9E57-2F35-436A-B38B-CB7B15B2B1F2");
            var apiRequest = LoginAndGetApiRequest<DTO.RequestChangeDataNoAuthAcceptRequestAuto>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            apiRequest.Body = new DTO.RequestChangeDataNoAuthAcceptRequestAuto()
            {                
                RequestId = requestId,     
                Operator = "userdev",
                OperatorCompany = "Aruba",
                OptionalTextMail = "Accettata perchè bla bla bla"
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator).CallWebApiPost<DTO.RequestChangeDataNoAuthAcceptRequestAuto, bool>(apiRequest, "ChangeDataNoAuth", "AcceptRequestAuto");
        }

        static void ChangeDataNoAuth_AcceptRequestManual()
        {
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            Guid requestId = new Guid("15497631-cbea-4216-b02a-0bc879f98c40");
            var apiRequest = LoginAndGetApiRequest<DTO.RequestChangeDataNoAuthAcceptRequestManual>(GetUserAuthData("admin-cart@aruba.it", "aruba123", "Aruba", null, null, null));

            apiRequest.Body = new DTO.RequestChangeDataNoAuthAcceptRequestManual()
            {
                RequestId = requestId,
                Operator = "userdev",
                OperatorCompany = "Aruba"                
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator).CallWebApiPost<DTO.RequestChangeDataNoAuthAcceptRequestManual, bool>(apiRequest, "ChangeDataNoAuth", "AcceptRequestManual");
        }

        static void ChangeDataNoAuth_TakeOverRequest()
        {
            Guid requestId = Guid.NewGuid();
            var apiRequest = LoginAndGetApiRequest<DTO.RequestChangeDataNoAuthTakeOver>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            apiRequest.Body = new DTO.RequestChangeDataNoAuthTakeOver()
            {
                RequestId = new Guid("C6BE9E57-2F35-436A-B38B-CB7B15B2B1F2"),
                Operator = "userdev",
                OperatorCompany = "Aruba",                
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator).CallWebApiPost<DTO.RequestChangeDataNoAuthTakeOver, bool>(apiRequest, "ChangeDataNoAuth", "TakeOverRequest");
        }

        static void ChangeDataNoAuth_TakeOverRequestForced()
        {
            Guid requestId = Guid.NewGuid();
            var apiRequest = LoginAndGetApiRequest<DTO.RequestChangeDataNoAuthTakeOver>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            apiRequest.Body = new DTO.RequestChangeDataNoAuthTakeOver()
            {
                RequestId = new Guid("412B27CB-2709-4904-9C01-CE9C047A69E9"),
                Operator = "userdev",
                OperatorCompany = "Aruba",
                ForceTake = true
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator).CallWebApiPost<DTO.RequestChangeDataNoAuthTakeOver, bool>(apiRequest, "ChangeDataNoAuth", "TakeOverRequest");
        }

        static void GetOrder()
        {

            var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("9netoperator", "123aruba", "9NET", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.CustomerInfo>(apiRequest, "Order", "GetOrder", "orderCode=01/2014/00014");

        }

        static void GetOrders()
        {

            var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("N20017", "123aruba", "9NET", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.CustomerInfo>(apiRequest, "Order", "GetOrders", "");

        }


        static void GetOrdersAruba()
        {

            //var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("10772440@aruba.it", "ciao456trE!", "Aruba", null, null, null));
            var apiRequest = LoginAndGetApiRequest<DTO.Customer>(GetUserAuthData("10772000@aruba.it", "123456Abc!", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.OrderGroupResult>(apiRequest, "Order", "GetOrdersAruba", "id=&orderId=&login=10772000@aruba.it&serviceTypes=7,61,11,1,2,6,2,20,21,22,23,6,5,9,91&statusID=1&pageSize=5&currentPage=1&sortBy=OrderCode&sortMode=Desc");

            // 13,14,15,    
        }

        //

        //static void PostCustomer()
        //{
        //    var apiRequest = GetApiRequest<Aruba.Business.DTO.Customer>();
        //    //apiRequest.Body = MockupFactory.GetFakeCustomer();
        //    apiRequest.Body = MockupFactory.GetFakeIndividualCustomerRandomEx();

        //    var timer = new Stopwatch();
        //    timer.Start();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Aruba.Business.DTO.Customer, ReadModel.CustomerInfo>(apiRequest, "customer", "PostCustomer", "validateOnly=false");

        //    timer.Stop();
        //    var elapsed = timer.Elapsed.ToString();

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        static void GetCountries()
        {
            //var apiRequest = LoginAndGetApiRequest("anonymous@9net.it", "123aruba", "9NET", null, null, null);
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-cart@aruba.it", "123aruba", "ARUBA", null, null, null));

            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.Country[]>(apiRequest, "Geography", "GetCountries", "isoCodes=IT", "includeChildren=True");

            if (!apiResponse.Success)
            {
                throw new Exception("Error while call web api");
            }
        }

        static void UpdateCity()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.ModifiedCity>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "ARUBA", null, null, null));
            apiRequest.Body = new DTO.ModifiedCity
            {
                ProvinceCode = "TE",
                CodiceCatastaleOld = "A001",
                CodiceCatastaleNew = "A001",
                IDRegione = 2,
                IsSuppressed = true
            };
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.ModifiedCity, ReadModel.City>(apiRequest, "Geography", "PutCity");

            if (!apiResponse.Success)
            {
                throw new Exception("Error while call web api");
            }
        }

        static void PostCity()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.NewCity>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "ARUBA", null, null, null));
            apiRequest.Body = new DTO.NewCity
            {
                ProvinceCode = "TE",
                CodiceCatastale = "A001",
                IDRegione = 2,
                Name = "DELETE",
                IsSuppressed = false,
                IstatCode = "1234",
                CAP = "48015",
                Prefix = "23"
            };
            var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.NewCity, ReadModel.City>(apiRequest, "Geography", "PostCity");

            if (!apiResponse.Success)
            {
                throw new Exception("Error while call web api");
            }
        }

        static void GetCompanies()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("9netoperator", "123aruba", "9NET", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<List<ReadModel.Company>>(apiRequest, "Company", "GetCompanies");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetCatalog()
        {
            var apiRequest = LoginAndGetApiRequest<ReadModel.Catalog>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);

            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("3558770@aruba.it", "123aruba", "Aruba", null, null, null));
            //
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.Catalog>(apiRequest, "Sales", "GetCatalog", "customerCode=&brandCode=Aruba&categoryCode=DED-SRV");
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
            else
            {
                //checking new products
                var test = result.Body.Products.Where(x => x.ProductName.Contains("Box Storage")).ToList();

            }
        }



        static void ImportOffer()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<ReadModel.ImportOffersOutput>(apiRequest, "Offer", "ImportOffers");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetPayments()
        {
            //?

            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("9netoperator", "123aruba", "9NET", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.PaymentInfoResult>(apiRequest, "Payment", "GetPayments", "currentPage=1&pageSize=10&companyCode=&customerCode=&orderCode=&paymentStatusIDs=&paymentTypeID=&paymentDateUtcBegin=&paymentDateUtcEnd=&paymentID=&currencyCode=&amount=&amountFrom=&amountTo=");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void GetPaymentDetails()
        {
            //?

            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("9netoperator", "123aruba", "9NET", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.Payment>(apiRequest, "Payment", "GetPaymentDetails", "paymentID=9");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void GetDnsLookup()
        {
            //?

            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-cart@aruba.it", "123aruba", "ARUBA", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.CommonServices)
                .CallWebApiGet<String>(apiRequest, "DNSLookup", "Get", "Domain=onmicrosoft.com&SubDomain=giulianodoni");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void GetPECMailboxAvailability()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("9netoperator", "123aruba", "9NET", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.ESecurity).CallWebApiGet<bool>(apiRequest, "Pec", "GetPECMailboxAvailability", "mailboxName=333@test.com");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void PostSsoRequest()
        {

            var apiRequest = LoginAndGetApiRequest<DTO.SsoRequest>("5219291@aruba.it", "123aruba", "ARUBA", null, null, null);

            var ssoRequestParameter = new DTO.SsoRequestParameter();
            ssoRequestParameter.Name = "email";
            ssoRequestParameter.Value = "pippi2@aruba.it";
            apiRequest.Body = new DTO.SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = "5219291@aruba.it",
                SsoType = "freeinternet_reset_password",
                AdditionalParameters = new List<DTO.SsoRequestParameter>() {
                    ssoRequestParameter
                }
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.SsoRequest, ReadModel.SsoResponse>(apiRequest, "SSO", "PostSsoRequest");

            // Call Impersonating
            //apiRequest.AuthToken = result.Body.AuthToken;
            //var result2 = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<List<ReadModel.Company>>(apiRequest, "Company", "GetCompanies");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostSsoRequestSMS()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.SsoRequest>("admin-cart@aruba.it", "123aruba", "ARUBA", null, null, null);

            //var ssoRequestParameterUser = new DTO.SsoRequestParameter();
            //ssoRequestParameterUser.Name = "User";
            //ssoRequestParameterUser.Value = "Sms46660";
            //var ssoRequestParameterPwd = new DTO.SsoRequestParameter();
            //ssoRequestParameterPwd.Name = "Pwd";
            //ssoRequestParameterPwd.Value = "97a970b06580fbb93c8ef894117fe2d2".Encrypt();

            apiRequest.Body = new DTO.SsoRequest()
            {
                CompanyCode = "ARUBA",
                BrandCode = "ARUBA",
                UserName = null,
                SsoType = "tokenfromsms",
                ExternalLogin = "Sms46660",
                ExternalPwd = new SecureString("97a970b06580fbb93c8ef894117fe2d2")
                //AdditionalParameters = new List<DTO.SsoRequestParameter>() {ssoRequestParameterUser, ssoRequestParameterPwd}
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.SsoRequest, ReadModel.SsoResponse>(apiRequest, "SSO", "PostSsoRequest");

            // Call Impersonating
            //apiRequest.AuthToken = result.Body.AuthToken;
            //var result2 = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<List<ReadModel.Company>>(apiRequest, "Company", "GetCompanies");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void PostSsoRequestWebMail()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.SsoRequest>("9netoperator", "123aruba", "9NET", null, null, null);

            var addPar = new List<DTO.SsoRequestParameter>();
            addPar.Add(new DTO.SsoRequestParameter()
            {
                Name = "domain",
                Value = "websol.com"
            });

            apiRequest.Body = new DTO.SsoRequest() { CompanyCode = "9NET", BrandCode = "WebSolutions", UserName = "N20017", SsoType = "webmail", AdditionalParameters = addPar };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.SsoRequest, ReadModel.SsoResponse>(apiRequest, "SSO", "PostSsoRequest");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void PostSsoRequestCustomerCare()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.SsoRequest>("9netoperator", "123aruba", "9NET", null, null, null);

            apiRequest.Body = new DTO.SsoRequest() { CompanyCode = "9NET", BrandCode = "WebSolutions", UserName = "N20017", SsoType = "customercare", AdditionalParameters = null };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.SsoRequest, ReadModel.SsoResponse>(apiRequest, "SSO", "PostSsoRequest");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostSsoRequestInvoice()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.SsoRequest>("N20095", "123aruba", "9NET", null, null, null);
            var apiRequest = LoginAndGetApiRequest<DTO.SsoRequest>("9netoperator", "123aruba", "9NET", null, null, null);

            apiRequest.Body = new DTO.SsoRequest() { CompanyCode = "9NET", BrandCode = "WebSolutions", UserName = "N20095", SsoType = "invoice", AdditionalParameters = null };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.SsoRequest, ReadModel.SsoResponse>(apiRequest, "SSO", "PostSsoRequest");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostSsoRequestPayment()
        {
            //var apiRequest = LoginAndGetApiRequest<DTO.SsoRequest>("N20095", "123aruba", "9NET", null, null, null);
            var apiRequest = LoginAndGetApiRequest<DTO.SsoRequest>("4001353@aruba.it", "123aruba", "Aruba", null, null, null);
            var addInfo = new List<DTO.SsoRequestParameter>(){
                new DTO.SsoRequestParameter(){
                    Name = "ORDERID",
                    Value = "26019902"
                },
                new DTO.SsoRequestParameter(){
                    Name = "TPPAG",
                    Value = "PP"
                },
                new DTO.SsoRequestParameter(){
                    Name = "SERVICENAME",
                    Value = "Office 365"
                }
            };
            apiRequest.Body = new DTO.SsoRequest() { CompanyCode = "ARUBA", BrandCode = "Aruba", UserName = "4001353@aruba.it", SsoType = "pay_order", AdditionalParameters = addInfo };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.SsoRequest, ReadModel.SsoResponse>(apiRequest, "SSO", "PostSsoRequest");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void TestInvalidRequest()
        {
            //var apiRequest = LoginAndGetApiRequest(GetUserAuthData("9netoperator", "123aruba", "9NET", null, null, null));

            ApiRequest apiRequest = new ApiRequest();

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<List<ReadModel.Company>>(apiRequest, "Company", "GetCompanies");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PutCustomer()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.ModifiedCustomer>("3545634@aruba.it", "123aruba", "Aruba", null, null, null);

            var json = "{\"CustomerCode\":\"2735471\",\"CompanyCode\":\"Aruba\",\"ContactData\":{\"Email\":\"n.lucchi@fastcode.it\",\"SecondaryEmail\":null,\"Gender\":null,\"StreetAddress\":\"via rodi, 25\",\"StreetNumber\":null,\"ZipCode\":\"00195\",\"CityCode\":\"B364\",\"City\":\"Caines\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"0698948045\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"\"},\"FaxNumber\":{\"Prefix\":\"+39\",\"Number\":\"0689284057\"},\"Province\":null,\"ProvinceCode\":\"BZ\",\"CoutryCode\":\"IT\",\"IdentificationDocumentValidToDate\":null,\"IdentificationDocumentValidFromDate\":\"1900-01-01T00:00:00\",\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":1,\"IdentificationDocumentNumber\":\"\",\"Skype\":null,\"Facebook\":null,\"Twitter\":null,\"FiscalCode\":\"11744121002\",\"VatNumber\":\"11744121002\"},\"LegaleRepresentative\":null,\"GdprParameters\":{\"GdprContractsRequestParameters\":{\"LanguageIsoCode\":\"en-US\",\"SubjectLegalType\":3,\"ServiceCode\":\"CLOUD\"},\"GdprContractSignatures\":[{\"ChannelType\":1,\"ContractTypeCode\":\"T\",\"ContractId\":52,\"IsSigned\":true},{\"ChannelType\":1,\"ContractTypeCode\":\"M\",\"ContractId\":54,\"IsSigned\":true},{\"ChannelType\":1,\"ContractTypeCode\":\"P\",\"ContractId\":55,\"IsSigned\":true}]},\"CommLanguage\":\"en\"}";
            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPut<DTO.ModifiedCustomer, ReadModel.CustomerInfo>(apiRequest, "customer", "PutCustomer", "");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void GetContractDetails()
        {
            var apiRequest = LoginAndGetApiRequest<ReadModel.Contract>("N20017", "123aruba", "9NET", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.Contract>(apiRequest, "ServiceContract", "GetContractDetails", "contractCode=C00001");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostAuthorizeFromToken()
        {
            //int cerberoCompanyID = 1;
            //string companyCode = "Aruba";
            //string login = "5219291@aruba.it";
            //string password = "123aruba";
            //string clientIP = "127.0.0.1";

            int cerberoCompanyID = 4;
            string companyCode = "9NET";
            string login = "9netoperator";
            string password = "123aruba";
            string clientIP = "127.0.0.1";

            var cerberoToken = LoginCerberoAndGetToken(cerberoCompanyID, login, password, clientIP);

            var userAuthSsoToken = new DTO.UserAuthSsoToken();
            userAuthSsoToken.CompanyCode = companyCode;
            userAuthSsoToken.Login = login;
            userAuthSsoToken.CerberoToken = cerberoToken;

            var apiRequest = GetApiRequestNew(userAuthSsoToken);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).AuthenticateFromToken(apiRequest);


            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostAuthorizeFromTokenString()
        {

            var apiRequestTmp = LoginAndGetApiRequest<string>("N20017", "123aruba", "9NET", null, null, null);

            var apiRequest = GetApiRequestNew(apiRequestTmp.AuthToken);
            //var apiRequest = GetApiRequestNew("bla bla bla");

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).AuthenticateFromToken(apiRequest);

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void GetContracts()
        {
            var apiRequest = LoginAndGetApiRequest<ReadModel.GetContractsResult>("N20017", "123aruba", "9NET", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.GetContractsResult>(apiRequest, "ServiceContract", "GetContracts", "currentPage=1&pageSize=5&companyCode=&brandCode=&contractStatusId=6&contractId=&description=&customerID=&categoryCode=&countryCode=&sortBy=&sortMode=&countOnly=&firstName=&lastName=&businessName=&fiscalCode=&vatNumber=&orderId=");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

            // 
        }


        static void GetCustomerByLogin()
        {
            //var apiRequest = LoginAndGetApiRequest<ReadModel.CustomerInfo>("5219291@aruba.it", "pl31175v83", "Aruba", null, null, null);
            var apiRequest = LoginAndGetApiRequest<ReadModel.CustomerInfo>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.CustomerInfo>(apiRequest, "Customer", "GetCustomerByLogin", "login=5219271@aruba.it&companyCode=Aruba");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void GetCloudCoupon()
        {
            //?

            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-cart@aruba.it", "123aruba", "ARUBA", null, null, null));

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud)
                .CallWebApiGet<ReadModel.CloudCoupon>(apiRequest, "Coupons", "GetCloudCoupon", "couponCode=ZKGOJDCHLP");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        //static void PostOrderDedicatedServer()
        //{
        //    //var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("3558770@aruba.it", "123aruba", "Aruba", null, null, null);

        //    var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>("5220789@aruba.it", "cmz0i0bh1e", "Aruba", null, null, null);

        //    //var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"2748340\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"PRO4_7_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"MR6_15A\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"DI25_15A\",\"Quantity\":2,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":5,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":6,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":7,\"ParentElementNumber\":1,\"ProductCode\":\"PSKN1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}]}}";
        //    var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4343623\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"BASIC1_3_15B\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}]}}";

        //    WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

        //    //var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers", null);
        //    var qs = "?serviceTypeId=1&sendMail=false";
        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.CustomerOrder, string>(apiRequest, "Order", "PostOrderDedicatedServers", qs);

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        static void PostArubaOrderPayment()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.ArubaOrderPayed>(GetUserAuthData("7420800@aruba.it", "bJJ005u12n", "ARUBA", null, null, null));


            apiRequest.Body = new Aruba.Business.DTO.ArubaOrderPayed()
            {
                OrderId = "53790333",
                TransactionId = "000000932810000004710000100001",
                SendMail = true,
                PaymentType = Aruba.Business.DTO.Enums.ArubaPaymentTypes.Ingenico,
                PaymentSubType = Aruba.Business.DTO.Enums.ArubaPaymentSubTypes.Credit_Card

            };


            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallWebApiPost<DTO.ArubaOrderPayed, ReadModel.ArubaOrderPayedResult>(apiRequest, "OrderPayment", "PostArubaOrderPayment", "validateOnly=false");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void PostOrderCloudRechargeCredit()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>(GetUserAuthData("10778138@aruba.it", "Ciao1234@@", "ARUBA", null, null, null));

            apiRequest.Body = new DTO.CustomerOrder()
            {                
                Order = new DTO.Order()
                {
                    CustomerCode = "10856158",
                    BrandCode = "Aruba",
                    CompanyCode = "Aruba",
                    ContractSignatures = null,                    
                    OrderElements = new List<DTO.OrderElement>()
                    {
                        new DTO.OrderElement()
                        {
                            ElementNumber = 1,
                            ParentElementNumber = null,
                            Periods = 0,
                            ProductCode = "CLDRICCRED",
                            Quantity = 1,
                            ProvisioningParameters = new List<DTO.OrderElementProvisioningParameter>()
                            {
                                new DTO.OrderElementProvisioningParameter()
                                {
                                    ParameterName = "CLOUD_CREDIT_VALUE",
                                    ParameterValue = "0",
                                    ProvisioningTypeID = 0
                                },
                                new DTO.OrderElementProvisioningParameter()
                                {
                                    ParameterName = "CLOUD_COMPANYID",
                                    ParameterValue = "1",
                                    ProvisioningTypeID = 0
                                }
                            }
                        }
                    },                    

                },
                //CustomerInvoiceIdentity = new Aruba.Business.DTO.CustomerInvoiceIdentity()
                //{
                //    SdiCode = "1234567"
                //},
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud)
                .CallWebApiPost<DTO.CustomerOrder, ReadModel.OrderResult>(apiRequest, "Order", "PostOrderCloudRechargeCredit", "validateOnly=false");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void PostOrderCloudRechargeCreditCoupon()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>(GetUserAuthData("6977077@aruba.it", "OH8IQa1c6z", "ARUBA", null, null, null));

            apiRequest.Body = new DTO.CustomerOrder()
            {
                Order = new DTO.Order()
                {
                    CustomerCode = "6047891",
                    BrandCode = "Aruba",
                    CompanyCode = "Aruba",
                    ContractSignatures = null,
                    VoucherCode = "YBK6MDZ4BE",
                    OrderElements = new List<DTO.OrderElement>()
                    {
                        new DTO.OrderElement()
                        {
                            ElementNumber = 1,
                            ParentElementNumber = null,
                            Periods = 0,
                            ProductCode = "CLDRICCRED",
                            Quantity = 1
                        }
                    }
                }
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud)
                .CallWebApiPost<DTO.CustomerOrder, ReadModel.OrderResult>(apiRequest, "Order", "PostOrderCloudRechargeCredit");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        static void PostOrderCloudRechargeCreditJson()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.CustomerOrder>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "ARUBA", null, null, null));
            var json = "{\"OrderCustomerIdentities\":[],\"OwnerData\":null,\"OwnerDataLegalRepresentative\":null,\"Order\":{\"CustomerCode\":\"4343623\",\"CompanyCode\":\"Aruba\",\"BrandCode\":\"Aruba\",\"OrderElements\":[{\"ElementNumber\":1,\"ParentElementNumber\":null,\"ProductCode\":\"CLOUD_CREDIT\",\"Quantity\":1,\"Periods\":0,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":2,\"ParentElementNumber\":1,\"ProductCode\":\"TS1\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":3,\"ParentElementNumber\":1,\"ProductCode\":\"BF2bis\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null},{\"ElementNumber\":4,\"ParentElementNumber\":1,\"ProductCode\":\"OS2\",\"Quantity\":1,\"Periods\":1,\"ProvisioningParameters\":[],\"ProductVariantCode\":null}],\"ContractSignatures\":[{\"ContractCode\":\"SD-GENR\",\"IsSigned\":true},{\"ContractCode\":\"SD-VESS\",\"IsSigned\":true}]}}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud)
                .CallWebApiPost<DTO.CustomerOrder, ReadModel.OrderResult>(apiRequest, "Order", "PostOrderCloudRechargeCredit");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }

        }

        //static void GenericRequest()
        //{
        //    //var json = "{\"EMail\":null,\"FiscalCode\":\"CSTSVT77M30G273Z\",\"VatNumber\":null}";
        //    //var apiRequest = GetApiRequestAdmin<Aruba.Business.DTO.Customer>(4);
        //    ////var apiRequest = GetApiRequest<DTO.Customer>(4);
        //    //WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

        //    //var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Aruba.Business.DTO.Customer, ReadModel.CustomerInfo>(apiRequest, "customer", "PostCustomer", "validateOnly=false");
        //    var json = @"?currentPage=1&pageSize=10&firstName=&lastName=&userName=&fiscalCode=&vatNumber=&zipCode=&streetAddress=&phoneNumber=+480575/1939531&mobilePhoneNumber=&email=&brandID=&customerTypeID=&registerDateMin=&registerDateMax=&countryID=&provinceID=&cityID=&cityName=&companyID=&priceListCode=";
        //    var apiRequest = GetApiRequestAdmin<Aruba.Business.DTO.Customer>(4);
        //    //var apiRequest = GetApiRequest<DTO.Customer>(4);
        //    WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.GetCustomersResult>(apiRequest, "customer", "GetCustomers");
        //}

        //static void GetProvisioningParametersByProduct()
        //{
        //    var apiRequest = GetApiRequestAdmin(4);

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<List<string>>(apiRequest, "Sales", "GetProvisioningParametersByProduct", "productCode=DOM-REDIRECT");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        //static void GetContractDetail()
        //{
        //    var apiRequest = GetApiRequestAdmin(4);

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.Contract>(apiRequest, "ServiceContract", "GetContractDetails", "contractID=89");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        //static void PrivateWebApiPostNotificationEvent()
        //{
        //    var apiRequest = new ApiRequest<DTO.PostNotificationEvent>();

        //    var notificationEvent = new DTO.PostNotificationEvent();
        //    notificationEvent.DeliveryData = new[] { new DTO.PostDeliveryData
        //        {
        //            ChannelID = 1,
        //            Recipient = "d.salviani@fastcode.it",
        //            ID = Guid.NewGuid()
        //        }};
        //    notificationEvent.CompanyID = 4;
        //    notificationEvent.BrandID = 1;
        //    notificationEvent.NotificationTypeID = 10; // need to add appropriate record to DB
        //    notificationEvent.Username = "N00001";
        //    notificationEvent.LanguageID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DefaultCommunicationLanguageID")); // get appropriate ID from DB (for now Italian)


        //    notificationEvent.NotificationEventParameters = new List<DTO.PostNotificationEventParameter>()
        //        {
        //            new DTO.PostNotificationEventParameter() {Name = "CUSTOMERNAME", Value = "Paolo Rossi" },
        //            new DTO.PostNotificationEventParameter() {Name = "USERNAME", Value = "N00001" },
        //            new DTO.PostNotificationEventParameter() {Name = "PASSWORDRESETTOKEN", Value = Guid.NewGuid().ToString() }
        //        };

        //    var client = new WebApiCaller("UrlWebApi_NotificationsPrivate");
        //    apiRequest.Body = notificationEvent;

        //    apiRequest.ContextUsername = "N00001";
        //    apiRequest.CompanyID = 4;
        //    apiRequest.ClientIP = "127.0.0.1";

        //    var response = client.CallWebApiPost<DTO.PostNotificationEvent, ReadModel.PostNotificationEventResult>(apiRequest, "Notifications", "PostNotificationEvent");
        //    if (!response.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", response.ResultMessage));
        //    }
        //}

        //static void UsernameRemindRequest()
        //{
        //    // 1. Post password
        //    var apiRequest = GetApiRequestAnonimous<DTO.CustomerHintsInput>(4);
        //    //apiRequest.Body = MockupFactory.GetFakeCustomer();
        //    apiRequest.Body = new DTO.CustomerHintsInput() { FiscalCode = "CSTSVT77M30G273Z" };

        //    var request = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Aruba.Business.DTO.CustomerHintsInput, ReadModel.CustomerHints>(apiRequest, "customer", "PostCustomerHintsRequest", "validateOnly=false");

        //    if (!request.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", request.ResultMessage));
        //    }


        //    if (request.Body == null || request.Body.Emails == null || request.Body.Emails.Count == 0 || request.Body.RequestToken == null)
        //        throw new Exception(string.Format("The CustomerHints returned has no result"));

        //    //2. PutPassword
        //    var apiRequest2 = GetApiRequestAnonimous<Aruba.Business.DTO.UsernameRemindRequest>(4);
        //    apiRequest2.Body = new DTO.UsernameRemindRequest()
        //    {
        //        Token = request.Body.RequestToken,
        //        HashedEmail = request.Body.Emails.First().Key,
        //        BrandId = 1
        //    };

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.UsernameRemindRequest, bool>(apiRequest2, "customer", "PostUsernameRemindRequest");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        ///// <summary>
        ///// Restituisce una password generata a caso
        ///// </summary>
        ///// <returns>string</returns>
        //private static string GeneratePassword()
        //{
        //    var rnd = new Random();
        //    string newPassword = string.Empty;
        //    while (true)
        //    {

        //        // genera una password casuale lunga 10
        //        string tempPassword = Membership.GeneratePassword(10, 0).ToLower();

        //        // Sostituisce tutti i caratteri non alfanumerici con un numero
        //        tempPassword = Regex.Replace(tempPassword, @"[^a-z0-9]", m => rnd.Next(0, 9).ToString());

        //        // controlla che la password contenga numeri e lettere
        //        int letterCounter = Regex.Matches(tempPassword, @"[a-z]").Count;
        //        int numberCounter = Regex.Matches(tempPassword, @"[0-9]").Count;
        //        if ((letterCounter > 0) && (numberCounter > 0))
        //        {
        //            newPassword = tempPassword;
        //            return newPassword;
        //        }
        //    }
        //}

        //static void PostAndPutPasswordReset()
        //{
        //    // 1. Post password
        //    var apiRequest = GetApiRequestAnonimous<DTO.PasswordResetRequestDetails>(4);
        //    //apiRequest.Body = MockupFactory.GetFakeCustomer();
        //    apiRequest.Body = new DTO.PasswordResetRequestDetails() { UserName = "N00038" };



        //    var request = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Aruba.Business.DTO.PasswordResetRequestDetails, ReadModel.PasswordResetRequestInfo>(apiRequest, "authentication", "PostPasswordResetRequest", "validateOnly=false");


        //    if (!request.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", request.ResultMessage));
        //    }

        //    //2. PutPassword
        //    var apiRequest2 = GetApiRequestAnonimous<Aruba.Business.DTO.PasswordResetDetails>(4);
        //    apiRequest2.Body = new DTO.PasswordResetDetails()
        //    {
        //        NewPassword = GeneratePassword(),
        //        RequestToken = request.Body.Token

        //    };

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPut<DTO.PasswordResetDetails, ReadModel.PasswordResetInfo>(apiRequest2, "authentication", "PutPasswordReset");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        //static void PutPasswordReset()
        //{
        //    var customer = PostCustomerNewArch();

        //    DTO.PasswordResetDetails par = new DTO.PasswordResetDetails()
        //    {
        //        NewPassword = "paperino123",
        //        RequestToken = customer.SsoToken

        //    };

        //    var apiRequest = GetApiRequestAnonimous<Aruba.Business.DTO.PasswordResetDetails>(4);
        //    apiRequest.Body = par;
        //    //apiRequest.Body.ContactData.StreetAddress = null;

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPut<DTO.PasswordResetDetails, ReadModel.PasswordResetInfo>(apiRequest, "authentication", "PutPasswordReset");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        //static void PostWebSolOrder()
        //{
        //    //Test PassValidation
        //    var apiRequest = GetApiRequestNewArchAsCustomer<DTO.CustomerOrder>();
        //    apiRequest.Body = MockupFactory.GetFakeWebSolOrderPassValidation();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.CustomerOrder, int>(apiRequest, "order", "PostOrder", "validateOnly=false");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }

        //    //Test FailAddOnDependency
        //    apiRequest = GetApiRequestNewArchAsCustomer<DTO.CustomerOrder>();
        //    apiRequest.Body = MockupFactory.GetFakeWebSolOrderFailAddOnDependencyValidation();

        //    result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.CustomerOrder, int>(apiRequest, "order", "PostOrder", "validateOnly=false");

        //    if (result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }

        //    //Test FailNotRoot
        //    apiRequest = GetApiRequestNewArchAsCustomer<DTO.CustomerOrder>();
        //    apiRequest.Body = MockupFactory.GetFakeWebSolOrderFailNotRootValidation();

        //    result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.CustomerOrder, int>(apiRequest, "order", "PostOrder", "validateOnly=false");

        //    if (result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }

        //    //Test FailQuantity
        //    apiRequest = GetApiRequestNewArchAsCustomer<DTO.CustomerOrder>();
        //    apiRequest.Body = MockupFactory.GetFakeWebSolOrderFailQuantityValidation();

        //    result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.CustomerOrder, int>(apiRequest, "order", "PostOrder", "validateOnly=false");

        //    if (result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}







        ////GetCustomers(int currentPage, int pageSize,
        ////    int? customerTypeID = null,
        ////    int? companyID = null, int? brandID = null, string userName = null,
        ////    DateTime? registerDateMin = null, DateTime? registerDateMax = null,
        ////    string firstName = null, string lastName = null, string businessName = null,
        ////    string fiscalCode = null, string vatNumber = null,
        ////    int? countryID = null, int? provinceID = null, int? cityID = null, string cityName = null,
        ////    string streetAddress = null, string zipCode = null,
        ////    string phoneNumber = null, string mobilePhoneNumber = null, string email = null)



        //static void PostCustomerEx()
        //{
        //    //var json = "{\"CustomerTypeID\":3,\"ContactData\":{\"Email\":\"p@p.it\",\"SecondaryEmail\":null,\"Gender\":\"m\",\"FirstName\":null,\"LastName\":null,\"BusinessName\":\"azionda\",\"StreetAddress\":\"sdfsdfsdfsdf\",\"StreetNumber\":null,\"ZipCode\":\"45654\",\"CityCode\":\"A089\",\"City\":\"Agrigento\",\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"054444546546\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"347456456465\"},\"FaxNumber\":{\"Prefix\":\"+39\",\"Number\":null},\"BirthDate\":\"2000-01-01T00:00:00\",\"FiscalCode\":\"02010260400\",\"VatNumber1\":\"02010260400\",\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":\"AG\",\"IdentificationDocumentValidFromDate\":\"2014-06-04T00:00:00\",\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":\"fdfsdfsdfsd\",\"DocumentTypeID\":1,\"IdentificationDocumentNumber\":\"321321321312\",\"BirthCity\":null,\"BirthCityCode\":null,\"BirthProvince\":null,\"BirthProvinceCode\":null,\"BirthCountryCode\":\"IT\",\"Skype\":null,\"Facebook\":null,\"Twitter\":null},\"LegaleRepresentative\":{\"Email\":\"p@p.it\",\"SecondaryEmail\":null,\"Gender\":\"m\",\"FirstName\":\"pippone\",\"LastName\":\"pappone\",\"BusinessName\":null,\"StreetAddress\":\"sdfjksdhfjsdfs\",\"StreetNumber\":null,\"ZipCode\":\"45465\",\"CityCode\":\"A089\",\"City\":null,\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"054445646546\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"347456454654\"},\"FaxNumber\":{\"Prefix\":\"+39\",\"Number\":null},\"BirthDate\":\"1970-01-01T00:00:00\",\"FiscalCode\":\"PPPPPN70A01A089W\",\"VatNumber1\":null,\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":\"AG\",\"IdentificationDocumentValidFromDate\":\"1900-01-01T00:00:00\",\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":0,\"IdentificationDocumentNumber\":null,\"BirthCity\":null,\"BirthCityCode\":\"A089\",\"BirthProvince\":null,\"BirthProvinceCode\":\"AG\",\"BirthCountryCode\":\"IT\",\"Skype\":null,\"Facebook\":null,\"Twitter\":null}}";

        //    //var json = "{\"CustomerTypeID\":3,\"ContactData\":{\"Email\":\"dario.solera@staff.aruba.it\",\"SecondaryEmail\":null,\"Gender\":\"m\",\"FirstName\":null,\"LastName\":null,\"BusinessName\":\"sfddssfdsfdsfdsfd\",\"StreetAddress\":\"sadsd653sd1s65a31d\",\"StreetNumber\":null,\"ZipCode\":\"65165\",\"CityCode\":\"F205\",\"City\":\"Milano\",\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"45645165151\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"651651651651\"},\"FaxNumber\":{\"Prefix\":\"+39\",\"Number\":null},\"BirthDate\":\"2000-01-01T00:00:00\",\"FiscalCode\":\"01231452093\",\"VatNumber1\":\"01231452093\",\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":\"MI\",\"IdentificationDocumentValidFromDate\":\"1900-01-01T00:00:00\",\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":0,\"IdentificationDocumentNumber\":null,\"BirthCity\":null,\"BirthCityCode\":null,\"BirthProvince\":null,\"BirthProvinceCode\":null,\"BirthCountryCode\":null,\"Skype\":\"asdasdasd\",\"Facebook\":\"http://www.facebook.com/sadsadsadsad\",\"Twitter\":\"sadsadsadsad\"},\"LegaleRepresentative\":{\"Email\":\"dario.solera@staff.aruba.it\",\"SecondaryEmail\":null,\"Gender\":\"m\",\"FirstName\":\"Gigetto\",\"LastName\":\"Gigetti\",\"BusinessName\":null,\"StreetAddress\":\"sadsadsadsadsad\",\"StreetNumber\":null,\"ZipCode\":\"65165\",\"CityCode\":null,\"City\":\"Milano\",\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"4514515231\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"651651651651\"},\"FaxNumber\":{\"Prefix\":\"+39\",\"Number\":\"651651651651\"},\"BirthDate\":\"1990-01-01T00:00:00\",\"FiscalCode\":\"GGTGTT90A01Z110T\",\"VatNumber1\":null,\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":\"MI\",\"IdentificationDocumentValidFromDate\":\"1900-01-01T00:00:00\",\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":0,\"IdentificationDocumentNumber\":null,\"BirthCity\":\"Parigi\",\"BirthCityCode\":null,\"BirthProvince\":null,\"BirthProvinceCode\":null,\"BirthCountryCode\":\"FR\",\"Skype\":null,\"Facebook\":null,\"Twitter\":null}}";

        //    var json = "{\"CustomerTypeID\":1,\"ContactData\":{\"Email\":\"test.dev@staff.aruba.it\",\"SecondaryEmail\":\"g.mancini@fastcode.it\",\"Gender\":\"m\",\"FirstName\":\"marco\",\"LastName\":\"Mancini\",\"BusinessName\":null,\"StreetAddress\":\"Via Gendarini 5\",\"StreetNumber\":null,\"ZipCode\":\"47521\",\"CityCode\":\"L191\",\"City\":\"Tolentino\",\"CoutryCode\":\"IT\",\"PhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"97979878979\"},\"MobilePhoneNumber\":{\"Prefix\":\"+39\",\"Number\":\"65165165165\"},\"FaxNumber\":{\"Prefix\":\"+39\",\"Number\":null},\"BirthDate\":\"1980-01-06T00:00:00\",\"FiscalCode\":\"MNCMRC80A06L191J\",\"VatNumber1\":null,\"VatNumber2\":null,\"Province\":null,\"ProvinceCode\":\"MC\",\"IdentificationDocumentValidFromDate\":\"2000-01-01T00:00:00\",\"IdentificationDocumentValidToDate\":null,\"CertifiedEmail\":null,\"IdentificationDocumentCertificationAuthority\":null,\"DocumentTypeID\":1,\"IdentificationDocumentNumber\":\"\",\"BirthCity\":\"Tolentino\",\"BirthCityCode\":\"L191\",\"BirthProvince\":null,\"BirthProvinceCode\":\"MC\",\"BirthCountryCode\":\"IT\",\"IdentityType\":0,\"Notes\":null,\"Skype\":null,\"Facebook\":null,\"Twitter\":null},\"LegaleRepresentative\":null,\"BrandID\":1,\"PaymentTypeId\":null,\"AutomaticRenew\":false,\"FullFillmentAutomaticRenew\":false}";


        //    var apiRequest = GetApiRequestAdmin<Aruba.Business.DTO.Customer>(4);
        //    //var apiRequest = GetApiRequest<DTO.Customer>(4);
        //    WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);

        //    var timer = new Stopwatch();
        //    timer.Start();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Aruba.Business.DTO.Customer, ReadModel.CustomerInfo>(apiRequest, "customer", "PostCustomer", "validateOnly=false");

        //    timer.Stop();
        //    var elapsed = timer.Elapsed.ToString();

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }


        //}

        //static void GetPaymentTypes()
        //{
        //    var apiRequest = GetApiRequest();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<List<ReadModel.PaymentType>>(apiRequest, "Order", "GetPaymentTypes", string.Format("productFamilyId={0}", 4));

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        //static void GetContractsByFlow()
        //{
        //    var apiRequest = GetApiRequest();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<List<ReadModel.LegalContract>>(apiRequest, "Contract", "GetContractsByFlow", string.Format("idFlow={0}", "customer-contracts"));

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        ////static void TestMultiThread()
        ////{
        ////    int numberOfClients = 0;
        ////    int numberOfClientsRpc = 1;
        ////    bool webApi = true;

        ////    // AUTHENTICATE & GET TOKEN
        ////    string login = "admin-cart@aruba.it";
        ////    string password = "123aruba";
        ////    string contextUserName = "5219291@aruba.it";
        ////    string clientIP = "127.0.0.1";
        ////    string appName = "ConsoleApplicationTest";
        ////    string sessionID = Guid.NewGuid().ToString();
        ////    string token = "";
        ////    int companyID = 1;

        ////    var apiResponseAuth = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(login, password, companyID, clientIP, appName, sessionID);
        ////    if (apiResponseAuth.Success)
        ////    {
        ////        token = apiResponseAuth.Body.SsoToken;
        ////    }
        ////    else
        ////    {
        ////        throw new Exception(apiResponseAuth.ResultMessage);
        ////    }
        ////    //

        ////    List<Task> tasks = new List<Task>();

        ////    for (int i = 1; i <= numberOfClients; i++)
        ////    {
        ////        tasks.Add(Task.Factory.StartNew(() => TestClient(webApi, true, contextUserName, token), TaskCreationOptions.LongRunning));
        ////    }

        ////    for (int i = 1; i <= numberOfClientsRpc; i++)
        ////    {
        ////        tasks.Add(Task.Factory.StartNew(() => TestClient(webApi, false, contextUserName, token), TaskCreationOptions.LongRunning));
        ////    }

        ////    Task.WaitAll(tasks.ToArray());
        ////}

        ////static void TestClient(bool webApi, bool isAsync, string contextUserName, string token)
        ////{
        ////    if (webApi)
        ////    {
        ////        // CALL WEB API - PASSING TOKEN
        ////        var apiRequest = new ApiRequest<DTO.Dummy>();
        ////        apiRequest.ContextUsername = contextUserName;
        ////        apiRequest.AuthToken = token;
        ////        apiRequest.IsAsync = false;
        ////        apiRequest.AppName = "ClientAppName";
        ////        apiRequest.ClientIP = "127.0.0.1";
        ////        apiRequest.SessionID = "SessionID";
        ////        apiRequest.Version = "0.1.23";


        ////        //apiRequest.Body = new Dummy { Name = "Test" };

        ////        var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.Dummy, ReadModel.DummyInfo>(apiRequest, "dummy", "Post");

        ////    }
        ////    else
        ////    {
        ////        // Producer
        ////        var messageBrokerRequest = new MessageBrokerRequest();
        ////        messageBrokerRequest.WorkflowClassAssembly = "Aruba.Workflow.ArubaWF";
        ////        messageBrokerRequest.WorkflowClassName = "Aruba.Workflow.ArubaWF.WFDummy.WFCreateDummy";
        ////        messageBrokerRequest.ClientIP = "127.0.0.1";
        ////        messageBrokerRequest.AppName = "App";
        ////        messageBrokerRequest.Login = "test@aruba.it";
        ////        messageBrokerRequest.CompanyID = new Random().Next(1, 3);
        ////        messageBrokerRequest.SessionID = "sessid";
        ////        messageBrokerRequest.RequestID = Guid.NewGuid().ToString();
        ////        messageBrokerRequest.Controller = "Test";
        ////        messageBrokerRequest.Action = "POST";

        ////        messageBrokerRequest.IsAsync = isAsync;
        ////        messageBrokerRequest.AddWorkflowParameter<DTO.Dummy>("Dummy", new DTO.Dummy() { Name = "Test new dummy", PrefixCode = "NCP" });

        ////        //messageBrokerRequest.AddWorkflowParameter<bool>("GenerateTestRandomError", true);
        ////        //messageBrokerRequest.AddWorkflowParameter<bool>("GenerateTestError", true);

        ////        var response = new Producer().EnqueueMessage(messageBrokerRequest);
        ////    }
        ////}

        //private static ApiRequest GetApiRequest(int companyID = 1)
        //{
        //    //string login = "admin-cart@aruba.it";
        //    //string password = "123aruba";
        //    //string contextUserName = "5219291@aruba.it";
        //    //string clientIP = "127.0.0.1";
        //    //string appName = "ConsoleApplicationTest";
        //    //string sessionID = Guid.NewGuid().ToString();
        //    //string token = "";
        //    //int companyID = 1;
        //    string login = "5219291@aruba.it";
        //    string password = "123aruba";
        //    string contextUserName = "5219291@aruba.it";
        //    string clientIP = "127.0.0.1";
        //    string appName = "ConsoleApplicationTest";
        //    string sessionID = Guid.NewGuid().ToString();
        //    string token = "";

        //    if (companyID == 4)
        //    {
        //        login = "9netoperator";
        //        password = "123aruba";
        //        contextUserName = "9netoperator";
        //    }

        //    // AUTHENTICATE & GET TOKEN
        //    var apiResponseAuth = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(login, password, companyID, clientIP, appName, sessionID);
        //    if (apiResponseAuth.Success)
        //    {
        //        token = apiResponseAuth.Body.SsoToken;
        //    }
        //    else
        //    {
        //        throw new Exception(apiResponseAuth.ResultMessage);
        //    }

        //    // CALL WEB API - PASSING TOKEN
        //    //var apiRequest = new ApiRequest<Dummy>();
        //    var apiRequest = new ApiRequest();
        //    apiRequest.ContextUsername = contextUserName;
        //    apiRequest.AuthToken = token;
        //    apiRequest.IsAsync = false;
        //    apiRequest.AppName = appName;
        //    apiRequest.SessionID = sessionID;
        //    apiRequest.ClientIP = "127.0.0.1";
        //    apiRequest.Version = "0.1.23";

        //    return apiRequest;
        //}


        //private static ApiRequest<T> GetApiRequestAnonimous<T>(int companyID = 1, int? brandID = null, int requiredRole = 3)
        //{
        //    //string login = "admin-cart@aruba.it";
        //    //string password = "123aruba";
        //    //string contextUserName = "5219291@aruba.it";
        //    //string clientIP = "127.0.0.1";
        //    //string appName = "ConsoleApplicationTest";
        //    //string sessionID = Guid.NewGuid().ToString();
        //    //string token = "";
        //    //int companyID = 1;

        //    string login = "5219291@aruba.it";
        //    string password = "123aruba";
        //    string contextUserName = "5219291@aruba.it";
        //    string clientIP = "127.0.0.1";
        //    string appName = "ConsoleApplicationTest";
        //    string sessionID = Guid.NewGuid().ToString();
        //    string token = "";

        //    if (companyID == 4)
        //    {
        //        login = "anonymous@9net.it";
        //        password = "123aruba";
        //        contextUserName = "anonymous@9net.it";
        //        brandID = 1;
        //        requiredRole = (int)RoleType.Anonymous;
        //    }

        //    // AUTHENTICATE & GET TOKEN
        //    var apiResponseAuth = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(login, password, companyID, clientIP, appName, sessionID, requiredRole, brandID);
        //    if (apiResponseAuth.Success)
        //    {
        //        token = apiResponseAuth.Body.SsoToken;
        //    }
        //    else
        //    {
        //        throw new Exception(apiResponseAuth.ResultMessage);
        //    }

        //    // CALL WEB API - PASSING TOKEN
        //    //var apiRequest = new ApiRequest<Dummy>();
        //    var apiRequest = new ApiRequest<T>();
        //    apiRequest.ContextUsername = contextUserName;
        //    apiRequest.AuthToken = token;
        //    apiRequest.IsAsync = false;
        //    apiRequest.AppName = appName;
        //    apiRequest.SessionID = sessionID;
        //    apiRequest.ClientIP = "127.0.0.1";
        //    apiRequest.Version = "0.1.23";

        //    return apiRequest;
        //}

        //private static ApiRequest<T> GetApiRequestAdmin<T>(int companyID = 1, int? brandID = null, int requiredRole = 3)
        //{
        //    //string login = "admin-cart@aruba.it";
        //    //string password = "123aruba";
        //    //string contextUserName = "5219291@aruba.it";
        //    //string clientIP = "127.0.0.1";
        //    //string appName = "ConsoleApplicationTest";
        //    //string sessionID = Guid.NewGuid().ToString();
        //    //string token = "";
        //    //int companyID = 1;

        //    string login = "5219291@aruba.it";
        //    string password = "123aruba";
        //    string contextUserName = "5219291@aruba.it";
        //    string clientIP = "127.0.0.1";
        //    string appName = "ConsoleApplicationTest";
        //    string sessionID = Guid.NewGuid().ToString();
        //    string token = "";

        //    if (companyID == 4)
        //    {
        //        login = "admin@9net.it";
        //        password = "123aruba";
        //        contextUserName = "admin@9net.it";
        //        brandID = 1;
        //        requiredRole = (int)RoleType.CompanyAdmin;
        //    }

        //    // AUTHENTICATE & GET TOKEN
        //    var apiResponseAuth = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(login, password, companyID, clientIP, appName, sessionID, requiredRole, brandID);
        //    if (apiResponseAuth.Success)
        //    {
        //        token = apiResponseAuth.Body.SsoToken;
        //    }
        //    else
        //    {
        //        throw new Exception(apiResponseAuth.ResultMessage);
        //    }

        //    // CALL WEB API - PASSING TOKEN
        //    //var apiRequest = new ApiRequest<Dummy>();
        //    var apiRequest = new ApiRequest<T>();
        //    apiRequest.ContextUsername = contextUserName;
        //    apiRequest.AuthToken = token;
        //    apiRequest.IsAsync = false;
        //    apiRequest.AppName = appName;
        //    apiRequest.SessionID = sessionID;
        //    apiRequest.ClientIP = "127.0.0.1";
        //    apiRequest.Version = "0.1.23";

        //    return apiRequest;
        //}

        //private static ApiRequest<T> GetApiRequestNewArchAsCustomer<T>()
        //{

        //    // Customer for Brand1
        //    //string login = "N00038";
        //    //string password = "9tl79t5jmd";
        //    //string contextUserName = "N00038";
        //    //string clientIP = "127.0.0.1";
        //    //string appName = "ConsoleApplicationTest";
        //    //string sessionID = Guid.NewGuid().ToString();
        //    //string token = "";
        //    //int brandID = 1;
        //    //int companyID = 4;
        //    //int requiredRole = (int)RoleType.Customer;


        //    string login = "N00128";
        //    string password = "3y2an0ju00";
        //    string contextUserName = "N00128";
        //    string clientIP = "127.0.0.1";
        //    string appName = "ConsoleApplicationTest";
        //    string sessionID = Guid.NewGuid().ToString();
        //    string token = "";
        //    int brandID = 2;
        //    int companyID = 4;
        //    int requiredRole = (int)RoleType.Customer;

        //    // AUTHENTICATE & GET TOKEN
        //    var apiResponseAuth = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(login, password, companyID, clientIP, appName, sessionID, requiredRole, brandID);
        //    if (apiResponseAuth.Success)
        //    {
        //        token = apiResponseAuth.Body.SsoToken;
        //    }
        //    else
        //    {
        //        throw new Exception(apiResponseAuth.ResultMessage);
        //    }

        //    // CALL WEB API - PASSING TOKEN
        //    //var apiRequest = new ApiRequest<Dummy>();
        //    var apiRequest = new ApiRequest<T>();
        //    apiRequest.ContextUsername = contextUserName;
        //    apiRequest.AuthToken = token;
        //    apiRequest.IsAsync = false;
        //    apiRequest.AppName = appName;
        //    apiRequest.SessionID = sessionID;
        //    apiRequest.ClientIP = "127.0.0.1";
        //    apiRequest.Version = "0.1.23";

        //    return apiRequest;
        //}

        //private static ApiRequest<T> GetApiRequest<T>(int companyID = 1, int? brandID = null, int requiredRole = 3)
        //{
        //    //string login = "admin-cart@aruba.it";
        //    //string password = "123aruba";
        //    //string contextUserName = "5219291@aruba.it";
        //    //string clientIP = "127.0.0.1";
        //    //string appName = "ConsoleApplicationTest";
        //    //string sessionID = Guid.NewGuid().ToString();
        //    //string token = "";
        //    //int companyID = 1;

        //    string login = "5219291@aruba.it";
        //    string password = "123aruba";
        //    string contextUserName = "5219291@aruba.it";
        //    string clientIP = "127.0.0.1";
        //    string appName = "ConsoleApplicationTest";
        //    string sessionID = Guid.NewGuid().ToString();
        //    string token = "";

        //    if (companyID == 4)
        //    {
        //        login = "9netoperator";
        //        password = "123aruba";
        //        contextUserName = "9netoperator";
        //        brandID = 1;
        //        requiredRole = (int)RoleType.Operator;
        //    }

        //    // AUTHENTICATE & GET TOKEN
        //    var apiResponseAuth = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(login, password, companyID, clientIP, appName, sessionID, requiredRole);
        //    if (apiResponseAuth.Success)
        //    {
        //        token = apiResponseAuth.Body.SsoToken;
        //    }
        //    else
        //    {
        //        throw new Exception(apiResponseAuth.ResultMessage);
        //    }

        //    // CALL WEB API - PASSING TOKEN
        //    //var apiRequest = new ApiRequest<Dummy>();
        //    var apiRequest = new ApiRequest<T>();
        //    apiRequest.ContextUsername = contextUserName;
        //    apiRequest.AuthToken = token;
        //    apiRequest.IsAsync = false;
        //    apiRequest.AppName = appName;
        //    apiRequest.SessionID = sessionID;
        //    apiRequest.ClientIP = "127.0.0.1";
        //    apiRequest.Version = "0.1.23";

        //    return apiRequest;
        //}

        //private static ApiRequest GetApiRequestAdmin(int companyID = 1, int? brandID = null, int requiredRole = 3)
        //{
        //    string login = "admin-cart@aruba.it";
        //    string password = "123aruba";
        //    string contextUserName = "admin-cart@aruba.it";
        //    string clientIP = "127.0.0.1";
        //    string appName = "ConsoleApplicationTest";
        //    string sessionID = Guid.NewGuid().ToString();
        //    string token = "";

        //    if (companyID == 4)
        //    {
        //        login = "9netoperator"; //"9netoperator";
        //        password = "123aruba";
        //        contextUserName = "9netoperator"; //"9netoperator";
        //        brandID = 1;
        //        requiredRole = (int)RoleType.Operator;
        //    }

        //    // AUTHENTICATE & GET TOKEN
        //    var apiResponseAuth = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).Authenticate(login, password, companyID, clientIP, appName, sessionID, requiredRole, brandID);
        //    if (apiResponseAuth.Success)
        //    {
        //        token = apiResponseAuth.Body.SsoToken;
        //    }
        //    else
        //    {
        //        throw new Exception(apiResponseAuth.ResultMessage);
        //    }

        //    // CALL WEB API - PASSING TOKEN
        //    //var apiRequest = new ApiRequest<Dummy>();
        //    var apiRequest = new ApiRequest();
        //    apiRequest.ContextUsername = contextUserName;
        //    apiRequest.AuthToken = token;
        //    apiRequest.IsAsync = false;
        //    apiRequest.AppName = appName;
        //    apiRequest.SessionID = sessionID;
        //    apiRequest.ClientIP = "127.0.0.1";
        //    apiRequest.Version = "0.1.23";

        //    return apiRequest;
        //}

        //static void TestBadRequests()
        //{
        //    var apiRequest = GetApiRequest();

        //    var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.LegalContract[]>(apiRequest, "xxxx", "yyyy");

        //    //var apiResponse = WebApiCaller.CallWebApiGet<LegalContract[]>(apiRequest, "Contract", "GetContractsByProduct", "idProductFamily=1", "idProduct=1");
        //    //var apiResponse = WebApiCaller.CallWebApiGet<LegalContract[]>(apiRequest, "Contract", "GetContractsByProduct", "idProductFamily=1");
        //    //var apiResponse = WebApiCaller.CallWebApiGet<LegalContract[]>(apiRequest, "Contract", "GetContractsByProduct");

        //    if (!apiResponse.Success)
        //    {
        //        throw new Exception("Error while call web api");
        //    }
        //}

        //static void PutCustomer()
        //{
        //    var apiRequest = GetApiRequest<DTO.Customer>();
        //    apiRequest.Body = MockupFactory.GetFakeCustomer();
        //    //apiRequest.Body.ContactData.StreetAddress = null;

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPut<DTO.Customer, ReadModel.CustomerInfo>(apiRequest, "customer", "PutCustomer", "");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        //static void PutCustomerNewArch()
        //{
        //    var apiRequest = GetApiRequestNewArchAsCustomer<DTO.ModifiedCustomer>();
        //    apiRequest.Body = MockupFactory.GetExistingCustomer();
        //    //apiRequest.Body.ContactData.StreetAddress = null;

        //    Console.WriteLine("Insert email to Modify");
        //    apiRequest.Body.ContactData.Email = Console.ReadLine();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPut<DTO.ModifiedCustomer, ReadModel.CustomerInfo>(apiRequest, "customer", "PutCustomer", "");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}


        //static void PostRegisterCustomer()
        //{
        //    var apiRequest = GetApiRequest<DTO.Customer>();
        //    apiRequest.Body = MockupFactory.GetFakeCustomer();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.Customer, ReadModel.CustomerInfo>(apiRequest, "customer", "PostCustomer", "validateOnly=false");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        //static void GetCustomerById()
        //{
        //    var apiRequest = GetApiRequest(4);

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.CustomerInfo>(apiRequest, "customer", "Get", "id=381780");

        //    if (!result.Success)
        //    {
        //        throw new Exception("Error while call web api");
        //    }
        //}

        //static void GetCustomerByLogin()
        //{
        //    var apiRequest = GetApiRequest();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.CustomerInfo>(apiRequest, "customer", "GetCustomerByLoginxxx", "login=100020@aruba.it");

        //    if (!result.Success)
        //    {
        //        throw new Exception("Error while call web api");
        //    }
        //}

        //static void PostContractSignature()
        //{
        //    var apiRequest = GetApiRequest<Aruba.Business.DTO.ContractSignature>();
        //    apiRequest.Body = MockupFactory.GetFakeContractSignature();
        //    //apiRequest.Body.ContractCode = null;

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Aruba.Business.DTO.ContractSignature, ReadModel.ContractSignatureInfo>(apiRequest, "contract", "PostContractSignature");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        //static void PutContractSignature()
        //{
        //    var apiRequest = GetApiRequest<DTO.ContractSignature>();
        //    apiRequest.Body = MockupFactory.GetFakeContractSignature();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPut<Aruba.Business.DTO.ContractSignature, ReadModel.ContractSignatureInfo>(apiRequest, "contract", "PutContractSignature");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        //static void PostCustomer()
        //{
        //    var apiRequest = GetApiRequest<Aruba.Business.DTO.Customer>();
        //    //apiRequest.Body = MockupFactory.GetFakeCustomer();
        //    apiRequest.Body = MockupFactory.GetFakeIndividualCustomerRandomEx();

        //    var timer = new Stopwatch();
        //    timer.Start();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Aruba.Business.DTO.Customer, ReadModel.CustomerInfo>(apiRequest, "customer", "PostCustomer", "validateOnly=false");

        //    timer.Stop();
        //    var elapsed = timer.Elapsed.ToString();

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        //static ReadModel.CustomerInfo PostCustomerNewArch()
        //{
        //    var apiRequest = GetApiRequestAdmin<Aruba.Business.DTO.Customer>(4);
        //    //apiRequest.Body = MockupFactory.GetFakeCustomer();
        //    apiRequest.Body = MockupFactory.GetFakeIndividualCustomerRandomEx();

        //    var timer = new Stopwatch();
        //    timer.Start();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Aruba.Business.DTO.Customer, ReadModel.CustomerInfo>(apiRequest, "customer", "PostCustomer", "validateOnly=false");

        //    timer.Stop();
        //    var elapsed = timer.Elapsed.ToString();

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //    return result.Body;
        //}

        //static ReadModel.CustomerInfo PostImportedCustomer()
        //{
        //    var apiRequest = GetApiRequestAdmin<Aruba.Business.DTO.ImportedCustomer>(4);
        //    //apiRequest.Body = MockupFactory.GetFakeCustomer();
        //    apiRequest.Body = MockupFactory.GetFakeIndividualImportedCustomerRandomEx();

        //    var timer = new Stopwatch();
        //    timer.Start();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Aruba.Business.DTO.ImportedCustomer, ReadModel.CustomerInfo>(apiRequest, "customer", "PostImportedCustomer", "validateOnly=false");

        //    timer.Stop();
        //    var elapsed = timer.Elapsed.ToString();

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //    return result.Body;
        //}

        //static void PostCustomer_FormalValidation_KO()
        //{
        //    var apiRequest = GetApiRequest<DTO.Customer>();

        //    apiRequest.Body = MockupFactory.GetFakeCustomer();
        //    apiRequest.Body.ContactData.FirstName = "";
        //    apiRequest.Body.ContactData.LastName = "";
        //    apiRequest.Body.ContactData.BusinessName = "";
        //    apiRequest.Body.ContactData.BirthCity = "";
        //    apiRequest.Body.ContactData.SecondaryEmail = "";
        //    apiRequest.Body.ContactData.PhoneNumber = new Aruba.Business.DTO.PhoneNumber() { Number = "pippo", Prefix = "sa" };

        //    var timer = new Stopwatch();
        //    timer.Start();

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<Aruba.Business.DTO.Customer, ReadModel.CustomerInfo>(apiRequest, "customer", "PostCustomer", "validateOnly=false");

        //    timer.Stop();
        //    var elapsed = timer.Elapsed.ToString();

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}

        //static void PutReadNotification()
        //{
        //    var apiRequest = GetApiRequest<DTO.ReadNotificationDetails>();
        //    apiRequest.Body = new DTO.ReadNotificationDetails() { NotificationEventID = 1 };

        //    var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPut<DTO.ReadNotificationDetails, bool>(apiRequest, "Notifications", "PutReadNotificationEvent");

        //    if (!result.Success)
        //    {
        //        throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
        //    }
        //}



        //static void GetContractSignature()
        //{
        //    var apiRequest = GetApiRequest();

        //    var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.ContractSignatureInfo[]>(apiRequest, "Contract", "GetContractSignatures");

        //    if (!apiResponse.Success)
        //    {
        //        throw new Exception("Error while call web api");
        //    }
        //}

        //static void GetContractSignatureByFlow()
        //{
        //    var apiRequest = GetApiRequest<ContractSignature>();

        //    var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.LegalContract[]>(apiRequest, "Contract", "GetContractsByFlow", "idFlow=1", "idStep=1");

        //    if (!apiResponse.Success)
        //    {
        //        throw new Exception("Error while call web api");
        //    }
        //}

        //static void GetContractsByProduct()
        //{
        //    var apiRequest = GetApiRequest<ContractSignature>();

        //    var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.LegalContract[]>(apiRequest, "Contract", "GetContractsByProduct", "idProductFamily=1", "idProduct=1");

        //    if (!apiResponse.Success)
        //    {
        //        throw new Exception("Error while call web api");
        //    }
        //}



        //static void PostPriceList()
        //{
        //    var apiRequest = GetApiRequest<DTO.PriceList>(4, 1, 3);

        //    var timer = new Stopwatch();
        //    timer.Start();

        //    apiRequest.Body = new DTO.PriceList();
        //    apiRequest.Body.BrandID = 1;
        //    apiRequest.Body.CompanyID = 4;
        //    apiRequest.Body.CurrencyID = 1;
        //    apiRequest.Body.Name = "gbaroncelli_test";

        //    //var apiResponse = WebApiCaller.CallWebApiGet<Country[]>(apiRequest, "Geography", "GetCountries", "isoCodes=IT", "includeChildren=True");
        //    var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPost<DTO.PriceList, ReadModel.PriceListInfo>(apiRequest, "Sales", "PostPriceList");

        //    timer.Stop();
        //    var elapsed = timer.Elapsed.ToString();

        //    if (!apiResponse.Success)
        //    {
        //        throw new Exception("Error while call web api");
        //    }
        //}


        //static void PutPriceListElement()
        //{
        //    var apiRequest = GetApiRequest<DTO.ModifiedPriceListElement>(4, 1, 3);

        //    var timer = new Stopwatch();
        //    timer.Start();

        //    apiRequest.Body = new DTO.ModifiedPriceListElement();
        //    apiRequest.Body.PriceListCode = "xx";
        //    apiRequest.Body.ProductCode = "xx";
        //    apiRequest.Body.Details = new List<DTO.ModifiedProductPricing>();
        //    apiRequest.Body.Details.Add(new DTO.ModifiedProductPricing
        //    {
        //        PriceListElementID = 7,
        //        DurationPeriods = 666,
        //        PeriodTypeID = 2,
        //        Price = 4,
        //        PricingTypeID = 3,
        //        StatusID = 1,

        //    });
        //    //var apiResponse = WebApiCaller.CallWebApiGet<Country[]>(apiRequest, "Geography", "GetCountries", "isoCodes=IT", "includeChildren=True");
        //    var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiPut<DTO.ModifiedPriceListElement, bool>(apiRequest, "Sales", "PutPriceListElement", new string[] { });

        //    timer.Stop();
        //    var elapsed = timer.Elapsed.ToString();

        //    if (!apiResponse.Success)
        //    {
        //        throw new Exception("Error while call web api");
        //    }
        //}


        ////static void TestExternalTokenLogin()
        ////{
        ////    string login = "admin-cart@aruba.it";
        ////    string password = "123aruba";
        ////    string contextUserName = "5219291@aruba.it";
        ////    string clientIP = "127.0.0.1";
        ////    int companyID = 1;

        ////    var tokenReqest = new CreateUserSsoTokenRequest()
        ////    {
        ////        UserName = login,
        ////        Password = password,
        ////        IPRequest = clientIP
        ////    };

        ////    // Get Token from CERBERO
        ////    var cerberoService = new WSCerberoClient();
        ////    cerberoService.ClientCredentials.UserName.UserName = "Framework-Generico";
        ////    cerberoService.ClientCredentials.UserName.Password = "aruba123";
        ////    int tokenExpiry = 30;
        ////    var resultToken = cerberoService.CreateUserSsoTokenExpiry(tokenReqest, tokenExpiry, companyID);

        ////    // Call WebApi passing External Token
        ////    var authToken = WebApiCaller.FormatToken(login, companyID, resultToken.ResponseData.userSsoToken);

        ////    var apiRequest = new ApiRequest();
        ////    apiRequest.ContextUsername = contextUserName;
        ////    apiRequest.AuthToken = authToken;
        ////    apiRequest.IsAsync = false;
        ////    apiRequest.AppName = "ClientAppName";
        ////    apiRequest.ClientIP = "127.0.0.1";
        ////    apiRequest.SessionID = "SessionID";
        ////    apiRequest.Version = "";

        ////    var apiResponse = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common).CallWebApiGet<ReadModel.Country[]>(apiRequest, "Geography", "GetCountries", "isoCodes=IT", "includeChildren=True");

        ////    if (!apiResponse.Success)
        ////    {
        ////        throw new Exception("Error while call web api");
        ////    }
        ////}

        /*static void PutOperationPermissions()
        {
            var apiRequest = LoginAndGetApiRequest<PutOperationPermissions>("admin-infrastructure@aruba.it", "123456Ab", "ARUBA", null, null, null);
            apiRequest.Body = new PutOperationPermissions()
            {
                OperationID  = 36,
                PermissionIds = new List<int>() { 4 }
            };

            var result = new WebApiCaller("UrlWebApi_Infrastructure")
                .CallEncodedWebApiPut<PutOperationPermissions, string>(apiRequest, "Permission", "PutOperationPermissions");

            if (!result.Success)
            {
                //throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }*/

        static void PutTemplate()
        {
            var apiRequest = LoginAndGetApiRequest<PutTemplate>("admin-infrastructure@aruba.it", "123456Ab", "ARUBA", null, null, null);
            apiRequest.Body = new PutTemplate()
            {
                NotificationId = 53,
                LanguageId = 1,
                ChannelId = 1,
                TemplateTitle = @"test_@CUSTOMERNAME@_mods_Reimpostazione password Websolutions.itsss",
                TemplateContent = @"Gentile @CUSTOMERNAME@,
<br/>
Username: @USERNAME@ 
Password: segui questo link per impostarla 
<a href='http://onecart.websolutions.it/StartArea/websolutions/Change-Password/it?token=@PASSWORDRESETTOKEN@'>http://onecart.websolutions.it/StartArea/websolutions/Change-Password/it?token=@PASSWORDRESETTOKEN@</a><br/>Grazie e cordiali saluti.
-Il team Websolutions.it"
            };

            var result = new WebApiCaller("UrlWebApi_Infrastructure")
                .CallEncodedWebApiPut<PutTemplate, string>(apiRequest, "Notification", "PutTemplate");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void SendNotificationV2()
        {
            var apiRequest = LoginAndGetApiRequest<SendNotification>("admin-infrastructure@aruba.it", "123456Ab", "ARUBA", null, null, null);
            apiRequest.Body = new SendNotification()
            {
                Addresses = new List<string> { "s.fantini@fastcode.it" },
                LanguageIsoCode = "IT",
                NotificationTypeCode = "REGUSER",
                Parameters = new SendNotificationParametersCollection()
                {
                    new SendNotificationParameter() { ParameterName = "NOTE_TEST", ParameterValue = "Ciao Mondo" },
                    new SendNotificationParameter() { ParameterName = "PASSWORD", ParameterValue = "123456Ab" },
                    new SendNotificationParameter() { ParameterName = "USERNAME", ParameterValue = "Aruba123" },
                },
                ServiceTypeCode = "CLOUDIT"
            };

            var result = new WebApiCaller("UrlWebApi_Notifications")
                .CallEncodedWebApiPost<SendNotification, string>(apiRequest, "Notifications", "SendNotification");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void SendNotificationV2_2()
        {
            //var apiRequest = LoginAndGetApiRequest<SendNotification>("onearchitecture-ntfuser@aruba.it", "123aruba", "ARUBA", null, null, null);        //test VLD_NOTIFICATION_NOT_ALLOWED_SERVICETYPE
            //var apiRequest = LoginAndGetApiRequest<SendNotification>("admin-infrastructure@aruba.it", "123456Ab", "ARUBA", null, null, null);           //test KO in token
            var apiRequest = LoginAndGetApiRequest<SendNotification>("admin-intranet@aruba.it", "zd5jge5m", "ARUBA", null, null, null);                   //test VLD_NOTIFICATION_NOT_ALLOWED_SERVICETYPE

            apiRequest.Body = new SendNotification()
            {
                Addresses = new List<string> { "elio.carretta@alten.it" },
                LanguageIsoCode = "IT",                
                NotificationTypeCode = "PERDITACREDITO",
                Parameters = new SendNotificationParametersCollection()
                {
                    new SendNotificationParameter() { ParameterName = "USERNAMEMOBYT", ParameterValue = "Ciao Mondo2" }
                },
                ServiceTypeCode = "SMS"
            };

            var result = new WebApiCaller("UrlWebApi_Notifications")
                .CallEncodedWebApiPost<SendNotification, string>(apiRequest, "Notifications", "SendNotification");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PostNotificationTemplate()
        {
            var apiRequest = LoginAndGetApiRequest<PostNotificationTemplate>("admin-infrastructure@aruba.it", "123456Ab", "ARUBA", null, null, null);


            var template = @"
<html>
<head>
	<title></title>
</head>
<body>
<div>{FOR value IN ORDERITEMS}
<p>@value.PRODUCTCODE@</p>

<p>@value.QUANTITY@</p>

<p>@value.TOTAL@</p>
{/END FOR ORDERITEMS}</div>

<div>{PAYMENTTYPE=CreditCard}
<div>Metodo di pagamento selezionato: Carta di Credito</div>

{/PAYMENTTYPE}
{PAYMENTTYPE=PayPal}
<div>Metodo di pagamento selezionato: PayPal <a>Accedi a PayPal</a></div>

{/PAYMENTTYPE}
</div>

<div>{FOR value IN ORDERITEMS}
<p>@value.PRODUCTCODE@</p>

<p>@value.QUANTITY@</p>

<p>@value.TOTAL@</p>
{/END FOR ORDERITEMS}</div>
</body>
</html>
";


            apiRequest.Body = new PostNotificationTemplate
            {
                Attachments = null,
                ChannelID = 1,
                FormatID = 2,
                LanguageID = 2,
                NotificationID = 50,
                TemplateContent = template,
                TemplateTitle = "Prova",
                Note = "Test"
            };

            var result = new WebApiCaller("UrlWebApi_Notifications")
                .CallEncodedWebApiPost<PostNotificationTemplate, string>(apiRequest, "Notifications", "PostNotificationTemplate");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void PutNotificationTemplate()
        {
            var apiRequest = LoginAndGetApiRequest<PutNotificationTemplate>("admin-infrastructure@aruba.it", "123456Ab", "ARUBA", null, null, null);
            apiRequest.Body = new PutNotificationTemplate
            {
                Attachments = null,
                ChannelID = 1,
                FormatID = 2,
                LanguageID = 2,
                NotificationID = 2,
                TemplateContent = @"Prova 123
                                valore int par:  @INTPAR@
                                valore string par : @STRINGPAR@",
                TemplateTitle = "Prova"
            };

            var result = new WebApiCaller("UrlWebApi_Notifications")
                .CallEncodedWebApiPut<PutNotificationTemplate, string>(apiRequest, "Notifications", "PutNotificationTemplate");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetCertificateStored()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.SslCertificate.SslCertificateStoredQuery>("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Delivery)
                                         .CallWebApiGet<SslCertificateStoredQueryResult>(apiRequest, "SslCertificate", "GetSslCertificateStored", "domainname=testbasekitssl2.com");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void SendDraftTemplate()
        {
            var apiRequest = LoginAndGetApiRequest<SendNotificationTemplateDraft>("admin-infrastructure@aruba.it", "123456Ab", "ARUBA", null, null, null);
            apiRequest.Body = new SendNotificationTemplateDraft()
            {
                Address = "s.fantini@fastcode.it",
                NotificationTemplateDraftId = 3,
                Parameters = new SendNotificationParametersCollection
                {
                    new SendNotificationParameter { ParameterName = "PASSWORD", ParameterValue = "123Aruba" },
                    new SendNotificationParameter { ParameterName = "USERNAME", ParameterValue = "s.fantini" }
                }
            };

            var result = new WebApiCaller("UrlWebApi_Notifications")
                .CallEncodedWebApiPost<SendNotificationTemplateDraft, string>(apiRequest, "Notifications", "SendNotificationTemplateDraft");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void CheckDocFlyLogin()
        {
            var apiRequest = LoginAndGetApiRequest<DocFlyLoginRequest>("admin-infrastructure@aruba.it", "123456Ab", "ARUBA", null, null, null);
            apiRequest.Body = new DocFlyLoginRequest()
            {
                Username = "mm1_dev_test",
                Password = "Passw0rd"
            };

            var result = new WebApiCaller("UrlWebApi_Notifications")
                .CallEncodedWebApiPost<DocFlyLoginRequest, string>(apiRequest, "SubConservation", "LoginDocFlyUser");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void DeleteCloudAbuse()
        {
            var apiRequest = LoginAndGetApiRequest<int>(GetUserAuthData("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null));            

            var requestPar = new QueryParameter("request", 2);

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Cloud)
                .CallEncodedWebApiDelete<int, bool>(apiRequest, "Abuse", "DeleteAbuseCloud", requestPar);

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        static void UpdateReferentData()
        {
            var apiRequest = LoginAndGetApiRequest<UpdateFiberServiceContactDataRequest>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));
            
            
            apiRequest.Body = new Aruba.Business.DTO.CONNECTIVITY.UpdateFiberServiceContactDataRequest()
            {
                ServiceID = 2157579,
                FirstName = "unit test name",
                LastName = "unit test last name",
                IpAddress = "127.0.0.1",
                Login = "testConsole",
                PhoneNumber = "3887984808",
                PhoneNumberCountryCode = "+39",
                NotifyToCustomer = true
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity)
                           .CallEncodedWebApiPost <UpdateFiberServiceContactDataRequest, bool> (apiRequest, "Connectivity", "PostUpdateFiberServiceContactData");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetServiceUserReferentHistory()
        {


            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null));


            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity)
                 .CallWebApiGet<IEnumerable< ReadModel.CONNECTIVITY.GetServiceUserReferentHistoryResult>>(apiRequest, "Connectivity", "GetServiceUserReferentHistory",
                     string.Format("serviceID={0}", 2157579));
            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void ProgramStopAndGo()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null));
            var request = new ApiRequest<DTO.FiberServiceStopGoRequest>
            {
                AppName = apiRequest.AppName,
                AuthToken = apiRequest.AuthToken,
                ClientIP = apiRequest.ClientIP,
                Body = new DTO.FiberServiceStopGoRequest
                {
                    ServiceId = 2213997,
                    StartDate = DateTime.Now.AddDays(1),
                    StopDate = DateTime.Now.AddDays(1)
                }

            };


            //return new ApiRequest<T>
            //{
            //    AppName = AreaConfigurationManager.Config.BaseConfigurations.ProjectType.ToString(),
            //    AuthToken = token,
            //    Body = body,
            //    ClientIP = ClientIp,
            //    IsAsync = false,
            //    SessionID = GetSessionId(),
            //    Version = AreaConfigurationManager.Config.BaseConfigurations.APIVersion,



            //};

            //var apiRequest = GetStandardApiRequest(auth.UserToken, MapperConfiguration.Mapper.Map<DTO.FiberServiceStopGoRequest>(model));
            //return
            //new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity)
            //.CallWebApiPost<DTO.FiberServiceStopGoRequest, ProgramFiberServiceStopGoResult>(
            //apiRequest,
            //"FiberService",
            //"ProgramStopGo");

            var apiCaller = new WebApiCaller(WebApiCaller.enWebApiUrlType.Connectivity);
            apiCaller.TimeoutSec = 86400;

            var result = apiCaller
                     .CallWebApiPost<DTO.FiberServiceStopGoRequest, ReadModel.ProgramFiberServiceStopGoResult>(request, "FiberService", "ProgramStopGo");

        }

        static void PostSimpleCustomer()
        {
            var apiRequest = LoginAndGetApiRequest<DTO.SimpleCustomer>(GetUserAuthData("admin-cart@aruba.it", "123aruba", "Aruba", null, null, null));

            apiRequest.Body = new DTO.SimpleCustomer()
            {
                Email = "test.a@fastcode.it",
                Password = "Password12345!",
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Common)
                .CallWebApiPost<Aruba.Business.DTO.SimpleCustomer, ReadModel.SimpleCustomerResponse>(apiRequest, "customer", "PostSimpleCustomer");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
    }
        }

            static void GetSWAASVirtualNetworks()
            {
            var apiRequest = LoginAndGetApiRequest<List<SDNVirtualNetworkResponse>>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<SDNVirtualNetworkResponse>>
                (apiRequest, "DedicatedServerSwitch", "GetSWAASVirtualNetworks", "idSwitch=298");
    }


        static void PostServerDedicatiCreateLicensePlesk()
        {

            var apiRequest = LoginAndGetApiRequest<DTO.ServerDedicatiCreateLicenzePlesk>("op-admin@aruba.it", "123aruba", "ARUBA", null, null, null);
            //var apiRequest = LoginAndGetApiRequest<DTO.ServerDedicatiCreateLicenzePlesk>("10770942@aruba.it", "123456Ab@@", "Aruba", null, null, null); //login Dario Clementi

            //apiRequest.Body = new DTO.ServerDedicatiCreateLicenzePlesk
            //{
            //    IDServizio = 52225,
            //    TabServizio = "serverdedicati",
            //    IDOrdine = 96327734,
            //    InvioEMail = true,
            //    EmailCliente = "d.clementi@fastcode.it",
            //    OperatorAssignment = "ARUBA\\dario.clementi",
            //    AssignedTo = "aruba",
            //    IP = "127.0.0.56586"
            //};

            apiRequest.Body = new DTO.ServerDedicatiCreateLicenzePlesk
            {
                IDServizio = 52225,
                TabServizio = "serverdedicati",
                IDOrdine = 99259217,
                InvioEMail = true,
                EmailCliente = "d.fraschini@fastcode.it",
                OperatorAssignment = "ARUBA\\dario.fraschini",
                AssignedTo = "aruba",
                IP = "127.0.0.11162"
            };

            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<bool>(apiRequest, "LicensePlesk", "PostServerDedicatiCreateLicensePlesk");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }

        static void GetVoucherDiscounts()
        {

            var apiRequest = LoginAndGetApiRequest<DTO.Voucher.Order>("10769335@aruba.it", "Password1_", "Aruba", null, null, null); //login Ciro Corvino

            var json = "{\"Code\":\"02975aab-a2d4-4974-89de-8d4f630e5929\",\"CompanyCode\":\"Aruba\",\"Username\":\"13391256@aruba.it\",\"SalesAreaCode\":\"6\",\"Items\":[{\"Code\":\"0dfac3f3-7d46-4461-9073-bda1efd4e268\",\"ProductFamilyCode\":\"4\",\"ArticleCode\":null,\"ProductCode\":\"FW2_22B\",\"PurchaseTypeCode\":\"2\",\"IsPromotionalArticle\":false,\"Amount\":0.0,\"VAT\":0.22,\"MetadataItems\":[{\"Item\":\"FW\"}],\"Duration\":1}],\"VoucherCode\":\"TESTPERC\"}";

            WebApiCaller.SetApiRequestBodyFromJson(apiRequest, json);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Voucher).CallWebApiPost<DTO.Voucher.Order, IEnumerable<ReadModel.Voucher.VoucherDiscountResult>>(apiRequest, "Voucher", "GetVoucherDiscounts", null);


            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
        }


        #region SWAAS
        static void GetSWAASVirtualNetwork()
        {
            var apiRequest = LoginAndGetApiRequest<SDNVirtualNetworkDetailsResponse>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<SDNVirtualNetworkDetailsResponse>(apiRequest, "DedicatedServerSwitch", "GetSWAASVirtualNetwork", "idSwitch=68&idVirtualNetwork=c1f7f198-e56f-460f-b629-29fc3e3c6b45");
        }

        static void GetSWAASVirtualNetworksDetails()
        {
            var apiRequest = LoginAndGetApiRequest<List<SDNResourceDetailsResponse>>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<SDNResourceDetailsResponse>>
                (apiRequest, "DedicatedServerSwitch", "GetSWAASVirtualNetworksResources", "idSwitch=298");
        }

        static void DeleteSWAASVirtualNetworks()
        {
            var apiRequest = LoginAndGetApiRequest<MyDatacenterSWAASDeleteVirtualNetworkParameter>("10851083@aruba.it", "1234Aruba!", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiDelete<MyDatacenterSWAASDeleteVirtualNetworkParameter, DeleteSwaasVirtualNetworkResponse>
                (apiRequest, "DedicatedServerSwitch", "DeleteSWAASVirtualNetwork", "idSwitch=724&idVirtualNetwork=e79b50ec-9700-448b-b314-e1429f6241b0");
        }

        static void DeleteSWAASVirtualNetworkResource()
        {
            var apiRequest = LoginAndGetApiRequest<MyDatacenterSWAASDeleteResourceParameter>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiDelete<MyDatacenterSWAASDeleteResourceParameter, DeleteSwaasVirtualNetworkResourceResponse>(apiRequest, "DedicatedServerSwitch", "DeleteSWAASVirtualNetworkResource", "idSwitch=298&idVirtualNetwork=e5d6973d-4e1e-450e-a8e2-4af7753914e9&idResource=35350a81-64bc-4e2e-a2fe-d554827c624a");
        }

        static void PostSwaasVirtualNetworkResponse()
        {
            var apiRequest = LoginAndGetApiRequest<Aruba.Business.DTO.MyDatacenterSWAASPostVirtualNetwork>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            apiRequest.Body = new Aruba.Business.DTO.MyDatacenterSWAASPostVirtualNetwork()
            {
                //CallbackUrl = null,
                FriendlyName = "vn_20240328_Avn_20240328_Avn_20240328_Avn_20240328_Avn_20240328_Avn_20240328_Avn_20240328_Avn_20240328_Avn_20240328_Avn_20240328_Avn_20240328_Avn_20240328_Avn_20240328_A",
                Region = "IT1-IT2",
                IdSwitch = 298
                //{"FriendlyName":"Test nuovo virtual switch","Region":"IT1-IT2","CallbackUrl":null,"IdSwitch":68}
            };
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<DTO.MyDatacenterSWAASPostVirtualNetwork,PostSwaasVirtualNetworkResponse>
                (apiRequest, "DedicatedServerSwitch", "PostSwaasNewVirtualNetwork");
        }

        static void PutSwaasVirtualNetworkResponse()
        {
            var apiRequest = LoginAndGetApiRequest<Aruba.Business.DTO.MyDatacenterSWAASPutVirtualNetworkFriendlyName>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            apiRequest.Body = new Aruba.Business.DTO.MyDatacenterSWAASPutVirtualNetworkFriendlyName()
            {
                FriendlyName = "vn_1412_0958rn",
                IdSwitch = 298, 
                IdVirtualNetwork = "19b4eb60-809a-495d-923d-06c55110e869"
            };
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPut<Aruba.Business.DTO.MyDatacenterSWAASPutVirtualNetworkFriendlyName, ReadModel.SDN.PutSwaasVirtualNetworkFriendlyNameResponse>(apiRequest, "DedicatedServerSwitch", "PutSwaasVirtualNetworkFriendlyName");
        }

        static void PostSwaasNewVirtualNetworkResource()
        {
            var apiRequest = LoginAndGetApiRequest<Aruba.Business.DTO.MyDatacenterSWAASPostVirtualNetworkResource>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            apiRequest.Body = new Aruba.Business.DTO.MyDatacenterSWAASPostVirtualNetworkResource()
            {
                //CallbackUrl = null,
                IdVirtualNetwork = "0164501c-8b82-4b12-9ce5-7891d7abceeb",
                //ResourceName = "",
                IdSwitch = 298,
                IdServizio = 120,
                //POD = string.Empty,
                //SwaasUserName = string.Empty,
                TipoServizio = DTO.Enums.MyDatacenterModuleType.Firewall

            };
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPost<Aruba.Business.DTO.MyDatacenterSWAASPostVirtualNetworkResource, ReadModel.SDN.PostSwaasVirtualNetworkResourceResponse>(apiRequest, "DedicatedServerSwitch", "PostSwaasNewVirtualNetworkResource");
        }

        static void GetDedicatedServersWithRegions()
        {
            var apiRequest = LoginAndGetApiRequest<List<DedicatedServerWithRegionResponse>>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<DedicatedServerWithRegionResponse>>(apiRequest, "DedicatedServerSwitch", "GetServicesWithRegions");
    }

        static void GetSwaasVirtualNetworksAdmin()
        {

            //, "13302517@aruba.it", "12345678Ab."
            var apiRequest = LoginAndGetApiRequest<List<SDNVirtualNetworkResponse>>("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<SDNVirtualNetworkResponse>>(apiRequest, "DedicatedServerSwitch", "GetSwaasVirtualNetworksAdmin?idSwitch=68");
        }

        static void GetSwaasVirtualNetworksResourcesAdmin()
        {
            var apiRequest = LoginAndGetApiRequest<List<SDNResourceDetailsResponse>>("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null);
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiGet<List<SDNResourceDetailsResponse>>(apiRequest, "DedicatedServerSwitch", "GetSwaasVirtualNetworksResourcesAdmin?idSwitch=68");
        }

        static void RetrySwaasVirtualNetworkResourceAdmin()
        {
            var apiRequest = LoginAndGetApiRequest<Aruba.Business.DTO.MyDatacenterSwaasRetryVirtualNetworkResource>("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null);
            apiRequest.Body = new Aruba.Business.DTO.MyDatacenterSwaasRetryVirtualNetworkResource()
            {
                IdResource = "2c3039f1-a5a5-4470-9971-f410e05cbbf4",
                IdSwitch = 298,
                IdVirtualNetwork = "723f8a4d-e093-46e5-b37b-53d6bef27a49"
            };
            //{"IdSwitch":68,"IdVirtualNetwork":"1c2dbf71-273f-4df4-b546-92f9018f34af","IdResource":"15526565-1747-4131-906b-9fd2e9850e4f"}
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPut<Aruba.Business.DTO.MyDatacenterSwaasRetryVirtualNetworkResource, ReadModel.SDN.RetrySwaasVirtualNetworkResourceResponse>(apiRequest, "DedicatedServerSwitch", "RetrySwaasVirtualNetworkResourceAdmin");
        }

        static void RetrySwaasVirtualNetworkAdmin()
        {
            var apiRequest = LoginAndGetApiRequest<Aruba.Business.DTO.MyDatacenterSwaasRetryVirtualNetwork>("admin-intranet@aruba.it", "123aruba", "Aruba", null, null, null);
            apiRequest.Body = new Aruba.Business.DTO.MyDatacenterSwaasRetryVirtualNetwork()
            {
                IdSwitch = 68,
                IdVirtualNetwork = "1c2dbf71-273f-4df4-b546-92f9018f34af"
            };
            //{"IdSwitch":68,"IdVirtualNetwork":"1c2dbf71-273f-4df4-b546-92f9018f34af","IdResource":"15526565-1747-4131-906b-9fd2e9850e4f"}
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPut<Aruba.Business.DTO.MyDatacenterSwaasRetryVirtualNetwork, ReadModel.SDN.RetrySwaasVirtualNetworkResponse>(apiRequest, "DedicatedServerSwitch", "RetrySwaasVirtualNetworkResourceAdmin");
        }


        static void RetrySwaasVirtualNetworkResource()
        {
            var apiRequest = LoginAndGetApiRequest<Aruba.Business.DTO.MyDatacenterSwaasRetryVirtualNetworkResource>("10770965@aruba.it", "123456Abc!", "Aruba", null, null, null);
            apiRequest.Body = new Aruba.Business.DTO.MyDatacenterSwaasRetryVirtualNetworkResource()
            {
                IdResource = "2bcaa46d-28a7-4bb3-897d-9aa3c5a51f9e",
                IdSwitch = 298,
                IdVirtualNetwork = "50992575-1ddb-40ae-961b-a148c89b56fd"
            };
            //{"IdSwitch":68,"IdVirtualNetwork":"1c2dbf71-273f-4df4-b546-92f9018f34af","IdResource":"15526565-1747-4131-906b-9fd2e9850e4f"}
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.DcServices).CallWebApiPut<Aruba.Business.DTO.MyDatacenterSwaasRetryVirtualNetworkResource, ReadModel.SDN.RetrySwaasVirtualNetworkResourceResponse>(apiRequest, "DedicatedServerSwitch", "RetrySwaasVirtualNetworkResource");
        }

        #endregion

        #region Operator functions

        static void Operator_GetExpiredServices(string listType)
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("op-admin@aruba.it", "123aruba", "Aruba", null, null, null));
            //
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator)
                .CallEncodedWebApiGet<List<ReadModel.TECHNORAIL.OperatorServiceInfo.OperatorAreaMyDatacenterExpiredService>>(apiRequest, "OperatorMyDatacenterInfo", $"GetExpiredServices?listType={listType}");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
    }
            else
            {
                string test = JsonConvert.SerializeObject(result.Body);
            }

        }

        static void Operator_GetServiceDetails(string serviceName)
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("op-admin@aruba.it", "123aruba", "Aruba", null, null, null));
            //
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator)
                .CallEncodedWebApiGet<ReadModel.TECHNORAIL.OperatorServiceInfo.OperatorAreaMyDatacenterServiceDetails>(apiRequest, "OperatorMyDatacenterInfo", $"GetServiceDetails?serviceName={serviceName}");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
            else
            {
                string test = JsonConvert.SerializeObject(result.Body);
            }
        }

        static void Operator_GetMultiorderServices(string multiOrderID)
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("op-admin@aruba.it", "123aruba", "Aruba", null, null, null));
            //
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator)
                .CallEncodedWebApiGet<List<ReadModel.TECHNORAIL.OperatorServiceInfo.OperatorAreaMyDatacenterMOService>>(apiRequest, "OperatorMyDatacenterInfo", $"GetMultiorderServices?multiOrderID={multiOrderID}");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
            else
            {
                string test = JsonConvert.SerializeObject(result.Body);
            }
        }

        static void Operator_GetServicesToEnable()
        {
            var apiRequest = LoginAndGetApiRequest(GetUserAuthData("op-admin@aruba.it", "123aruba", "Aruba", null, null, null));
            //
            var result = new WebApiCaller(WebApiCaller.enWebApiUrlType.Operator)
                .CallEncodedWebApiGet<List<ReadModel.TECHNORAIL.OperatorServiceInfo.OperatorAreaMyDatacenterServiceToEnable>>(apiRequest, "OperatorMyDatacenterInfo", $"GetServicesToEnable");

            if (!result.Success)
            {
                throw new Exception(string.Format("Error while call web api: {0})", result.ResultMessage));
            }
            else
            {
                string test = JsonConvert.SerializeObject(result.Body);
            }
        }

        #endregion


    }
}
