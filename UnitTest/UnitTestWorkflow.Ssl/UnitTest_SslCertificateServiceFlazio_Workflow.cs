using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate;
using Aruba.ServiceReferences.PEC_FWServiceReference;

namespace UnitTestWorkflow
{
    [TestClass]
    public partial class UnitTest_SslCertificateServiceFlazio_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void InstallCertificate()
        {
            try
            {
                // TO BE CHANGED WITH THE LATEST SERVICE IS AVAILABLE (see GetMostRecentSslCertificateServicesServiceIDByDomainName)
                //using CSRGeneration 
                // YOU HAVE TO WAIT FOT THE CSR GENERATION TO BE COMPLETED
                // OR YOU CAN CHOOSE A CSR_ID ALREADY GENERATED
                // see UnitTest_SslCertificateServiceFlazio_Workflow Query.sql
                int serviceID = 2224694;
                SslCertificateInstallServiceHostingType hostingType = SslCertificateInstallServiceHostingType.Flazio;
                // WFInstallSslCertificate
                var sslCertificateInstallation = new SslCertificateInstallation()
                {
                    CompanyCode = "ARUBA",
                    CustomerCode = "5699196",
                    ServiceID = serviceID,
                    DomainName = "pippo20240927.com",
                    DomainName_Installing = "www.pippo20240927.com",
                    Note = RandomHelper.GetRandomPasswordAruba(),
                    UserIns = "userdev",
                    HostingType = hostingType,
                    ProvisioningIpAddress = "10.150.40.245", // SuperSite Flazio  has a fixed ProvisioningIpAddress "::1",
                    IdDominio = 0,
                    IdDominioTerzoLivello = 0,
                    IdArticolo = 0,
                    UserIpAddress = "::1",
                    Name = "Name",
                    Surname = "Surname",
                    CodiceFiscale = "FiscalCode",
                    PartitaIva = "VAT Number",
                    Email = "e@m.com",
                    IsRenew = false,
                    SkipEmailNotification = true,
                    SkipForceSsl = true
                };

                Aruba.MessageBrokerSystem.Entities.MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallation);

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
                    HostingType = hostingType,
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
            catch (Exception e)
            {
                Console.WriteLine(  e.Message );
                throw;
            }
        }


        [TestMethod] 
        public void Generate_Certificate_Install_SuperSiteFlazio()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Flazio);

            // WFGenerateSslCertificate
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "5699196",
                DomainName = "experisflaziosite17102024.com",
                UserIns = "userdev",
                Notes = RandomHelper.GetRandomPasswordAruba(),
                UserIpAddress = "10.150.40.245", // SuperSite Flazio  has a fixed IpAddress "::1",
                //Installations = new SslCertificateGeneration.Installation[]                 {
                //    new SslCertificateGeneration.Installation()
                //    {
                //        ProvisioningIpAddress = "::1",
                //        DomainName = "www.pippo20240927.com",
                //        HostingType = hostingType,
                //        SkipEmailNotification = true,
                //        SkipForceSsl = true
                //    }
                //}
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
        public void Generate_Certificate_Install_SuperSiteFlazio2()
        {
            var sslCertificateInstallServiceHostingType_List = new List<SslCertificateInstallServiceHostingType>();
            sslCertificateInstallServiceHostingType_List.Add(SslCertificateInstallServiceHostingType.Flazio);

            // WFGenerateSslCertificate
            var sslCertificateGeneration = new SslCertificateGeneration()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "5699196",
                DomainName = "test-cert-ssl.net",
                UserIns = "userdev",
                Notes = RandomHelper.GetRandomPasswordAruba(),
                UserIpAddress = "10.150.40.245", // SuperSite Flazio  has a fixed IpAddress "::1",
                //Installations = new SslCertificateGeneration.Installation[]                 {
                //    new SslCertificateGeneration.Installation()
                //    {
                //        ProvisioningIpAddress = "::1",
                //        DomainName = "www.pippo20240927.com",
                //        HostingType = hostingType,
                //        SkipEmailNotification = true,
                //        SkipForceSsl = true
                //    }
                //}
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
        public void Uninstall_SuperSiteFlazio()
        {
            // WFUninstallSslCertificate
            // WFUninstallSslCertificate
            //var sslCertificateUninstallation = new SslCertificateUninstallation()
            //{
            //    CompanyCode = "ARUBA",
            //    CustomerCode = "5699196",
            //    //ServiceID = 2224629,
            //    ServiceID = 2224513,
            //    DomainName = "experisflaziosite.com",
            //    HostingType = SslCertificateInstallServiceHostingType.Flazio
            //};

            var sslCertificateUninstallation = new SslCertificateUninstallation()
            {
                CompanyCode = "ARUBA",
                CustomerCode = "5699196",
                ServiceID = 2224635,
                DomainName = "experisflaziosite17102024.com",
                HostingType = SslCertificateInstallServiceHostingType.Flazio
            };

            sslCertificateUninstallation.DomainName_Uninstalling = "www." + sslCertificateUninstallation.DomainName;

            sslCertificateUninstallation.HostingType = SslCertificateInstallServiceHostingType.Flazio;

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateUninstallation);

            var wfUninstallSslCertificate = new WFUninstallSslCertificate(messageBrokerRequest);
            wfUninstallSslCertificate.Run();

            Assert.IsTrue(wfUninstallSslCertificate.IsSuccess, "Workflow not success: {0}", wfUninstallSslCertificate.GetErrorDescription());
        }

        [TestMethod]
        public void SslCertificatesRenovationSingle()
        {
            try
            {

                // TO BE CHANGED WITH THE LATEST SERVICE IS AVAILABLE (see GetMostRecentSslCertificateServicesServiceIDByDomainName)
                //using CSRGeneration 
                // YOU HAVE TO WAIT FOT THE CSR GENERATION TO BE COMPLETED
                // OR YOU CAN CHOOSE A CSR_ID ALREADY GENERATED
                // see UnitTest_SslCertificateServiceFlazio_Workflow Query.sql
                int serviceID = 2224700;             //TODO
                string ca_Certificate_ID = "509392"; //TODO
                SslCertificateInstallServiceHostingType hostingType = SslCertificateInstallServiceHostingType.Flazio;
                // WFInstallSslCertificate
                var sslCertificatesRenovationSingle = new SslCertificatesRenovationSingle()
                {
                    CompanyCode = "ARUBA",
                    CustomerCode = "5699196",
                    DomainName = "test-cert-ssl.net",
                    Name = "Name",
                    Surname = "Surname",
                    CodiceFiscale = "FiscalCode",
                    PartitaIva = "VAT Number",
                    Email = "e@m.com",
                    ServiceID = serviceID,
                    CA_Certificate_ID = ca_Certificate_ID,
                    SkipEmailNotification = true,
                    Installations = new SslCertificateRenewal.Installation[]
                    {
                        new SslCertificateRenewal.Installation()
                        {
                            DomainName = "test-cert-ssl.net",
                            DomainName_Installing = "www.test-cert-ssl.net",
                            IdDominio = 0,
                            IdDominioTerzoLivello = 0,
                            IdArticolo = 0,
                            HostingType = hostingType
                        }
                    },
                    Notes = RandomHelper.GetRandomPasswordAruba(),
                    UserIns = "userdev"
                };

                Aruba.MessageBrokerSystem.Entities.MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(sslCertificatesRenovationSingle);

                var WFRenewSslCertificatesSingle = new WFRenewSslCertificatesSingle(messageBrokerRequest);
                WFRenewSslCertificatesSingle.Run();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }

        [TestMethod]
        public void SslCertificatesRenovationSingleRenewalAsync()
        {
            try
            {

                // TO BE CHANGED WITH THE LATEST SERVICE IS AVAILABLE (see GetMostRecentSslCertificateServicesServiceIDByDomainName)
                //using CSRGeneration 
                // YOU HAVE TO WAIT FOT THE CSR GENERATION TO BE COMPLETED
                // OR YOU CAN CHOOSE A CSR_ID ALREADY GENERATED
                // see UnitTest_SslCertificateServiceFlazio_Workflow Query.sql
                int serviceID = 2224677;             
                string ca_Certificate_ID = "1558937";
                SslCertificateInstallServiceHostingType hostingType = SslCertificateInstallServiceHostingType.Flazio;
                // WFInstallSslCertificate
                var sslCertificateRenewalAsync = new SslCertificateRenewalAsync()
                {
                    ServiceID = serviceID,
                    CA_Certificate_ID = ca_Certificate_ID,
                    SkipEmailNotification = true,
                    SkipUpdateExpireDate = false,
                    CompanyCode = "ARUBA",
                    CustomerCode = "10849567",
                    DomainName = "test-cert-ssl.net",
                    Name = null,
                    Surname = "Di Roberto",
                    CodiceFiscale = "DRBVCN87H20L738D",
                    PartitaIva =  "75641400330",
                    Email = "e@m.com", //"vincenzo.diroberto@consultant.aruba.it",
                    Installations = new SslCertificateRenewal.Installation[]
                    {
                            new SslCertificateRenewal.Installation()
                            {
                                DomainName = "test-cert-ssl.net",
                                DomainName_Installing = "www.test-cert-ssl.net",
                                IdDominio = 5707810,
                                IdDominioTerzoLivello = 0,
                                IdArticolo = 7200,
                                //IdStatus: null,
                                HostingType = hostingType
                            }
                    },
                    Notes = "Rinnovo del certificato richiesto" +  RandomHelper.GetRandomPasswordAruba(),
                    UserIns = "userdev"
                };

                Aruba.MessageBrokerSystem.Entities.MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(sslCertificateRenewalAsync);

                var wfRenewSslCertificatesAsync = new WFRenewSslCertificatesAsync(messageBrokerRequest);
                wfRenewSslCertificatesAsync.Run();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }
    }

    public static class RandomHelper
    {
        public static string GetRandomPasswordAruba()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(RandomString(4, true));
            builder.Append(RandomNumber(1000, 9999));
            builder.Append(RandomString(4, false));
            return builder.ToString();
        }

        private static string RandomString(int size, bool lowerCase)
        {
            StringBuilder builder = new StringBuilder();
            Random random = new Random();
            char ch;
            for (int i = 0; i < size; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                builder.Append(ch);
            }
            if (lowerCase)
                return builder.ToString().ToLower();
            return builder.ToString();
        }

        private static int RandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }
    }

}