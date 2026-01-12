using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using Read = Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPGetSslInstallationInfo : OPSslCertificateBase<SslInstallationInfo, SslInstallationInfoResult, NullWorkflowOperationValidator<SslInstallationInfo>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private DELIVERY_ReadModelInterface                 delivery_ReadModelInterface;
        private List<SslCertificateInstallServicesResult>   SslCertificateInstallServicesResultList;
        private SslCertificateInstallServicesResult         _CertificateInstallation;
        private SslCertificateServicesResult                _CertificateService;

        public OPGetSslInstallationInfo(SslInstallationInfo parameter) : base(parameter)
        { }

        public override void Run()
        {
            this.delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
           
            /* All certificates on domain */
            var certificates = this.delivery_ReadModelInterface
                .GetSslCertificateServicesByDomainName(this.Parameter.DomainName);
            if (certificates == null || certificates.Count() == 0)
                throw new Exception("SSL Certificate not found for domain " + this.Parameter.DomainName);

            /* Last certificate in a valid state */
            _CertificateService = certificates.OrderByDescending(p => p.ServiceID).FirstOrDefault(p => p.SslCertificateServiceStatusID == 2 || p.SslCertificateServiceStatusID == 18);
            if (_CertificateService  == null)
                throw new Exception("Wrong SSL Certificate status for domain " + this.Parameter.DomainName);
            
            SslCertificateInstallServicesResultList = delivery_ReadModelInterface
                .GetSslCertificateInstallServices(null, null, null, _CertificateService.ServiceID);
             
            if (SslCertificateInstallServicesResultList == null)
                throw new Exception(string.Format("SSL certificate seems not installed on domain {0}", this.Parameter.DomainName));

            /* Retrieve hosting type from input ip address */
            var hostingType = this.Parameter.HostingType;
            var hostingTypeId = 
                (hostingType == Read.SslCertificateInstallServiceHostingType.Linux || 
                hostingType == Read.SslCertificateInstallServiceHostingType.LinuxNew)
                                    ? (int)Read.SslCertificateInstallServiceHostingType.Linux // Why Linux OLD?
                                    : (int)hostingType;
            
            _CertificateInstallation = SslCertificateInstallServicesResultList
                .OrderByDescending(p => p.ServiceID)
                .Where(c => c.SslCertificateInstallServiceStatusID == 2 && c.SslCertificateInstallServiceHostingTypeID == hostingTypeId).FirstOrDefault();

            if (_CertificateInstallation == null)
                throw new Exception(string.Format("Wrong SSL certificate installation status on domain {0}", this.Parameter.DomainName));
            
            this.Result = new SslInstallationInfoResult()
            {
                 CertificateInstallation = this._CertificateInstallation,
                 CertificateService = this._CertificateService
            };
        }
        
        public override void Reverse()
        { }
    }
}
