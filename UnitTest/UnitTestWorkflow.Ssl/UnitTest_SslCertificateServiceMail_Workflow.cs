using Aruba.Business.DTO.DELIVERY.SslCertificate;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_SslCertificateServiceMail_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void SendMailSslCertificate_Swite_OK()
        {
            var sslCertificateInstallServiceChangeStatus = new SslCertificateSendingMail()
            {
                CompanyCode = "ARUBA",
                ServiceID = 5787,
                HostingType = Aruba.Business.DTO.Enums.SslCertificateInstallServiceHostingType.Swite,
                DomainName = "epagesdoppio01.com",
                CustomerCode = "2034871",
                NotificationTypeId = Aruba.Business.DTO.Enums.NotificationType.SslCertificate_Mail_Installed
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallServiceChangeStatus);
            var wf = new WFSendMailSslCertificate(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }

        [TestMethod]
        public void SendMailSslCertificate_Staging_OK()
        {
            var sslCertificateInstallServiceChangeStatus = new SslCertificateSendingMail()
            {
                CompanyCode = "ARUBA",
                ServiceID = 5787,
                HostingType = Aruba.Business.DTO.Enums.SslCertificateInstallServiceHostingType.LinuxNew,
                DomainName = "staging.prova-wp-marco-x-ssl-dai.eu",
                CustomerCode = "2034871",
                NotificationTypeId = Aruba.Business.DTO.Enums.NotificationType.SslCertificate_Mail_Installed
            };

            var messageBrokerRequest = GetMessageBrokerRequest(sslCertificateInstallServiceChangeStatus);
            var wf = new WFSendMailSslCertificate(messageBrokerRequest);
            wf.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            wf.Run();
        }
    }
}