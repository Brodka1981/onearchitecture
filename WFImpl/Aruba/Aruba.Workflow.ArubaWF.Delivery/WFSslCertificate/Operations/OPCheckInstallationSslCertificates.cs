using Aruba.Business.DTO.DELIVERY;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    public class OPCheckInstallationSslCertificates : OperationBase<SslCertificatesCheckInstallation, SslCertificatesCheckInstallationResult, NullWorkflowOperationValidator<SslCertificatesCheckInstallation>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly DELIVERY_ReadModelInterface Delivery_ReadModelInterface;
        private readonly DELIVERY_ModelInterface Delivery_ModelInterface;
        private readonly ArubaTechnorailDAL TechnorailDAL;
        private readonly HostingTypeRecognizer HostingTypeRecognizer;

        private int PageSize { get; set; }
        private int FromDaysAgo { get; set; }
        private int ToDaysAgo { get; set; }
        private int TimeoutSeconds { get; set; }

        public OPCheckInstallationSslCertificates(SslCertificatesCheckInstallation parameter)
            : base(parameter)
        {
            this.Result = new SslCertificatesCheckInstallationResult();

            this.Delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            this.Delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
            this.TechnorailDAL = new ArubaTechnorailDAL();
            this.HostingTypeRecognizer = new HostingTypeRecognizer();

            int _pageSize;
            int.TryParse(ConfigurationManager.AppSettings["SslCertificate_RenewCheckInstallation_PageSize"], out _pageSize);
            this.PageSize = _pageSize > 0 ? _pageSize: 10000;

            int _fromDaysAgo;
            int.TryParse(ConfigurationManager.AppSettings["SslCertificate_RenewCheckInstallation_FromDaysAgo"], out _fromDaysAgo);
            this.FromDaysAgo = _fromDaysAgo > 0 ? _fromDaysAgo : 180;

            int _toDaysAgo;
            int.TryParse(ConfigurationManager.AppSettings["SslCertificate_RenewCheckInstallation_ToDaysAgo"], out _toDaysAgo);
            this.ToDaysAgo = _toDaysAgo > 0 ? _toDaysAgo : 7;

            int _timeoutSeconds;
            int.TryParse(ConfigurationManager.AppSettings["SslCertificate_RenewCheckInstallation_TimeoutSeconds"], out _timeoutSeconds);
            this.TimeoutSeconds = _timeoutSeconds;
        }

        public override void Run()
        {
            try
            {
                var listOfSslCertificatesToBeChecked = Delivery_ReadModelInterface.GetSslCertificateToBeCheckedInstallation(this.PageSize, this.FromDaysAgo, this.ToDaysAgo, this.TimeoutSeconds);
                if (listOfSslCertificatesToBeChecked.CertificatesToBeCheckedInstallation.Count > 0)
                {
                    foreach (GetSslCertificateToBeCheckedInstallationItem certificateToBeCheckedInstallationItem in listOfSslCertificatesToBeChecked.CertificatesToBeCheckedInstallation)
                    {
                        var sslCertificatesCheckInstallationAsyncParam = new SslCertificatesCheckInstallationAsync()
                        {
                            CertificateToBeCheckedInstallation = certificateToBeCheckedInstallationItem
                        };
                        var wfResult = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF.Delivery",
                                            "Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.WFCheckInstallationSslCertificatesAsync",
                                            sslCertificatesCheckInstallationAsyncParam);
                    }
                }
            }
            catch (Exception e)
            {
                this.Result.ErrorMessage = e.ToString();

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_SSL_CERTIFICATES_CHECK_RENEW_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
