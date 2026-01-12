using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.TECHNORAIL;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate;
using Aruba.Workflow.Swite;
using Aruba.Workflow.Swite.Provisioning;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Text;

namespace UnitTestWorkflow.Swite
{
    [TestClass]
    public class UnitTest_SwiteService_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void InstallCertificate()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Swite);

            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                DomainName = "grillolegno.com",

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
                    DomainName_Installing = "www.grillolegno.com",
                    HostingType = sslCertificateInstallServiceHostingType,
                    ServiceID = 4512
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
            }
        }

        [TestMethod]
        public void GenerateCertificate()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Swite);

            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                DomainName = "www.plutoswite.com",
            };

            //var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGeneration);
            //var wfGenerateSslCertificate = new WFGenerateSslCertificate(messageBrokerRequest);
            //wfGenerateSslCertificate.Run();

            var sslCertificateGenerationAsync = new SslCertificateGenerationAsync()
            {
                CompanyCode = sslCertificateGeneration.CompanyCode,
                CustomerCode = sslCertificateGeneration.CustomerCode,
                DomainName = sslCertificateGeneration.DomainName,
                ServiceID = 2212454,
                
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateGenerationAsync);

            // WFGenerateSslCertificateAsync
            var wfGenerateSslCertificateAsync = new WFGenerateSslCertificateAsync(messageBrokerRequest);
            wfGenerateSslCertificateAsync.Run();



        }

        [TestMethod]
        public void Uninstall_Swite()
        {

            var sslCertificateUninstallation = new SslCertificateUninstallation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                ServiceID = 3597,
                DomainName = "www.smrfashionschool.com",
                //HostingType = SslCertificateInstallServiceHostingType.Swite,
                DomainName_Uninstalling = "smrfashionschool.com"
            };

            //sslCertificateUninstallation.DomainName_Uninstalling = sslCertificateUninstallation.DomainName;

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);

            var wfUninstallSslCertificate = new WFUninstallSslCertificate(messageBrokerRequest);
            wfUninstallSslCertificate.Run();


            var sslCertificateUninstallationAsync = new SslCertificateUninstallationAsync()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                ServiceID = 3597,
                DomainName = "www.smrfashionschool.com",
                HostingType = SslCertificateInstallServiceHostingType.Swite,
                ServiceID_Uninstalling = 3733,
                DomainName_Uninstalling = "smrfashionschool.com"
            };

            messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallationAsync);
            var wfUninstallSslCertificateAsync = new WFUninstallSslCertificateAsync(messageBrokerRequest);
            wfUninstallSslCertificateAsync.Run();
        }

        [TestMethod]
        public void GetSwiteExpiredServices()
        {
            var switeUnprovisionExpired = new SwiteUnprovisionExpired();
            var messageBrokerRequest = GetMessageBrokerRequest(switeUnprovisionExpired);
            var wfUnprovisionSwiteExpired = new WFUnprovisionSwiteExpired(messageBrokerRequest);
            wfUnprovisionSwiteExpired.Run();
        }

        [TestMethod]
        public void UnprovisionSwiteService()
        {
            var switeUnprovision = new SwiteUnprovision()
            {
                GUID = "c0190044-0514-4d3a-a8d4-2ced8238f88f",
                Login = "7421783@aruba.it",
                NomeDominioSwite = "www.testprovadeprovisioning2.eu"
            };
            var messageBrokerRequest = GetMessageBrokerRequest(switeUnprovision);
            var wfUnprovisionSwite = new WFUnprovisionSwite(messageBrokerRequest);
            wfUnprovisionSwite.Run();
        }
    }
}
