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
        public void TestOpenSslCSR()
        {
            string domainName = "z.com";
            string default_cn = "*." + domainName;
            var csr = new Aruba.SSLRobot.DAL.Entities.CSR()
            {
                domain_domain_name = domainName,
                password = Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations.SSLRobot.password_generator(domainName.GetHashCode()),
                cn = default_cn.Length <= OpenSsl.MAX_CN_SIZE ? default_cn : string.Empty,
                c = "IT",
                st = "AR",
                l = "Arezzo",
                o = "Aruba S.p.a.",
                ou = "Hosting Department",
                request_date = DateTime.Now,
            };

            OpenSsl openSsl = new OpenSsl();
            OpenSslCSR opensslCsr = openSsl.GetCSRAsync(csr.st, csr.l, csr.o, csr.ou, csr.cn, csr.password).Result;

            Console.WriteLine(opensslCsr.csr);
        }
    }
}
