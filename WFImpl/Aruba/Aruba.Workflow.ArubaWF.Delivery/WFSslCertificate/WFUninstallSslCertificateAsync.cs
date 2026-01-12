using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class WFUninstallSslCertificateAsync : WorkflowBase<SslCertificateUninstallationAsync, SslCertificateUninstallationResult, WFUninstallSslCertificateAsyncValidator>
    {
        private bool _canretry = true;
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return _canretry; } }

        private SslCertificateServicesResult SslCertificateServicesResult
        {
            get
            {
                if (_SslCertificateServicesResult == null)
                {
                    var delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                    _SslCertificateServicesResult = delivery_ReadModelInterface.GetSslCertificateService(this.Parameter.ServiceID);
                }
                return _SslCertificateServicesResult;
            }
        }
        private SslCertificateServicesResult _SslCertificateServicesResult;

        public WFUninstallSslCertificateAsync(MessageBrokerRequest message) : base(message) 
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPInsertServiceNote(new SslInsertServiceNoteRequest()
            {
                ServiceID = this.Parameter.ServiceID,
                Operator = this.Parameter.UserIns,
                Text = this.Parameter.Notes
            }));

            steps.Add(new OPSetHttpsRedirect(new SetHttpsRedirect
            {
                ServiceID_Install = this.Parameter.ServiceID_Uninstalling,
                DomainName = this.Parameter.DomainName,
                DomainName_Install = this.Parameter.DomainName_Uninstalling,
                HostingType = this.Parameter.HostingType,
                ProvisioningIpAddress = this.Parameter.UnprovisioningIpAddress,
                Enabled = false,
            }));

            steps.Add(new OPMakeSslCertificateUnprovision(new SslCertificateUnprovisioning
            {
                ServiceID_Uninstalling = this.Parameter.ServiceID_Uninstalling,
                DomainName = this.Parameter.DomainName,
                DomainName_Uninstalling = this.Parameter.DomainName_Uninstalling,
                HostingType = this.Parameter.HostingType,
            }));

            steps.Add(new OPVerifySslCertificateUnprovision(new SslCertificateProvisionVerification
            {
                ServiceID_Install = this.Parameter.ServiceID_Uninstalling,
                DomainName = this.Parameter.DomainName,
                DomainName_Install = this.Parameter.DomainName_Uninstalling,
                HostingType = this.Parameter.HostingType,
            }));

            steps.Add(new OPChangeSslCertificateInstallServiceStatus(new SslCertificateInstallServiceChangeStatus
            {
                ServiceID_Install = this.Parameter.ServiceID_Uninstalling,
                Status = Business.DTO.Enums.SslCertificateInstallServiceStatus.Unprovisioned,
                Operator = this.Parameter.UserIns
            }));

            if (!Parameter.SkipEmailNotification)
            {
                steps.Add(new OPSendMailSslCertificateUninstallation(new SslCertificateUninstallationSendMailAsync
                {
                     SslCertificateUninstallationAsync = this.Parameter,
                }));
            }

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 3: // uninstall
                    var opMakeSslCertificateUnprovision = (OPMakeSslCertificateUnprovision)operation;
                    opMakeSslCertificateUnprovision.Parameter.Certificate_SerialNumber = this.SslCertificateServicesResult.Certificate_SerialNumber;
                    break;

                case 4: // verify
                    var opVerifySslCertificateUnprovision = (OPVerifySslCertificateUnprovision)operation;
                    opVerifySslCertificateUnprovision.Parameter.Certificate_SerialNumber = this.SslCertificateServicesResult.Certificate_SerialNumber;
                    break;

                case 6:
                    var opSendMailSslCertificateUninstallationAsync = operation as OPSendMailSslCertificateUninstallation;
                    if (opSendMailSslCertificateUninstallationAsync != null)
                    {
                        if (this.Parameter.HostingType == SslCertificateInstallServiceHostingType.Epages)
                        {
                            var opMakeSslCertificateProvision = GetStepOperation<OPMakeSslCertificateProvision>();

                            opSendMailSslCertificateUninstallationAsync.Parameter.UnprovisionedItems =
                                opMakeSslCertificateProvision.EpagesWrapper.UnprovisionedItems;
                        }
                    }
                    break;
            }
        }

        public override SslCertificateUninstallationResult GetResult()
        {
            return new SslCertificateUninstallationResult
            {
            };
        }

        public override void Validate()
        {
            try
            {
                base.Validate();
            }
            catch (WorkflowOperationException e)
            {
                if (e.SystemException != null)
                {
                    var WorkflowOperationException = e.SystemException as SslWorkflowOperationException;
                    _canretry &= WorkflowOperationException.CanRetry;
                }
                throw;
            }
        }
    }
}