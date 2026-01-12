using System;
using Aruba;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.Common;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;

using Aruba.MessageBrokerSystem.Entities;

namespace ConsoleSslCertificateTest
{
    public partial class Test: UnitTest_Workflow_Base
    {
        public void TestGenerate_Certificate_OKv2()
        {
            try
            {
                //var dal = new Aruba.SSLRobot.DAL.DAL();
                //var domain = dal.GetDomainAsync("345454353425342.com", 504263).Result;

                //var openSsl = new OpenSsl();
                //var opensslPfx = openSsl.ConvertPEM2PKCS12Async(domain.CSR.crt.pem, domain.CSR.private_encrypted_key, domain.CSR.password, domain.CSR.crt.pfx_export_password).Result;

                ////var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(domain.CSR.crt.pfx);
                ////var bas = System.Convert.ToBase64String(plainTextBytes);

                var sslCertificateGeneration = new SslCertificateGeneration()
                {
                    DomainName = "pippoplutopaperino2024.it",
                    CodiceFiscale = "DDOJHN80A01F205Z",
                    CompanyCode = "ARUBA",
                    CustomerCode = "10925868", //IDAnagrafica 12491
                    Email = "a@a.aruba.it", //"m.r.b@consultant.aruba.it"
                    Notes = Guid.NewGuid().ToString(),
                    UserIns = "userDev" //"UniTest"
                };

                var sslCertificateGenerationAsync = new SslCertificateGenerationAsync()
                {
                    CompanyCode = sslCertificateGeneration.CompanyCode,
                    CustomerCode = sslCertificateGeneration.CustomerCode,
                    DomainName = sslCertificateGeneration.DomainName,
                    ServiceID = 2224339
                };

                var messageBrokerRequest = GetMessageBrokerRequestv2(sslCertificateGenerationAsync);

                var wf = new WFGenerateSslCertificateAsync(messageBrokerRequest);
                wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
                wf.Run();

                if (!wf.IsSuccess)
                {
                    Console.WriteLine($"Workflow not success: {wf.GetErrorDescription()}");
                }
            }
            catch (WorkflowOperationException woe)
            {
                Console.WriteLine(woe.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
