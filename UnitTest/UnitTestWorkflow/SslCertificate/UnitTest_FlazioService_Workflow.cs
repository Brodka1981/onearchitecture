using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.TECHNORAIL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Aruba.Workflow.Swite;
using Aruba.Workflow.Swite.Provisioning;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace UnitTestWorkflow.Swite
{
    [TestClass]
    public class UnitTest_FlazioService_Workflow : UnitTest_Workflow_Base
    {
        public class UnitTest_SslCertificateService_Workflow : UnitTest_Workflow_Base
        {
            //[TestMethod]
            //public void Install_SuperSite_Flazio_Certificate()
            //{
            //    string certificate_pem = "-----BEGIN CERTIFICATE-----\nMIIFrDCCBJSgAwIBAgIIeIcr+QYWZLMwDQYJKoZIhvcNAQELBQAwgZgxCzAJBgNVBAYTAklUMSMw\nIQYDVQQKDBpBY3RhbGlzIFMucC5BLi8wMzM1ODUyMDk2NzExMC8GA1UECwwoUXVhbGlmaWVkIENl\ncnRpZmljYXRpb24gU2VydmljZSBQcm92aWRlcjExMC8GA1UEAwwoQWN0YWxpcyBRdWFsaWZpZWQg\nQ2VydGlmaWNhdGVzIFBURSBDQSBHMTAeFw0xNzAyMDcxMzU2MjhaFw0xOTAyMDcxMzU2MjhaMFQx\nMzAxBgNVBAsMKkRvbWFpbiBDb250cm9sIFZhbGlkYXRlZCBieSBBY3RhbGlzIFMucC5BLjEdMBsG\nA1UEAwwUKi5wcm92YWV1c2ViaXNzbC5jb20wggEiMA0GCSqGSIb3DQEBAQUAA4IBDwAwggEKAoIB\nAQDm236jO8r3ya1ugMep+kz0tYOd+hXYI2nKgRIrKuA9x5qjMCbgSzskw6kmwNHKupVFo7Cs6ow0\nFau5h3AtnvPXJCTbB4WpaeeXP9MN0XYci9bSYEIaLwdqjKF8Z9Bkpdv7WyE9vwCe0Wn8868NbzVI\nlbtOJXc1CBsTcG//pjFcZr+33k4/1zJrZRK135AvrunTrhMJLVWHrpNlRvYrj8AM+0SWekhQ3aOS\nt88wZYDScEdwuVYntYqFK7ZNWOvD+EnGD2d8kHjmqnPyqfhOxJ7dkuIqADS9JwqS3scJAL+fnXnu\nb3wH+nBcHPgTFRqnhkhGrDj3ngNNuVLgJsHF+CXhAgMBAAGjggI7MIICNzAdBgNVHQ4EFgQUe9wl\ni7xzavMyGAP/3RFoLJWeUTQwDAYDVR0TAQH/BAIwADAfBgNVHSMEGDAWgBScoAza2yT3eQXDS1Yd\niMYrD3XbqjBWBgNVHSAETzBNMEsGBiuBHwEXATBBMD8GCCsGAQUFBwIBFjNodHRwczovL3BvcnRh\nbC5hY3RhbGlzLml0L1JlcG9zaXRvcnkvUG9saWN5L1NTTC9DUFMwggEpBgNVHR8EggEgMIIBHDCB\n2qCB16CB1IaB0WxkYXA6Ly9sZGFwLXB0ZS5hY3RhbGlzLml0L2NuJTNkQWN0YWxpcyUyMFF1YWxp\nZmllZCUyMENlcnRpZmljYXRlcyUyMFBURSUyMENBJTIwRzEsb3UlM2RRdWFsaWZpZWQlMjBDZXJ0\naWZpY2F0aW9uJTIwU2VydmljZSUyMFByb3ZpZGVyLG8lM2RBY3RhbGlzJTIwUy5wLkEuJTJmMDMz\nNTg1MjA5NjcsYyUzZElUP2NlcnRpZmljYXRlUmV2b2NhdGlvbkxpc3Q7YmluYXJ5MD2gO6A5hjdo\ndHRwOi8vcG9ydGFsLXB0ZS5hY3RhbGlzLml0L1JlcG9zaXRvcnkvUUxGUFRFRzEvZ2V0Q1JMMA4G\nA1UdDwEB/wQEAwIFoDAdBgNVHSUEFjAUBggrBgEFBQcDAQYIKwYBBQUHAwIwMwYDVR0RBCwwKoIU\nKi5wcm92YWV1c2ViaXNzbC5jb22CEnByb3ZhZXVzZWJpc3NsLmNvbTANBgkqhkiG9w0BAQsFAAOC\nAQEACfBoahrIc+NS3rtrb/Tnb5su32dzHxVB9o8M9IqvdpoPZDQ+zKVpvsXyeI0z0qVZDF5681Tx\nwbqRGa7VKlaYxr4xnt34073CspDeChVPPpbl6eUjaa4gqj/ZWgDIjjwNnmuW4srsDYxM7x9ei410\n+tUbH6bKkckrSs18an31vyX0unxxGDOZK1eJNGisIWYvE7I51d/PeJrAgthJbnOrarkBbh5tmcsR\noGlhtqauHwGin2MB+wQyEULWrC+LyHnktQ6v/Z7qgKETDZ1VtUcFeP9fak3F5qdwl+VXZUdCL1ER\njUtyGuoL9Yo3jR6JY9j/IJNpLLmenLMwr8L/9nyinQ==\n-----END CERTIFICATE-----";
            //    string private_key = "-----BEGIN PRIVATE KEY-----\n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\n-----END PRIVATE KEY-----";
            //    Basekit_Provisioning_ServiceWrapper srv = new Basekit_Provisioning_ServiceWrapper();
            //    var cert = new X509Certificate2("myCertificate.pfx", "myPassword");

            //    // srv.DeployDomain_Async("provaeusebissl.com", private_key, certificate_pem);
            //}

            [TestMethod]
            public void InstallCertificate()
            {
                var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
                sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Flazio);

                var sslCertificateGeneration = new SslCertificateGeneration()
                {
                    CompanyCode = "ARUBA",
                    CustomerCode = "12491",
                    DomainName = "test20241022.com" //"grillolegno.com",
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
                        DomainName_Installing = "www.test20241022.com", // "www.grillolegno.com",
                        HostingType = sslCertificateInstallServiceHostingType,
                        ServiceID = 2224794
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
                //X509Certificate2 x509Certificate2 = null;
                //try
                //{
                //    CA_ServiceWrapper ca_ServiceWrapper = new CA_ServiceWrapper();
                //    x509Certificate2 = ca_ServiceWrapper.Get_ClientCertificate_From_Store();
                //}
                //catch (Exception ex)
                //{
                //    throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CA_VERIFY_REQUEST_FAILED)
                //    {
                //        SystemException = new Exception($"Error During VerifySslCertificateCARequest_Async ---> " +
                //        $"Get_ClientCertificate_From_Store() Error Message - {ex.Message} InnerError:{ex.InnerException?.Message}", ex)
                //    };
                //}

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
}
