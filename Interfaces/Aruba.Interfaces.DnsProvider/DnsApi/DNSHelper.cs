using Aruba.MessageBrokerSystem.Entities;
using System.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.DnsProvider
{
    public class DnsHelper
    {
        private static readonly int maxPoolingAttempts = ConfigurationManager.AppSettings["DNS.ProviderApi.MaxPoolingAttempts"].ToInt(30);
        private static readonly int poolingInterval = ConfigurationManager.AppSettings["DNS.ProviderApi.PoolingIntervalInMilisec"].ToInt(1000);

        private string clientIp;
        private string applicationId;
        public DnsHelper(string clientIp, string applicationId)
        {
            this.clientIp = clientIp;
            this.applicationId = applicationId;
        }

        public void CheckDomainExistenceForIPAddress(string domainName)
        {
            ApiClient dnsApiClient = new ApiClient(this.clientIp, this.applicationId);
            GetZoneRequest getZoneRequest = new GetZoneRequest
            {
                ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName)
            };
            var getZoneApiResult = dnsApiClient.GetZone(getZoneRequest);
            getZoneApiResult.EnsureSuccess();
        }

        public ReadModel.ReverseDNSDetails GetReversDnsHosts(string domainName, string rrSetName, string ipAddress)
        {
            ApiClient dnsApiClient = new ApiClient(this.clientIp, this.applicationId);
            GetZoneRequest getZoneRequest = new GetZoneRequest
            {
                ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName),
                RRSetType = DnsUtils.ConvertRRSetTypeToName(RRType.Ptr),
                RRSetName = rrSetName
            };
            var getZoneApiResult = dnsApiClient.GetZone(getZoneRequest);
            getZoneApiResult.EnsureSuccess();

            var hosts = getZoneApiResult.ResultData.RRSets?.SelectMany(s => s.Records?.Select(s1 => s1.Content)).ToArray();
            ReadModel.ReverseDNSDetails reverseDns = new ReadModel.ReverseDNSDetails()
            {
                IPAddress = ipAddress,
                HostNames = getZoneApiResult.ResultData.RRSets?.SelectMany(s => s.Records?.Select(s1 => s1.Content)).ToArray(),
                HasToBeUpdate = CheckUpdateStatus(getZoneApiResult.ResultData.Status)
            };

            return reverseDns;
        }

        public void SetReverseDns(string domainName, string rrSetName, string[] hostNames)
        {
            ApiClient dnsApiClient = new ApiClient(this.clientIp, this.applicationId);
            GetZoneExtendedRequest getZoneExtendedRequest = new GetZoneExtendedRequest
            {
                ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName)
            };
            var getZoneExtendedResult = dnsApiClient.GetZoneExtended(getZoneExtendedRequest);
            getZoneExtendedResult.EnsureSuccess();

            var rrSets = getZoneExtendedResult.ResultData.ZoneValue.RRSets;
            rrSets.RemoveAll(r => DnsUtils.IsRRSetTypePtr(r.Type) && r.Name == DnsUtils.ConvertDomainNameToZoneId(rrSetName));
            rrSets.Add(new RRSet
            {
                Name = DnsUtils.ConvertDomainNameToZoneId(rrSetName),
                Type = DnsUtils.ConvertRRSetTypeToName(RRType.Ptr),
                Ttl = 3600,
                Records = DnsUtils.CreateRecords(hostNames)
            });

            PutZoneRecordsRequest putZoneRecordsRequest = new PutZoneRecordsRequest
            {
                ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName),
                RRSets = rrSets.ToArray()
            };
            var putZoneRecordsResult = dnsApiClient.PutZoneRecords(putZoneRecordsRequest);
            putZoneRecordsResult.EnsureSuccess();

            PoolingOperations(putZoneRecordsResult.OperationId);
        }

        public void InsertHost(string domainName, string verificationLabel)
        {
            ApiClient dnsApiClient = new ApiClient(this.clientIp, this.applicationId);
            PostRRSetRequest postRRSetRequest = new PostRRSetRequest
            {
                ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName),
                Name = DnsUtils.ConvertDomainNameToZoneId(domainName),
                Type = DnsUtils.ConvertRRSetTypeToName(RRType.Txt),
                Ttl = 3600,
                Records = DnsUtils.CreateRecords(verificationLabel)
            };

            var postRRSetResult = dnsApiClient.PostRRSet(postRRSetRequest);
            postRRSetResult.EnsureSuccess();
        }

        public void BackupHost(int domainId, string domainName, int serviceArticleId)
        {
            ApiClient dnsApiClient = new ApiClient(this.clientIp, this.applicationId);
            GetZoneRequest getZoneRequest = new GetZoneRequest
            {
                ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName)
            };
            var getZoneApiResult = dnsApiClient.GetZone(getZoneRequest);
            getZoneApiResult.EnsureSuccess();
            if (DnsUtils.IsZoneTypeH(getZoneApiResult.ResultData.TypeZone))
            {
                PostZoneConversionRequest postZoneConversionRequest = new PostZoneConversionRequest
                {
                    ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName)
                };
                var postZoneConversionApiResult = dnsApiClient.PostZoneConversion(postZoneConversionRequest);
                postZoneConversionApiResult.EnsureSuccess();
            }
            PostBackupRequest postBackupRequest = new PostBackupRequest
            {
                ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName),
                DomainId = domainId,
                ArticleId = serviceArticleId
            };
            var postBackupResult = dnsApiClient.PostBackup(postBackupRequest);
            postBackupResult.EnsureSuccess();
        }


        public bool SetVerificationRecord(string domainName, string verificationLabel, out string errorMessage)
        {
            string templateName = "ZONE_MS365";
            string expToReplace = "\"MS=ms";

            try
            {
                errorMessage = null;
                ApiClient dnsApiClient = new ApiClient(this.clientIp, this.applicationId);
                GetZonesRequest getZonesRequest = new GetZonesRequest
                {
                    ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName)
                };
                var getZonesApiResult = dnsApiClient.GetZones(getZonesRequest);
                getZonesApiResult.EnsureSuccess(allowNotFoundResult:true);
                if (getZonesApiResult.ResultData.FirstOrDefault() == null)
                {
                    PostProvisionRequest postProvisionRequest = new PostProvisionRequest
                    {
                        ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName),
                        TemplateName = templateName,
                        TemplateParameters = new Dictionary<string, string>() { { "domainName-hyphens", DnsUtils.ReplaceDotByHyphensInDomainName(domainName) } }
                    };

                    var postProvisionResult = dnsApiClient.PostProvision(postProvisionRequest);
                    postProvisionResult.EnsureSuccess();
                }

                GetZoneExtendedRequest getZoneExtendedRequest = new GetZoneExtendedRequest
                {
                    ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName)
                };
                var getZoneExtendedResult = dnsApiClient.GetZoneExtended(getZoneExtendedRequest);
                getZoneExtendedResult.EnsureSuccess();

                var rrSets = getZoneExtendedResult.ResultData.ZoneValue.RRSets;
                List<RRSet> rrSetToModify = rrSets.FindAll(rrSet => DnsUtils.IsRRSetTypeTxt(rrSet.Type)
                                                        && rrSet.Records.Any(record => record.Content.StartsWith(expToReplace, StringComparison.CurrentCultureIgnoreCase)));

                if (rrSetToModify.Count > 0) //has records to update
                {
                    foreach (var rrSet in rrSetToModify)
                    {
                        rrSets.Remove(rrSet);
                        var newRecordList = rrSet.Records.Where(record => !record.Content.StartsWith(expToReplace, StringComparison.CurrentCultureIgnoreCase)).ToList();
                        newRecordList.Add(new Record { Content = verificationLabel });
                        rrSet.Records = newRecordList.ToArray();
                        rrSets.Add(rrSet);
                    }
                }
                else
                {
                    rrSets.Add(new RRSet
                    {
                        Name = DnsUtils.ConvertDomainNameToZoneId(domainName),
                        Type = DnsUtils.ConvertRRSetTypeToName(RRType.Txt),
                        Ttl = 3600,
                        Records = DnsUtils.CreateRecords(verificationLabel)
                    });
                }

                PutZoneRecordsRequest putZoneRecordsRequest = new PutZoneRecordsRequest
                {
                    ZoneId = DnsUtils.ConvertDomainNameToZoneId(domainName),
                    RRSets = rrSets.ToArray()
                };

                var putZoneRecordsResult = dnsApiClient.PutZoneRecords(putZoneRecordsRequest);
                putZoneRecordsResult.EnsureSuccess();

                PoolingOperations(putZoneRecordsResult.OperationId);

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        private void PoolingOperations(string operationId)
        {
            if (string.IsNullOrWhiteSpace(operationId))
                return;

            ApiClient dnsApiClient = new ApiClient(this.clientIp, this.applicationId);
            ApiResult<GetOperationResult> getOperationResult;
            int attempts = 0;
            do
            {
                GetOperationRequest getOperationRequest = new GetOperationRequest
                {
                    OperationId = operationId
                };
                getOperationResult = dnsApiClient.GetOperation(getOperationRequest);
                if (getOperationResult.ResultData.IsSuccess)
                    return;
                Thread.Sleep(poolingInterval);
                attempts++;
            } while (attempts < maxPoolingAttempts);

            throw new WorkflowOperationException(
                    MessageCodesDns.ERR_DNSPROVIDERAPI_POOLING_OPERATION_ERROR.AddPar(getOperationResult.ApiEndpointUrl,
                    maxPoolingAttempts,
                    getOperationResult.ResultData?.Status,
                    getOperationResult.ResponseContent ?? "(unknown)"));

        }

        private bool CheckUpdateStatus(string domainStatus)
        {
            if (string.IsNullOrWhiteSpace(domainStatus))
                return false;

            var domainStatusNormalized = domainStatus.ToUpper();
            if (domainStatusNormalized == "M" || domainStatusNormalized == "R")
                return true;

            return false;
        }
    }
}