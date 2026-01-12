using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPVerifySslCertificateUnprovision : 
        OPSslCertificateBase<SslCertificateProvisionVerification, SslCertificateProvisionVerificationResult,
            NullWorkflowOperationValidator<SslCertificateProvisionVerification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        private readonly TECHNO_SERV_ReadModelInterface _techno_ReadModelInterface;
        private readonly HostingTypeRecognizer _hostingTypeRecognizer;
        private static readonly Random _rnd = new Random();

        public OPVerifySslCertificateUnprovision(SslCertificateProvisionVerification parameter)
            : base(parameter)
        {
            _techno_ReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            _hostingTypeRecognizer = new HostingTypeRecognizer();
        }

        public override void Run()
        {
            this.Result = new SslCertificateProvisionVerificationResult();

            try
            {
                var isArubaHostedDomain = true;

                var isHostedInternal = false;
                switch (this.Parameter.HostingType)
                {
                    case Business.DTO.Enums.SslCertificateInstallServiceHostingType.Windows:
                    case Business.DTO.Enums.SslCertificateInstallServiceHostingType.Linux:
                    case Business.DTO.Enums.SslCertificateInstallServiceHostingType.LinuxNew:
                        isHostedInternal = true;
                        break;
                }

                var toVerify = false;
                if (isHostedInternal)
                {
                    isArubaHostedDomain = _hostingTypeRecognizer.IsArubaHostedDomain(Parameter.DomainName);
                    toVerify = isArubaHostedDomain;
                }
                else
                {
                    // TODO ??? basekit terzo livello / epages / swite  ?
                    toVerify =
                        this.Parameter.HostingType == Business.DTO.Enums.SslCertificateInstallServiceHostingType.BaseKit &&
                        this.Parameter.DomainName_Install.StartsWith("www.");
                }

                Result.Messages.Add(string.Format("DomainName:{0}, IsArubaHostedDomain:{1}, IsHostedInternal:{2}, ToVerify:{3}",
                    Parameter.DomainName, isArubaHostedDomain, isHostedInternal, toVerify));

                if (toVerify)
                {
                    if (this.Parameter.HostingType == Business.DTO.Enums.SslCertificateInstallServiceHostingType.Epages)
                    {
                        Epages_Provisioning_ServiceWrapper wrapper = new Epages_Provisioning_ServiceWrapper();
                        var sslStatus = wrapper.CheckStatusDomain_Async(this.Parameter.DomainName_Install, false);
                        if (!sslStatus.Result)
                        {
                            throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_VERIFY_SSL_CERTIFICATE_UNPROVISION_FAILED)
                            {
                                SystemException = new Exception(string.Format(
                                    "Incorrect certificate status : {0}", JsonConvert.SerializeObject(sslStatus.Result)))
                            };
                        }
                        // Uninstallation OK
                        return;
                    }

                    string certificate_SerialNumber_ServerCertificateValidationCallback = null;
                    var success = false;
                    var maxAttempt = 10;
                    var currentAttempt = 1;

                    var Url = "https://";
                    if (this.Parameter.HostingType == Business.DTO.Enums.SslCertificateInstallServiceHostingType.BaseKit)  
                        Url += _techno_ReadModelInterface.SSLGetBasekitDomains(this.Parameter.DomainName).First().dominio;
                    else         
                        Url += this.Parameter.DomainName_Install;        
                    Url += "?";

                    while (true)
                    {
                        Url += _rnd.Next(0, 100);
                        System.Threading.Thread.Sleep(5000);

                        var webRequestHandler = new WebRequestHandler
                        {
                            AllowAutoRedirect = false,
                            CachePolicy = new System.Net.Cache.RequestCachePolicy(
                                System.Net.Cache.RequestCacheLevel.NoCacheNoStore)
                        };

                        var sslPolicyError = default(SslPolicyErrors);
                        webRequestHandler.ServerCertificateValidationCallback +=
                            (sender, certificate, chain, sslPolicyErrors) =>
                            {
                                sslPolicyError = sslPolicyErrors;
                                switch (sslPolicyErrors)
                                {
                                    case SslPolicyErrors.None:

                                        var tempSN_1 = certificate.GetSerialNumberString();
                                        certificate_SerialNumber_ServerCertificateValidationCallback = tempSN_1;
                                      
                                        Result.Messages.Add(string.Format(
                                            "Request certificate result:{0} SerialNumber:{1}",
                                            sslPolicyErrors, tempSN_1));
                                       
                                        return true;

                                    case SslPolicyErrors.RemoteCertificateNotAvailable:

                                        Result.Messages.Add(string.Format("Request certificate result:{0}",
                                            sslPolicyErrors));

                                        return false;

                                    default:

                                        var tempSN_2 = certificate.GetSerialNumberString();
                                        certificate_SerialNumber_ServerCertificateValidationCallback = tempSN_2;

                                        Result.Messages.Add(string.Format(
                                            "Request certificate result:{0} SerialNumber:{1}", 
                                            sslPolicyErrors, tempSN_2));

                                        return false;
                                }
                            };

                        using (var httpClient = new HttpClient(webRequestHandler))
                        {
                            httpClient.DefaultRequestHeaders.ConnectionClose = true;
                            try
                            {
                                var httpResponseMessage = httpClient.GetAsync(Url).Result;

                                Result.StatusCodes.Add(new KeyValuePair<DateTime, int>(
                                    DateTime.Now, (int)httpResponseMessage.StatusCode));

                                switch (httpResponseMessage.StatusCode)
                                {
                                    case HttpStatusCode.NotFound:
                                        if (!string.IsNullOrEmpty(certificate_SerialNumber_ServerCertificateValidationCallback))
                                        {
                                            success = CompareSerialNumbers(certificate_SerialNumber_ServerCertificateValidationCallback);
                                            break;
                                        }
                                        success = true;
                                        break;
                                    default:
                                        success = CompareSerialNumbers(certificate_SerialNumber_ServerCertificateValidationCallback);
                                        break;
                                }
                            }
                            catch (HttpRequestException rex)
                            {
                                success = true;
                                Result.Exceptions.Add(rex.ToString());
                            }
                            catch (AggregateException aggregateException)
                            {
                                var httpRequestException = aggregateException.InnerException as HttpRequestException;
                                if (httpRequestException == null)
                                    throw;
                                success = true;
                                Result.Exceptions.Add(aggregateException.ToString());
                            }

                            if (!success && currentAttempt < maxAttempt)
                                currentAttempt++;
                            else
                                break;
                        }
                    }
                    if (!success)
                    {
                        var error = $"SslPolicyStatus:{SslPolicyErrors.RemoteCertificateNotAvailable}, ClientSerialNumber:{certificate_SerialNumber_ServerCertificateValidationCallback}, DeliverySerialNumber:{Parameter.Certificate_SerialNumber}, Url:{Url}, InstallHost:{Parameter.DomainName_Install}";
                        throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_VERIFY_SSL_CERTIFICATE_UNPROVISION_FAILED, error);
                    }
                }
            }
            catch (WorkflowOperationException woe)
            {
                this.SetServiceDeliveryStatus(this.Parameter.ServiceID_Install, woe);
                new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID_Install).SetErrorStatus();
                throw;
            }
            catch (Exception e)
            {
                this.SetServiceDeliveryStatus(this.Parameter.ServiceID_Install, e);
                new ForceChangeStatusWrapper(ParentWorkflow, Parameter.ServiceID_Install).SetErrorStatus();

                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_VERIFY_SSL_CERTIFICATE_UNPROVISION_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        private bool CompareSerialNumbers(string certificate_SerialNumber_ServerCertificateValidationCallback)
        {
            bool success;
            var serialNo = this.Parameter.Certificate_SerialNumber.RemoveStringMarks();
            var callbackSerialNo = certificate_SerialNumber_ServerCertificateValidationCallback.RemoveStringMarks();
            success = !string.Equals(serialNo, callbackSerialNo, StringComparison.InvariantCultureIgnoreCase);

            if (success)
            {
                //HACK: HttpClient and Browser pad serial number with an extra initial zero
                int diff;
                if (serialNo.Length > callbackSerialNo.Length)
                {
                    diff = serialNo.Length - callbackSerialNo.Length;
                    for (var i = 0; i < diff; i++)
                        callbackSerialNo = "0" + callbackSerialNo;
                }
                else
                {
                    diff = callbackSerialNo.Length - serialNo.Length;
                    for (var i = 0; i < diff; i++)
                        serialNo = "0" + serialNo;
                }
                success = !string.Equals(serialNo, callbackSerialNo, StringComparison.InvariantCultureIgnoreCase);
            }
            return success;
        }
    }
}
