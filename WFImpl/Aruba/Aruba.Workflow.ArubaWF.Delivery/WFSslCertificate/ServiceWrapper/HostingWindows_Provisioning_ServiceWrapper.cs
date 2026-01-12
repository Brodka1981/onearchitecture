using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.HostingWindows_DomainSNI_ServiceReference;
using System;
using System.Configuration;
using System.ServiceModel;
using System.Text.RegularExpressions;
using HostingWindows_DomainSNI = Aruba.ServiceReferences.HostingWindows_DomainSNI_ServiceReference;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    public class HostingWindows_Provisioning_ServiceWrapper
    {
        private readonly IClientProxy_Factory<HostingWindows_DomainSNI.UtilitiesSoapChannel> _domainSNI_ClientProxy_Factory;
        private string _provisioningTargetAddress;
        private readonly ServiceWrapper.HostingTypeRecognizer _hostingTypeRecognizer;

        public HostingWindows_Provisioning_ServiceWrapper(IClientProxy_Factory<HostingWindows_DomainSNI.UtilitiesSoapChannel> domainSNI_ClientProxy_Factory,string provisioningTargetAddress = null)
        {
            this._domainSNI_ClientProxy_Factory = domainSNI_ClientProxy_Factory;
            this._provisioningTargetAddress = provisioningTargetAddress;
            this._hostingTypeRecognizer = new ServiceWrapper.HostingTypeRecognizer();
        }

        public void SetDomainSNI(string domainName, byte[] pfx_Content, string pfx_Password)
        {
            try
            {
                var endpointAddress = this.Build_DomainSNI_EndpointAddress_Uri(domainName);
                using (var domainSNI_ClientProxy = _domainSNI_ClientProxy_Factory.Create(endpointAddress))
                {
                    //REMARKS: get & remove can be removed when provisioner will do override action!
                    var getDomainSNIResponse = this.GetDomainSNI(domainName, domainSNI_ClientProxy);
                    if (getDomainSNIResponse.GetDomainSNIResult != null && !string.IsNullOrEmpty(getDomainSNIResponse.GetDomainSNIResult.Thumbprint))
                        this.RemoveDomainSNI(domainName, domainSNI_ClientProxy);
                    this.SetDomainSNI(domainName, pfx_Content, pfx_Password, domainSNI_ClientProxy);
                }
            }
            catch(Exception ex)
            {
                throw new Exception($"HostingWindows_Provisioning_ServiceWrapper ---> SetDomainSNI() failed domainName:{domainName} Error:{ex.Message} Stack:{ex.StackTrace}", ex);
            }
        }

        public void RemoveDomainSNI(string domainName)
        {
            try
            {
                var endpointAddress = this.Build_DomainSNI_EndpointAddress_Uri(domainName);
                using (var domainSNI_ClientProxy = this._domainSNI_ClientProxy_Factory.Create(endpointAddress))
                {
                    this.RemoveDomainSNI(domainName, domainSNI_ClientProxy);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"HostingWindows_Provisioning_ServiceWrapper ---> RemoveDomainSNI() failed domainName:{domainName} Error:{ex.Message} Stack:{ex.StackTrace}", ex);
            }
        }

        public bool GetRedirHttp2Https(string domainName)
        {
            try
            {
                var endpointAddress = this.Build_DomainSNI_EndpointAddress_Uri(domainName);
                using (var domainSNI_ClientProxy = _domainSNI_ClientProxy_Factory.Create(endpointAddress))
                {
                    var getRedirHttp2Https = domainSNI_ClientProxy.Execute(domainSNI_Channel =>
                    {
                        using (var operationContextScope = new OperationContextScope(domainSNI_Channel))
                        {
                            ServiceManager.ServerCertificateValidationCallback_OperationContext = true;

                            return domainSNI_Channel.GetRedirHttp2Https(new HostingWindows_DomainSNI.GetRedirHttp2HttpsRequest
                            {
                                AuthenticationHeader = new HostingWindows_DomainSNI.AuthenticationHeader
                                {
                                    SOAPusername = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPusername"],
                                    SOAPpasswd = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPpasswd"],
                                },
                                dominio = Adjust_DomainName(domainName),
                            });
                        }
                    });

                    switch (getRedirHttp2Https.GetRedirHttp2HttpsResult.ReturnCode)
                    {
                        case "0":
                            return true;
                        case "-1":
                            return false;
                        default:
                            throw new WorkflowOperationException
                               (
                                   MessageCodesSslCertificate.ERR_GET_REDIRECT_HTTP_TO_HTTPS_WINDOWS_FAILED.AddPar
                                   (
                                       string.Format("HostingWindows_Provisioning_ServiceWrapper ---> GetRedirHttp2Https() Domain:{0}", domainName),
                                       string.Format("ReturnCode:{0}", getRedirHttp2Https.GetRedirHttp2HttpsResult.ReturnCode),
                                       string.Format("ReturnValue:{0}", getRedirHttp2Https.GetRedirHttp2HttpsResult.ReturnValue)
                                   )
                               );
                    }
                }
            }
            catch (WorkflowOperationException)
            { throw; }
            catch (Exception ex)
            {
                throw new Exception($"HostingWindows_Provisioning_ServiceWrapper ---> GetRedirHttp2Https() failed domainName:{domainName} Error:{ex.Message} Stack:{ex.StackTrace}", ex);
            }
        }

        public void SetRedirHttp2Https(string domainName)
        {
            try
            {
                var endpointAddress = this.Build_DomainSNI_EndpointAddress_Uri(domainName);
                using (var domainSNI_ClientProxy = _domainSNI_ClientProxy_Factory.Create(endpointAddress))
                {
                    var setRedirHttp2HttpsResponse = domainSNI_ClientProxy.Execute(domainSNI_Channel =>
                    {
                        using (var operationContextScope = new OperationContextScope(domainSNI_Channel))
                        {
                            ServiceManager.ServerCertificateValidationCallback_OperationContext = true;

                            return domainSNI_Channel.SetRedirHttp2Https(new HostingWindows_DomainSNI.SetRedirHttp2HttpsRequest
                            {
                                AuthenticationHeader = new HostingWindows_DomainSNI.AuthenticationHeader
                                {
                                    SOAPusername = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPusername"],
                                    SOAPpasswd = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPpasswd"],
                                },
                                dominio = Adjust_DomainName(domainName),
                            });
                        }
                    });

                    switch (setRedirHttp2HttpsResponse.SetRedirHttp2HttpsResult.ReturnCode)
                    {
                        case "0":
                        case "-2":
                            break;
                        default:
                            throw new WorkflowOperationException
                           (
                               MessageCodesSslCertificate.ERR_SET_REDIRECT_HTTP_TO_HTTPS_WINDOWS_FAILED.AddPar
                               (
                                   string.Format("Domain:{0}", domainName),
                                   string.Format("ReturnCode:{0}", setRedirHttp2HttpsResponse.SetRedirHttp2HttpsResult.ReturnCode),
                                   string.Format("ReturnValue:{0}", setRedirHttp2HttpsResponse.SetRedirHttp2HttpsResult.ReturnValue)
                               )
                           );
                    }
                }
            }
            catch (WorkflowOperationException)
            { throw; }
            catch (Exception ex)
            {
                throw new Exception($"HostingWindows_Provisioning_ServiceWrapper ---> SetRedirHttp2Https() failed domainName:{domainName} Error:{ex.Message} Stack:{ex.StackTrace}", ex);
            }
        }

        public void RemoveRedirHttp2Https(string domainName)
        {
            try
            { 
                var endpointAddress = this.Build_DomainSNI_EndpointAddress_Uri(domainName);
                using (var domainSNI_ClientProxy = _domainSNI_ClientProxy_Factory.Create(endpointAddress))
                {
                    // <SWHD-1691> Change http redirect only if site exists
                    var domainExistResponse = domainSNI_ClientProxy.Execute(domainSNI_Channel =>
                    {
                        using (var operationContextScope = new OperationContextScope(domainSNI_Channel))
                        {
                            ServiceManager.ServerCertificateValidationCallback_OperationContext = true;

                            return domainSNI_Channel.GetDomainExist(new HostingWindows_DomainSNI.GetDomainExistRequest
                            {
                                AuthenticationHeader = new HostingWindows_DomainSNI.AuthenticationHeader
                                {
                                    SOAPusername = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPusername"],
                                    SOAPpasswd = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPpasswd"],
                                },
                                Dominio = Adjust_DomainName(domainName)
                            });
                        }
                    });
                    if (!domainExistResponse.GetDomainExistResult) return; // exit if site not exists
                    // </SWHD-1691>

                    var removeRedirHttp2HttpsResponse = domainSNI_ClientProxy.Execute(domainSNI_Channel =>
                    {
                        using (var operationContextScope = new OperationContextScope(domainSNI_Channel))
                        {
                            ServiceManager.ServerCertificateValidationCallback_OperationContext = true;

                            return domainSNI_Channel.RemoveRedirHttp2Https(new HostingWindows_DomainSNI.RemoveRedirHttp2HttpsRequest
                            {
                                AuthenticationHeader = new HostingWindows_DomainSNI.AuthenticationHeader
                                {
                                    SOAPusername = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPusername"],
                                    SOAPpasswd = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPpasswd"],
                                },
                                dominio = Adjust_DomainName(domainName),
                            });
                        }
                    });

                    switch (removeRedirHttp2HttpsResponse.RemoveRedirHttp2HttpsResult.ReturnCode)
                    {
                        case "0":
                        case "-97":
                            break;
                        default:
                            throw new WorkflowOperationException
                           (
                               MessageCodesSslCertificate.ERR_REMOVE_REDIRECT_HTTP_TO_HTTPS_WINDOWS_FAILED.AddPar
                               (
                                   string.Format("HostingWindows_Provisioning_ServiceWrapper ---> RemoveRedirHttp2Https() Domain:{0}", domainName),
                                   string.Format("ReturnCode:{0}", removeRedirHttp2HttpsResponse.RemoveRedirHttp2HttpsResult.ReturnCode),
                                   string.Format("ReturnValue:{0}", removeRedirHttp2HttpsResponse.RemoveRedirHttp2HttpsResult.ReturnValue)
                               )
                           );
                    }
                }
            }
            catch (WorkflowOperationException)
            { throw; }
            catch (Exception ex)
            {
                throw new Exception($"HostingWindows_Provisioning_ServiceWrapper ---> RemoveRedirHttp2Https() failed domainName:{domainName} Error:{ex.Message} Stack:{ex.StackTrace}", ex);
            }
        }        

        public static string Adjust_DomainName(string domainName)
        {
            var wwwRegEx = new Regex(@"^www\.");
            var adjusted_DomainName = wwwRegEx.Replace(domainName, string.Empty);
            if (adjusted_DomainName == domainName)
            {
                var winRegEx = new Regex(@"^win\.");
                adjusted_DomainName = winRegEx.Replace(domainName, string.Empty);
            }
            return adjusted_DomainName;
        }

        #region PRIVATE FUNCTIONS

        private void SetDomainSNI(string domainName, byte[] pfx_Content, string pfx_Password,
            IClientProxy<UtilitiesSoapChannel> domainSNI_ClientProxy)
        {
            var setDomainSNIResponse = domainSNI_ClientProxy.Execute(domainSNI_Channel =>
            {
                using (var operationContextScope = new OperationContextScope(domainSNI_Channel))
                {
                    ServiceManager.ServerCertificateValidationCallback_OperationContext = true;

                    return domainSNI_Channel.SetDomainSNI(new HostingWindows_DomainSNI.SetDomainSNIRequest
                    {
                        AuthenticationHeader = new HostingWindows_DomainSNI.AuthenticationHeader
                        {
                            SOAPusername = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPusername"],
                            SOAPpasswd = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPpasswd"],
                        },
                        IP = "*",
                        dominio = Adjust_DomainName(domainName),
                        binaryCertificato = pfx_Content,
                        pfxPassword = pfx_Password,
                    });

                }
            });

            if (setDomainSNIResponse.SetDomainSNIResult.ReturnCode.Trim().StartsWith("-"))
            {
                throw new WorkflowOperationException
                (
                    MessageCodesSslCertificate.ERR_SET_SSL_CERTIFICATE_WINDOWS_FAILED.AddPar
                    (
                        string.Format("Domain:{0}", domainName),
                        string.Format("ReturnCode:{0}", setDomainSNIResponse.SetDomainSNIResult.ReturnCode),
                        string.Format("ReturnValue:{0}", setDomainSNIResponse.SetDomainSNIResult.ReturnValue)
                    )
                );
            }
        }

        private GetDomainSNIResponse GetDomainSNI(string domainName, IClientProxy<UtilitiesSoapChannel> domainSNI_ClientProxy)
        {
            var getDomainSNIResponse = domainSNI_ClientProxy.Execute(domainSNI_Channel =>
            {
                using (var operationContextScope = new OperationContextScope(domainSNI_Channel))
                {
                    ServiceManager.ServerCertificateValidationCallback_OperationContext = true;
                    return domainSNI_Channel.GetDomainSNI(new GetDomainSNIRequest
                    {
                        AuthenticationHeader = new AuthenticationHeader
                        {
                            SOAPusername = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPusername"],
                            SOAPpasswd = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPpasswd"],
                        },
                        dominio = Adjust_DomainName(domainName),
                    });
                }
            });
            var returnCode = getDomainSNIResponse.GetDomainSNIResult.ReturnValues.ReturnCode.Trim();
            // REMARKS: 
            // -1 => non c'è il certifcato
            // -2 => non c'è il binding https
            if (returnCode.StartsWith("-") && returnCode != "-1" && returnCode != "-2")
            {
                throw new WorkflowOperationException
                (
                    MessageCodesSslCertificate.ERR_GET_SSL_CERTIFICATE_WINDOWS_FAILED.AddPar
                    (
                        string.Format("Domain:{0}", domainName),
                        string.Format("ReturnCode:{0}", getDomainSNIResponse.GetDomainSNIResult.ReturnValues.ReturnCode),
                        string.Format("ReturnValue:{0}", getDomainSNIResponse.GetDomainSNIResult.ReturnValues.ReturnValue)
                    )
                );
            }
            return getDomainSNIResponse;
        }

        private void RemoveDomainSNI(string domainName, IClientProxy<HostingWindows_DomainSNI.UtilitiesSoapChannel> domainSNI_ClientProxy)
        {
            var removeDomainSNIResponse = domainSNI_ClientProxy.Execute(domainSNI_Channel =>
            {
                using (var operationContextScope = new OperationContextScope(domainSNI_Channel))
                {
                    ServiceManager.ServerCertificateValidationCallback_OperationContext = true;

                    var adjusted_DomainName = Adjust_DomainName(domainName);

                    return domainSNI_Channel.RemoveDomainSNI(new HostingWindows_DomainSNI.RemoveDomainSNIRequest
                    {
                        AuthenticationHeader = new HostingWindows_DomainSNI.AuthenticationHeader
                        {
                            SOAPusername = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPusername"],
                            SOAPpasswd = ConfigurationManager.AppSettings["SslCertificate_HostingWindows_DomainSNI_SOAPpasswd"],
                        },
                        dominio = adjusted_DomainName
                    });
                }
            });

            // REMARKS: 
            // -1 => non c'è il certifcato
            // -2 => non c'è il binding https
            // -10 => rimosso solo il binding https
            var returnCode = removeDomainSNIResponse.RemoveDomainSNIResult.ReturnCode.Trim();
            if (returnCode.StartsWith("-") && returnCode != "-1" && returnCode != "-2" && returnCode != "-10")
            {
                throw new WorkflowOperationException
                (
                    MessageCodesSslCertificate.ERR_REMOVE_SSL_CERTIFICATE_WINDOWS_FAILED.AddPar
                    (
                        string.Format("Domain:{0}", domainName),
                        string.Format("ReturnCode:{0}", removeDomainSNIResponse.RemoveDomainSNIResult.ReturnCode),
                        string.Format("ReturnValue:{0}", removeDomainSNIResponse.RemoveDomainSNIResult.ReturnValue)
                    )
                );
            }
        }

        private Uri Build_DomainSNI_EndpointAddress_Uri(string domainName)
        {
            string ipAddress;
            if (!string.IsNullOrEmpty(this._provisioningTargetAddress))
                ipAddress = this._provisioningTargetAddress;
            else
                ipAddress = _hostingTypeRecognizer.GetHostedDomainIpAddress(domainName);
            return new Uri(string.Format("https://{0}:15100/utilities/startup.asmx", ipAddress));
        }

        #endregion
    }
}