using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Linq.Expressions;
using System.Linq;
using System.Collections;
using System.Xml.Serialization;
using System.Xml;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_SslCertificateService_Workflow : UnitTest_Workflow_Base
    {
        //[TestMethod]
        //public void Install_BaseKit_Certificate()
        //{
        //    string certificate_pem = "-----BEGIN CERTIFICATE-----\nMIIFrDCCBJSgAwIBAgIIeIcr+QYWZLMwDQYJKoZIhvcNAQELBQAwgZgxCzAJBgNVBAYTAklUMSMw\nIQYDVQQKDBpBY3RhbGlzIFMucC5BLi8wMzM1ODUyMDk2NzExMC8GA1UECwwoUXVhbGlmaWVkIENl\ncnRpZmljYXRpb24gU2VydmljZSBQcm92aWRlcjExMC8GA1UEAwwoQWN0YWxpcyBRdWFsaWZpZWQg\nQ2VydGlmaWNhdGVzIFBURSBDQSBHMTAeFw0xNzAyMDcxMzU2MjhaFw0xOTAyMDcxMzU2MjhaMFQx\nMzAxBgNVBAsMKkRvbWFpbiBDb250cm9sIFZhbGlkYXRlZCBieSBBY3RhbGlzIFMucC5BLjEdMBsG\nA1UEAwwUKi5wcm92YWV1c2ViaXNzbC5jb20wggEiMA0GCSqGSIb3DQEBAQUAA4IBDwAwggEKAoIB\nAQDm236jO8r3ya1ugMep+kz0tYOd+hXYI2nKgRIrKuA9x5qjMCbgSzskw6kmwNHKupVFo7Cs6ow0\nFau5h3AtnvPXJCTbB4WpaeeXP9MN0XYci9bSYEIaLwdqjKF8Z9Bkpdv7WyE9vwCe0Wn8868NbzVI\nlbtOJXc1CBsTcG//pjFcZr+33k4/1zJrZRK135AvrunTrhMJLVWHrpNlRvYrj8AM+0SWekhQ3aOS\nt88wZYDScEdwuVYntYqFK7ZNWOvD+EnGD2d8kHjmqnPyqfhOxJ7dkuIqADS9JwqS3scJAL+fnXnu\nb3wH+nBcHPgTFRqnhkhGrDj3ngNNuVLgJsHF+CXhAgMBAAGjggI7MIICNzAdBgNVHQ4EFgQUe9wl\ni7xzavMyGAP/3RFoLJWeUTQwDAYDVR0TAQH/BAIwADAfBgNVHSMEGDAWgBScoAza2yT3eQXDS1Yd\niMYrD3XbqjBWBgNVHSAETzBNMEsGBiuBHwEXATBBMD8GCCsGAQUFBwIBFjNodHRwczovL3BvcnRh\nbC5hY3RhbGlzLml0L1JlcG9zaXRvcnkvUG9saWN5L1NTTC9DUFMwggEpBgNVHR8EggEgMIIBHDCB\n2qCB16CB1IaB0WxkYXA6Ly9sZGFwLXB0ZS5hY3RhbGlzLml0L2NuJTNkQWN0YWxpcyUyMFF1YWxp\nZmllZCUyMENlcnRpZmljYXRlcyUyMFBURSUyMENBJTIwRzEsb3UlM2RRdWFsaWZpZWQlMjBDZXJ0\naWZpY2F0aW9uJTIwU2VydmljZSUyMFByb3ZpZGVyLG8lM2RBY3RhbGlzJTIwUy5wLkEuJTJmMDMz\nNTg1MjA5NjcsYyUzZElUP2NlcnRpZmljYXRlUmV2b2NhdGlvbkxpc3Q7YmluYXJ5MD2gO6A5hjdo\ndHRwOi8vcG9ydGFsLXB0ZS5hY3RhbGlzLml0L1JlcG9zaXRvcnkvUUxGUFRFRzEvZ2V0Q1JMMA4G\nA1UdDwEB/wQEAwIFoDAdBgNVHSUEFjAUBggrBgEFBQcDAQYIKwYBBQUHAwIwMwYDVR0RBCwwKoIU\nKi5wcm92YWV1c2ViaXNzbC5jb22CEnByb3ZhZXVzZWJpc3NsLmNvbTANBgkqhkiG9w0BAQsFAAOC\nAQEACfBoahrIc+NS3rtrb/Tnb5su32dzHxVB9o8M9IqvdpoPZDQ+zKVpvsXyeI0z0qVZDF5681Tx\nwbqRGa7VKlaYxr4xnt34073CspDeChVPPpbl6eUjaa4gqj/ZWgDIjjwNnmuW4srsDYxM7x9ei410\n+tUbH6bKkckrSs18an31vyX0unxxGDOZK1eJNGisIWYvE7I51d/PeJrAgthJbnOrarkBbh5tmcsR\noGlhtqauHwGin2MB+wQyEULWrC+LyHnktQ6v/Z7qgKETDZ1VtUcFeP9fak3F5qdwl+VXZUdCL1ER\njUtyGuoL9Yo3jR6JY9j/IJNpLLmenLMwr8L/9nyinQ==\n-----END CERTIFICATE-----";
        //    string private_key = "-----BEGIN PRIVATE KEY-----\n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\n-----END PRIVATE KEY-----";
        //    Basekit_Provisioning_ServiceWrapper srv = new Basekit_Provisioning_ServiceWrapper();
        //    var cert = new X509Certificate2("myCertificate.pfx", "myPassword");

        //    srv.DeployDomain_Async("provaeusebissl.com", private_key, certificate_pem);
        //}

        //[TestMethod]
        //public void UninstallCertificateOnCustomServer()
        //{
        //    var sslCertificateUninstallation = new SslCertificateUninstallation()
        //    {
        //        DomainName = "hostingssllinux904.com",
        //        TargetIpAddress = "10.150.40.71"

        //        //DomainName = "hostingsslwindows904.com",
        //        //TargetIpAddress = "31.11.32.254"
        //    };
        //    var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);

        //    var wfGenerateSslCertificateAsync = new WFInstallSslCertificateOnCustomServer(messageBrokerRequest);
        //    wfGenerateSslCertificateAsync.Run();
        //}

        [TestMethod]
        public void Uninstall_Epages()
        {
            // WFUninstallSslCertificate
            var sslCertificateUninstallation = new SslCertificateUninstallation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "6583135",
                ServiceID = 134647,
                DomainName = "83433l.com",
                HostingType = SslCertificateInstallServiceHostingType.Epages
            };

            sslCertificateUninstallation.DomainName_Uninstalling = sslCertificateUninstallation.DomainName;

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);

            var wfUninstallSslCertificate = new WFUninstallSslCertificate(messageBrokerRequest);
            wfUninstallSslCertificate.Run();

            Assert.IsTrue(wfUninstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfUninstallSslCertificate.GetErrorDescription());

            // WFUninstallSslCertificateAsync
            var sslCertificateUninstallationAsync = new SslCertificateUninstallationAsync()
            {
                CompanyCode = sslCertificateUninstallation.CompanyCode,
                CustomerCode = sslCertificateUninstallation.CustomerCode,
                DomainName = sslCertificateUninstallation.DomainName,
                DomainName_Uninstalling = sslCertificateUninstallation.DomainName_Uninstalling,
                HostingType = SslCertificateInstallServiceHostingType.Epages,
                ServiceID_Uninstalling = wfUninstallSslCertificate.SslCertificateInstallServicesResult.ServiceID,
                ServiceID = sslCertificateUninstallation.ServiceID
            };

            messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallationAsync);

            // WFUninstallSslCertificateAsync
            var wfUninstallSslCertificateAsync = new WFUninstallSslCertificateAsync(messageBrokerRequest);
            wfUninstallSslCertificateAsync.Run();

            Assert.IsTrue(wfUninstallSslCertificateAsync.IsSuccess, "Workflow not success: {0}", wfUninstallSslCertificateAsync.GetErrorDescription());
        }

        [TestMethod]
        public void Certificate_Install_Epages()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Epages);

            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                DomainName = "83433l.com",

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
            }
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
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.BaseKit);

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
            OPVerifySslCertificateUnprovision op = new OPVerifySslCertificateUnprovision(new SslCertificateProvisionVerification() {
                DomainName_Install = "www.hostingssllinux001.com",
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
                    HostingType = sslCertificateInstallServiceHostingType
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
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Linux);

            // WFGenerateSslCertificate
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                DomainName = "epagesdoppio01.com"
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
                    DomainName_Installing = "lnx." + sslCertificateGeneration.DomainName,
                    HostingType = sslCertificateInstallServiceHostingType,
                    ServiceID = 4543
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
                    HostingType = sslCertificateInstallServiceHostingType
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
        public void Uninstall_Windows()
        {
            // WFUninstallSslCertificate
            var sslCertificateUninstallation = new SslCertificateUninstallation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "6583135",
                ServiceID = 243,
                DomainName = "hostingssldoppiodev016.com",
                HostingType = SslCertificateInstallServiceHostingType.Windows
            };

            sslCertificateUninstallation.DomainName_Uninstalling = "www." + sslCertificateUninstallation.DomainName;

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
                HostingType = SslCertificateInstallServiceHostingType.Linux 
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
                HostingType = SslCertificateInstallServiceHostingType.LinuxNew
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
                HostingType = SslCertificateInstallServiceHostingType.BaseKit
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
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Windows);

            // WFGenerateSslCertificate
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                DomainName = "hostingsslwindows904.com"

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
                CustomerCode = "6483923",
                ServiceID = 243,
                DomainName = "hostingssldoppiodev016.com"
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
                ServiceID = 243,
                CA_Certificate_ID = "6002"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRevocationAsync);

            var wfRevokeSslCertificateAsync = new WFRevokeSslCertificateAsync(messageBrokerRequest);
            wfRevokeSslCertificateAsync.Run();
        }

        //[TestMethod]
        //public void RevokeOnSchedule()
        //{
        //    var sslCertificateRevocationSchedule = new SslCertificateRevocationSchedule()
        //    {
        //        NumberOfElements = 100
        //    };

        //    var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRevocationSchedule);
        //    var wfRevokeSslCertificateOnSchedule = new WFRevokeSslCertificateOnSchedule(messageBrokerRequest);
        //    wfRevokeSslCertificateOnSchedule.Run();
        //}

        //[TestMethod]
        //public void UninstallOnSchedule()
        //{
        //    var sslCertificateRevocationSchedule = new SslCertificateUninstallationAndRevoke()
        //    {
        //        NumberOfElements = 100
        //    };

        //    var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRevocationSchedule);
        //    var wfRevokeSslCertificateOnSchedule = new WFUninstallAndRevokeSslCertificate(messageBrokerRequest);
        //    wfRevokeSslCertificateOnSchedule.Run();
        //}

        [TestMethod]
        public void VerifyProvision()
        {
            var sslCertificateProvisionVerification = new SslCertificateProvisionVerification()
            {
                ServiceID_Install = 1274,
                DomainName = "hostingssllinux001.com",
                DomainName_Install = "www.hostingssllinux001.com",
                HostingType = SslCertificateInstallServiceHostingType.Windows,
                Certificate_SerialNumber = "‎df2a842769c7327"                
            };

            var opVerifySslCertificateProvision = new OPVerifySslCertificateProvision(sslCertificateProvisionVerification);
            opVerifySslCertificateProvision.Run();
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
                DomainName_Installing  ="tlwindows.hosting.ssllinux.name",
                ServiceID_Install = 1520,
                HostingType = SslCertificateInstallServiceHostingType.Windows,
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
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Linux);

            // WFGenerateSslCertificate
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "12491",
                DomainName = "epagesdoppio01.com"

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
                    DomainName_Installing = "lnx." + sslCertificateGeneration.DomainName,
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
        public void Renew()
        {
            var sslCertificatesRenovation = new SslCertificatesRenovation() { };
            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificatesRenovation);
            var wfRenewSslCertificates = new WFRenewSslCertificates(messageBrokerRequest);
            wfRenewSslCertificates.ExecuteNextWorkflowAsync();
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


    }
}