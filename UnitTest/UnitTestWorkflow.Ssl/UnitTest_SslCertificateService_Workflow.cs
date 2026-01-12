using Aruba;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.ServiceReferences;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

using HostingWindows_DomainSNI = Aruba.ServiceReferences.HostingWindows_DomainSNI_ServiceReference;

using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.TechnorailSec;
using Aruba.Managment.DAL.FullDAL;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_SslCertificateService_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Generate_Certificate_OK()
        {
            //var dal = new Aruba.SSLRobot.DAL.DAL();
            //var domain = dal.GetDomainAsync("345454353425342.com", 504263).Result;

            //var openSsl = new OpenSsl();
            //var opensslPfx = openSsl.ConvertPEM2PKCS12Async(domain.CSR.crt.pem, domain.CSR.private_encrypted_key, domain.CSR.password, domain.CSR.crt.pfx_export_password).Result;

            ////var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(domain.CSR.crt.pfx);
            ////var bas = System.Convert.ToBase64String(plainTextBytes);

            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                DomainName = "hwms026.eu",
                CodiceFiscale = "LLEMRC89R28H199K",
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                Email = "teststaging@staff.aruba.it",
                Notes = "Generazione UnitTest-" + DateTime.Now,
                UserIns = "UniTest"
            };

            var sslCertificateGenerationAsync = new SslCertificateGenerationAsync()
            {
                CompanyCode = sslCertificateGeneration.CompanyCode,
                CustomerCode = sslCertificateGeneration.CustomerCode,
                DomainName = sslCertificateGeneration.DomainName,
                ServiceID = 2212454,
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGenerationAsync);
            var wf = new WFGenerateSslCertificateAsync(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();

            Assert.IsTrue(wf.IsSuccess, "Workflow not success: {0}", wf.GetErrorDescription());
        }

        [TestMethod]
        public void OPSendMailSslCertificateUninstallation_BaseKit_Test()
        {
            // WFUninstallSslCertificate
            var sslCertificateUninstallationSendMailAsync = new SslCertificateUninstallationSendMailAsync()
            {
                SslCertificateUninstallationAsync = new SslCertificateUninstallationAsync
                {
                    CompanyCode = "ARUBA",
                    CustomerCode = "666",
                    ServiceID = 607290,
                    HostingType = SslCertificateInstallServiceHostingType.BaseKit,
                    DomainName = "silver.ar2000.it",
                    DomainName_Uninstalling = "silver.ar2000.it",
                    SkipEmailNotification = true,
                },
            };

            var wfUninstallSslCertificate = new OPSendMailSslCertificateUninstallation(sslCertificateUninstallationSendMailAsync);

            wfUninstallSslCertificate.Run();
        }

        [TestMethod]
        public void OPSendMailSslCertificateUninstallation_Unknown_Active_Test()
        {
            // WFUninstallSslCertificate
            var sslCertificateUninstallationSendMailAsync = new SslCertificateUninstallationSendMailAsync()
            {
                SslCertificateUninstallationAsync = new SslCertificateUninstallationAsync
                {
                    CompanyCode = "ARUBA",
                    CustomerCode = "666",
                    ServiceID = 607290,
                    HostingType = SslCertificateInstallServiceHostingType.Unknown,
                    DomainName = "silver.areatrix.com",
                    DomainName_Uninstalling = "silver.areatrix.com",
                    SkipEmailNotification = true,
                },
            };

            var wfUninstallSslCertificate = new OPSendMailSslCertificateUninstallation(sslCertificateUninstallationSendMailAsync);

            wfUninstallSslCertificate.Run();
        }

        [TestMethod]
        public void Uninstall()
        {
            // WFUninstallSslCertificate
            var sslCertificateUninstallation = new SslCertificateUninstallation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "666",
                ServiceID = 2221587, // PArent Service ID
                DomainName = "windowsdmarcfox.com",
                HostingType = SslCertificateInstallServiceHostingType.Redirect,
                DomainName_Uninstalling = "testsubdom1.windowsdmarcfox.com",
                SkipEmailNotification = true,
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);

            var wfUninstallSslCertificate = new WFUninstallSslCertificate(messageBrokerRequest);
            wfUninstallSslCertificate.Run();

            Assert.IsTrue(wfUninstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfUninstallSslCertificate.GetErrorDescription());

            // WFUninstallSslCertificateAsync
            /*var sslCertificateUninstallationAsync = new SslCertificateUninstallationAsync()
            {
                CompanyCode = sslCertificateUninstallation.CompanyCode,
                CustomerCode = sslCertificateUninstallation.CustomerCode,
                DomainName = sslCertificateUninstallation.DomainName,
                DomainName_Uninstalling = sslCertificateUninstallation.DomainName_Uninstalling,
                HostingType = SslCertificateInstallServiceHostingType.Linux,
                ServiceID_Uninstalling = wfUninstallSslCertificate.SslCertificateInstallServicesResult.ServiceID,
                ServiceID = sslCertificateUninstallation.ServiceID
            };

            messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallationAsync);

            // WFUninstallSslCertificateAsync
            var wfUninstallSslCertificateAsync = new WFUninstallSslCertificateAsync(messageBrokerRequest);
            wfUninstallSslCertificateAsync.Run();

            Assert.IsTrue(wfUninstallSslCertificateAsync.IsSuccess, "Workflow not success: {0}", wfUninstallSslCertificateAsync.GetErrorDescription());*/
        }

        [TestMethod]
        public void Certificate_Install_Epages()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.LinuxNew);

            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "3517055",
                DomainName = "www.giorgio-baroncelli-fastcode-20210226-1.com",
                IdDominio = 5707181,
                IdArticolo = 5069,
                Name = "MELTMELT",
                Surname = "MELTMELT",
                CodiceFiscale = null,
                PartitaIva = null,
                Email = "vadim.dubovitskii@consultant.aruba.it",
                Installations = new SslCertificateGeneration.Installation[]
                {
                    new SslCertificateGeneration.Installation()
                    {
                        HostingType = SslCertificateInstallServiceHostingType.LinuxNew,
                        DomainName = "foxcheckredirectflow.com",
                        SkipForceSsl = false,
                        ProvisioningIpAddress = null,
                        SkipEmailNotification = true
                    }
                },
                UserIpAddress = null,
                IdDominioTerzoLivello = null,
                Notes = "hed domain redirect",
                UserIns = "hed-domains Redirect"
            };
            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGeneration);
            var generateREquest = new WFGenerateSslCertificate(messageBrokerRequest);
            generateREquest.Run();


            /*foreach (var sslCertificateInstallServiceHostingType in sslCertificateInstallServiceHostingType_List)
            {
                var sslCertificateInstallation = new SslCertificateInstallation()
                {
                    CompanyCode = sslCertificateGeneration.CompanyCode,
                    CustomerCode = sslCertificateGeneration.CustomerCode,
                    DomainName = sslCertificateGeneration.DomainName,
                    DomainName_Installing = "www.83433l.com",
                    HostingType = sslCertificateInstallServiceHostingType,
                    ServiceID = 134647
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallation);

                var wfInstallSslCertificate = new WFInstallSslCertificate(messageBrokerRequest);
                wfInstallSslCertificate.Run();
                var opSetSslCertificateInstallServiceActivating =
                  wfInstallSslCertificate.GetStepOperation<OPSetSslCertificateInstallServiceActivating>();

                // WFInstallSslCertificateAsync
                var sslCertificateInstallationAsync = new SslCertificateInstallationAsync()
                {
                    CompanyCode = sslCertificateInstallation.CompanyCode,
                    CustomerCode = sslCertificateInstallation.CustomerCode,
                    DomainName = sslCertificateInstallation.DomainName,
                    DomainName_Installing = sslCertificateInstallation.DomainName_Installing,
                    HostingType = sslCertificateInstallServiceHostingType,
                    CompanyID = wfInstallSslCertificate.SslCertificateServicesResult.CompanyID,
                    CustomerID = wfInstallSslCertificate.SslCertificateServicesResult.CustomerID,
                    CSR_ID = wfInstallSslCertificate.SslCertificateServicesResult.CSR_ID.Value,
                    ServiceID = wfInstallSslCertificate.SslCertificateServicesResult.ServiceID,
                    ServiceID_Installing = opSetSslCertificateInstallServiceActivating.Result.ServiceID_Install,
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallationAsync);

                // WFInstallSslCertificateAsync
                var wfInstallSslCertificateAsync = new WFInstallSslCertificateAsync(messageBrokerRequest);
                wfInstallSslCertificateAsync.Run();
            }*/
        }

        [TestMethod]
        public void Ceftificate_Install_ArubaDrive()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Windows);

            //Other Type
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "10844486",
                DomainName = "foxcheckarubadriveservices2071025.com",// foxshortdomain06102025.com
                IdDominio = 5711117,
                IdArticolo = 6255,
                UserIpAddress = "10.150.10.173",
                UserIns = "ARUBA\\vadim.dubovitskii",
                Installations = new List<SslCertificateGeneration.Installation>(){new SslCertificateGeneration.Installation()
                {
                    HostingType = SslCertificateInstallServiceHostingType.ArubaDrive,
                    DomainName = "www.foxcheckarubadriveservices2071025.com",
                    SkipForceSsl = false,
                    ProvisioningIpAddress = null,
                    SkipEmailNotification = true
                } }.ToArray()
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGeneration);

            var wfGenerateSslCertificate = new WFGenerateSslCertificate(messageBrokerRequest);
            wfGenerateSslCertificate.Run();

           

            /*foreach (var sslCertificateInstallServiceHostingType in sslCertificateInstallServiceHostingType_List)
            {
                // WFInstallSslCertificate
                var sslCertificateInstallation = new SslCertificateInstallation()
                {
                    CompanyCode = "ARUBA",
                    CustomerCode = "10046953", // 
                    ServiceID = 2230183,  //
                    DomainName = "conversionlnx.com",
                    DomainName_Installing = "conversionlnx.com",
                    HostingType = SslCertificateInstallServiceHostingType.Linux,
                    IdDominio = 5710808,
                    IdArticolo = 7656,
                    UserIpAddress = "127.0.0.1",
                    ProvisioningIpAddress = null,
                    UserIns = "Long domain name",
                    SkipForceSsl = false,
                    SkipEmailNotification = true,
                    IsRenew = false,
                    Note = "Long domain name"
                };

                var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallation);

                var wfInstallSslCertificate = new WFInstallSslCertificate(messageBrokerRequest);
                wfInstallSslCertificate.Run();

                var opSetSslCertificateInstallServiceActivating =
                   wfInstallSslCertificate.GetStepOperation<OPSetSslCertificateInstallServiceActivating>();

                // WFInstallSslCertificateAsync
                /*var sslCertificateInstallationAsync = new SslCertificateInstallationAsync()
                {
                    CompanyCode = sslCertificateInstallation.CompanyCode,
                    CustomerCode = sslCertificateInstallation.CustomerCode,
                    DomainName = sslCertificateInstallation.DomainName,
                    DomainName_Installing = sslCertificateInstallation.DomainName_Installing,
                    HostingType = sslCertificateInstallServiceHostingType,
                    CompanyID = wfInstallSslCertificate.SslCertificateServicesResult.CompanyID,
                    CustomerID = wfInstallSslCertificate.SslCertificateServicesResult.CustomerID,
                    CSR_ID = wfInstallSslCertificate.SslCertificateServicesResult.CSR_ID.Value,
                    ServiceID = wfInstallSslCertificate.SslCertificateServicesResult.ServiceID,
                    ServiceID_Installing = opSetSslCertificateInstallServiceActivating.Result.ServiceID_Install,
                    ProvisioningIpAddress = sslCertificateInstallation.ProvisioningIpAddress
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallationAsync);

                var wfInstallSslCertificateAsync = new WFInstallSslCertificateAsync(messageBrokerRequest);
                wfInstallSslCertificateAsync.Run();*/

        }

        [TestMethod]
        public void Certificate_Install_Basekit()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.BaseKit);

            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                DomainName = "sslbasekit201.com",
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGeneration);

            foreach (var sslCertificateInstallServiceHostingType in sslCertificateInstallServiceHostingType_List)
            {
                // WFInstallSslCertificate
                var sslCertificateInstallation = new SslCertificateInstallation()
                {
                    CompanyCode = sslCertificateGeneration.CompanyCode,
                    CustomerCode = sslCertificateGeneration.CustomerCode,
                    DomainName = sslCertificateGeneration.DomainName,
                    DomainName_Installing = "sslbasekit200.com",
                    HostingType = sslCertificateInstallServiceHostingType,
                    ServiceID = 3153
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallation);

                var wfInstallSslCertificate = new WFInstallSslCertificate(messageBrokerRequest);
                wfInstallSslCertificate.Run();

                var opSetSslCertificateInstallServiceActivating =
                   wfInstallSslCertificate.GetStepOperation<OPSetSslCertificateInstallServiceActivating>();

                // WFInstallSslCertificateAsync
                var sslCertificateInstallationAsync = new SslCertificateInstallationAsync()
                {
                    CompanyCode = sslCertificateInstallation.CompanyCode,
                    CustomerCode = sslCertificateInstallation.CustomerCode,
                    DomainName = sslCertificateInstallation.DomainName,
                    DomainName_Installing = sslCertificateInstallation.DomainName_Installing,
                    HostingType = sslCertificateInstallServiceHostingType,
                    CompanyID = wfInstallSslCertificate.SslCertificateServicesResult.CompanyID,
                    CustomerID = wfInstallSslCertificate.SslCertificateServicesResult.CustomerID,
                    CSR_ID = wfInstallSslCertificate.SslCertificateServicesResult.CSR_ID.Value,
                    ServiceID = wfInstallSslCertificate.SslCertificateServicesResult.ServiceID,
                    ServiceID_Installing = opSetSslCertificateInstallServiceActivating.Result.ServiceID_Install,
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallationAsync);

                var wfInstallSslCertificateAsync = new WFInstallSslCertificateAsync(messageBrokerRequest);
                wfInstallSslCertificateAsync.Run();
            }
        }

        [TestMethod]
        public void Generate_Certificate_Install_Basekit()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.LinuxNew);

            // WFGenerateSslCertificate
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                DomainName = "8684sslwin.eu"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGeneration);

            var generate = true;
            if (generate)
            {
                var wfGenerateSslCertificate = new WFGenerateSslCertificate(messageBrokerRequest);
                wfGenerateSslCertificate.Run();

                var opSetSslCertificateServiceActivating =
                    wfGenerateSslCertificate.GetStepOperation<OPSetSslCertificateServiceActivating>();
                // WFGenerateSslCertificateAsync
                var sslCertificateGenerationAsync = new SslCertificateGenerationAsync()
                {
                    CompanyCode = sslCertificateGeneration.CompanyCode,
                    CustomerCode = sslCertificateGeneration.CustomerCode,
                    DomainName = sslCertificateGeneration.DomainName,
                    ServiceID = opSetSslCertificateServiceActivating.Result.ServiceID,
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGenerationAsync);

                // WFGenerateSslCertificateAsync
                var wfGenerateSslCertificateAsync = new WFGenerateSslCertificateAsync(messageBrokerRequest);
                wfGenerateSslCertificateAsync.Run();
            }
        }

        [TestMethod]
        public void Create_Install_Uninstall()
        {
            OPVerifySslCertificateUnprovision op = new OPVerifySslCertificateUnprovision(new SslCertificateProvisionVerification()
            {
                DomainName_Install = "www.foxwindowsamsm111.com",
                Certificate_SerialNumber = "570c863380de215d"
            });

            op.Run();

            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Linux);

            // WFGenerateSslCertificate
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "1400414",
                DomainName = "hostingssllinuxold100.com",
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGeneration);

            var generate = true;
            if (generate)
            {
                var wfGenerateSslCertificate = new WFGenerateSslCertificate(messageBrokerRequest);
                wfGenerateSslCertificate.Run();

                var opSetSslCertificateServiceActivating =
                    wfGenerateSslCertificate.GetStepOperation<OPSetSslCertificateServiceActivating>();

                Assert.IsTrue(wfGenerateSslCertificate.IsSuccess, "Workflow not success: {0}", wfGenerateSslCertificate.GetErrorDescription());

                // WFGenerateSslCertificateAsync
                var sslCertificateGenerationAsync = new SslCertificateGenerationAsync()
                {
                    CompanyCode = sslCertificateGeneration.CompanyCode,
                    CustomerCode = sslCertificateGeneration.CustomerCode,
                    DomainName = sslCertificateGeneration.DomainName,
                    ServiceID = opSetSslCertificateServiceActivating.Result.ServiceID,
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGenerationAsync);

                // WFGenerateSslCertificateAsync
                var wfGenerateSslCertificateAsync = new WFGenerateSslCertificateAsync(messageBrokerRequest);
                wfGenerateSslCertificateAsync.Run();

                Assert.IsTrue(wfGenerateSslCertificateAsync.IsSuccess, "Workflow not success: {0}", wfGenerateSslCertificateAsync.GetErrorDescription());
            }

            foreach (var sslCertificateInstallServiceHostingType in sslCertificateInstallServiceHostingType_List)
            {
                // WFInstallSslCertificate
                var sslCertificateInstallation = new SslCertificateInstallation()
                {
                    CompanyCode = sslCertificateGeneration.CompanyCode,
                    CustomerCode = sslCertificateGeneration.CustomerCode,
                    DomainName = sslCertificateGeneration.DomainName,
                    DomainName_Installing = "www." + sslCertificateGeneration.DomainName,
                    HostingType = sslCertificateInstallServiceHostingType,
                    ServiceID = 41493
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallation);

                var wfInstallSslCertificate = new WFInstallSslCertificate(messageBrokerRequest);
                wfInstallSslCertificate.Run();

                Assert.IsTrue(wfInstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfInstallSslCertificate.GetErrorDescription());

                var opSetSslCertificateInstallServiceActivating =
                    wfInstallSslCertificate.GetStepOperation<OPSetSslCertificateInstallServiceActivating>();

                // WFInstallSslCertificateAsync
                var sslCertificateInstallationAsync = new SslCertificateInstallationAsync()
                {
                    CompanyCode = sslCertificateInstallation.CompanyCode,
                    CustomerCode = sslCertificateInstallation.CustomerCode,
                    DomainName = sslCertificateInstallation.DomainName,
                    DomainName_Installing = sslCertificateInstallation.DomainName_Installing,
                    HostingType = sslCertificateInstallServiceHostingType,
                    CompanyID = wfInstallSslCertificate.SslCertificateServicesResult.CompanyID,
                    CustomerID = wfInstallSslCertificate.SslCertificateServicesResult.CustomerID,
                    CSR_ID = wfInstallSslCertificate.SslCertificateServicesResult.CSR_ID.Value,
                    ServiceID = wfInstallSslCertificate.SslCertificateServicesResult.ServiceID,
                    ServiceID_Installing = opSetSslCertificateInstallServiceActivating.Result.ServiceID_Install,
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallationAsync);

                // WFInstallSslCertificateAsync
                var wfInstallSslCertificateAsync = new WFInstallSslCertificateAsync(messageBrokerRequest);
                wfInstallSslCertificateAsync.Run();

                Assert.IsTrue(wfInstallSslCertificateAsync.IsSuccess, "Workflow not success: {0}", wfInstallSslCertificateAsync.GetErrorDescription());

                // WFUninstallSslCertificate
                var sslCertificateUninstallation = new SslCertificateUninstallation()
                {
                    CompanyCode = sslCertificateInstallation.CompanyCode,
                    CustomerCode = sslCertificateInstallation.CustomerCode,
                    DomainName = sslCertificateInstallation.DomainName,
                    DomainName_Uninstalling = sslCertificateInstallation.DomainName_Installing,
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);

                var wfUninstallSslCertificate = new WFUninstallSslCertificate(messageBrokerRequest);
                wfUninstallSslCertificate.Run();

                Assert.IsTrue(wfUninstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfUninstallSslCertificate.GetErrorDescription());

                // WFUninstallSslCertificateAsync
                var sslCertificateUninstallationAsync = new SslCertificateUninstallationAsync()
                {
                    CompanyCode = sslCertificateInstallation.CompanyCode,
                    CustomerCode = sslCertificateInstallation.CustomerCode,
                    DomainName = sslCertificateInstallation.DomainName,
                    DomainName_Uninstalling = sslCertificateInstallation.DomainName_Installing,
                    HostingType = sslCertificateInstallServiceHostingType,
                    ServiceID_Uninstalling = wfUninstallSslCertificate.SslCertificateInstallServicesResult.ServiceID,
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallationAsync);

                // WFUninstallSslCertificateAsync
                var wfUninstallSslCertificateAsync = new WFUninstallSslCertificateAsync(messageBrokerRequest);
                wfUninstallSslCertificateAsync.Run();

                Assert.IsTrue(wfUninstallSslCertificateAsync.IsSuccess, "Workflow not success: {0}", wfUninstallSslCertificateAsync.GetErrorDescription());
            }
        }

        [TestMethod]
        public void Install_Uninstall()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            //sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Windows);
            //sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Linux);
            //sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.LinuxNew);
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Swite);

            // WFGenerateSslCertificate
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                DomainName = "giorgio-fastcode-20191002-3.com"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGeneration);

            foreach (var sslCertificateInstallServiceHostingType in sslCertificateInstallServiceHostingType_List)
            {
                var prefix = "www";
                switch (sslCertificateInstallServiceHostingType)
                {
                    case SslCertificateInstallServiceHostingType.Linux:
                        if (sslCertificateInstallServiceHostingType_List
                            .Where(ht => ht == SslCertificateInstallServiceHostingType.Windows).Any())
                        {
                            prefix = "lnx";
                        }

                        break;
                    case SslCertificateInstallServiceHostingType.Windows:
                        if (sslCertificateInstallServiceHostingType_List
                            .Where(ht => ht == SslCertificateInstallServiceHostingType.Linux).Any())
                        {
                            prefix = "win";
                        }
                        break;
                }

                // WFInstallSslCertificate
                var sslCertificateInstallation = new SslCertificateInstallation()
                {
                    CompanyCode = sslCertificateGeneration.CompanyCode,
                    CustomerCode = sslCertificateGeneration.CustomerCode,
                    DomainName = sslCertificateGeneration.DomainName,
                    DomainName_Installing = prefix + "." + sslCertificateGeneration.DomainName,
                    HostingType = sslCertificateInstallServiceHostingType,
                    ServiceID = 2158158,
                    SkipEmailNotification = true
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallation);

                var wfInstallSslCertificate = new WFInstallSslCertificate(messageBrokerRequest);
                wfInstallSslCertificate.Run();

                var opInstallSslCertificate =
                    wfInstallSslCertificate.GetStepOperation<OPInstallSslCertificate>();

                if (opInstallSslCertificate.Error.MessageCode.Code !=
                    MessageCodesSslCertificate.ERR_INSTALL_SSL_CERTIFICATE_FAILED.Code)
                {
                    Assert.IsTrue(wfInstallSslCertificate.IsSuccess,
                        "Workflow not success: {0}", wfInstallSslCertificate.GetErrorDescription());
                }

                // WFInstallSslCertificateAsync              
                messageBrokerRequest = GetMessageBrokerRequest(opInstallSslCertificate.Parameter);

                // WFInstallSslCertificateAsync
                var wfInstallSslCertificateAsync = new WFInstallSslCertificateAsync(messageBrokerRequest);
                wfInstallSslCertificateAsync.Run();

                Assert.IsTrue(wfInstallSslCertificateAsync.IsSuccess,
                    "Workflow not success: {0}", wfInstallSslCertificateAsync.GetErrorDescription());

                // WFUninstallSslCertificate
                var sslCertificateUninstallation = new SslCertificateUninstallation()
                {
                    CompanyCode = sslCertificateInstallation.CompanyCode,
                    CustomerCode = sslCertificateInstallation.CustomerCode,
                    DomainName = sslCertificateInstallation.DomainName,
                    DomainName_Uninstalling = sslCertificateInstallation.DomainName_Installing,
                    SkipEmailNotification = true
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);

                var wfUninstallSslCertificate = new WFUninstallSslCertificate(messageBrokerRequest);
                wfUninstallSslCertificate.Run();

                var opUninstallSslCertificate =
                    wfUninstallSslCertificate.GetStepOperation<OPUninstallSslCertificate>();

                if (opUninstallSslCertificate.Error.MessageCode.Code !=
                    MessageCodesSslCertificate.ERR_UNINSTALL_SSL_CERTIFICATE_FAILED.Code)
                {
                    Assert.IsTrue(wfUninstallSslCertificate.IsSuccess,
                        "Workflow not success: {0}", wfUninstallSslCertificate.GetErrorDescription());
                }

                // WFUninstallSslCertificateAsync
                messageBrokerRequest = GetMessageBrokerRequest(opUninstallSslCertificate.Parameter);

                // WFUninstallSslCertificateAsync
                var wfUninstallSslCertificateAsync = new WFUninstallSslCertificateAsync(messageBrokerRequest);
                wfUninstallSslCertificateAsync.Run();

                Assert.IsTrue(wfUninstallSslCertificateAsync.IsSuccess,
                    "Workflow not success: {0}", wfUninstallSslCertificateAsync.GetErrorDescription());
            }
        }

        [TestMethod]
        public void Uninstall_Windows()
        {
            // WFUninstallSslCertificate
            var sslCertificateUninstallation = new SslCertificateUninstallation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "10844486",
                DomainName = "windowsdmarcfox.com",
                DomainName_Uninstalling = "testsubdom1.windowsdmarcfox.com"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);

            var wfUninstallSslCertificate = new WFUninstallSslCertificate(messageBrokerRequest);
            wfUninstallSslCertificate.Run();

            Assert.IsTrue(wfUninstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfUninstallSslCertificate.GetErrorDescription());
        }

        [TestMethod]
        public void Uninstall_Linux()
        {
            // WFUninstallSslCertificate
            var sslCertificateUninstallation = new SslCertificateUninstallation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "6583135",
                ServiceID = 1904,
                DomainName = "hostingssllinuxdev001.com",
            };

            sslCertificateUninstallation.DomainName_Uninstalling = "lnx." + sslCertificateUninstallation.DomainName;

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);

            var wfUninstallSslCertificate = new WFUninstallSslCertificate(messageBrokerRequest);
            wfUninstallSslCertificate.Run();

            Assert.IsTrue(wfUninstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfUninstallSslCertificate.GetErrorDescription());

            var sslCertificateUninstallationAsync = new SslCertificateUninstallationAsync()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "6583135",
                ServiceID = 1903,
                DomainName = "hostingssllinuxdev001.com",
                DomainName_Uninstalling = "www.hostingssllinuxdev001.com",
                HostingType = SslCertificateInstallServiceHostingType.Linux,
                ServiceID_Uninstalling = 1904
            };

            sslCertificateUninstallationAsync.DomainName_Uninstalling = "www." + sslCertificateUninstallationAsync.DomainName;

            messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallationAsync);
            var wfUninstallSslCertificateAsync = new WFUninstallSslCertificateAsync(messageBrokerRequest);
            wfUninstallSslCertificateAsync.Run();


        }

        [TestMethod]
        public void Uninstall_LinuxNew()
        {
            // WFUninstallSslCertificate
            var sslCertificateUninstallation = new SslCertificateUninstallation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "6583135",
                ServiceID = 1276,
                DomainName = "hostingssllinux001.com",
            };

            sslCertificateUninstallation.DomainName_Uninstalling = "www." + sslCertificateUninstallation.DomainName;

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);

            var wfUninstallSslCertificate = new WFUninstallSslCertificate(messageBrokerRequest);
            wfUninstallSslCertificate.Run();

            Assert.IsTrue(wfUninstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfUninstallSslCertificate.GetErrorDescription());
        }

        [TestMethod]
        public void Uninstall_Basekit()
        {

            var sslCertificateUninstallation = new SslCertificateUninstallation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                ServiceID = 2762,
                DomainName = "testbasekitssl2.com",
            };

            sslCertificateUninstallation.DomainName_Uninstalling = "www." + sslCertificateUninstallation.DomainName;

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);

            var wfUninstallSslCertificate = new WFUninstallSslCertificate(messageBrokerRequest);
            wfUninstallSslCertificate.Run();


            var sslCertificateUninstallationAsync = new SslCertificateUninstallationAsync()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                ServiceID = 2762,
                DomainName = "testbasekitssl2.com",
                HostingType = SslCertificateInstallServiceHostingType.BaseKit,
                ServiceID_Uninstalling = 2773
            };

            sslCertificateUninstallationAsync.DomainName_Uninstalling = "www." + sslCertificateUninstallationAsync.DomainName;

            messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallationAsync);
            var wfUninstallSslCertificateAsync = new WFUninstallSslCertificateAsync(messageBrokerRequest);
            wfUninstallSslCertificateAsync.Run();



        }

        [TestMethod]
        public void UninstallAsync_LinuxNew()
        {
            // WFUninstallSslCertificate
            var sslCertificateUninstallationAsync = new SslCertificateUninstallationAsync()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "6483923",
                ServiceID = 2052,
                DomainName = "hostingssldoppiodev016.com",
                HostingType = SslCertificateInstallServiceHostingType.LinuxNew,
                ServiceID_Uninstalling = 2053
            };

            sslCertificateUninstallationAsync.DomainName_Uninstalling = "lnx." + sslCertificateUninstallationAsync.DomainName;

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallationAsync);
            var wfUninstallSslCertificateAsync = new WFUninstallSslCertificateAsync(messageBrokerRequest);
            wfUninstallSslCertificateAsync.Run();

            Assert.IsTrue(wfUninstallSslCertificateAsync.IsSuccess, "Workflow not success: {0}", wfUninstallSslCertificateAsync.GetErrorDescription());
        }

        [TestMethod]
        public void Generate_Renew_Certificate()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Redirect);

            // WFGenerateSslCertificate
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                DomainName = "foxmeltaniantest.com",

            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGeneration);

            var generate = true;
            if (generate)
            {
                var wfGenerateSslCertificate = new WFGenerateSslCertificate(messageBrokerRequest);
                wfGenerateSslCertificate.Run();

                var opSetSslCertificateServiceActivating =
                    wfGenerateSslCertificate.GetStepOperation<OPSetSslCertificateServiceActivating>();
                // WFGenerateSslCertificateAsync
                var sslCertificateGenerationAsync = new SslCertificateGenerationAsync()
                {
                    CompanyCode = sslCertificateGeneration.CompanyCode,
                    CustomerCode = sslCertificateGeneration.CustomerCode,
                    DomainName = sslCertificateGeneration.DomainName,
                    ServiceID = opSetSslCertificateServiceActivating.Result.ServiceID,
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGenerationAsync);

                // WFGenerateSslCertificateAsync
                var wfGenerateSslCertificateAsync = new WFGenerateSslCertificateAsync(messageBrokerRequest);
                wfGenerateSslCertificateAsync.Run();
            }

        }

        [TestMethod]
        public void Revoke()
        {
            var sslCertificateRevocation = new SslCertificateRevocation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "10850833",
                ServiceID = 2228129,
                DomainName = "terzo.20252204-hosting-adv-linux-tarek.com",
                SkipEmailNotification = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRevocation);

            var wfRevokeSslCertificate = new WFRevokeSslCertificate(messageBrokerRequest);
            wfRevokeSslCertificate.Run();

            Assert.IsTrue(wfRevokeSslCertificate.IsSuccess, "Workflow not success: {0}", wfRevokeSslCertificate.GetErrorDescription());
            var DomainsToUninstall = new List<SslCertificateUninstallationDomain>();

            DomainsToUninstall.Add(new SslCertificateUninstallationDomain() { DomainName_Uninstalling = "www.hostingsslconname.name", HostingType = SslCertificateInstallServiceHostingType.Windows });
        }

        [TestMethod]
        public void RevokeAsync()
        {
            var sslCertificateRevocationAsync = new SslCertificateRevocationAsync()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "1400414",
                ServiceID = 2183312,
                CA_Certificate_ID = "38437"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRevocationAsync);

            var wfRevokeSslCertificateAsync = new WFRevokeSslCertificateAsync(messageBrokerRequest);
            wfRevokeSslCertificateAsync.Run();
        }

        [TestMethod]
        public void SslCertificateUninstallationAndRevoke()
        {
            var sslCertificateRevocationSchedule = new SslCertificateUninstallationAndRevoke();
            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRevocationSchedule);
            var wfRevokeSslCertificateOnSchedule = new WFUninstallAndRevokeSslCertificate(messageBrokerRequest);
            wfRevokeSslCertificateOnSchedule.Run();
        }

        [TestMethod]
        public void RevokeOnSchedule()
        {
            var sslCertificateRevocationSchedule = new SslCertificateRevocationSchedule();
            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRevocationSchedule);
            var wfRevokeSslCertificateOnSchedule = new WFRevokeSslCertificateOnSchedule(messageBrokerRequest);
            wfRevokeSslCertificateOnSchedule.Run();
        }


        [TestMethod]
        public void VerifyProvision()
        {
            //var sslCertificateProvisionVerification = new SslCertificateProvisionVerification()
            //{
            //    ServiceID_Install = 2156819,
            //    DomainName = "formaps.it",
            //    DomainName_Install = "ascoli.formaps.it",
            //    HostingType = SslCertificateInstallServiceHostingType.Windows,
            //    Certificate_SerialNumber = "48a108d33783eb07df237bfb28ad82a7"
            //};
            var sslCertificateProvisionVerification = new SslCertificateProvisionVerification()
            {
                ServiceID_Install = 2158125,
                DomainName = "duk200114.eu",
                DomainName_Install = "staging.duk200114.eu",
                HostingType = SslCertificateInstallServiceHostingType.Linux,
                Certificate_SerialNumber = "429409edb959cba9bd24915013dcf659"
            };

            //var sslCertificateProvisionVerification = new SslCertificateProvisionVerification()
            //{
            //    ServiceID_Install = 2044539,
            //    DomainName = "12148lnx.eu",
            //    DomainName_Install = "easy.12148lnx.eu",
            //    HostingType = SslCertificateInstallServiceHostingType.BaseKit,
            //    Certificate_SerialNumber = "4a0b52ba766fb7ae8ea0d53878187baf"
            //};
            //var sslCertificateProvisionVerification = new SslCertificateProvisionVerification()
            //{
            //    ServiceID_Install = 2044539,
            //    DomainName = "12148wpg2.net",
            //    DomainName_Install = "staging.12148wpg2.net",
            //    HostingType = SslCertificateInstallServiceHostingType.LinuxNew,
            //    Certificate_SerialNumber = "17b84fc0d69f28030a125851a2b57c21"
            //};
            var opVerifySslCertificateProvision = new OPVerifySslCertificateProvision(sslCertificateProvisionVerification, 1);
            opVerifySslCertificateProvision.Run();
            //should be (without exception): 
            //var codes = opVerifySslCertificateProvision.Result.StatusCodes;
            //if (codes[codes.Count - 1].Value == (int)HttpStatusCode.OK)
            //{
            //    // verified
            //}
        }

        [TestMethod]
        public void SetSSLCertificateStatusToBeRevoke()
        {
            var changeStatus = new OPChangeSslCertificateServiceStatus(new SslCertificateServiceChangeStatus
            {
                Status = Aruba.Business.DTO.Enums.SslCertificateServiceStatus.ToBeRevoke,
                ServiceID = 2224846, //'experisflaziosite.com'
                CA_Certificate_ID = "1570792",
                Certificate_SerialNumber = "f1cac2594ec10b89ae45365471b564f",
                CSR_ID = 509476,
                Certificate_ExpiresOnUtc = DateTime.Parse("2025-10-23 10:04:51.000"),
                UserIpAddress = "::1",
                Notes = null,
                Operator = "userdev"
            });
            changeStatus.UserContext = new UserContext() { UserName = "userdev" };
            changeStatus.Run();
        }


        [TestMethod]
        public void Verify_OPRequestSslCertificateCA()
        {
            var request = new SslCertificateCARequest()
            {
                DomainName = "hostingssllinuxdev014.com",
                ServiceID = 1870,
                Certificate_CN = "*.hostingssllinuxdev014.com",
                Certificate_CSR = @"-----BEGIN CERTIFICATE REQUEST-----\nMIICyzCCAbMCAQAwgYUxCzAJBgNVBAYTAklUMQswCQYDVQQIDAJBUjEPMA0GA1UE\nBwwGQXJlenpvMRUwEwYDVQQKDAxBcnViYSBTLnAuYS4xGzAZBgNVBAsMEkhvc3Rp\nbmcgRGVwYXJ0bWVudDEkMCIGA1UEAwwbKi5ob3N0aW5nc3NsbGludXhkZXYwMTQu\nY29tMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA1U5dNwyPlB/x3v9R\n+unNIZs24bjPTcqIH9rDo46k2IDtUz3W3kNdrHL616iV7VzIq2sbiGnIR3fe3P4I\n4OmNOUZehrqBzOEf3iYdWxLFDKelXqCx0dk+y9RbkYupzBYTG4fVHSUW70BjXIx5\n+p84ITQ9ZBpnBkDBjdgKSULYmkT8S1pXMkdMN+OaxVOJ/2Wyh1NJcKUwGR8+qjma\neXm7KVxdCZ9H1mAcZjuBYVAfWxjt5pQJpU4LUQGY12fc4uf5FY1dzF2m7XZWFlV0\nbxvJeOrFXwCyKo+swHtDNiVczRztUzQ4oSm5MpoRqEbe7xKnxOZuwvirW3nxEDRE\nQg37JQIDAQABoAAwDQYJKoZIhvcNAQELBQADggEBAJu7nbNr6a3CTkHGyvfnzXcr\nG2KRpo1+/3rJKYt0NtSE5rl1yUiIui9yhkwFIogdE5fXOJhMKOeeHOpWV75DfFPj\n7VNOSocYdRJ/3OzpVPsxnCA4SXNYWMq4b6cmMaSOWrUrBwiT08D56TTK/+dwShr4\nBASy+MOcWZsZst0o06cmfPT5UayeLleiBaNQ3pIB2hJH2SdS+HpOc8hf1gtswzpk\n0u/ePmYyAgtKZicWTABYVyFHxgolK4RizRmpFm9k7RcyRdMAxLkNZuZxtzbLMgzZ\nU3AsOVNkecLtjZH1L/XXAjqUwmHqwLU4XDyKVQ1ta4UbDk7jC/Sb0+SBPZYMD2w=\n-----END CERTIFICATE REQUEST-----\n",
                Admin_Email = "teststaging@staff.aruba.it",
                User_Email = "teststaging@staff.aruba.it"
            };

            var opRequestSslCertificateCA = new OPRequestSslCertificateCA(request);
            opRequestSslCertificateCA.Run();
        }

        [TestMethod]
        public void Verify_OPMakeSslCertificateProvision()
        {
            var request = new SslCertificateProvisioning()
            {
                DomainName = "hosting.ssllinux.name",
                DomainName_Installing = "tlwindows.hosting.ssllinux.name",
                ServiceID_Install = 1520,
                HostingType = SslCertificateInstallServiceHostingType.Windows,
                CSR_ID = 1305,
                Certificate_PEM = @"-----BEGIN CERTIFICATE REQUEST-----\nMIICyzCCAbMCAQAwgYUxCzAJBgNVBAYTAklUMQswCQYDVQQIDAJBUjEPMA0GA1UE\nBwwGQXJlenpvMRUwEwYDVQQKDAxBcnViYSBTLnAuYS4xGzAZBgNVBAsMEkhvc3Rp\nbmcgRGVwYXJ0bWVudDEkMCIGA1UEAwwbKi5ob3N0aW5nc3NsbGludXhkZXYwMTQu\nY29tMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA1U5dNwyPlB/x3v9R\n+unNIZs24bjPTcqIH9rDo46k2IDtUz3W3kNdrHL616iV7VzIq2sbiGnIR3fe3P4I\n4OmNOUZehrqBzOEf3iYdWxLFDKelXqCx0dk+y9RbkYupzBYTG4fVHSUW70BjXIx5\n+p84ITQ9ZBpnBkDBjdgKSULYmkT8S1pXMkdMN+OaxVOJ/2Wyh1NJcKUwGR8+qjma\neXm7KVxdCZ9H1mAcZjuBYVAfWxjt5pQJpU4LUQGY12fc4uf5FY1dzF2m7XZWFlV0\nbxvJeOrFXwCyKo+swHtDNiVczRztUzQ4oSm5MpoRqEbe7xKnxOZuwvirW3nxEDRE\nQg37JQIDAQABoAAwDQYJKoZIhvcNAQELBQADggEBAJu7nbNr6a3CTkHGyvfnzXcr\nG2KRpo1+/3rJKYt0NtSE5rl1yUiIui9yhkwFIogdE5fXOJhMKOeeHOpWV75DfFPj\n7VNOSocYdRJ/3OzpVPsxnCA4SXNYWMq4b6cmMaSOWrUrBwiT08D56TTK/+dwShr4\nBASy+MOcWZsZst0o06cmfPT5UayeLleiBaNQ3pIB2hJH2SdS+HpOc8hf1gtswzpk\n0u/ePmYyAgtKZicWTABYVyFHxgolK4RizRmpFm9k7RcyRdMAxLkNZuZxtzbLMgzZ\nU3AsOVNkecLtjZH1L/XXAjqUwmHqwLU4XDyKVQ1ta4UbDk7jC/Sb0+SBPZYMD2w=\n-----END CERTIFICATE REQUEST-----\n"
            };

            var opRequestSslCertificateCA = new OPMakeSslCertificateProvision(request);
            opRequestSslCertificateCA.Run();
        }

        [TestMethod]
        public void Verify_OPMakeSslCertificateProvision_Basekit()
        {
            var request = new SslCertificateProvisioning()
            {
                DomainName = "basekit-not-existent.com",
                DomainName_Installing = "www.basekit-not-existent.com",
                ServiceID_Install = 1520,
                HostingType = SslCertificateInstallServiceHostingType.BaseKit,
                CSR_ID = 1305,
                Certificate_PEM = @"-----BEGIN CERTIFICATE REQUEST-----\nMIICyzCCAbMCAQAwgYUxCzAJBgNVBAYTAklUMQswCQYDVQQIDAJBUjEPMA0GA1UE\nBwwGQXJlenpvMRUwEwYDVQQKDAxBcnViYSBTLnAuYS4xGzAZBgNVBAsMEkhvc3Rp\nbmcgRGVwYXJ0bWVudDEkMCIGA1UEAwwbKi5ob3N0aW5nc3NsbGludXhkZXYwMTQu\nY29tMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA1U5dNwyPlB/x3v9R\n+unNIZs24bjPTcqIH9rDo46k2IDtUz3W3kNdrHL616iV7VzIq2sbiGnIR3fe3P4I\n4OmNOUZehrqBzOEf3iYdWxLFDKelXqCx0dk+y9RbkYupzBYTG4fVHSUW70BjXIx5\n+p84ITQ9ZBpnBkDBjdgKSULYmkT8S1pXMkdMN+OaxVOJ/2Wyh1NJcKUwGR8+qjma\neXm7KVxdCZ9H1mAcZjuBYVAfWxjt5pQJpU4LUQGY12fc4uf5FY1dzF2m7XZWFlV0\nbxvJeOrFXwCyKo+swHtDNiVczRztUzQ4oSm5MpoRqEbe7xKnxOZuwvirW3nxEDRE\nQg37JQIDAQABoAAwDQYJKoZIhvcNAQELBQADggEBAJu7nbNr6a3CTkHGyvfnzXcr\nG2KRpo1+/3rJKYt0NtSE5rl1yUiIui9yhkwFIogdE5fXOJhMKOeeHOpWV75DfFPj\n7VNOSocYdRJ/3OzpVPsxnCA4SXNYWMq4b6cmMaSOWrUrBwiT08D56TTK/+dwShr4\nBASy+MOcWZsZst0o06cmfPT5UayeLleiBaNQ3pIB2hJH2SdS+HpOc8hf1gtswzpk\n0u/ePmYyAgtKZicWTABYVyFHxgolK4RizRmpFm9k7RcyRdMAxLkNZuZxtzbLMgzZ\nU3AsOVNkecLtjZH1L/XXAjqUwmHqwLU4XDyKVQ1ta4UbDk7jC/Sb0+SBPZYMD2w=\n-----END CERTIFICATE REQUEST-----\n"
            };

            var opRequestSslCertificateCA = new OPMakeSslCertificateProvision(request);
            opRequestSslCertificateCA.Run();
        }

        [TestMethod]
        public void Verify_WFInsertSslCertificateNotes()
        {
            var sslCertificateRevocationSchedule = new SslCertificateNoteCreation()
            {
                ServiceID = 243,
                Notes = "test" + Guid.NewGuid().ToString(),
                UserIns = "UNIT TEST"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRevocationSchedule);

            var wfInsertSslCertificateNotes = new WFInsertSslCertificateNotes(messageBrokerRequest);
            wfInsertSslCertificateNotes.Run();
        }

        [TestMethod]
        public void GET_sslCertificateStoredQuery()
        {
            var sslCertificateStoredQuery = new SslCertificateStoredQuery()
            {
                CSR_ID = 1305,
                DomainName = "hosting.ssllinux.name"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateStoredQuery);

            var wfGetSslCertificateStored = new WFGetSslCertificateStored(messageBrokerRequest);
            wfGetSslCertificateStored.Run();
        }

        [TestMethod]
        public void Generate_Certificate_And_Install()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Redirect);

            // WFGenerateSslCertificate
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "9426014",
                DomainName = "carlo.foxcheckredirectflow.com"

            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGeneration);

            var wfGenerateSslCertificate = new WFGenerateSslCertificate(messageBrokerRequest);
            wfGenerateSslCertificate.Run();

            var opSetSslCertificateServiceActivating =
                wfGenerateSslCertificate.GetStepOperation<OPSetSslCertificateServiceActivating>();
            // WFGenerateSslCertificateAsync
            var sslCertificateGenerationAsync = new SslCertificateGenerationAsync()
            {
                CompanyCode = sslCertificateGeneration.CompanyCode,
                CustomerCode = sslCertificateGeneration.CustomerCode,
                DomainName = sslCertificateGeneration.DomainName,
                ServiceID = opSetSslCertificateServiceActivating.Result.ServiceID,
            };

            messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGenerationAsync);

            // WFGenerateSslCertificateAsync
            var wfGenerateSslCertificateAsync = new WFGenerateSslCertificateAsync(messageBrokerRequest);
            wfGenerateSslCertificateAsync.Run();

            // Install certificate             
            foreach (var sslCertificateInstallServiceHostingType in sslCertificateInstallServiceHostingType_List)
            {
                // WFInstallSslCertificate
                var sslCertificateInstallation = new SslCertificateInstallation()
                {
                    CompanyCode = sslCertificateGeneration.CompanyCode,
                    CustomerCode = sslCertificateGeneration.CustomerCode,
                    DomainName = sslCertificateGeneration.DomainName,
                    DomainName_Installing = sslCertificateGeneration.DomainName,
                    HostingType = sslCertificateInstallServiceHostingType,
                    ServiceID = opSetSslCertificateServiceActivating.Result.ServiceID
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallation);

                var wfInstallSslCertificate = new WFInstallSslCertificate(messageBrokerRequest);
                wfInstallSslCertificate.Run();

                Assert.IsTrue(wfInstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfInstallSslCertificate.GetErrorDescription());

                var opSetSslCertificateInstallServiceActivating =
                    wfInstallSslCertificate.GetStepOperation<OPSetSslCertificateInstallServiceActivating>();

                // WFInstallSslCertificateAsync
                var sslCertificateInstallationAsync = new SslCertificateInstallationAsync()
                {
                    CompanyCode = sslCertificateInstallation.CompanyCode,
                    CustomerCode = sslCertificateInstallation.CustomerCode,
                    DomainName = sslCertificateInstallation.DomainName,
                    DomainName_Installing = sslCertificateInstallation.DomainName_Installing,
                    HostingType = sslCertificateInstallServiceHostingType,
                    CompanyID = wfInstallSslCertificate.SslCertificateServicesResult.CompanyID,
                    CustomerID = wfInstallSslCertificate.SslCertificateServicesResult.CustomerID,
                    CSR_ID = wfInstallSslCertificate.SslCertificateServicesResult.CSR_ID.Value,
                    ServiceID = wfInstallSslCertificate.SslCertificateServicesResult.ServiceID,
                    ServiceID_Installing = opSetSslCertificateInstallServiceActivating.Result.ServiceID_Install,
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallationAsync);

                // WFInstallSslCertificateAsync
                var wfInstallSslCertificateAsync = new WFInstallSslCertificateAsync(messageBrokerRequest);
                wfInstallSslCertificateAsync.Run();

                Assert.IsTrue(wfInstallSslCertificateAsync.IsSuccess, "Workflow not success: {0}", wfInstallSslCertificateAsync.GetErrorDescription());
            }
        }

        [TestMethod]
        public void Generate_Certificate_And_InstallFazio()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.BaseKit);

            // WFGenerateSslCertificate
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "9426014",
                DomainName = "pippoplutopaperino2024.it"

            };

            // Install certificate             
            foreach (var sslCertificateInstallServiceHostingType in sslCertificateInstallServiceHostingType_List)
            {
                // WFInstallSslCertificate
                var sslCertificateInstallation = new SslCertificateInstallation()
                {
                    CompanyCode = sslCertificateGeneration.CompanyCode,
                    CustomerCode = sslCertificateGeneration.CustomerCode,
                    DomainName = sslCertificateGeneration.DomainName,
                    DomainName_Installing = sslCertificateGeneration.DomainName,
                    HostingType = sslCertificateInstallServiceHostingType,
                    ServiceID = 2224344
                };

                var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallation);

                var wfInstallSslCertificate = new WFInstallSslCertificate(messageBrokerRequest);
                wfInstallSslCertificate.Run();

                Assert.IsTrue(wfInstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfInstallSslCertificate.GetErrorDescription());

                var opSetSslCertificateInstallServiceActivating =
                    wfInstallSslCertificate.GetStepOperation<OPSetSslCertificateInstallServiceActivating>();

                // WFInstallSslCertificateAsync
                var sslCertificateInstallationAsync = new SslCertificateInstallationAsync()
                {
                    CompanyCode = sslCertificateInstallation.CompanyCode,
                    CustomerCode = sslCertificateInstallation.CustomerCode,
                    DomainName = sslCertificateInstallation.DomainName,
                    DomainName_Installing = sslCertificateInstallation.DomainName_Installing,
                    HostingType = sslCertificateInstallServiceHostingType,
                    CompanyID = wfInstallSslCertificate.SslCertificateServicesResult.CompanyID,
                    CustomerID = wfInstallSslCertificate.SslCertificateServicesResult.CustomerID,
                    CSR_ID = wfInstallSslCertificate.SslCertificateServicesResult.CSR_ID.Value,
                    ServiceID = wfInstallSslCertificate.SslCertificateServicesResult.ServiceID,
                    ServiceID_Installing = opSetSslCertificateInstallServiceActivating.Result.ServiceID_Install,
                };

                messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallationAsync);

                // WFInstallSslCertificateAsync
                var wfInstallSslCertificateAsync = new WFInstallSslCertificateAsync(messageBrokerRequest);
                wfInstallSslCertificateAsync.Run();

                Assert.IsTrue(wfInstallSslCertificateAsync.IsSuccess, "Workflow not success: {0}", wfInstallSslCertificateAsync.GetErrorDescription());
            }
        }

        [TestMethod]
        public void Renew()
        {
            /*var sslCertificatesRenovation = new SslCertificatesRenovation() { };
            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificatesRenovation);
            var wfRenewSslCertificates = new WFRenewSslCertificates(messageBrokerRequest);
            wfRenewSslCertificates.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wfRenewSslCertificates.Run();*/


            var sslCertificatesRenovation = new SslCertificatesRenovation()
            {
                SkipCustomerEmailNotification = false,
                SkipUpdateExpireDate = false,
                UserIns = "AutomaticRenewSSL"
            };
            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificatesRenovation);
            var wfRenewSslCertificates = new WFRenewSslCertificates(messageBrokerRequest);
            wfRenewSslCertificates.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wfRenewSslCertificates.Run();
        }

        [TestMethod]
        public void CheckInstallation()
        {
            var sslCertificatesCheckInstallation = new SslCertificatesCheckInstallation() { };
            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificatesCheckInstallation);
            var wfCheckInstallationSslCertificates = new WFCheckInstallationSslCertificates(messageBrokerRequest);
            wfCheckInstallationSslCertificates.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wfCheckInstallationSslCertificates.Run();
        }

        [TestMethod]
        public void RenewalAsync()
        {
            var files = Directory.GetFiles(@"c:\Test", "*.xml");
            foreach (string file in files)
            {
                SslCertificateRenewalAsync sslCertificateRenewalAsync = null;
                using (XmlReader stream_reader = XmlReader.Create(file))
                {
                    // var serialized = stream_reader.ReadContentAsString();
                    XmlSerializer serializer = new XmlSerializer(typeof(SslCertificateRenewalAsync));
                    sslCertificateRenewalAsync = (SslCertificateRenewalAsync)serializer.Deserialize(stream_reader);
                    stream_reader.Close();
                }

                var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRenewalAsync);
                var wfRenewSslCertificatesAsync = new WFRenewSslCertificatesAsync(messageBrokerRequest);
                wfRenewSslCertificatesAsync.Run();

                var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
                sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Linux);
                sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Windows);


                var opSetSslCertificateServiceActivating =
                wfRenewSslCertificatesAsync.GetStepOperation<OPSetSslCertificateServiceActivating>();

                // Install certificate             
                foreach (var sslCertificateInstallServiceHostingType in sslCertificateInstallServiceHostingType_List)
                {
                    // WFInstallSslCertificate
                    var sslCertificateInstallation = new SslCertificateInstallation()
                    {
                        CompanyCode = opSetSslCertificateServiceActivating.Parameter.CompanyCode,
                        CustomerCode = opSetSslCertificateServiceActivating.Parameter.CustomerCode,
                        DomainName = opSetSslCertificateServiceActivating.Parameter.DomainName,
                        DomainName_Installing = sslCertificateInstallServiceHostingType ==
                        SslCertificateInstallServiceHostingType.Linux ?
                        "lnx." + opSetSslCertificateServiceActivating.Parameter.DomainName :
                        "win." + opSetSslCertificateServiceActivating.Parameter.DomainName,
                        HostingType = sslCertificateInstallServiceHostingType,
                        ServiceID = opSetSslCertificateServiceActivating.Result.ServiceID
                    };

                    messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallation);

                    var wfInstallSslCertificate = new WFInstallSslCertificate(messageBrokerRequest);
                    wfInstallSslCertificate.Run();

                    Assert.IsTrue(wfInstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfInstallSslCertificate.GetErrorDescription());

                    var opSetSslCertificateInstallServiceActivating =
                        wfInstallSslCertificate.GetStepOperation<OPSetSslCertificateInstallServiceActivating>();

                    // WFInstallSslCertificateAsync
                    var sslCertificateInstallationAsync = new SslCertificateInstallationAsync()
                    {
                        CompanyCode = sslCertificateInstallation.CompanyCode,
                        CustomerCode = sslCertificateInstallation.CustomerCode,
                        DomainName = sslCertificateInstallation.DomainName,
                        DomainName_Installing = sslCertificateInstallation.DomainName_Installing,
                        HostingType = sslCertificateInstallServiceHostingType,
                        CompanyID = wfInstallSslCertificate.SslCertificateServicesResult.CompanyID,
                        CustomerID = wfInstallSslCertificate.SslCertificateServicesResult.CustomerID,
                        CSR_ID = wfInstallSslCertificate.SslCertificateServicesResult.CSR_ID.Value,
                        ServiceID = wfInstallSslCertificate.SslCertificateServicesResult.ServiceID,
                        ServiceID_Installing = opSetSslCertificateInstallServiceActivating.Result.ServiceID_Install,
                    };

                    messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallationAsync);

                    // WFInstallSslCertificateAsync
                    var wfInstallSslCertificateAsync = new WFInstallSslCertificateAsync(messageBrokerRequest);
                    wfInstallSslCertificateAsync.Run();

                    Assert.IsTrue(wfInstallSslCertificateAsync.IsSuccess, "Workflow not success: {0}", wfInstallSslCertificateAsync.GetErrorDescription());
                }
            }
        }

        [TestMethod]
        public void Change_Service_Status_OK()
        {
            var sslCertificateServiceChangeStatus = new SslCertificateServiceChangeStatus()
            {
                Operator = "Unit Test",
                Notes = "UnitTest note (" + DateTime.Now + ")",
                Status = SslCertificateServiceStatus.Renewing,
                ServiceID = 4588
            };
            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateServiceChangeStatus);
            var wfRenewSslCertificates = new WFChangeStatusSslCertificate(messageBrokerRequest);
            wfRenewSslCertificates.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wfRenewSslCertificates.Run();
        }

        [TestMethod]
        public void Change_Install_Service_Status_OK()
        {
            var sslCertificateInstallServiceChangeStatus = new SslCertificateInstallServiceChangeStatus()
            {
                Operator = "Unit Test",
                Notes = "UnitTest note (" + DateTime.Now + ")",
                ServiceID_Install = 4532,
                Status = SslCertificateInstallServiceStatus.Unprovisioned
            };
            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallServiceChangeStatus);
            var wf = new WFChangeStatusSslInstallation(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }

        [TestMethod]
        public void SslService_Set_NotRenew_Flag_OK()
        {
            var sslCertificateInstallServiceChangeStatus = new SslCertificateServiceNotRenew()
            {
                Operator = "Unit Test",
                Notes = "UnitTest note (" + DateTime.Now + ")",
                ServiceID = 4588
            };
            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallServiceChangeStatus);
            var wf = new WFSetSslCertificateServiceNotRenew(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }

        [TestMethod]
        public void OP_Make_Provision_Hst_Win_OK()
        {
            try
            {
                var par = new SslCertificateProvisioning()
                {
                    DomainName = "basekitmbombardipro.com",
                    HostingType = SslCertificateInstallServiceHostingType.Windows,
                    DomainName_Installing = "www.basekitmbombardipro.com",
                    ServiceID_Install = 47
                };
                var op = new OPMakeSslCertificateProvision(par);
                op.Run();
            }
            catch (Exception e)
            {
                Assert.Fail(e.ToString());
            }
        }

        [TestMethod]
        public void OP_Make_Provision_Hst_TL_Win_OK()
        {
            try
            {
                var par = new SslCertificateProvisioning()
                {
                    DomainName = "ssltestredirectoldlnx2.com",
                    HostingType = SslCertificateInstallServiceHostingType.Linux,
                    DomainName_Installing = "www.ssltestredirectoldlnx2.com",
                    ServiceID_Install = 395232,
                    CSR_ID = 53700,
                    IsRenew = false,
                    Certificate_PFX_EXPORT_PASSWORD = "VUZRNDO3IYNL",
                    ProvisioningIpAddress = null,
                    Certificate_PEM = "-----BEGIN CERTIFICATE-----\nMIIFiDCCBHCgAwIBAgIIBdbfe0TJahgwDQYJKoZIhvcNAQELBQAwXTELMAkGA1UE\nBhMCSVQxIzAhBgNVBAoMGkFjdGFsaXMgUy5wLkEuLzAzMzU4NTIwOTY3MSkwJwYD\nVQQDDCBBY3RhbGlzIEF1dGhlbnRpY2F0aW9uIENBIFBURSBHMTAeFw0xODAzMDIx\nNTAzMjFaFw0xOTAzMDIxNTAzMjFaMFwxMzAxBgNVBAsMKkRvbWFpbiBDb250cm9s\nIFZhbGlkYXRlZCBieSBBY3RhbGlzIFMucC5BLjElMCMGA1UEAwwcKi5zc2x0ZXN0\ncmVkaXJlY3RvbGRsbngyLmNvbTCCASIwDQYJKoZIhvcNAQEBBQADggEPADCCAQoC\nggEBAM1Ry2//mFtIayxiKeTYm8W+z32wmWHw98GhgE+cr2yJJUnsvHmGPuxkLnAd\nihXGpI0eAwpBC7h5WcoIZ+dOQOsseiDsMX9YgYMlxntkXNGC2zPJ/aMdaEqrvJTt\nVLJnrxFpf+q6gfmm9lJ4mipPL5xrkFdoHxxVBtulMTC+HxvqRj2yFa3iRZ24om3T\nbufxhW1SJc9vAjA2HEmewALVm48YATmhmYOTLCeCF/Ea+Fz+BdH3UgOszPvju0oD\nrXn3mMgIMkwwlXiaZVMI/JjTlD4OZrz4gnPTJgzvxG5CzNcV5lTDh2Z1t6wnu9ne\nhInOJCIPhUykyuBYEygt+VgTm/UCAwEAAaOCAkswggJHMB0GA1UdDgQWBBRYMmUJ\nZDOkcjEFG3nkraN2onAgpjAMBgNVHRMBAf8EAjAAMB8GA1UdIwQYMBaAFJ+tIseE\n+JZtiXJIpW9w7f8shhqjMFYGA1UdIARPME0wSwYGK4EfARcBMEEwPwYIKwYBBQUH\nAgEWM2h0dHBzOi8vcG9ydGFsLmFjdGFsaXMuaXQvUmVwb3NpdG9yeS9Qb2xpY3kv\nU1NML0NQUzCCASkGA1UdHwSCASAwggEcMIHaoIHXoIHUhoHRbGRhcDovL2xkYXAt\ncHRlLmFjdGFsaXMuaXQvY24lM2RBY3RhbGlzJTIwUXVhbGlmaWVkJTIwQ2VydGlm\naWNhdGVzJTIwUFRFJTIwQ0ElMjBHMSxvdSUzZFF1YWxpZmllZCUyMENlcnRpZmlj\nYXRpb24lMjBTZXJ2aWNlJTIwUHJvdmlkZXIsbyUzZEFjdGFsaXMlMjBTLnAuQS4l\nMmYwMzM1ODUyMDk2NyxjJTNkSVQ/Y2VydGlmaWNhdGVSZXZvY2F0aW9uTGlzdDti\naW5hcnkwPaA7oDmGN2h0dHA6Ly9wb3J0YWwtcHRlLmFjdGFsaXMuaXQvUmVwb3Np\ndG9yeS9RTEZQVEVHMS9nZXRDUkwwDgYDVR0PAQH/BAQDAgWgMB0GA1UdJQQWMBQG\nCCsGAQUFBwMBBggrBgEFBQcDAjBDBgNVHREEPDA6ghwqLnNzbHRlc3RyZWRpcmVj\ndG9sZGxueDIuY29tghpzc2x0ZXN0cmVkaXJlY3RvbGRsbngyLmNvbTANBgkqhkiG\n9w0BAQsFAAOCAQEAI3Yq08HHFgcCxiJ126WjOa2Q4RgrROzpJqOXEaCcx+IKYZnp\n5G8/vgzi5O5LZ2ewc0Fnf+8EEwnmK0JPBvVcijOg3ANc/BEZ5pOrCIBgCp7LkEl6\ni0bi8rg3Mey0uOOs37k6cdtMi1xN5ehIpgwfIrDJcDOiI6tQtfpngZjdtktFSaM/\nV+GICLCX79/lEOmC7awB84m53Enx5dlTIkPZARY52uNFufr7W51xpQX+5AOBBS5i\nkE/BGhNT4vQDHZY+oXPK7Oy/Y4iMM2GU1bc7TBnTdqki5FAqzIcPzj3FAmkbyJOY\n4Xf8ngwlLGfiDHNYDbJ4s8VVhiA9+FYQPwaAFA==\n-----END CERTIFICATE-----\n",
                    Certificate_PFX = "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"
                };

                var op = new OPMakeSslCertificateProvision(par);
                op.Run();
            }
            catch (Exception e)
            {
                Assert.Fail(e.ToString());
            }
        }

        [TestMethod]
        public void OP_Make_Provision_Staging_LnxNew_OK()
        {
            try
            {
                var par = new SslCertificateProvisioning()
                {
                    DomainName = "14176lnx.com ",
                    HostingType = SslCertificateInstallServiceHostingType.LinuxNew,
                    DomainName_Installing = "www.14176lnx.com ",
                    ServiceID_Install = 2409754,
                    CSR_ID = 502715,
                    IsRenew = true,
                    ProvisioningIpAddress = null,
                    Certificate_PEM = "-----BEGIN CERTIFICATE-----\nMIIFgDCCBGigAwIBAgIQOBe5sDQpT1DVSehKseYmuzANBgkqhkiG9w0BAQsFADCB\niTELMAkGA1UEBhMCSVQxEDAOBgNVBAgMB0JlcmdhbW8xGTAXBgNVBAcMEFBvbnRl\nIFNhbiBQaWV0cm8xFzAVBgNVBAoMDkFjdGFsaXMgUy5wLkEuMTQwMgYDVQQDDCtB\nY3RhbGlzIERvbWFpbiBWYWxpZGF0aW9uIFNlcnZlciBDQSBHMSBUZXN0MB4XDTIw\nMDkxMDA5MDUyM1oXDTIxMTIwOTA5MDUyM1owGTEXMBUGA1UEAwwOKi4xNDE3Nmxu\neC5jb20wggEiMA0GCSqGSIb3DQEBAQUAA4IBDwAwggEKAoIBAQDQrm9jjQ/ozLqB\nrB6jDdjs6UQKSVEMP4T9pQXIqZMewna/TTXcj56MN0gxF8jb7HTqTUBdNP2WgkvL\nV5tUEUBO0xUAsiZY+1/PyMLkrsnz7imJSdsnaCBht3GdCd0VEcXq9VR2wA+rTg8D\nqcW+usU8g0Axn9tXQUU8blLzUIRFD0ijdZyt2O55Mw3OyAnJh1ERfgK7QRBZiQ0s\nKaRR761rCZqRLwqM35uFJ3skXG8Nxcp5wxIXg+vFwgKod6kYWQgCsVv+aKPRhoW3\nScZJudFfeSLnixQLjT+2+7y2dcsf0uFCLjwOv5yy+7UOyaBBufc/P8TFgsbK8Uxm\nX0AzlRSRAgMBAAGjggJRMIICTTAMBgNVHRMBAf8EAjAAMB8GA1UdIwQYMBaAFPuX\np8ajxYDRsOjwI4dEQj/h1+5nMIGDBggrBgEFBQcBAQR3MHUwOgYIKwYBBQUHMAKG\nLmh0dHA6Ly9jYWNlcnQtcHRlLmFjdGFsaXMuaXQvY2VydHMvYXV0aHN1YmNhZHYw\nNwYIKwYBBQUHMAGGK2h0dHA6Ly9vY3NwLXB0ZS5hY3RhbGlzLml0L29jc3AvYXV0\naHN1YmNhZHYwJwYDVR0RBCAwHoIOKi4xNDE3NmxueC5jb22CDDE0MTc2bG54LmNv\nbTBRBgNVHSAESjBIMDwGBiuBHwEXATAyMDAGCCsGAQUFBwIBFiRodHRwczovL3d3\ndy5hY3RhbGlzLml0L2FyZWEtZG93bmxvYWQwCAYGZ4EMAQIBMB0GA1UdJQQWMBQG\nCCsGAQUFBwMCBggrBgEFBQcDATA/BgNVHR8EODA2MDSgMqAwhi5odHRwOi8vcG9y\ndGFsLXB0ZS5hY3RhbGlzLml0L2NybHMvYXV0aGR2ZzEuY3JsMB0GA1UdDgQWBBQb\nBKbHmKwOpaqq8ARrCrDh2MJLFDAOBgNVHQ8BAf8EBAMCBaAwgYoGCisGAQQB1nkC\nBAIEfAR6AHgAdgCwzIPlpfl9a698CcwoSQSHKsfoixMsY1C3xv0m4WxsdwAAAXR3\nTE3fAAAEAwBHMEUCIAC3HVW+jbt7mDLZFA/Gzjqp1gGN7prFFuMhmQaV8MCxAiEA\nt2LOL5YBVx3d7VgX2VbEMqfTyuC+I/F4F3Mf8oeMTlYwDQYJKoZIhvcNAQELBQAD\nggEBACK28RYbGtPw1IrLLjKuCN8CA8/y8+wmiBPT4geiVircgpUowbS/nwejagvZ\ne5yApgmi7CHfntgdu3QwmzTkT9GH6KOiNR0wV1lZwX98KbcgELkJ0PCUWGlhyYkj\n+wMUkE2AiOkSsAJcN86sO+pLX7G9C5zIvvEBDbiU6yllwDjlPaBRUt7y8BIyTR8k\n5QpIJlW68YUzNlbM+XYOQ+okB6FyfD71XPzDLxQdKIXvcIyor8pseiKBJVkz108C\n4d1wgCp1xyRQDtYLrY8wuN1IiDruE8giOw8al2yWfhqpyv+HrSnRrCHKSnJFj0rQ\ng4xR8kXmH1zbrIfrMfk1wamj5V8=\n-----END CERTIFICATE-----\n",
                };

                var op = new OPMakeSslCertificateProvision(par);
                op.Run();
            }
            catch (Exception e)
            {
                Assert.Fail(e.ToString());
            }
        }

        [TestMethod]
        public void OP_VerifyProvision_OK()
        {
            try
            {
                var par = new SslCertificateProvisionVerification()
                {
                    ServiceID_Install = 47,
                    DomainName = "thomasitebuilder2.it",
                    DomainName_Install = "terzolivello.thomasitebuilder2.it"
                };
                var op = new OPVerifySslCertificateProvision(par);
                op.Run();
            }
            catch (Exception e)
            {
                Assert.Fail(e.ToString());
            }
        }

        [TestMethod]
        public void OP_VerifyProvision2_OK()
        {
            try
            {
                var par = new SslCertificateProvisionVerification()
                {
                    ServiceID_Install = 47,
                    DomainName = "10110swite.eu",
                    DomainName_Install = "www.10110swite.eu",
                    HostingType = SslCertificateInstallServiceHostingType.Swite,
                    Certificate_SerialNumber = "3c3c09d1a65b8e1b"
                };
                var op = new OPVerifySslCertificateProvision(par);
                op.Run();
            }
            catch (Exception e)
            {
                Assert.Fail(e.ToString());
            }
        }

        [TestMethod]
        public void OP_VerifyProvision2_KO()
        {
            try
            {
                var par = new SslCertificateProvisionVerification()
                {
                    ServiceID_Install = 47,
                    DomainName = "dom--not--exists--1.eu",
                    DomainName_Install = "www.dom--not--exists--1.eu",
                    HostingType = SslCertificateInstallServiceHostingType.Swite,
                    Certificate_SerialNumber = "3c3c09d1a65b8e1b"
                };
                var op = new OPVerifySslCertificateProvision(par);
                op.Run();
            }
            catch (Exception e)
            {
                Assert.Fail(e.ToString());
            }
        }

        [TestMethod]
        public void OP_MakeSslCertificateUnprovision_OK()
        {
            try
            {
                var par = new SslCertificateUnprovisioning()
                {
                    DomainName = "8826win.eu",
                    HostingType = SslCertificateInstallServiceHostingType.Windows,
                    DomainName_Uninstalling = "www.8826win.eu",
                    ServiceID_Uninstalling = 419568
                };
                var op = new OPMakeSslCertificateUnprovision(par);
                op.Run();
            }
            catch (Exception e)
            {
                Assert.Fail(e.ToString());
            }
        }

        [TestMethod]
        public void WFRenewSslCertificateBulkAsync()
        {
            var sslCertificateRenewBulk = new SslCertificateRenewBulk()
            {
                //
                FromGeneratedOnUtc = new DateTime(2018, 6, 4, 0, 0, 0, 0, 0),
                ToGeneratedOnUtc = new DateTime(2018, 6, 4, 14, 23, 59, 999),
                //FromExpiresOnUtc = new DateTime(2019, 3, 15, 11, 10, 0, 0, 0),
                //ToExpiresOnUtc = new DateTime(2019, 5, 20, 11, 23,59, 999),
                //SslCertificateServiceStatus = SslCertificateServiceStatus.Renewed,
                UserIns = "Test " + Guid.NewGuid()
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRenewBulk);
            messageBrokerRequest.IsAsync = true;
            var wf = new WFRenewSslCertificateBulk(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }

        [TestMethod]
        public void WFRenewSslCertificateBulkAsync_Single()
        {
            var sslCertificateRenewBulk = new SslCertificateRenewBulk()
            {
                UserIns = "Test-" + Guid.NewGuid(),
                MaxCount = 1
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRenewBulk);
            messageBrokerRequest.IsAsync = true;
            var wf = new WFRenewSslCertificateBulk(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }

        [TestMethod]
        public void RenewBulk_SendReportNotificationIfNeeded()
        {
            var par1 = new List<Aruba.Business.ReadModel.SslCertificate.GetSslCertificateRenewBulkResult.SslCertificateService>()
            {
               new Aruba.Business.ReadModel.SslCertificate.GetSslCertificateRenewBulkResult.SslCertificateService() { DomainName = "test.com" }
            };

            var op = new OPRenewSslCertificateBulk(new SslCertificateRenewBulk() { ReportEmailAddress = "m.leali@fastcode.it" });
            op.SendReportNotificationIfNeeded(par1.ToArray());
        }

        [TestMethod]
        public void WFInstallSslCertificateBulkAsync()
        {
            var sslCertificateInstallationBulk = new SslCertificateInstallationBulk()
            {
                //22/05/2018 17:00
                FromProvisioningOnUtc = new DateTime(2018, 5, 22, 17, 0, 0, 0, 0),
                ToProvisioningOnUtc = new DateTime(2018, 5, 22, 17, 0, 59, 999),
                //SslCertificateInstallServiceStatus = SslCertificateInstallServiceStatus.ProvisioningError,
                ReportEmailAddress = "g.baroncelli@fastcode.it",
                // SslCertificateInstallServiceHostingType = 
                UserIns = "Test " + Guid.NewGuid()
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallationBulk);
            messageBrokerRequest.IsAsync = true;
            var wf = new WFInstallSslCertificateBulk(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }

        [TestMethod]
        public void WFInstallSslCertificate()
        {
            // WFInstallSslCertificate
            var sslCertificateInstallation = new SslCertificateInstallation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "10088765",
                ServiceID = 2211712,
                DomainName = "giorgio-fastcode-20200316-1.com",
                DomainName_Installing = "www.giorgio-fastcode-20200316-1.com",
                HostingType = SslCertificateInstallServiceHostingType.Windows, //is linux new !!
                //IdDominio = 6037752,
                //IsRenew = true,
                UserIns = "ARUBA\\userdev",
                //Note = "Installazione BULK From FILE",
                SkipEmailNotification = false,
                SkipForceSsl = true,
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallation);

            var wfInstallSslCertificate = new WFInstallSslCertificate(messageBrokerRequest);
            wfInstallSslCertificate.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wfInstallSslCertificate.Run();

            Assert.IsTrue(wfInstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfInstallSslCertificate.GetErrorDescription());
        }

        [TestMethod]
        public void OPSetHttpsRedirectSsl()
        {
            try
            {
                var par = new SetHttpsRedirect()
                {
                    ServiceID_Install = 2157857,
                    DomainName = "testdomaindmitry59.com",
                    DomainName_Install = "lnx.testdomaindmitry59.com",
                    HostingType = SslCertificateInstallServiceHostingType.LinuxNew,
                    Enabled = true
                };
                var op = new OPSetHttpsRedirect(par);
                op.Run();
            }
            catch (Exception e)
            {
                Assert.Fail(e.ToString());
            }
        }

        [TestMethod]
        public void WFInstallSslCertificateAsync()
        {
            // WFInstallSslCertificate
            var sslCertificateInstallation = new SslCertificateInstallation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "666",
                ServiceID = 2157583,
                DomainName = "giorgio-fastcode-20191002-1.com",
                DomainName_Installing = "staging.giorgio-fastcode-20191002-1.com",
                HostingType = SslCertificateInstallServiceHostingType.LinuxNew,
                SkipEmailNotification = true,
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallation);

            var wfInstallSslCertificate = new WFInstallSslCertificate(messageBrokerRequest);
            wfInstallSslCertificate.Run();

            Assert.IsTrue(wfInstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfInstallSslCertificate.GetErrorDescription());

            var opSetSslCertificateInstallServiceActivating =
                wfInstallSslCertificate.GetStepOperation<OPSetSslCertificateInstallServiceActivating>();

            // WFInstallSslCertificateAsync
            var sslCertificateInstallationAsync = new SslCertificateInstallationAsync()
            {
                CompanyCode = sslCertificateInstallation.CompanyCode,
                CustomerCode = sslCertificateInstallation.CustomerCode,
                DomainName = sslCertificateInstallation.DomainName,
                DomainName_Installing = sslCertificateInstallation.DomainName_Installing,
                HostingType = sslCertificateInstallation.HostingType,
                CompanyID = wfInstallSslCertificate.SslCertificateServicesResult.CompanyID,
                CustomerID = wfInstallSslCertificate.SslCertificateServicesResult.CustomerID,
                CSR_ID = wfInstallSslCertificate.SslCertificateServicesResult.CSR_ID.Value,
                ServiceID = wfInstallSslCertificate.SslCertificateServicesResult.ServiceID,
                ServiceID_Installing = opSetSslCertificateInstallServiceActivating.Result.ServiceID_Install,
            };

            messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallationAsync);

            // WFInstallSslCertificateAsync
            var wfInstallSslCertificateAsync = new WFInstallSslCertificateAsync(messageBrokerRequest);
            wfInstallSslCertificateAsync.Run();

            Assert.IsTrue(wfInstallSslCertificateAsync.IsSuccess, "Workflow not success: {0}", wfInstallSslCertificateAsync.GetErrorDescription());
        }


        [TestMethod]
        public void OP_GetSslDomainsToRevoke_OK()
        {
            try
            {
                var par = new SslDomainsToRevokeParameter()
                {

                    //DomainName = "8826win.eu",
                    //HostingType = SslCertificateInstallServiceHostingType.Windows,
                    //DomainName_Uninstalling = "www.8826win.eu",
                    //ServiceID_Uninstalling = 419568
                };
                var op = new OPGetSslDomainsToRevoke(par);
                op.Run();
            }
            catch (Exception e)
            {
                Assert.Fail(e.ToString());
            }
        }

        [TestMethod]
        public void GetSslCertificateToBeRevoke()
        {
            var DELIVERY_ReadModelInterface = new DELIVERY_ReadModelInterface(new UserContext());
            var sslCertificates = DELIVERY_ReadModelInterface.GetSslCertificateToBeRevoke();
        }


        [TestMethod]
        public void WFUninstallAndRevokeSslCertificate_ExecuteNextWorkflowAsync()
        {
            var sslCertificateRevocationSchedule = new SslCertificateUninstallationAndRevoke();
            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRevocationSchedule);
            var wfRevokeSslCertificateOnSchedule = new WFUninstallAndRevokeSslCertificate(messageBrokerRequest);
            wfRevokeSslCertificateOnSchedule.ExecuteNextWorkflowAsync();
        }

        [TestMethod]
        public void WFInstallSslCertificateBulkFromFileAsync()
        {
            var sslCertificateInstallationBulkFromFile = new SslCertificateInstallationBulkFromFile()
            {
                DomainsNames = new string[]
                {
                    "experisflaziosite.com",
                    //basekit  "giorgio-fastcode-20191002-3.com",     
                    //"14176winlnx.com",  //win+lnx 
                     //lnx "tl-2.giorgio-fastcode-20200211-2.eu",
                    ////win+lnx "tl-1.giorgio-fastcode-20200211-2.eu", 
                  //"giorgio-fastcode-20200316-1.com", //managed  
                },
                SkipCustomerEmailNotification = false,
                UserIns = "Test " + Guid.NewGuid()
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallationBulkFromFile);
            messageBrokerRequest.IsAsync = true;
            var wf = new WFInstallSslCertificateBulkFromFile(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }

        [TestMethod]
        public void WFEnqueueSslCertificatesBulkInstallationFromFile()
        {
            var enqueueSslCertificatesBulkInstallationFromFile = new EnqueueSslCertificatesBulkInstallationFromFile()
            {
                DomainName = "duk241003.com", //14176winlnx.com",
                SkipCustomerEmailNotification = false,
                UserIns = "Test " + Guid.NewGuid()
            };

            var messageBrokerRequest = GetMessageBrokerRequest(enqueueSslCertificatesBulkInstallationFromFile);
            messageBrokerRequest.IsAsync = true;
            var wf = new WFEnqueueSslCertificatesBulkInstallationFromFile(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }

        [TestMethod]
        public void BaseKit_RemoveSslCertificateAsync()
        {
            var basekit_Provisioning_ServiceWrapper = new Basekit_Provisioning_ServiceWrapper();
            basekit_Provisioning_ServiceWrapper.DeleteDomain_Async("giorgio-fastcode-20191002-3.com").Wait();
        }

        [TestMethod]
        public void Windows_GetRedirHttp2Https()
        {
            var serviceManager = new ServiceManager();

            var hostingWindows_DomainSNI_ServiceWrapper =
                    new HostingWindows_Provisioning_ServiceWrapper(
                        serviceManager.Get_ClientProxy_Factory<
                            HostingWindows_DomainSNI.UtilitiesSoapChannel>(), null);

            var getRedirHttp2HttpsResponse = hostingWindows_DomainSNI_ServiceWrapper
                    .GetRedirHttp2Https("win.giorgio-fastcode-20200211-2.eu");
        }

        [TestMethod]
        public void GetSslCertificateInstallServiceHostingType()
        {
            new HostingTypeRecognizer().GetSslCertificateInstallServiceHostingType(
                "14176swite.eu", "www.14176swite.eu", SslCertificateInstallServiceHostingType.Linux);
        }

        [TestMethod]
        public void WFConvertSslCertificateInstallation()
        {
            var domainName_Install = "staging.giorgio-fastcode-20200316-1.com";

            var sslCertificateInstallationConversion = new SslCertificateInstallationConversion()
            {
                ServiceID_Install = 2192430,
                DomainName_Install = domainName_Install + ".",
                Notes = "Test " + Guid.NewGuid(),
                UserIns = "Test " + Guid.NewGuid(),
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallationConversion);
            messageBrokerRequest.IsAsync = true;
            var wf = new WFConvertSslCertificateInstallation(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();

            var arubaDeliveryReadDAL = new ArubaDeliveryReadDAL();
            var getSslCertificateInstallServices_Result = arubaDeliveryReadDAL.Context
                .GetSslCertificateInstallServices(null, null, sslCertificateInstallationConversion.ServiceID_Install, null);

            Assert.IsTrue(getSslCertificateInstallServices_Result.Single().DomainName
                .Equals(sslCertificateInstallationConversion.DomainName_Install, StringComparison.InvariantCultureIgnoreCase));

            sslCertificateInstallationConversion.DomainName_Install =
                sslCertificateInstallationConversion.DomainName_Install.TrimEnd('.');

            wf.Run();
        }

        [TestMethod]
        public void WFUnistallSslCertificate()
        {
            var sslCertificateUninstallation = new SslCertificateUninstallation()
            {
                DomainName = "giorgio-fastcode-20200316-1.com",
                DomainName_Uninstalling = "www.giorgio-fastcode-20200316-1.com",
                HostingType = SslCertificateInstallServiceHostingType.LinuxNew,
                CompanyCode = "ARUBA",
                CustomerCode = "123",
                ServiceID = 2211712,
                SkipEmailNotification = true,
                Notes = "Test " + Guid.NewGuid(),
                UserIns = "Test " + Guid.NewGuid(),
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);
            messageBrokerRequest.IsAsync = true;
            var wf = new WFUninstallSslCertificate(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }

        [TestMethod]
        public void WFRenewSslCertificatesBulkFromFileAsync()
        {
            var sslCertificatesRenewBulkFromFile = new SslCertificatesRenewBulkFromFile()
            {
                DomainsNames = new string[]
                {               
                   //basekit  "giorgio-fastcode-20191002-3.com",     
                    "14176winlnx.com",  //win+lnx 
                     //lnx "tl-2.giorgio-fastcode-20200211-2.eu",
                    ////win+lnx "tl-1.giorgio-fastcode-20200211-2.eu", 
                  "giorgio-fastcode-20200316-1.com", //managed  
                },
                SkipCustomerEmailNotification = true,
                SkipUpdateExpireDate = false,
                UserIns = "Test " + Guid.NewGuid()
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificatesRenewBulkFromFile);
            messageBrokerRequest.IsAsync = true;
            var wf = new WFRenewSslCertificatesBulkFromFile(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }

        [TestMethod]
        public void WFEnqueueSslCertificatesRenewBulkFromFile()
        {
            var enqueueSslCertificatesRenewBulkFromFile = new EnqueueSslCertificatesRenewBulkFromFile()
            {
                DomainName = "giorgio-fastcode-20200316-1.com",
                SkipCustomerEmailNotification = true,
                SkipUpdateExpireDate = false,
                UserIns = "Test " + Guid.NewGuid()
            };

            var messageBrokerRequest = GetMessageBrokerRequest(enqueueSslCertificatesRenewBulkFromFile);
            messageBrokerRequest.IsAsync = true;
            var wf = new WFEnqueueSslCertificatesRenewBulkFromFile(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }

        [TestMethod]
        public void OP_VerifyUnprovision()
        {
            try
            {
                var par = new SslCertificateProvisionVerification()
                {
                    ServiceID_Install = 47,
                    DomainName = "thomasitebuilder2.it",
                    DomainName_Install = "terzolivello.thomasitebuilder2.it"
                };
                var op = new OPVerifySslCertificateUnprovision(par);
                op.Run();
            }
            catch (Exception e)
            {
                Assert.Fail(e.ToString());
            }
        }

        [TestMethod]
        public void swite_Provisioning_ServiceWrapper_DeployDomain_Async()
        {
            var swite_Provisioning_ServiceWrapper = new Swite_Provisioning_ServiceWrapper();
            swite_Provisioning_ServiceWrapper.DeployDomain_Async(
                "qaxxxwinlnx.eu",
                @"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",
                @"-----BEGIN CERTIFICATE-----\nMIIFhjCCBG6gAwIBAgIQScV0NYcFg4RzYl3l5xIysDANBgkqhkiG9w0BAQsFADCB\niTELMAkGA1UEBhMCSVQxEDAOBgNVBAgMB0JlcmdhbW8xGTAXBgNVBAcMEFBvbnRl\nIFNhbiBQaWV0cm8xFzAVBgNVBAoMDkFjdGFsaXMgUy5wLkEuMTQwMgYDVQQDDCtB\nY3RhbGlzIERvbWFpbiBWYWxpZGF0aW9uIFNlcnZlciBDQSBHMSBUZXN0MB4XDTIx\nMDMwNDE2NTA1M1oXDTIyMDMwNDE2NTA1M1owGzEZMBcGA1UEAwwQKi5xYXh4eHdp\nbmxueC5ldTCCASIwDQYJKoZIhvcNAQEBBQADggEPADCCAQoCggEBAN+UuYHV+OsA\nrmUlRkMooVgrQfECDCgCxOBlk09qIfyfJ9mtOnnAA84vCsPZuxLNy94nuGpzoA5U\ntHFpWbqzQ5YVTGigKzAbvSFfOHGUoTgqe5Mx85urwT7mpXFtklWMm6nj4W/IXo2i\nP5qruwPzLgDaVhdA9pNo8xRFIHNm97L8PJRpiEioGUZDy08n071I77sdv3k1MNUN\nQOO1JQ4uNJiSpI9/tCigH4GTRQKhvscxwyba7wpJ56vPm62+J5ZUbAqLs7ZTfoP7\nlr4NbWv0DjUZn04LPFrh4Sf8oAwy//9vo2GYHYgqXCiWLgetafdIfHUSU87WNIhI\n4FSnGzotpJkCAwEAAaOCAlUwggJRMAwGA1UdEwEB/wQCMAAwHwYDVR0jBBgwFoAU\n+5enxqPFgNGw6PAjh0RCP+HX7mcwgYMGCCsGAQUFBwEBBHcwdTA6BggrBgEFBQcw\nAoYuaHR0cDovL2NhY2VydC1wdGUuYWN0YWxpcy5pdC9jZXJ0cy9hdXRoc3ViY2Fk\ndjA3BggrBgEFBQcwAYYraHR0cDovL29jc3AtcHRlLmFjdGFsaXMuaXQvb2NzcC9h\ndXRoc3ViY2FkdjArBgNVHREEJDAigg5xYXh4eHdpbmxueC5ldYIQKi5xYXh4eHdp\nbmxueC5ldTBRBgNVHSAESjBIMDwGBiuBHwEXATAyMDAGCCsGAQUFBwIBFiRodHRw\nczovL3d3dy5hY3RhbGlzLml0L2FyZWEtZG93bmxvYWQwCAYGZ4EMAQIBMB0GA1Ud\nJQQWMBQGCCsGAQUFBwMCBggrBgEFBQcDATA/BgNVHR8EODA2MDSgMqAwhi5odHRw\nOi8vcG9ydGFsLXB0ZS5hY3RhbGlzLml0L2NybHMvYXV0aGR2ZzEuY3JsMB0GA1Ud\nDgQWBBSxa0xEntB4VWpB7i7gTb52ckgmXzAOBgNVHQ8BAf8EBAMCBaAwgYoGCisG\nAQQB1nkCBAIEfAR6AHgAdgCwzIPlpfl9a698CcwoSQSHKsfoixMsY1C3xv0m4Wxs\ndwAAAXf+L2BGAAAEAwBHMEUCIQD24NoGZdVXRusFmGl/NgnUB8hr0QtEGfGlrd6Z\nFPosFwIgI/HLc7/fILFZfJMn1ETnAPeJmN6aap2iNBbOWezfbNswDQYJKoZIhvcN\nAQELBQADggEBADGozdNe5xSkkbAnwOj2Na1aYRN4ekS0/KkYZT9aOrLPz3Jl2rT1\nYgqQvVpaWmeOTfD/Y1r4ycDBZ7rLfTDuOMQfY4rJ4uUqy33MHaogXprbyM17Z7lK\n7srAFGNC8bWKa+BcBLR52W2KGPLqPZNXVRBV/u3IWXjZJ7tznAtnEOTckMuOQO7k\nTjrrda4MBiCw1S3W+sAUYLYat/FCAPpKI3OypSlGOQOkbskK6SMOyd2jnQFZfTO1\nxuFPM4gSMNx4E185RkBBBDyknDUjx707zrRzhsADr54iy4uL6PDOXScdWvOO/mzR\nhBFmHFdJg2Nzh2vIkdIbnU8aZt3/2UYlQig=\n-----END CERTIFICATE-----\n",
                "NINIYJXZCATV").Wait();
        }

        [TestMethod]
        public void Basekit_Provisioning_ServiceWrapper_DeployDomain_Async()
        {
            var Basekit_Provisioning_ServiceWrapper = new Basekit_Provisioning_ServiceWrapper();
            Basekit_Provisioning_ServiceWrapper.DeployDomain_Async(
                "qaxxxwinlnx.eu",
                @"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",
                @"-----BEGIN CERTIFICATE-----\nMIIFhjCCBG6gAwIBAgIQScV0NYcFg4RzYl3l5xIysDANBgkqhkiG9w0BAQsFADCB\niTELMAkGA1UEBhMCSVQxEDAOBgNVBAgMB0JlcmdhbW8xGTAXBgNVBAcMEFBvbnRl\nIFNhbiBQaWV0cm8xFzAVBgNVBAoMDkFjdGFsaXMgUy5wLkEuMTQwMgYDVQQDDCtB\nY3RhbGlzIERvbWFpbiBWYWxpZGF0aW9uIFNlcnZlciBDQSBHMSBUZXN0MB4XDTIx\nMDMwNDE2NTA1M1oXDTIyMDMwNDE2NTA1M1owGzEZMBcGA1UEAwwQKi5xYXh4eHdp\nbmxueC5ldTCCASIwDQYJKoZIhvcNAQEBBQADggEPADCCAQoCggEBAN+UuYHV+OsA\nrmUlRkMooVgrQfECDCgCxOBlk09qIfyfJ9mtOnnAA84vCsPZuxLNy94nuGpzoA5U\ntHFpWbqzQ5YVTGigKzAbvSFfOHGUoTgqe5Mx85urwT7mpXFtklWMm6nj4W/IXo2i\nP5qruwPzLgDaVhdA9pNo8xRFIHNm97L8PJRpiEioGUZDy08n071I77sdv3k1MNUN\nQOO1JQ4uNJiSpI9/tCigH4GTRQKhvscxwyba7wpJ56vPm62+J5ZUbAqLs7ZTfoP7\nlr4NbWv0DjUZn04LPFrh4Sf8oAwy//9vo2GYHYgqXCiWLgetafdIfHUSU87WNIhI\n4FSnGzotpJkCAwEAAaOCAlUwggJRMAwGA1UdEwEB/wQCMAAwHwYDVR0jBBgwFoAU\n+5enxqPFgNGw6PAjh0RCP+HX7mcwgYMGCCsGAQUFBwEBBHcwdTA6BggrBgEFBQcw\nAoYuaHR0cDovL2NhY2VydC1wdGUuYWN0YWxpcy5pdC9jZXJ0cy9hdXRoc3ViY2Fk\ndjA3BggrBgEFBQcwAYYraHR0cDovL29jc3AtcHRlLmFjdGFsaXMuaXQvb2NzcC9h\ndXRoc3ViY2FkdjArBgNVHREEJDAigg5xYXh4eHdpbmxueC5ldYIQKi5xYXh4eHdp\nbmxueC5ldTBRBgNVHSAESjBIMDwGBiuBHwEXATAyMDAGCCsGAQUFBwIBFiRodHRw\nczovL3d3dy5hY3RhbGlzLml0L2FyZWEtZG93bmxvYWQwCAYGZ4EMAQIBMB0GA1Ud\nJQQWMBQGCCsGAQUFBwMCBggrBgEFBQcDATA/BgNVHR8EODA2MDSgMqAwhi5odHRw\nOi8vcG9ydGFsLXB0ZS5hY3RhbGlzLml0L2NybHMvYXV0aGR2ZzEuY3JsMB0GA1Ud\nDgQWBBSxa0xEntB4VWpB7i7gTb52ckgmXzAOBgNVHQ8BAf8EBAMCBaAwgYoGCisG\nAQQB1nkCBAIEfAR6AHgAdgCwzIPlpfl9a698CcwoSQSHKsfoixMsY1C3xv0m4Wxs\ndwAAAXf+L2BGAAAEAwBHMEUCIQD24NoGZdVXRusFmGl/NgnUB8hr0QtEGfGlrd6Z\nFPosFwIgI/HLc7/fILFZfJMn1ETnAPeJmN6aap2iNBbOWezfbNswDQYJKoZIhvcN\nAQELBQADggEBADGozdNe5xSkkbAnwOj2Na1aYRN4ekS0/KkYZT9aOrLPz3Jl2rT1\nYgqQvVpaWmeOTfD/Y1r4ycDBZ7rLfTDuOMQfY4rJ4uUqy33MHaogXprbyM17Z7lK\n7srAFGNC8bWKa+BcBLR52W2KGPLqPZNXVRBV/u3IWXjZJ7tznAtnEOTckMuOQO7k\nTjrrda4MBiCw1S3W+sAUYLYat/FCAPpKI3OypSlGOQOkbskK6SMOyd2jnQFZfTO1\nxuFPM4gSMNx4E185RkBBBDyknDUjx707zrRzhsADr54iy4uL6PDOXScdWvOO/mzR\nhBFmHFdJg2Nzh2vIkdIbnU8aZt3/2UYlQig=\n-----END CERTIFICATE-----\n",
                "NINIYJXZCATV").Wait();
        }

        [TestMethod]
        public void GetSslCertificateToBeUninstall()
        {
            var DELIVERY_ReadModelInterface = new DELIVERY_ReadModelInterface(null);
            var sslCertificates = DELIVERY_ReadModelInterface.GetSslCertificateToBeUninstall();
        }
    }
}