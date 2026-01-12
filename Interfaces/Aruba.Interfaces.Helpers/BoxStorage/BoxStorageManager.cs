using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using InternalModels = Aruba.Interfaces.Helpers.BoxStorage.Models.InternalModels;
using Aruba.ServiceReferences;
using System.Threading;

namespace Aruba.Interfaces.Helpers.BoxStorage
{
    public class BoxStorageManager
    {
        private string _serviceName;
        private string _baseAddress;
        private string _securityToken;
        private string _strDatasetReplace;
        private int _timeoutSec;

        #region ctor

        /// <summary>
        /// Setup the orchestrator service for Box Storage (Underlying service: TrueNas)
        /// </summary>
        /// <param name="endpoint">The url</param>
        /// <param name="securityToken">The token provided by BoxStorage team</param>
        /// <param name="serviceName">it's the _utente variable in the swagger interface</param>
        public BoxStorageManager(string endpoint, string securityToken, string serviceName, int timeoutSec = 60)
        {
            _serviceName = serviceName.ToUpper();
            _baseAddress = endpoint;
            _securityToken = securityToken;
            _strDatasetReplace = $"base/{_serviceName}/";
            _timeoutSec = timeoutSec;
        }

        #endregion

        #region Private Methods

        private HttpClient GetHttpClient()
        {
            var newClient = new HttpClient();
            newClient.BaseAddress = new Uri(_baseAddress);
            newClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_securityToken}");
            newClient.DefaultRequestHeaders.Add("Accept", "application/json");

            ServiceManager.SetApplicationTls();

            return newClient;
        }

        private async Task<string> EvaluateResponse(HttpResponseMessage response)
        {
            string result = string.Empty;

            if (response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Accepted
                || response.StatusCode == HttpStatusCode.Created)
            {
                result = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
            else if (response.StatusCode == HttpStatusCode.NoContent) //andata a buon fine ma non ho content da ritornare
            {
                result = string.Empty;
            }
            else
            {
                Models.ProxyResponseCode responseCode;
                Models.ProxyResponse responseContent;
                string errorMessage = string.Empty;

                string strContent = await response.Content.ReadAsStringAsync();

                try
                {
                    responseContent = JsonConvert.DeserializeObject<Models.ProxyResponse>(strContent);
                    responseCode = responseContent.detail.FirstOrDefault().GetProxyResponseCode();
                    
                    errorMessage = responseContent.detail != null && responseContent.detail.FirstOrDefault() != null ? responseContent.detail.FirstOrDefault().msg  : "";

                }
                catch
                {
                    responseCode = Models.ProxyResponseCode.SERVER_ERROR;
                    errorMessage = strContent;
                }

                throw new BoxStorageInternalException(responseCode, errorMessage);
            }

            return result;
        }

        private string CallApi(HttpMethod method, string path, string bodyContent = null)
        {
            string result = string.Empty;

            using (var request = new HttpRequestMessage(method, path))
            {
                if (!string.IsNullOrEmpty(bodyContent))
                {
                    request.Content = new StringContent(bodyContent, Encoding.UTF8, "application/json");
                }
                HttpClient client;

                using (client = GetHttpClient())
                {
                    var response = client.SendAsync(request).Result;
                    result = EvaluateResponse(response).Result;
                }
            }

            return result;
        }

        private async Task<string> CallApiAsync(HttpMethod method, string path, string bodyContent = null)
        {
            HttpResponseMessage response;
            string result = string.Empty;
            // Make the API call and return the response as a string
            //HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(_timeoutSec)); // Use CancellationTokenSource for cleaner cancellation
            HttpClient client = GetHttpClient();
            using (client = GetHttpClient())
            {
                try
                {
                    var request = new HttpRequestMessage(method, path);

                    if (bodyContent != null)
                    {
                        request.Content = new StringContent(bodyContent, Encoding.UTF8, "application/json");
                    }

                    response = await client.SendAsync(request, cts.Token).ConfigureAwait(false);

                    // Process response
                    result = await EvaluateResponse(response).ConfigureAwait(false);

                }
                catch (OperationCanceledException ex)
                {
                    // Handle timeout
                    throw new Exception($"No response after {_timeoutSec} sec.", ex);
                }
                catch (BoxStorageInternalException bsie)
                {
                    throw bsie;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Communication failed with remote service.", ex);
                }
                finally
                {
                    cts.Dispose();
                }
            }

            return result;
        }

        private string GenerateDatasetId(string datasetName)
        {
            string result = $"base/{_serviceName}";
            if(datasetName.Length > 0)
            {
                result = $"{result}/{datasetName}";
            }
            
            return result;
        }

        private async Task<InternalModels.Responses.GetUserData> GetUserData()
        {
            InternalModels.Responses.GetUserData result = null;
            string reqPath = $"truenas/{_serviceName}/proxy/user";
            string receivedData = await CallApiAsync(HttpMethod.Get, reqPath).ConfigureAwait(false);

            var objResponse = JsonConvert.DeserializeObject<List<InternalModels.Responses.GetUserData>>(receivedData);

            result = objResponse.Where(x => x.username == _serviceName).FirstOrDefault();

            return result;
        }

        //private T getObjectProperty<T>(object obj, string key)
        //{
        //    T result = default(T);

        //    Type objType = obj.GetType(); //.GetProperties().Any(p => p.Name == "status");
        //    var objProp = objType.GetProperty(key);

        //    if (objProp != null)
        //    {
        //        //I have the property, I can read it!
        //        result = (T)objProp.GetValue(obj, null);
        //    }

        //    return result;
        //}

        #endregion Private Methods

        #region GET Actions

        public ReadModel.DedicatedServerBoxStorageConfiguration GetBoxStorageConfiguration(int maxSnapshots)
        {
            var result = new ReadModel.DedicatedServerBoxStorageConfiguration();

            result = GetAllBoxStorageInfo(maxSnapshots).Result;

            return result;
        }

        public async Task<ReadModel.DedicatedServerBoxStorageConfiguration> GetAllBoxStorageInfo(int maxSnapshots)
        {
            ReadModel.DedicatedServerBoxStorageConfiguration result = new ReadModel.DedicatedServerBoxStorageConfiguration();

            var servicesTask = GetBoxStorageServicesConfiguration();
            var diskInfoTask = GetBoxStorageDiskInfo();
            var datasetsTask = GetBoxStorageDatasets();
            var snapshotTask = GetBoxStorageSnapshotsInfo(maxSnapshots);

            try
            {
                await Task.WhenAll(servicesTask, diskInfoTask, datasetsTask, snapshotTask).ConfigureAwait(false);
            }
            catch
            {
                //doing nothing, just finishing all tasks...
            }

            if(servicesTask.Exception == null)
            {
                result.Services = servicesTask.Result;
            }
            
            if(diskInfoTask.Exception == null)
            {
                result.DiskInfo = diskInfoTask.Result;
            }

            if (datasetsTask.Exception == null)
            {
                result.Datasets = datasetsTask.Result;
            }

            if (snapshotTask.Exception == null)
            {
                result.SnapshotsInfo = snapshotTask.Result;
            }

            return result;
        }

        public async Task<List<ReadModel.DedicatedServerBoxStorageService>> GetBoxStorageServicesConfiguration()
        {
            var result = new List<ReadModel.DedicatedServerBoxStorageService>();
            List<string> responses = new List<string>();

            //default values:
            string publicIpStasus = "running";
            //string rsyncdStatus = "running";
            string snapFolderStatus = "running";

            //Defining all the tasks:
            var taskSSH = CallApiAsync(HttpMethod.Get, $"truenas/{_serviceName}/services/ssh");
            var taskSamba = CallApiAsync(HttpMethod.Get, $"truenas/{_serviceName}/services/samba");
            var taskWebDav = CallApiAsync(HttpMethod.Get, $"truenas/{_serviceName}/services/webdav");
            //var taskWebDav = CallApiAsync(HttpMethod.Get, $"truenas/{_serviceName}/proxy/chart/release/id/webdav");
            //var taskRSyncd = CallApiAsync(HttpMethod.Get, $"truenas/{_serviceName}/proxy/chart/release/id/rsyncd");
            var taskSnapshotVisible = CallApiAsync(HttpMethod.Get, $"truenas/{_serviceName}/proxy/pool/dataset/id/base/{_serviceName}");
            var taskPublicIP = CallApiAsync(HttpMethod.Get, $"truenas/{_serviceName}/publicip");

            try
            {

                //apiResults = Task.WhenAll(taskServices, taskWebDav, taskRSyncd, taskSnapshotVisible, taskPublicIP);
                //await Task.WhenAll(taskServices, taskWebDav, taskRSyncd, taskSnapshotVisible, taskPublicIP).ConfigureAwait(false);
                await Task.WhenAll(taskSSH, taskSamba, taskWebDav, taskSnapshotVisible, taskPublicIP).ConfigureAwait(false);
            }
            catch
            {
                //doing nothing, just completing all tasks...
            }

            //retrieving SSH, SAMBA status
            //NOTICE: Webdav is in the collection but we don' need the standar service, because it's managed by a 3rd party plugin.
            //We will retrieve it with next call;
            if (taskSSH.Exception == null && !string.IsNullOrEmpty(taskSSH.Result))
            {
                var apiResponse = JsonConvert.DeserializeObject<InternalModels.Responses.ServiceStatus>(taskSSH.Result);
                result.Add(new ReadModel.DedicatedServerBoxStorageService("ssh", apiResponse.Status == "up" ? "running" : "stopped"));
            }

            if (taskSamba.Exception == null && !string.IsNullOrEmpty(taskSamba.Result))
            {
                var apiResponse = JsonConvert.DeserializeObject<InternalModels.Responses.ServiceStatus>(taskSamba.Result);
                result.Add(new ReadModel.DedicatedServerBoxStorageService("samba", apiResponse.Status == "up" ? "running" : "stopped"));
            }

            if (taskWebDav.Exception == null && !string.IsNullOrEmpty(taskWebDav.Result))
            {
                var apiResponse = JsonConvert.DeserializeObject<InternalModels.Responses.ServiceStatus>(taskWebDav.Result);
                result.Add(new ReadModel.DedicatedServerBoxStorageService("webdav", apiResponse.Status == "up" ? "running" : "stopped"));
            }


            //retrieving External Reachability status
            if (taskPublicIP.Exception == null && !string.IsNullOrEmpty(taskPublicIP.Result))
            {
                var apiResult_2 = JsonConvert.DeserializeObject<InternalModels.Responses.GetPublicIP>(taskPublicIP.Result);

                if (apiResult_2.Status == "down")
                {
                    publicIpStasus = "stopped";
                }

                result.Add(new ReadModel.DedicatedServerBoxStorageService("publicip", publicIpStasus));
            }
            else
            {
                result.Add(new ReadModel.DedicatedServerBoxStorageService("publicip", "stopped", true, taskPublicIP.Exception.InnerException.Message));
            }

            //retrieving RSyncD status
            //if (taskRSyncd.Exception == null && !string.IsNullOrEmpty(taskRSyncd.Result))
            //{
            //    var apiResult_3 = JsonConvert.DeserializeObject<InternalModels.Responses.GetRSyncDStatus>(taskRSyncd.Result);
            //    if (apiResult_3 != null && apiResult_3.status == "STOPPED")
            //    {
            //        rsyncdStatus = "stopped";
            //    }

            //    result.Add(new ReadModel.DedicatedServerBoxStorageService("rsyncd", rsyncdStatus));
            //}
            //else
            //{
            //    result.Add(new ReadModel.DedicatedServerBoxStorageService("rsyncd", "stopped", true, taskRSyncd.Exception.InnerException.Message));
            //}

            //retrieving snapshot folder visibility status
            if (taskSnapshotVisible.Exception == null && !string.IsNullOrEmpty(taskSnapshotVisible.Result))
            {
                var apiResult_4 = JsonConvert.DeserializeObject<InternalModels.Responses.DatasetInfo>(taskSnapshotVisible.Result);
                if (apiResult_4 != null && apiResult_4.snapdir != null && apiResult_4.snapdir.value == "HIDDEN")
                {
                    snapFolderStatus = "stopped";
                }

                result.Add(new ReadModel.DedicatedServerBoxStorageService("snapfolder", snapFolderStatus));
            }
            else
            {
                result.Add(new ReadModel.DedicatedServerBoxStorageService("snapfolder", "stopped", true, taskSnapshotVisible.Exception.InnerException.Message));
            }

            return result;
        }

        public async Task<ReadModel.DedicatedServerBoxStorageDiskInfo> GetBoxStorageDiskInfo()
        {
            ReadModel.DedicatedServerBoxStorageDiskInfo result = new ReadModel.DedicatedServerBoxStorageDiskInfo();
            string reqPath = $"truenas/{_serviceName}/storage_info";
            string receivedData = await CallApiAsync(HttpMethod.Get, reqPath).ConfigureAwait(false);

            if(receivedData != null)
            {
                var apiResult = JsonConvert.DeserializeObject<InternalModels.Responses.GetStorageInfo>(receivedData);
                result = new ReadModel.DedicatedServerBoxStorageDiskInfo()
                {
                    AvailableSpaceGB = apiResult.size_available_gb,
                    UsedSpaceGB = apiResult.size_used_gb,
                    TotalSpaceGB = apiResult.size_total_gb,
                    UserQuotaGB = apiResult.size_quota_user_gb
                };
            }


            return result;

        }

        public async Task<ReadModel.DedicatedServerBoxStorageInfo> GetBoxStorageInfo()
        {
            var result = new ReadModel.DedicatedServerBoxStorageInfo(status: ReadModel.Enums.DedicatedServerBoxStorageStatus.Unavailable);

            string reqPath = $"truenas/{_serviceName}";
            try
            {
                string receivedData = await CallApiAsync(HttpMethod.Get, reqPath).ConfigureAwait(false);
                var apiResult = JsonConvert.DeserializeObject<InternalModels.Responses.GetBoxStorageInfo>(receivedData);

                if (apiResult != null)
                {
                    result.Status = (ReadModel.Enums.DedicatedServerBoxStorageStatus)Enum.Parse(typeof(ReadModel.Enums.DedicatedServerBoxStorageStatus), apiResult.status, true);
                    result.SizeList = apiResult.size_list;
                    result.Size = apiResult.size;

                }
            }

            catch (BoxStorageInternalException bsiex)
            {
                if (bsiex.ErrorCode == Models.ProxyResponseCode.MAINTENANCE_IN_PROGRESS)
                {
                    result.Status = ReadModel.Enums.DedicatedServerBoxStorageStatus.Maintenance;
                }
            }

            catch (Exception) 
            {
                result.Status = ReadModel.Enums.DedicatedServerBoxStorageStatus.Unavailable;
            }

            return result;
        }

        public async Task<List<ReadModel.DedicatedServerBoxStorageDataset>> GetBoxStorageDatasets()
        {
            var result = new List<ReadModel.DedicatedServerBoxStorageDataset>();
            string reqPath = $"truenas/{_serviceName}/proxy/pool/dataset/id/base/{_serviceName}";
            string receivedData = await CallApiAsync(HttpMethod.Get, reqPath).ConfigureAwait(false);

            var apiResult = JsonConvert.DeserializeObject<InternalModels.Responses.DatasetInfo>(receivedData);
            
            if(apiResult != null && apiResult.children != null)
            {
                //Adding Root:
                var rootFolder = new ReadModel.DedicatedServerBoxStorageDataset()
                {
                    DatasetID = apiResult.id,
                    Name = apiResult.name.Replace("base/", ""),
                    Position = $"/{apiResult.name}",
                    PositionDisplay = $"{apiResult.name.Replace("base/", "")}",
                    UsedSpace = apiResult.usedbydataset.value + "B", //adding B of Bytes
                    RawUsedSpace = apiResult.usedbydataset.parsed,
                    AvailableSpace = apiResult.available.value + "B", //adding B of Bytes
                    RawAvailableSpace = apiResult.available.parsed,
                    Readonly = apiResult.@readonly.parsed,
                    IsRootFolder = true
                };

                result.Add(rootFolder);

                //Adding Children
                var children = apiResult.children.Select(x => new ReadModel.DedicatedServerBoxStorageDataset() { 
                    DatasetID = x.id,
                    Name = x.name.Replace(_strDatasetReplace,""),
                    Position = $"/{x.name}",
                    PositionDisplay = $"{x.name.Replace("base/","")}",
                    UsedSpace = x.usedbydataset.value + "B", //adding B of Bytes
                    RawUsedSpace = x.usedbydataset.parsed,
                    AvailableSpace = apiResult.available.value + "B", //adding B of Bytes
                    RawAvailableSpace = apiResult.available.parsed,
                    Readonly = x.@readonly.parsed,
                    IsRootFolder = false
                }).OrderBy(x => x.Name).ToList();

                result.AddRange(children);

            }

            return result;
        }

        public async Task<ReadModel.DedicatedServerBoxStorageDatasetsInfo> GetBoxStorageDatasetsInfo(int maxDatasets)
        {
            ReadModel.DedicatedServerBoxStorageDatasetsInfo result = null;
            var datasets = new List<ReadModel.DedicatedServerBoxStorageDataset>();

            string reqPath = $"truenas/{_serviceName}/proxy/pool/dataset/id/base/{_serviceName}";
            string receivedData = await CallApiAsync(HttpMethod.Get, reqPath).ConfigureAwait(false);

            var apiResult = JsonConvert.DeserializeObject<InternalModels.Responses.DatasetInfo>(receivedData);

            if (apiResult != null && apiResult.children != null)
            {
                //Adding Root:
                var rootFolder = new ReadModel.DedicatedServerBoxStorageDataset()
                {
                    DatasetID = apiResult.id,
                    Name = apiResult.name.Replace("base/", ""),
                    Position = $"/{apiResult.name}",
                    PositionDisplay = $"{apiResult.name.Replace("base/", "")}",
                    UsedSpace = apiResult.usedbydataset.value + "B", //adding B of Bytes
                    RawUsedSpace = apiResult.usedbydataset.parsed,
                    AvailableSpace = apiResult.available.value + "B", //adding B of Bytes
                    RawAvailableSpace = apiResult.available.parsed,
                    Readonly = apiResult.@readonly.parsed,
                    IsRootFolder = true
                };

                datasets.Add(rootFolder);

                //Adding Children
                var children = apiResult.children.Select(x => new ReadModel.DedicatedServerBoxStorageDataset()
                {
                    DatasetID = x.id,
                    Name = x.name.Replace(_strDatasetReplace, ""),
                    Position = $"/{x.name}",
                    PositionDisplay = $"{x.name.Replace("base/", "")}",
                    UsedSpace = x.usedbydataset.value + "B", //adding B of Bytes
                    RawUsedSpace = x.usedbydataset.parsed,
                    AvailableSpace = apiResult.available.value + "B", //adding B of Bytes
                    RawAvailableSpace = apiResult.available.parsed,
                    Readonly = x.@readonly.parsed,
                    IsRootFolder = false
                }).OrderBy(x => x.Name).ToList();

                datasets.AddRange(children);

                //output model
                result = new ReadModel.DedicatedServerBoxStorageDatasetsInfo(datasets, maxDatasets);
            }

            return result;
        }



        public async Task<List<ReadModel.DedicatedServerBoxStorageSnapshot>> GetBoxStorageSnapshots()
        {
            var result = new List<ReadModel.DedicatedServerBoxStorageSnapshot>();
            string reqPath = $"truenas/{_serviceName}/proxy/zfs/snapshot";
            string receivedData = await CallApiAsync(HttpMethod.Get, reqPath).ConfigureAwait(false);
            var apiResult = JsonConvert.DeserializeObject<List<InternalModels.Responses.GetSnapshot>>(receivedData);

            if(apiResult != null)
            {
                result = apiResult
                    .Select(x => new ReadModel.DedicatedServerBoxStorageSnapshot()
                    {
                        CreationDate = (x.properties != null && x.properties.creation != null) ? new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(Convert.ToInt64(x.properties.creation.rawvalue)) : (DateTime?)null,
                        DatasetName = (x.dataset == $"base/{_serviceName}") ? $"{_serviceName}" : x.dataset.Replace(_strDatasetReplace, ""), //x.dataset.Replace(_strDatasetReplace, ""),
                        ManualSnapshot = (x.snapshot_name.StartsWith("manual_")) ? true : false,
                        Name = x.snapshot_name,
                        SnapshotId = x.id,

                        //Size & RawSize: adding used (written is a virtual data)
                        Size = ConvertDiskSizeToString((x.properties != null && x.properties.used != null) ? x.properties.used.parsed : 0),
                        RawSize = (x.properties != null && x.properties.used != null) ? x.properties.used.parsed : 0,

                        ReferencedSize = ConvertDiskSizeToString((x.properties != null && x.properties.referenced != null) ? x.properties.referenced.parsed : 0),
                        RawReferencedSize = (x.properties != null && x.properties.referenced != null) ? x.properties.referenced.parsed : 0,
                    }).OrderBy(x => x.Name).ToList();
            }

            return result;
        }

        public async Task<List<ReadModel.DedicatedServerBoxStorageSnapshotTask>> GetBoxStorageSnapshotTasks()
        {
            var result = new List<ReadModel.DedicatedServerBoxStorageSnapshotTask>();

            string reqPath = $"truenas/{_serviceName}/proxy/pool/snapshottask";
            string receivedData = await CallApiAsync(HttpMethod.Get, reqPath).ConfigureAwait(false);
            var apiResult = JsonConvert.DeserializeObject<List<InternalModels.Responses.GetSnapshotTask>>(receivedData);

            if (apiResult != null)
            {
                result = apiResult.Where(x => x.dataset.Contains($"base/{_serviceName}"))
                    .Select(x => new ReadModel.DedicatedServerBoxStorageSnapshotTask()
                {
                    CreationDate = null,
                    DatasetName = (x.dataset == $"base/{_serviceName}") ? $"{_serviceName}" : x.dataset.Replace(_strDatasetReplace, ""),
                    Enabled = x.enabled,
                    Iterations = x.lifetime_value,
                    ScheduleType = x.lifetime_unit,
                    SnapshotTaskId = x.id,
                    Schedule = new ReadModel.DedicatedServerBoxStorageSnapshotTask.SnapshotTaskSchedule(x.schedule.minute, x.schedule.hour, x.schedule.dom, x.schedule.month, x.schedule.dow)
                }).OrderBy(x => x.DatasetName).ToList();
            }

            return result;
        }

        public async Task<ReadModel.DedicatedServerBoxStorageSnapshotsInfo> GetBoxStorageSnapshotsInfo(int maxSnapshots)
        {
            var result = new ReadModel.DedicatedServerBoxStorageSnapshotsInfo();

            result.Snapshots = await GetBoxStorageSnapshots().ConfigureAwait(false);

            //removing snapshots not created by users:
            result.Snapshots = result.Snapshots.Where(x => x.SnapshotId.StartsWith($"base/{_serviceName}")).ToList();

            result.SnapshotTasks = await GetBoxStorageSnapshotTasks().ConfigureAwait(false);

            int totalTaskIterations = result.SnapshotTasks.Select(x => x.Iterations).Sum();
            var autoSnapshotCount = result.Snapshots.Where(x => !x.ManualSnapshot).Count();
            //if automaticSnapshots are Higher than task iterations, I add the count to used snapshots.
            if(autoSnapshotCount > totalTaskIterations) totalTaskIterations = autoSnapshotCount;

            result.TotalSnapshots = maxSnapshots; 
            result.UsedSnapshots = totalTaskIterations + result.Snapshots.Where(x => x.ManualSnapshot).Count();
            result.AvailableSnapshots = result.TotalSnapshots - result.UsedSnapshots;

            //Data adjustments:
            if (result.AvailableSnapshots < 0)
            {
                result.AvailableSnapshots = 0;
            }

            if (result.UsedSnapshots > result.TotalSnapshots)
            {
                result.UsedSnapshots = result.TotalSnapshots;
            }

            return result;
        }

        public async Task<ReadModel.DedicatedServerBoxStorageStats> GetBoxStorageStats()
        {
            ReadModel.DedicatedServerBoxStorageStats result = new ReadModel.DedicatedServerBoxStorageStats();

            var datasets = await GetBoxStorageDatasets().ConfigureAwait(false);
            var snapshots = await GetBoxStorageSnapshots().ConfigureAwait(false);
            var boxStorageInfo = await GetBoxStorageInfo().ConfigureAwait(false);

            long totalDatasetSpace = 0;

            var reservedForSystemSnapshot = new ReadModel.DedicatedServerBoxStorageSnapshotStat();
            reservedForSystemSnapshot.Name = "System Snapshots";

            //Datasets
            foreach (var dataset in datasets.OrderByDescending(x => x.RawUsedSpace))
            {
                totalDatasetSpace += dataset.RawUsedSpace;

                result.Datasets.Add(new ReadModel.DedicatedServerBoxStorageDatasetStat(dataset));
            }

            var rootDataset = datasets.FirstOrDefault(x => x.IsRootFolder);

            //Snapshots
            foreach(var snapshot in snapshots.Where(x => x.SnapshotId.StartsWith($"base/{_serviceName}")).OrderByDescending(x => x.RawSize))
            {
                result.Snapshots.Add(new ReadModel.DedicatedServerBoxStorageSnapshotStat(snapshot));
            }


            var reservedSnaps = snapshots.Where(x => !x.SnapshotId.StartsWith($"base/{_serviceName}"));
            reservedForSystemSnapshot.RawSize = reservedSnaps.Sum(x => x.RawSize) + reservedSnaps.Sum(x => x.RawReferencedSize );
            reservedForSystemSnapshot.Size = ConvertDiskSizeToString(reservedForSystemSnapshot.RawSize);

            //result.Snapshots.Add(reservedForSystemSnapshot); //This must be hidden in user interface, so it was removed from collection.

            //totals
            result.TotalDatasets = result.Datasets.Count;
            result.RawTotalDatasetsSize = result.Datasets.Sum(x => x.RawSize);
            result.TotalDatasetsSize = ConvertDiskSizeToString(result.RawTotalDatasetsSize);

            result.TotalSnapshots = result.Snapshots.Count;
            result.RawTotalSnapshotsSize = result.Snapshots.Sum(x => x.RawSize);
            result.TotalSnapshotsSize = ConvertDiskSizeToString(result.RawTotalSnapshotsSize);


            result.RawTotalDiskSpace = boxStorageInfo.Size * Convert.ToInt64(Math.Pow(1024,3));
            result.TotalDiskSpace = ConvertDiskSizeToString(result.RawTotalDiskSpace);

            result.RawAvailableDiskSpace = (rootDataset != null) ? rootDataset.RawAvailableSpace : 0;
            result.AvailableDiskSpace = ConvertDiskSizeToString(result.RawAvailableDiskSpace);

            result.RawTotalUsedSpace = result.RawTotalDiskSpace - result.RawAvailableDiskSpace;  //result.RawTotalDatasetsSize + result.RawTotalSnapshotsSize + reservedForSystemSnapshot.RawSize;
            result.TotalUsedSpace = ConvertDiskSizeToString(result.RawTotalUsedSpace);

            //difference between available+used space (used already include system snapshots)
            result.RawReservedDiskSpace = result.RawTotalDiskSpace - (result.RawAvailableDiskSpace + result.RawTotalUsedSpace);
            result.ReserverdDiskSpace = ConvertDiskSizeToString(result.RawReservedDiskSpace);

            return result;
        }

        #endregion GET Actions

        #region POST Actions

        public async Task<bool> CreateDataset(string datasetName)
        {
            bool result = false;
            var remoteUser = await GetUserData();

            if(remoteUser != null)
            {
                string datasetID = GenerateDatasetId(datasetName);

                string requestUrl1 = $"truenas/{_serviceName}/proxy/pool/dataset";
                object objRequest1 = new { type = "FILESYSTEM", name = datasetID };
                string strRequest1 = JsonConvert.SerializeObject(objRequest1);
                string strApiResult1 = await CallApiAsync(HttpMethod.Post, requestUrl1, strRequest1).ConfigureAwait(false);

                var objResult1 = JsonConvert.DeserializeObject<InternalModels.Responses.DatasetInfo>(strApiResult1);

                if (objResult1 != null)
                {
                    //chiamata andata bene!, posso proseguire:
                    string requestUrl2 = $"truenas/{_serviceName}/proxy/filesystem/chown";
                    object objRequest2 = new { path = $"/mnt/{datasetID}" , uid = remoteUser.uid, gid = remoteUser.group.bsdgrp_gid };
                    string strRequest2 = JsonConvert.SerializeObject(objRequest2);
                    string strApiResult2 = await CallApiAsync(HttpMethod.Post, requestUrl2, strRequest2).ConfigureAwait(false);

                    if (!string.IsNullOrEmpty(strApiResult2))
                    {
                        result = true;
                    }

                }
            }

            return result;
        }

        public async Task<bool> CreateManualSnapshot(string datasetName)
        {
            bool result = false;

            string datasetID = GenerateDatasetId(datasetName);
            string fileName = $"manual_{DateTime.UtcNow.ToString("yyyy_MM_dd_hh_mm_ss")}";

            string requestUrl = $"truenas/{_serviceName}/proxy/zfs/snapshot";
            object objRequest = new { dataset = datasetID, name = fileName, recursive = false };
            string strRequest = JsonConvert.SerializeObject(objRequest);
            string strApiResult = await CallApiAsync(HttpMethod.Post, requestUrl, strRequest).ConfigureAwait(false);

            var objResult = JsonConvert.DeserializeObject<InternalModels.Responses.GetSnapshot>(strApiResult);

            if(objResult != null && !string.IsNullOrEmpty(objResult.name))
            {
                result = true;
            }

            return result;
        }

        public async Task<bool> RestoreSnapshot(string snapshotId)
        {
            bool result = false;

            string requestUrl = $"truenas/{_serviceName}/proxy/zfs/snapshot/rollback";
            object objRequest = new InternalModels.Requests.RestoreSnapshot(snapshotId);
            string strRequest = JsonConvert.SerializeObject(objRequest);

            string strApiResult = await CallApiAsync(HttpMethod.Post, requestUrl, strRequest).ConfigureAwait(false);
            result = true;

            return result;
        }

        public async Task<bool> CreateSnapshotTask(string datasetName, Models.SnapshotSchedule snapshotTask, int lifeTimeValue, string lifeTimeUnit, bool enabled = true)
        {
            bool result = false;
            string datasetID = GenerateDatasetId(datasetName);
            string nameSchema = $"auto_%Y-%m-%d_%H-%M";

            object objRequest = new { dataset = datasetID, enabled = enabled,  naming_schema = nameSchema, recursive = false, schedule = snapshotTask, lifetime_unit = lifeTimeUnit, lifetime_value = lifeTimeValue };
            string strRequest = JsonConvert.SerializeObject(objRequest);

            string requestUrl = $"truenas/{_serviceName}/proxy/pool/snapshottask";
            string strApiResult = await CallApiAsync(HttpMethod.Post, requestUrl, strRequest).ConfigureAwait(false);

            var objResult = JsonConvert.DeserializeObject<InternalModels.Responses.GetSnapshotTask>(strApiResult);
            if(objRequest != null)
            {
                result = true;
            }

            return result;
        }

        #endregion POST Actions

        #region PUT Actions

        public async Task<bool> SetPassword(SecureString password) 
        {
            bool result = false;
            string requestUrl = $"truenas/{_serviceName}/password";
            //getter che torna la password cryptata (SecureString)
            string strPassword = password.GetClearTextValue();
            var apiReq = new InternalModels.Requests.SetPasswordRequest(strPassword);
            string bodyContent = JsonConvert.SerializeObject(apiReq);

            try
            {
                var response = await CallApiAsync(HttpMethod.Put, requestUrl, bodyContent).ConfigureAwait(false);
                result = true;
                //the service return the 204 state if ok
            }
            catch (Exception ex)
            {
                //TODO: Si può loggare solo l'errore?
                throw new Exception("Problems on communitcation with remote service", ex);
            }

            return result;

        }

        public async Task<bool> EnableService(DTO.Enums.DedicatedServerBoxStorageServiceType serviceType, bool enableService = true)
        {
            bool result = false;
            string requestUrl = string.Empty;
            string bodyContent = string.Empty;
            string strServiceType = serviceType.ToString().ToLower();

            switch (serviceType)
            {
                case DTO.Enums.DedicatedServerBoxStorageServiceType.Ssh:
                case DTO.Enums.DedicatedServerBoxStorageServiceType.Samba:
                case DTO.Enums.DedicatedServerBoxStorageServiceType.WebDav:
                case DTO.Enums.DedicatedServerBoxStorageServiceType.RSyncd:
                    {
                        requestUrl = $"truenas/{_serviceName}/services/{strServiceType}";
                        var requestBody = new InternalModels.Requests.ServiceEnable(enableService);
                        bodyContent = JsonConvert.SerializeObject(requestBody);
                        break;
                    }

                case DTO.Enums.DedicatedServerBoxStorageServiceType.ExternalReachability:
                    {
                        //InternalModels.Requests.PublicIPEnableRequest requestIP = new InternalModels.Requests.PublicIPEnableRequest(enableService);
                        requestUrl = $"truenas/{_serviceName}/publicip";

                        //var strGetIPStatus = await CallApiAsync(HttpMethod.Get, $"truenas/{_serviceName}/publicip").ConfigureAwait(false);

                        //I need to get data in order to build the request object:
                        //var ipStatus = JsonConvert.DeserializeObject<InternalModels.Responses.GetPublicIP>(strGetIPStatus);
                        
                        //if (ipStatus != null)
                        //{
                            var setIPReq = new InternalModels.Requests.PublicIPEnableRequest(enableService);//, ipStatus);
                            bodyContent = JsonConvert.SerializeObject(setIPReq);
                        //}

                        break;
                    }

                case DTO.Enums.DedicatedServerBoxStorageServiceType.SnapShotDirectoryDisplay:
                    {
                        requestUrl = $"truenas/{_serviceName}/proxy/pool/dataset/id/base/{_serviceName}";
                        var reqObj = new InternalModels.Requests.ExternalReachabilityEnableRequest();
                        reqObj.snapdir = enableService ? "VISIBLE" : "HIDDEN";
                        bodyContent = JsonConvert.SerializeObject(reqObj);

                        break;
                    }


            }

            try
            {
                var response = await CallApiAsync(HttpMethod.Put, requestUrl, bodyContent).ConfigureAwait(false);

                result = true;
            }
            catch(BoxStorageInternalException bsie)
            {
                throw bsie;
            }
            catch (Exception ex)
            {
                throw new Exception($"Communication failed with remote service.", ex);
            }

            return result;
        }

        public async Task<bool> EnableSnapshotTask(int snapshotTaskId, bool enableTask = true)
        {
            bool result = false;

            //getting the current snapshot
            string requestUrl = $"truenas/{_serviceName}/proxy/pool/snapshottask/id/{snapshotTaskId}";
            object myReq = new { enabled = enableTask };
            string bodyContent = JsonConvert.SerializeObject(myReq);
            var strApiResult = await CallApiAsync(HttpMethod.Put, requestUrl, bodyContent);
            var objResult = JsonConvert.DeserializeObject<InternalModels.Responses.GetSnapshotTask>(strApiResult);

            if (objResult != null)
            {
                result = true;
            }

            return result;
        }

        #endregion PUT Actions

        #region DELETE Actions

        public async Task<bool> DeleteDataset(string datasetId)
        {
            bool result = false;
            string reqPath = $"truenas/{_serviceName}/proxy/pool/dataset/id/{datasetId}";
            object objReq = new { recursive = true, force = true };
            string strReq = JsonConvert.SerializeObject(objReq);

            string strApiResult = await CallApiAsync(HttpMethod.Delete, reqPath, strReq).ConfigureAwait(false);

            if (strApiResult != null)
            {
                bool.TryParse(strApiResult, out result);
            }

            return result;
        }

        public async Task<bool> DeleteSnapshot(string snapshotID)
        {
            bool result = false;

            string requestUrl = $"truenas/{_serviceName}/proxy/zfs/snapshot/id/{snapshotID}";
            object objReq = new {  };
            string strReq = JsonConvert.SerializeObject(objReq);
            string strApiResult = await CallApiAsync(HttpMethod.Delete, requestUrl, strReq).ConfigureAwait(false);

            if (strApiResult == "true")
            {
                result = true;
            }

            return result;
        }

        public async Task<bool> DeleteSnapshotTask(int snapshotTaskID)
        {
            bool result = false;

            string requestUrl = $"truenas/{_serviceName}/proxy/pool/snapshottask/id/{snapshotTaskID}";
            object objReq = new { };
            string strReq = JsonConvert.SerializeObject(objReq);
            string strApiResult = await CallApiAsync(HttpMethod.Delete, requestUrl, strReq).ConfigureAwait(false);

            if (strApiResult == "true")
            {
                result = true;
            }

            return result;
        }

        #endregion DELETE Actions

        #region private functions

        private string ConvertDiskSizeToString(long diskSize)
        {
            var result = string.Empty;
            int exponent = 1;
            string suffix = "KB";


            if (diskSize >= Math.Pow(1024,4))
            {
                exponent = 4;
                suffix = "TB";
            }
            else if (diskSize >= Math.Pow(1024, 3))
            {
                exponent = 3;
                suffix = "GB";
            }
            else if (diskSize >= Math.Pow(1024, 2))
            {
                exponent = 2;
                suffix = "MB";
            }

            double value = diskSize / (Math.Pow(1024, exponent));
            result = $"{value:N2}{suffix}";

            return result;
        }

        #endregion
    }
}
