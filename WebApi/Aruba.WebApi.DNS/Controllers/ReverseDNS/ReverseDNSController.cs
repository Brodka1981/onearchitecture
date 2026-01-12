#region Namespaces

using Aruba.Interfaces.DnsProvider.PowerDNS;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.DNS.Controllers.ReverseDNS.Validators;
using Aruba.WebApi.DNS.Extensions;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

#endregion

namespace Aruba.WebApi.DNS.Controllers.ReverseDNS
{
    public class ReverseDNSController : ApiControllerBase
    {
        #region Operations

        /// <summary>
        /// Searches the specified domain name in mysql dns db.
        /// </summary>
        /// <param name="domain">domain name</param>
        /// <returns>
        /// The domainid, if found, otherwise null. Eventual errors reported in ResultMessage field.
        /// </returns>
        public ApiResponse<string> GetMySQLDnsDomainID(string domain)
        {
            var response = new ApiResponse<string>();
            var dns = Interfaces.DnsProvider.DnsProviderFactory.CreateDnsProvider();
            var domain_id = dns.GetDomainID(domain);
            response.Success = true;
            response.Body = domain_id;
            return response;
        }

        /// <summary>
        /// Returns current Reverse DNS records for specified IP Addresses on Server DNS.
        /// </summary>
        /// <param name="ipaddresses">Semicolon-separated (;) list of IP Addresses</param>
        /// <returns>
        /// Reverse DNS records of specified IP Addresses.
        /// StatusID can has following values:
        /// Ready = 0,
        /// Updating = 1
        /// </returns>
        public ApiResponse<List<RM.ReverseDNS.ReverseDNSResult>> GetReverseDNSByIps(string ipaddresses)
        {
            return ExecuteAndCatch<List<RM.ReverseDNS.ReverseDNSResult>>(() =>
            {
                var response = new ApiResponse<List<RM.ReverseDNS.ReverseDNSResult>>();

                try
                {
                    var readModel = new DELIVERY_ReadModelInterface(UserContext);
                    var dns = Interfaces.DnsProvider.DnsProviderFactory.CreateDnsProvider();

                    new GetReverseDnsByIpsValidator(this).Validate(ipaddresses);

                    var addresses = ipaddresses.Split(';').ToList();

                    var reverseDnsQueues = readModel.GetReverseDnsQueues().ToArray();

                    var result = new List<RM.ReverseDNS.ReverseDNSResult>();
                    addresses.ForEach(ip =>
                    {
                        var address = reverseDnsQueues
                                        .Where(q => q.IPAddress == ip)
                                        .Select(r => new RM.ReverseDNS.ReverseDNSResult
                                        {
                                            IPAddress = r.IPAddress,
                                            HostNames = r.HostNames,
                                            StatusID = RM.Enums.ReverseDnsStatuses.Updating
                                        }).SingleOrDefault();

                        if (address == null)
                        {
                            var domain = dns.GetDomainNameByIPAddress(ip);
                            var hostFormats = readModel.GetReverseHostFormats(domain).Select(s => s.HostFormat).ToArray();
                            var dnsResponse = dns.GetReverseDns(ip, hostFormats);
                            address = new RM.ReverseDNS.ReverseDNSResult
                            {
                                IPAddress = dnsResponse.IPAddress,
                                HostNames = dnsResponse.IsDefault ?
                                    new string[] { } : dnsResponse.HostNames,
                                StatusID = RM.Enums.ReverseDnsStatuses.Ready
                            };
                        }
                        result.Add(address);
                    });

                    response.Success = true;
                    response.Body = result;

                    return response;
                }
                //catch (AmbiguousResponseException arex)
                //{
                //    throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_AMBIGUOUS_RESPONSE, arex);
                //}
                catch (DnsServerConnectionException dscex)
                {
                    throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_UNABLE_TO_CONNECT, dscex);
                }
                catch (MissingDomainException mdex)
                {
                    throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_MISSING_DOMAIN, mdex);
                }
                catch (GenericDnsServerException gdsex)
                {
                    throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_GENERIC_ERROR, gdsex);
                }
            });
        }

        /// <summary>
        /// Sets specified Reverse DNS record on Server DNS.
        /// </summary>
        /// <param name="value">
        /// IPAddress: the IP Address for wich has request the Reverse DNS;
        /// HostNames: list of hosts to be associated.
        /// </param>
        /// <returns></returns>
        public ApiResponse PostSetReverseDNS([FromBody] DTO.ReverseDNS.SetReverseDNS value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.ReverseDNS.SetReverseDNSInternal setReverseDNSInternal = new DTO.ReverseDNS.SetReverseDNSInternal(value);

                ExecuteWorkflow<DTO.ReverseDNS.SetReverseDNSInternal, bool>(setReverseDNSInternal, new PostSetReverseDnsValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        /// <summary>
        /// Reset specified IP Addresses Reverse DNS records to its defaults.
        /// </summary>
        /// <param name="value">List of IP Addresses to resets</param>
        /// <returns></returns>
        public ApiResponse PostReset([FromBody] DTO.ReverseDNS.Reset value)
        {
            return ExecuteAndCatch(() =>
            {
                DTO.ReverseDNS.ResetInternal resetInternal = new DTO.ReverseDNS.ResetInternal(value);

                ExecuteWorkflow<DTO.ReverseDNS.ResetInternal, bool>(resetInternal, new PostResetValidator(this))
                    .ThrowExceptionIfFailed();
            });
        }

        #endregion

        #region ExecuteAndCatch

        private ApiResponse ExecuteAndCatch(Action action, Action onError = null)
        {
            var result = new ApiResponse();

            try
            {
                action.Invoke();
                result.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(ex.MessageCode);
                result.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(MessageCodesReverseDns.ERR_REVERSE_DNS_GENERIC_ERROR);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        private ApiResponse<TOut> ExecuteAndCatch<TOut>(Func<ApiResponse<TOut>> function, Action onError = null)
        {
            var result = new ApiResponse<TOut>();

            try
            {
                var response = function.Invoke();

                result = new ApiResponse<TOut>(response);

                if (response.Success && response.Body != null)
                {
                    result.Body = response.Body;
                }
            }
            catch (WorkflowOperationException ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(ex.MessageCode);
                result.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(MessageCodesReverseDns.ERR_REVERSE_DNS_GENERIC_ERROR);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        private void ExecuteAndIgnoreException(Action action)
        {
            try { action.Invoke(); }
            catch { }
        }

        #endregion
    }
}