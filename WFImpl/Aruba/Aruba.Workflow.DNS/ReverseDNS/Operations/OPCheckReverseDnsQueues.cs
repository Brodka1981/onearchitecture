#region Namespaces

using Aruba.Interfaces.DnsProvider;
using Aruba.Interfaces.DnsProvider.Entities;
using Aruba.Interfaces.DnsProvider.Enums;
using Aruba.Interfaces.DnsProvider.PowerDNS;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

#endregion

namespace Aruba.Workflow.DNS
{
    public class OPCheckReverseDnsQueues : OperationBase<DTO.ReverseDNS.CheckReverseQueuesInternal, bool, NullWorkflowOperationValidator<DTO.ReverseDNS.CheckReverseQueuesInternal>>
    {
        private static readonly int LockZoneInMin = ConfigurationManager.AppSettings["DNS.ModificationZoneLockInMin"].ToInt(10);
        private readonly string ApplicationId = "OneArchitecture.DnsQueues";

        #region Constructor

        public OPCheckReverseDnsQueues(DTO.ReverseDNS.CheckReverseQueuesInternal parameter) : base(parameter) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
        }

        #endregion

        #region Run method

        public override void Run()
        {
            var exceptions = new List<Exception>();

            var model = new DELIVERY_ModelInterface(UserContext);
            var readModel = new DELIVERY_ReadModelInterface(UserContext);

            var dns = DnsProviderFactory.CreateDnsProvider(this.ClientIP, ApplicationId);
            string currentZone = null;
            var reverseDnsQueues = readModel.GetReverseDnsQueues().ToList();

            reverseDnsQueues.ForEach(q =>
            {
                currentZone = null;
                try
                {
                    try
                    {
                        var domain = dns.GetDomainNameByIPAddress(q.IPAddress);
                        var hostFormats = readModel.GetReverseHostFormats(domain).Select(s => s.HostFormat).ToArray();
                        //The Record has to be insert on PowerDNS MySQL db
                        if (q.ToInsert)
                        {
                            currentZone = dns.GetZoneByIPAddress(q.IPAddress);
                            bool isLockSet = model.SetReverseDNSZoneLock(currentZone, q.IPAddress, LockZoneInMin);
                            if (!isLockSet)
                            {
                                currentZone = null;
                                return;
                            }
                            if (q.HostNames != null && q.HostNames.Any())
                                dns.SetReverseDns(new ReverseDnsRecord(q.IPAddress, q.HostNames));
                            else
                                dns.ResetReverseDns(q.IPAddress, hostFormats);

                            //Mark reverse dns queue as inserted
                            model.SetInsertedReverseDns(q.IPAddress);
                            model.DeleteReverseDNSZoneLock(currentZone);
                        }
                        else
                        {
                            var hostName = q.HostNames;
                            //If reset operation must check with default host names
                            if (!hostName.Any())
                                hostName = dns.GetDefaultReverseDns(q.IPAddress, hostFormats);

                            var record = new ReverseDnsRecord(q.IPAddress, hostName);
                            var status = dns.CheckReverseDns(record);

                            if (status == RecordStatuses.Ready || status == RecordStatuses.NotEqual)
                            {
                                model.DeleteReverseDnsQueueByIp(q.IPAddress);
                                if (status == RecordStatuses.NotEqual)
                                    throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_NOT_EQUALS_TO_SET);
                            }


                        }
                    }
                    catch (SetReverseDnsRetryException rex)
                    {
                        throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_RETRY_SET, rex);
                    }
                    catch (MissingDomainException mdex)
                    {
                        throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_MISSING_DOMAIN, mdex);
                    }
                    catch (DnsServerConnectionException)
                    {
                        throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_UNABLE_TO_CONNECT);
                    }
                    catch (GenericDnsServerException gdsex)
                    {
                        throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_GENERIC_ERROR, gdsex);
                    }
                    catch (WorkflowOperationException woe)
                    {
                        throw woe;
                    }
                }
                catch (Exception ex)
                {
                    exceptions.Add(
                        new Exception(string.Format("Error during check Reverse Dns for IP \'{0}\' [{1}].",
                                q.IPAddress,
                                string.Join(",", q.HostNames.Select(h => "\'" + h + "\'"))),
                        ex)
                    );
                }
            });


            if (exceptions.Any())
                throw new WorkflowOperationException(MessageCodesReverseDns.ERR_REVERSE_DNS_CHECKING_QUEUE, new AggregateException(exceptions).ToString());

            Result = true;
        }

        #endregion
    }
}