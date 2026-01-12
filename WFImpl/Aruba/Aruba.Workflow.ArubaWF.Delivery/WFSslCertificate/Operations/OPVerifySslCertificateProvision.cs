using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Aruba.Workflow.Swite;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Security;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPVerifySslCertificateProvision : OPSslCertificateBase<SslCertificateProvisionVerification, SslCertificateProvisionVerificationResult, NullWorkflowOperationValidator<SslCertificateProvisionVerification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly HostingTypeRecognizer _hostingTypeRecognizer;
        private readonly int _maxAttemptCount;

        public OPVerifySslCertificateProvision(SslCertificateProvisionVerification parameter, int maxAttemptCount = 10)
            : base(parameter)
        {
            _hostingTypeRecognizer = new HostingTypeRecognizer();
            _maxAttemptCount = maxAttemptCount;
        }

        public override void Run()
        {
            Result = new SslCertificateProvisionVerificationResult();
            try
            {
                var isHostedInternal =
                    Parameter.HostingType == SslCertificateInstallServiceHostingType.Linux
                    || Parameter.HostingType == SslCertificateInstallServiceHostingType.LinuxNew
                    || Parameter.HostingType == SslCertificateInstallServiceHostingType.Windows;

                var isArubaHostedDomain = true;
                var toVerify = true;

                if (isHostedInternal)
                    toVerify = isArubaHostedDomain = _hostingTypeRecognizer.IsArubaHostedDomain(Parameter.DomainName);

                Result.Messages.Add(string.Format("DomainName:{0}, IsArubaHostedDomain:{1}, IsHostedInternal:{2}, ToVerify:{3} HostingType:{4}",
                    Parameter.DomainName, isArubaHostedDomain, isHostedInternal, toVerify, Parameter.HostingType));
                
                if (toVerify)
                {
                    OPVerifySslCertificateProvision.Verify(Parameter.DomainName, 
                        this.Parameter.DomainName_Install, this.Parameter.HostingType,
                         this.Parameter.Certificate_SerialNumber, Result, _maxAttemptCount, this.Parameter.ProvisioningIpAddress);
                }
            }
            catch (WorkflowOperationException woe)
            {
                SetServiceDeliveryStatus(Parameter.ServiceID_Install, woe);
                new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID_Install).SetErrorStatus();
                throw;
            }
            catch (Exception e)
            {
                SetServiceDeliveryStatus(Parameter.ServiceID_Install, e);
                new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID_Install).SetErrorStatus();

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_VERIFY_SSL_CERTIFICATE_PROVISION_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public static void Verify(string domainName, string DomainName_Install,
            Business.DTO.Enums.SslCertificateInstallServiceHostingType SslCertificateInstallServiceHostingType,
            string DeliverySerialNumber, SslCertificateProvisionVerificationResult Result,
            int _maxAttemptCount = 1, string provisioningIP = null)
        {
            var success = false;
            var maxAttempt = _maxAttemptCount;
            var currentAttempt = 1;
            var installDomainName = DomainName_Install;

            if (SslCertificateInstallServiceHostingType == SslCertificateInstallServiceHostingType.ArubaDrive)
            {
                var exists = new ArubaDrive_Provisioning_ServiceWrapper().Exists(DomainName_Install).Result;
                var domain = new ArubaDrive_Provisioning_ServiceWrapper().GetDomain(DomainName_Install).Result;
                if (domain != null && (bool)domain.ssl_status)
                    return;
                var error = $"Redirect validation SSL error Redierct Exists: {(exists ? "true" : "false")}, SslStatus: {(domain != null ? ((bool)domain.ssl_status).ToString().ToLower() : "false")}" +
                  $"SslPolicyStatus:{SslPolicyErrors.None}, DeliverySerialNumber:{DeliverySerialNumber}, domain:{domainName}, InstallHost:{DomainName_Install}, provisioningIP:{provisioningIP}";
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_VERIFY_SSL_CERTIFICATE_PROVISION_FAILED, error);
            }
            //if redirect do check only for Redirect SSL status from OW server
            else if (SslCertificateInstallServiceHostingType == SslCertificateInstallServiceHostingType.Redirect)
            {
                var responce = "";
                var exists = new Redirect_ServiceWrapper().Exist(DomainName_Install, true);
                var sslStatus = new Redirect_ServiceWrapper().SslStatus(DomainName_Install, out responce);
                if (exists && sslStatus)
                    return;
                var error = $"Redirect validation SSL error Redierct Exists: {(exists ? "true" : "false")}, SslStatus: {(sslStatus ? "true" : "false")}" +
                    $"SslPolicyStatus:{SslPolicyErrors.None}, DeliverySerialNumber:{DeliverySerialNumber}, domain:{domainName}, InstallHost:{DomainName_Install}, provisioningIP:{provisioningIP}";
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_VERIFY_SSL_CERTIFICATE_PROVISION_FAILED, error);    
            }
            else if(SslCertificateInstallServiceHostingType == SslCertificateInstallServiceHostingType.HostingCDN)
            {
                var hostingCDN = new HostingCDN_ServiceWrapper().GetCDN(DomainName_Install);
                var exists = hostingCDN?.name != null;
                if (hostingCDN?.ssl_enabled ?? false)
                    return;
                var error = $"Hsoting CDN validation SSL error Exists: {(exists ? "true" : "false")}, SslStatus: {(hostingCDN?.ssl_enabled ?? false ? "true" : "false")}" +
                    $"domain:{domainName}, InstallHost:{DomainName_Install}, provisioningIP:{provisioningIP}";
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_VERIFY_SSL_CERTIFICATE_PROVISION_FAILED, error);
            }
            // change installed domain name for BaseKit hosting type
            else if (SslCertificateInstallServiceHostingType == SslCertificateInstallServiceHostingType.BaseKit)
            {
                var _techno_ReadModelInterface = new TECHNO_SERV_ReadModelInterface(null);
                var basekitDomains = _techno_ReadModelInterface.SSLGetBasekitDomains(domainName);
                if (basekitDomains != null && basekitDomains.Count > 0)
                    installDomainName = basekitDomains.First().dominio;
            }
            var hostedIp = OperationsCommon.GetHostedIP(SslCertificateInstallServiceHostingType, installDomainName);

            
            // add provisioned ip only for aruba drive
            var certificate_SerialNumber = default(string);
            var openSslError = string.Empty;
            var openSsl = new OpenSsl();
            //
            var ips = string.IsNullOrEmpty(hostedIp) ? new string[] { "" }.ToList() : (";" + hostedIp).Split(';').ToList();
            if (!string.IsNullOrEmpty(provisioningIP))
                ips.Add(provisioningIP);

            if (SslCertificateInstallServiceHostingType != SslCertificateInstallServiceHostingType.Windows)
            {
                try 
                {
                    var result = new HostingLinuxNew_Provisioning_ServiceWrapper().GetDomain(installDomainName).Result;
                    var fromOW = (string)result.parent_publicip_ip;
                    if (!string.IsNullOrEmpty(fromOW) && !ips.Contains(fromOW))
                        ips.Add(fromOW);
                }
                catch { /* Ignore as internal additional ip*/ }
                try
                {
                    var _hostedIp = new HostingTypeRecognizer().GetHostIpAddress(domainName, installDomainName, SslCertificateInstallServiceHostingType.LinuxNew);
                    if (!string.IsNullOrEmpty(_hostedIp) && !ips.Contains(_hostedIp))
                        ips.Add(_hostedIp);
                }
                catch { /* Ignore as internal additional ip*/ }
            }

            while (true)
            {
                // make verifications: 1st by hostname, 2nd by each value from hostedIp (separated by ";")
                foreach (var ip in ips)
                {
                    try
                    {
                        // run SSL certificate check with using OpenSSL
                        openSsl.GetRemoteCertSerial(installDomainName, ip);
                        openSslError = openSsl.Result.CustomErrorMessage + ": " + openSsl.Result.ErrorString;
                        if (!openSsl.Result.HasError)
                        {
                            certificate_SerialNumber = openSsl.Result.DecyptedPrivateKey;
                            success = CompareSerialNumbers(DeliverySerialNumber, certificate_SerialNumber);
                            if(!success) // try to check without www or with www
                            {
                                openSsl.GetRemoteCertSerial(installDomainName.StartsWith("www.") ? installDomainName.Replace("www.", "") : "www." + installDomainName, ip);
                                if(!openSsl.Result.HasError)
                                {
                                    certificate_SerialNumber = openSsl.Result.DecyptedPrivateKey;
                                    success = CompareSerialNumbers(DeliverySerialNumber, certificate_SerialNumber);
                                }
                            }
                            Result.StatusCodes.Add(new KeyValuePair<DateTime, int>(DateTime.Now, (int)HttpStatusCode.OK));
                        }
                        else
                        {
                            success = false;
                            Result.StatusCodes.Add(new KeyValuePair<DateTime, int>(DateTime.Now, (int)HttpStatusCode.NotFound));
                            Result.Exceptions.Add("openssl check cert failed: " + openSslError);
                        }
                    }
                    catch (Exception ex)
                    {
                        success = false;
                        Result.Exceptions.Add(ex.ToString());
                    }

                    if (success)
                        break;
                }

                if (success || currentAttempt >= maxAttempt)
                    break;

                currentAttempt++;
                System.Threading.Thread.Sleep(5000); // pause between attempts
            }

            if (!success)
            {
                var error = $"SslPolicyStatus:{SslPolicyErrors.RemoteCertificateNotAvailable}, ClientSerialNumber:{certificate_SerialNumber}, " +
                    $"DeliverySerialNumber:{DeliverySerialNumber}, domain:{domainName}, InstallHost:{DomainName_Install}, OpenSSL error: {openSslError}, HostedIP:{hostedIp}";
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_VERIFY_SSL_CERTIFICATE_PROVISION_FAILED, error);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public static bool CompareSerialNumbers(string certificate_SerialNumber, string certificate_SerialNumber_ServerCertificateValidationCallback)
        {
            bool success;

            if (string.IsNullOrWhiteSpace(certificate_SerialNumber))
            {
                success = true;
            }
            else
            {
                var serialNo = certificate_SerialNumber.RemoveStringMarks();
                var callbackSerialNo = certificate_SerialNumber_ServerCertificateValidationCallback.RemoveStringMarks();
                success = string.Equals(serialNo, callbackSerialNo, StringComparison.InvariantCultureIgnoreCase);

                if (!success && serialNo != null && callbackSerialNo != null)
                {
                    //HACK: HttpClient and Browser pad serial number with an extra initial zero
                    int diff;
                    if (serialNo.Length > callbackSerialNo.Length)
                    {
                        diff = serialNo.Length - callbackSerialNo.Length;
                        for (var i = 0; i < diff; i++)
                        {
                            callbackSerialNo = "0" + callbackSerialNo;
                        }
                    }
                    else
                    {
                        diff = callbackSerialNo.Length - serialNo.Length;
                        for (var i = 0; i < diff; i++)
                        {
                            serialNo = "0" + serialNo;
                        }
                    }
                    success = string.Equals(serialNo, callbackSerialNo, StringComparison.InvariantCultureIgnoreCase);
                }
            }
            return success;
        }


        public static GetStatusResponse GetSwiteStatus(string hostedName)
        {
            var login = new TECHNO_SERV_ReadModelInterface(null).GetLoginByDomainName(hostedName);
            var switeWrapper = new SwiteServiceWrapper();

            try
            {
                var response = switeWrapper.GetStatus(login, hostedName);
                if (!response.Success)
                {
                    throw new ApplicationException(
                        $"SwiteServiceWrapper.GetStatus: {response.Exception.ToString()}");
                }
                return response.Body;
            }
            catch (WebException webexc)
            {
                if (webexc.Response == null)
                    throw;

                var statusCode = ((HttpWebResponse)webexc.Response).StatusCode;
                if (statusCode != HttpStatusCode.NotFound)
                {
                    throw;
                }
            }
            return null;
        }
    }
}
