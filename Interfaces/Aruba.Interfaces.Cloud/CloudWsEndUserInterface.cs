using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.WsEndUser.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CloudWsEndUser;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using ReadModels = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Cloud
{
    public class CloudWsEndUserInterface
    {

        /// <summary>
        /// used to retrieve customer authentication token
        /// </summary>
        private readonly ServiceReferences.WsAdminService.WsAdminClient wsAdminClient = null;

        private readonly int? customerUserId = null;
        private readonly string customerUsername = null;
        private readonly string wsAdminConfigSection = null;
        private readonly bool validateAdminToken = false;
        private readonly bool validateCustomerToken = false;
        private readonly string clientIpAddress = null;

        private ServiceReferences.CloudWsEndUser.WsEndUserClient wsEndUserClient = null;


        public CloudWsEndUserInterface(ServiceReferences.WsAdminService.WsAdminClient wsAdminClient = null, ServiceReferences.CloudWsEndUser.WsEndUserClient wsEndUserClient = null, int? customerUserId = null, string customerUsername = null, bool validateCustomerToken = false, string wsAdminConfigSection = null, bool validateAdminToken = false, string ipAddress = null) {

            this.wsAdminClient = wsAdminClient;
            this.wsEndUserClient = wsEndUserClient;
            this.customerUserId = customerUserId;
            this.customerUsername = customerUsername;
            this.wsAdminConfigSection = wsAdminConfigSection;
            this.validateAdminToken = validateAdminToken;
            this.validateCustomerToken = validateCustomerToken;
            this.clientIpAddress = ipAddress;
        }

        public static string GetCloudJobTypeOperationName(CloudJobType jobType)
        {
            return Enum.GetName(typeof(CloudJobType), jobType);
        }

        private ServiceReferences.CloudWsEndUser.WsEndUserClient GetServiceInstance() {

            if (wsEndUserClient == null || validateAdminToken || validateCustomerToken)
            {
                wsEndUserClient = new ServiceManager().GetWsEndUserServiceByWsAdmin(wsAdminClient, customerUserId??0, customerUsername, wsEndUserClient?.ClientCredentials.UserName.Password, wsAdminConfigSection, wsAdminClient?.ClientCredentials.UserName.Password, validateAdminToken, clientIpAddress);
            }

            return wsEndUserClient;
        }

        /// <summary>
        /// Returns a list of Cloud OpenStack servers for a given language
        /// </summary>
        /// <param name="languageId"></param>
        /// <param name="flavorId"></param>
        /// <returns></returns>
        public List<ReadModels.CloudOpenStackInfo> GetOpenStackInfo(int languageId, int? flavorId = null, bool? isAvailable = null)
        {

            var wsEndUserClient = GetServiceInstance();

            var result = new List<ReadModels.CloudOpenStackInfo>();

            var requestResult = wsEndUserClient.GetOpenStackFlavors(new ServiceReferences.CloudWsEndUser.GetOpenStackFlavorsRequest {
                FlavorID = flavorId,
                IsAvailable = isAvailable
            });

            if (requestResult.Success)
            {
                var wsaResult = requestResult.Value;
                if (wsaResult.Length > 0)
                {
                    foreach (var flavor in wsaResult)
                    {
                        result.Add(new ReadModels.CloudOpenStackInfo
                        {
                            ID = flavor.ID,
                            IdentificationCode = flavor.IdentificationCode,
                            Description = flavor.Descriptions.FirstOrDefault(d => d.LanguageID == languageId)?.Description,
                            IsAvailable = flavor.IsAvailable
                        });
                    }
                }

                return result;
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_GET_OPENSTACK_FLAVOR.AddPar(languageId, flavorId, requestResult.ResultMessage));
        }

        public List<ReadModels.CloudHypervisorTemplate> GetHypervisorTemplates(HypervisorTypes hypervisorType, string[] templatesTags = null)
        {

            var wsEndUserClient = GetServiceInstance();

            var result = new List<ReadModels.CloudHypervisorTemplate>();

            var requestResult = wsEndUserClient.GetHypervisorTemplates(new ServiceReferences.CloudWsEndUser.GetHypervisorTemplatesRequest {
                Tags = templatesTags,
                VMMServerTypeID = (int)hypervisorType
            });

            if (requestResult.Success)
            {
                var wsaResult = requestResult.Value;
                if (wsaResult.Items.Length > 0)
                {
                    foreach (var template in wsaResult.Items)
                    {
                        result.Add(new ReadModels.CloudHypervisorTemplate
                        {
                            ID = template.TemplateID,
                            IdentificationCode = template.IdentificationCode,
                            Description = template.Description,
                            OSFamily = template.OSFamily.ToString(),
                            TemplateName = template.TemplateName,
                            TemplateType = template.TemplateType.ToString(),
                        });
                    }
                }

                return result;
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_GET_HYPERVISOR_TEMPLATES.AddPar(string.Join(",", templatesTags ?? new[] { "[NULL]" }), hypervisorType.ToString(), requestResult.ResultMessage));
        }

        public List<ReadModels.CloudHypervisorTemplate> GetHypervisorDetails(HypervisorTypes hypervisorType)
        {

            var wsEndUserClient = GetServiceInstance();

            var result = new List<ReadModels.CloudHypervisorTemplate>();

            var requestResult = wsEndUserClient.GetHypervisorDetails(hypervisorType);

            if (requestResult.Success)
            {
                var wsaResult = requestResult.Value;
                if (wsaResult.Templates.Length > 0)
                {
                    foreach (var template in wsaResult.Templates)
                    {
                        result.Add(new ReadModels.CloudHypervisorTemplate
                        {
                            ID = template.Id,
                            IdentificationCode = template.IdentificationCode,
                            Description = template.Description,
                            OSFamily = template.OSFamily.ToString(),
                            TemplateName = template.Name,
                            TemplateType = template.TemplateType.ToString(),
                        });
                    }
                }

                return result;
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_GET_HYPERVISOR_DETAILS.AddPar(hypervisorType.ToString(), requestResult.ResultMessage));
        }

        /// <summary>
        /// Creates OpenStack Server. It is possible to choose if create server with random ip address or a purchased one.
        /// </summary>
        /// <param name="openstackFlavorId"></param>
        /// <param name="serverName"></param>
        /// <param name="adminPwd"></param>
        /// <param name="osTemplateId"></param>
        /// <returns></returns>
        /// <remarks>OpenStack servers always have virtual disks, ram and cpu features already configured based on their flavorid</remarks>
        public ReadModels.CloudOpenStackNewServer CreateOpenStackServer(int openstackFlavorId, string serverName, string adminPwd, int osTemplateId, bool randomIp = true, int? ipAddressResourceId = null)
        {
            var wsEndUserClient = GetServiceInstance();

            ReadModels.CloudOpenStackNewServer result = null;

            var networkAdapterConfiguration = new NetworkAdapterConfiguration[] { 
                new NetworkAdapterConfiguration()
            };
            if (randomIp)
            {
                networkAdapterConfiguration[0].RandomPublicIP = true;
            }
            else {
                if (!ipAddressResourceId.HasValue) {
                    throw new ArgumentException("WsEndUser.CreateOpenStackServer failed because ipAddressResourceId argument is null.");
                }
                networkAdapterConfiguration[0].PublicIpAddresses = new PublicIpAddressDetails[] {
                        new PublicIpAddressDetails{
                            PrimaryIPAddress = true,
                            PublicIpAddressResourceId = ipAddressResourceId.Value
                        }
                };
            }

            var requestResult = wsEndUserClient.SetEnqueueServerCreationEx(new NewServer {
                Name = serverName,
                VMMServerTypeId = 7,
                AdministratorPassword = adminPwd,
                OpenStackFlavorID = openstackFlavorId,
                OSTemplateId = osTemplateId,
                ConfigureIPv6 = false,
                VirtualMachinePricingTypeID = 2,
                NetworkAdaptersConfiguration = networkAdapterConfiguration,
                VirtualDisks = new VirtualDiskDetails[] { },
            }, null);

            if (requestResult.Success)
            {
                var wsaResult = requestResult.Value;
                if (wsaResult != null && wsaResult.Server != null) {

                    result = new ReadModels.CloudOpenStackNewServer {

                        JobId = wsaResult.JobId,
                        DataCenterID = wsaResult.DataCenterID,
                        ServerId = wsaResult.Server.ServerId,
                        Name = wsaResult.Server.Name,
                        UniqueName = wsaResult.Server.UniqueName,
                        ServerStatus = (CloudServerStatus)Enum.Parse(typeof(CloudServerStatus), wsaResult.Server.ServerStatus.ToString()),
                        IPAddress = GetFirstIpAddress(wsaResult.Server), 
                        FlavorId = wsaResult.Server.OpenStackFlavor.ID,
                        FlavorIdentificationCode = wsaResult.Server.OpenStackFlavor.IdentificationCode,
                        UserId = wsaResult.Server.UserId,
                        CreationDate = wsaResult.Server.CreationDate
                    };
                }

                return result;
            }

            if (requestResult.ResultCode == 16) { //DuplicatedVirtualMachineNameException,
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_CREATE_SERVER_DUPLICATEVM.AddPar(openstackFlavorId, serverName, requestResult.ResultMessage));
            }
            
            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_CREATE_SERVER.AddPar(openstackFlavorId, serverName, requestResult.ResultMessage));
        }

        /// <summary>
        /// Returns an openstack server from cloud    ===> throws an invalidopexc if server returned is not an openstack
        /// </summary>
        /// <param name="serverId"></param>
        /// <returns></returns>
        public ReadModels.CloudOpenStackServerDetails GetOpenStackServerDetails(int serverId)
        {
            var wsEndUserClient = GetServiceInstance();

            ReadModels.CloudOpenStackServerDetails result = null;

            var requestResult = wsEndUserClient.GetServerDetails(serverId);

            try {
                if (requestResult.Success) {

                    var wsaResult = requestResult.Value;
                    if (wsaResult.HypervisorServerType != HypervisorServerTypes.OpenStack) {
                        throw new InvalidOperationException($"HypervisorServerType retrieved from Cloud is not an OpenStack server. HypervisorServerTypes returned: {wsaResult.HypervisorServerType}");
                    }

                    result = new ReadModels.CloudOpenStackServerDetails {
                        DataCenterID = wsaResult.DatacenterId,
                        ServerId = wsaResult.ServerId,
                        Name = wsaResult.Name,
                        UniqueName = wsaResult.UniqueName,
                        ServerStatus = (CloudServerStatus)Enum.Parse(typeof(CloudServerStatus), wsaResult.ServerStatus.ToString()),
                        IPAddress = GetFirstIpAddress(wsaResult),
                        FlavorId = wsaResult.OpenStackFlavor.ID,
                        FlavorIdentificationCode = wsaResult.OpenStackFlavor.IdentificationCode,
                        UserId = wsaResult.UserId,
                        CreationDate = wsaResult.CreationDate
                    };

                    foreach(var job in wsaResult.ActiveJobs) {
                        result.ActiveJobs = new List<CloudOpenStackJob> {
                            new CloudOpenStackJob {
                                JobId = job.JobId,
                                JobType = (CloudJobType) Enum.Parse(typeof(CloudJobType), job.OperationName)
                            }
                        };
                    }

                    return result;
                }
            }
            catch (Exception ex) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_GET_SERVER_DETAILS__EXCEPTION.AddPar(serverId, ex.Message), ex);
            }

            if (requestResult.ResultCode == 15 && requestResult.ResultMessage.ToLower().Contains($"Could not find Server Id {serverId}".ToLower())) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_GET_SERVER_DETAILS__VM_ALREADY_CANCELLED.AddPar(serverId, requestResult.ResultMessage));
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_GET_SERVER_DETAILS.AddPar(serverId, requestResult.ResultMessage));
        }


        //UpdateServer
        public bool UpdateOpenStackServerFlavor(int serverId, int flavorId)
        {

            var wsEndUserClient = GetServiceInstance();

            var requestResult = wsEndUserClient.SetEnqueueServerUpdate(new ServerUpdate { 
                ServerId = serverId,
                OpenStackFlavorID = flavorId,
                RestartAfterExecuted = false,
            });

            if (requestResult.Success) {
                return true;
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_DELETE_SERVER.AddPar(serverId, requestResult.ResultMessage));
        }

        //DeleteServer
        public bool DeleteServer(int serverId)
        {

            var wsEndUserClient = GetServiceInstance();

            var requestResult = wsEndUserClient.SetEnqueueServerDeletion(serverId, true, true, null, null);

            if (requestResult.Success)
            {
                return true;
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_DELETE_SERVER.AddPar(serverId, requestResult.ResultMessage));
        }

        //StartServer
        public bool StartServer(int serverId)
        {

            var wsEndUserClient = GetServiceInstance();

            var requestResult = wsEndUserClient.SetEnqueueServerStart(serverId);

            if (requestResult.Success)
            {
                return true;
            }

            if(requestResult.ResultCode == 15) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_START_SERVER_ALREADY_RUNNING.AddPar(serverId, requestResult.ResultMessage));
            }

            if (requestResult.ResultCode == 17) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_START_SERVER_ALREADY_ENQUEUED.AddPar(serverId, requestResult.ResultMessage));
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_START_SERVER.AddPar(serverId, requestResult.ResultMessage));
        }

        //StopServer     --> shutdown
        public bool StopServer(int serverId)
        {

            var wsEndUserClient = GetServiceInstance();

            var requestResult = wsEndUserClient.SetEnqueueServerStop(serverId);

            if (requestResult.Success)
            {
                return true;
            }

            if (requestResult.ResultCode == 15) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_STOP_SERVER_ALREADY_STOPPED.AddPar(serverId, requestResult.ResultMessage));
            }

            if (requestResult.ResultCode == 17) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_STOP_SERVER_ALREADY_ENQUEUED.AddPar(serverId, requestResult.ResultMessage));
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_STOP_SERVER.AddPar(serverId, requestResult.ResultMessage));
        }

        //PowerOffServer --> forces to halt the server
        public bool PowerOffServer(int serverId)
        {

            var wsEndUserClient = GetServiceInstance();

            var requestResult = wsEndUserClient.SetEnqueueServerPowerOff(serverId);

            if (requestResult.Success)
            {
                return true;
            }

            if (requestResult.ResultCode == 15) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_POWEROFF_SERVER_ALREADY_STOPPED.AddPar(serverId, requestResult.ResultMessage));
            }

            if (requestResult.ResultCode == 17) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_POWEROFF_SERVER_ALREADY_ENQUEUED.AddPar(serverId, requestResult.ResultMessage));
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_POWEROFF_SERVER.AddPar(serverId, requestResult.ResultMessage));
        }

        //RenameServer
        //CloudWsEndUserInterface.RenameServer - To be tested
        //public bool RenameServer(int serverId, string serverName)
        //{

        //    var wsEndUserClient = GetServiceInstance();

        //    var requestResult = wsEndUserClient.SetRenameServer(serverId, serverName);

        //    if (requestResult.Success)
        //    {
        //        return true;
        //    }

        //    throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_RENAME_SERVER.AddPar(serverId, serverName, requestResult.ResultMessage));
        //}


        /// <summary>
        /// Returns traffic info to/from the server
        /// </summary>
        /// <param name="serverId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public Tuple<string, List<NetMetric>> GetServerNetMetrics(int serverId, DateTime? startDate, DateTime? endDate)
        {
            var wsEndUserClient = GetServiceInstance();

            Tuple<string, List<NetMetric>> result = null;

            startDate = startDate ?? DateTime.Now.AddDays(-31);//DateTime.MinValue;
            endDate = endDate ?? DateTime.Now;//DateTime.MaxValue;

            var requestResult = wsEndUserClient.GetVMMetrics(new GetVMMetricsRequest[] {
                new GetVMMetricsRequest {
                    VmID = serverId,
                    Net = new ResourceRequest {
                      StartDate = startDate.Value,
                      EndDate = endDate.Value
                    }
                }
            });

            if (requestResult.Success)
            {
                var wsaResult = requestResult.Value;
                if (wsaResult.Length > 0) {

                    var netMetricsResult = wsaResult.FirstOrDefault();

                    result = new Tuple<string, List<NetMetric>>(netMetricsResult.VMUniqueName, new List<NetMetric>());
                    foreach (var netMetric in netMetricsResult?.NetMetrics) {

                        if(netMetric.NetKbpsIn != null && netMetric.NetKbpsOut != null) { //cleaned of non-existent measurements
                            result.Item2.Add(netMetric);
                        }
                    }
                }

                return result;
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_GET_SERVER_NETMETRICS.AddPar(serverId, nv(startDate), nv(endDate), requestResult.ResultMessage));
        }


        /// <summary>
        /// Returns a request ID from Cloud linked to a job that Cloud have to execute in order to create an url to allow the user access by remote desktop to the server from web browser
        /// </summary>
        /// <param name="cloudVirtualMachineId"></param>
        /// <returns></returns>
        public int? RequestRemoteAccessUrl(int cloudVirtualMachineId)
        {
            var wsEndUserClient = GetServiceInstance();

            var requestResult = wsEndUserClient.GetRemoteAccessUrlEx(new GetRemoteAccessUrlRequest {
                VirtualMachineId = cloudVirtualMachineId
            });

            if (requestResult.Success) {

                var wsaResult = requestResult.Value;
                if(wsaResult.AsyncRequestID == null) throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_REQUEST_REMOTE_ACCESS_URL.AddPar(cloudVirtualMachineId, "AsyncRequestId is null")); 
                return wsaResult.AsyncRequestID;
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_REQUEST_REMOTE_ACCESS_URL.AddPar(cloudVirtualMachineId, requestResult.ResultMessage));
        }


        /// <summary>
        /// Returns an url, after a specific url creation job request has been executed, to allow the user access by remote desktop to the server from web browser
        /// </summary>
        /// <param name="requestId"></param>
        /// <returns></returns>
        public CloudOpenStackRemoteUrlAsyncInfo GetRemoteAccessUrlAsyncResponse(int requestId)
        {
            var wsEndUserClient = GetServiceInstance();

            var requestResult = wsEndUserClient.GetRemoteAccessUrlAsyncResponse(requestId);

            if (requestResult.Success) {

                var wsaResult = requestResult.Value;

                return new CloudOpenStackRemoteUrlAsyncInfo {
                    JobCompleted = wsaResult.Completed,
                    Uri = wsaResult.Result?.Uri
                };
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_GET_REMOTE_ACCESS_URL.AddPar(requestId, requestResult.ResultMessage));
        }

        /// <summary>
        /// Returns currently executing jobs for a given cloud user
        /// </summary>
        /// <returns></returns>
        public List<Job> GetCurrentJobs()
        {
            var wsEndUserClient = GetServiceInstance();

            var requestResult = wsEndUserClient.GetJobs();

            if (requestResult.Success) {
                return requestResult.Value.ToList();
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_GET_CURRENT_JOBS.AddPar(wsEndUserClient.ClientCredentials.UserName, requestResult.ResultMessage));
        }

        /// <summary>
        /// Returns logs of jobs execution. If "from" and "to" are null the api returns the last 24h logs at least getLast24HoursLogs flag is set to false.
        /// </summary>
        /// <param name="serverId">Allows to get logs for a given server, otherwise if null get returned all logs for a given user</param>
        /// <param name="from">if null it is set 24h before current execution datetime (see also getLast24HoursLogs param)</param>
        /// <param name="to">if null it is set to the current execution datetime</param>
        /// <param name="getLast24HoursLogs">if true and from date is null get returned the last 24 hours logs, otherwise all logs from server creation or "from" param value get returned</param>
        /// <returns></returns>
        public List<Log> GetLogs(int? serverId, DateTime? from = null, DateTime? to = null, bool getLast24HoursLogs = true)
        {
            var wsEndUserClient = GetServiceInstance();

            if (getLast24HoursLogs) {
                from = from ?? DateTime.Now.AddDays(-1);
                to = to ?? DateTime.Now;
            }

            var requestResult = wsEndUserClient.GetLogs(serverId, from, to);

            if (requestResult.Success) {
                return requestResult.Value.ToList();
            }

            throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_CLOUD_GET_LOGS.AddPar(wsEndUserClient.ClientCredentials.UserName, nv(serverId), nv(from), nv(to), requestResult.ResultMessage));
        }

        #region utils
        private string nv(object data) => data?.ToString() ?? "NULL";
        private string nv(DateTime? data) => data?.ToString("yyy-MM-dd HH:mm:ss") ?? "NULL";
        private string GetFirstIpAddress(ServerDetails sd) => sd.NetworkAdapters.Where(na => na.IPAddresses != null && na.IPAddresses.Length > 0).FirstOrDefault()?.IPAddresses.FirstOrDefault()?.Value;

        #endregion utils
    }
}
