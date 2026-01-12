using System;
using System.Collections.Generic;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences.WsAdminService;
using Aruba.ServiceReferences.CloudWsEndUser;
using Aruba.Business.ReadModel;
using System.Linq;
using System.Transactions;
using Aruba.Business.ReadModel.Enums;

using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using ProvisioningType = Aruba.Business.ReadModel.Enums.VDSOpenStackPendingProvisioningType;
using NTF = Aruba.WebApi.Client.Notifications;
using System.Configuration;

namespace Aruba.Workflow.ArubaWF.DcServices.WFVDSOpenStack
{
    /// <summary>
    /// Creates, upgrades and deletes VDS-OpenStack servers
    /// </summary>
    public class OPVDSOpenStackProvisioning : OperationBase<DTO.VDSOpenStackProvisioningParameter, ReadModel.VDSOpenStackProvisioningResult, NullWorkflowOperationValidator<DTO.VDSOpenStackProvisioningParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }
        public override void Reverse() { }

        public OPVDSOpenStackProvisioning(DTO.VDSOpenStackProvisioningParameter parameter) : base(parameter) { }

        private Dictionary<string, string> Mappings = null;
        private List<CloudHypervisorTemplate> CloudHypervisorTemplates = null;
        private List<CloudOpenStackInfo> CloudOpenStackInfo = null;
        private List<int> processedServerIds = new List<int>();

        public override void Run()
        {
            try {

                CloudUser cloudUser = null;
                WsAdminClient wsAdminService = null;

                Result = new ReadModel.VDSOpenStackProvisioningResult() { Details = new List<ReadModel.VDSOpenStackProvisioningResultDetail>() };

                var readModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var modelInterface = new TECHNO_SERV_ModelInterface(UserContext);

                //retrieve already paid servers that have to be processed for provisioning, deprovisioning or upgrade
                var pendingVDServers = readModelInterface.GetVDSOpenStackAllPaidPendings(Parameter.NumMaxRecordsToProvisioning, Parameter.NumMaxRetryProvisioning);

                foreach (var pendingVDS in pendingVDServers) {
                    try {

                        //orderid is mandatory for activation and upgrade requests
                        if ((pendingVDS.ProvisioningType == ProvisioningType.Activation || pendingVDS.ProvisioningType == ProvisioningType.Upgrade) && !pendingVDS.OrderId.HasValue) {
                            throw new InvalidOperationException("Invalid provisioning request: OrderId is null.");
                        }

                        //if there are 2 or more update items for the same server in the same wf session then from the second one onwards an exception will be raised
                        if (pendingVDS.ProvisioningType == ProvisioningType.Upgrade && processedServerIds.Any(s => s == pendingVDS.ServerId)) {
                            throw new InvalidOperationException($"Duplicated upgrade provisioning request: for this server {pendingVDS.ServerId} there is another upgrade request in charge. Once this request get processed, the current will be evaded in one of the next sessions.");
                        }

                        processedServerIds.Add(pendingVDS.ServerId);

                        //instantiate/validate WsAdmin service with VDSOpenStack credentials
                        wsAdminService = modelInterface.GetCloudVDSOpenStackWsAdminInstance(wsAdminService);

                        //Check if exists ARUSD user (or create it if provisioning-type is Activation)
                        cloudUser = GetValidCloudUser(pendingVDS, readModelInterface, modelInterface, wsAdminService);

                        //instantiate/validate WsEndUser service to get customer authentication token
                        var wsEndUser = readModelInterface.GetCloudVDSOpenStackWsEndUserInstance(cloudUser.ID, cloudUser.Username, wsAdminService, ClientIP);

                        var processActionMsg = "";
                        switch (pendingVDS.ProvisioningType) {

                            case ProvisioningType.Activation:
                                processActionMsg = CreateNewServer(pendingVDS, readModelInterface, modelInterface, wsAdminService, wsEndUser, cloudUser);
                                break;
                            case ProvisioningType.Upgrade:
                                processActionMsg = UpgradeServer(pendingVDS, readModelInterface, modelInterface, wsAdminService, wsEndUser, cloudUser);
                                break;
                            case ProvisioningType.Delete:
                                processActionMsg = DeleteServer(pendingVDS, readModelInterface, modelInterface, wsAdminService, wsEndUser, cloudUser);
                                try
                                {
                                    modelInterface.SetVDSOpenStackProvisioning_IncrementNumRetry(pendingVDS.PendingVDSOpenStackProvisioningId);
                                }
                                catch { /*intentionally suppressed*/ }
                                break;
                        }

                        Result.Details.Add(new ReadModel.VDSOpenStackProvisioningResultDetail() {
                            ServerId = pendingVDS.ServerId,
                            Success = true,
                            ProcessAction = $"VDS-OpenStack server {pendingVDS.ServerId} order-id: {nv(pendingVDS.OrderId)} cloud-username/id: {nv(cloudUser?.Username)}/{nv(cloudUser?.ID)} provisioning-{pendingVDS.ProvisioningType} status: {processActionMsg}"
                        });

                        cloudUser = null;
                    }
                    catch (Exception ex) {

                        //Log error in table
                        modelInterface.SetVDSOpenStackProvisioning_LogError(pendingVDS.PendingVDSOpenStackProvisioningId, GetAllExcMessage(ex));

                        Result.Details.Add(new ReadModel.VDSOpenStackProvisioningResultDetail() {
                            ServerId = pendingVDS.ServerId,
                            Success = false,
                            Error = $"VDS-OpenStack server {pendingVDS.ServerId} order-id: {nv(pendingVDS.OrderId)} cloud-username/id: {nv(cloudUser?.Username)}/{nv(cloudUser?.ID)} provisioning-{pendingVDS.ProvisioningType} status: {GetAllExcMessage(ex)}  \n\nError with stacktrace:\n  {ex}"
                        });

                        //reset wsAdminInstance to handle potential token expired errors
                        wsAdminService = null;
                        cloudUser = null;
                    }
                }
            }
            catch (WorkflowOperationException wex) {
                throw wex;
            }
            catch (Exception e) {
                throw new WorkflowOperationException(MessageCodesVDSOpenStack.ERR_VDSOPENSTACK_WF_PROVISIONING, e);
            }
        }

        #region provisioning logic

        private string CreateNewServer(VDSOpenStackPendingProvisioning pendingVDS, TECHNO_SERV_ReadModelInterface readModelInterface, TECHNO_SERV_ModelInterface modelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, ReadModel.CloudUser cloudUser)
        {
            //getting user data:
            string commLanguage = null;
            string nomeCognomeOragioneSociale = "";

            if (pendingVDS.IDLogin.HasValue)
            {
                var custReadModel = new TECHNO_CUST_ReadModelInterface(null);
                var customerInfo = custReadModel.GetAnagraficaByLoginId(pendingVDS.IDLogin.Value);
                commLanguage = customerInfo.CommLanguage;
                if (customerInfo.FirstName != "") { nomeCognomeOragioneSociale = customerInfo.FirstName + " " + customerInfo.BusinessName; }
                else { nomeCognomeOragioneSociale = customerInfo.BusinessName; }


            }

            //1st step
            if (!pendingVDS.JobId.HasValue) {
                //Retrieve Cloud PRO OpenStack servers type from Aruba Cloud 
                var vdsOpenstackInfo = GetVDSOpenStackInfo(pendingVDS, readModelInterface, wsAdminService, wsEndUser, cloudUser);

                try {
                    //Create the new VDS OpenStack server
                    var cloudOpenStackServer = CreateServerOnCloud(pendingVDS, vdsOpenstackInfo, readModelInterface, modelInterface, wsAdminService, wsEndUser, cloudUser);

                    //exit from processing
                    return $"launched server creation job {cloudOpenStackServer.JobId} on Cloud for cloud-server-id: {cloudOpenStackServer.ServerId}. This server, if successfully created, will be evaded on Technorail in the next provisioning session.";
                }
                catch (DuplicatedServerCloudToBeDeletedException ex) {
                    //duplicated vm by job in error state case (vm deletion)
                    var msg = $"a server with name {ex.VM.Name} has been created on Cloud by a job terminated with errors ({ex.VM.JobId}) on {ex.VM.CreationDate} with cloud-server-id: {ex.VM.ServerId}. This server will be deleted on Cloud and a new server creation try will be executed in the next provisioning session (if you see this message for more wf sessions, maybe the deletion job on cloud is running yet, or there are problems with deletion job).";
                    throw new InvalidOperationException(msg, ex);
                }
                catch (DuplicatedServerCloudException ex) {
                    //duplicated vm case
                    return $"a server with name {ex.VM.Name} already exists on Cloud, created by job {ex.VM.JobId} on {ex.VM.CreationDate} with cloud-server-id: {ex.VM.ServerId}. This server will be evaded on Technorail in the next provisioning session.";
                }
            }

            //2nd step
            var jobStatus = TryToGetCreationServerJobStatus(pendingVDS.CloudServerId.Value, pendingVDS.JobId.Value, readModelInterface, wsAdminService, wsEndUser, cloudUser);
            if (jobStatus == VDSOpenStackJobStatus.Completed) {
                string migrationStatus = "";

                //Retrieve server data from cloud
                var vdsOpenStackServerFromCloud = readModelInterface.GetCloudVDSOpenStackServerDetails(pendingVDS.CloudServerId.Value, cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);

                //Fulfill the order on technorail platform
                if (pendingVDS.ArubaProducts.Any(p => p.ProductType == VDSOpenStackPendingProvisioning.ProductType.Server && !p.Evaso)) {

                    TryToEvadeFirstPurchaseOrderOnTechnorail(vdsOpenStackServerFromCloud, pendingVDS, readModelInterface, modelInterface, wsAdminService, wsEndUser, cloudUser);
                }

                //Set this request as processed and send activation email
                var clBackup = pendingVDS.ArubaProducts.FirstOrDefault(p => p.ProductType == VDSOpenStackPendingProvisioning.ProductType.CloudBackup);
                if (clBackup == null || (clBackup != null && (!string.IsNullOrEmpty(pendingVDS.CloudBackupUrl) || !string.IsNullOrEmpty(pendingVDS.CloudBackupUsername)))) 
                {
                    using (var trans = new TransactionScope()) {
                        //Send the user notification of new server activation
                        SendMailActivationServer(pendingVDS.Email, pendingVDS.OrderId.Value, pendingVDS.ArubaLogin, nomeCognomeOragioneSociale, vdsOpenStackServerFromCloud.IPAddress, vdsOpenStackServerFromCloud.Name, commLanguage);

                        //Set pending record in the queue as processed and cancel the pwd stored in the record
                        modelInterface.SetVDSOpenStackProvisioning_Processed(pendingVDS.PendingVDSOpenStackProvisioningId);

                        trans.Complete();
                    }

                    // CHECK MIGRATION:
                    try
                    {
                        int SD_MYDC_PAYMENTID_MIGRATION = ConfigurationManager.AppSettings["MYDC.PAYMENTID_MIGRATION"].ToInt();

                        bool isServerMigrated = modelInterface.MyDatacenterCheckMigration(pendingVDS.ServerId, SD_MYDC_PAYMENTID_MIGRATION);
                        if (isServerMigrated)
                        {
                            migrationStatus = "The server was migrated to MyDatacenter";
                        }
                    }
                    catch (Exception ex)
                    {
                        //Non è riuscito a migrare, ignoro.
                        migrationStatus = $"WRN: Server migration not completed: {ex.Message}";
                    }

                    return $"server successfully created on Cloud and evaded on Technorail.{(clBackup != null ? " Cloud Bakcup successfully evaded on Cloud and Technorail.": "")} Activation email has been sent. {migrationStatus}";
                }
                else 
                {
                    return $"server successfully created on Cloud and evaded on Technorail but need to wait for cloud backup provisioning before to send activation email to the customer.";
                }
            }
            else if (jobStatus == VDSOpenStackJobStatus.Error) {

                //Clear failed job data in the pending provisionings and exit for restart from 1st step in the next session
                modelInterface.SetVDSOpenStackProvisioning_JobId(pendingVDS.PendingVDSOpenStackProvisioningId, null, null);
                throw new InvalidOperationException($"server creation job {pendingVDS.JobId.Value} for cloud user {nv(cloudUser.Username)} was unsuccessfully terminated. Cloud server creation will be retrayed in the next provisioning session.");
            }

            //job is running yet, retry next session...
            return $"server creation job {nv(pendingVDS.JobId)} for cloud user {nv(cloudUser.Username)} is in the {jobStatus} status. The cloud server {nv(pendingVDS.CloudServerId)}, if successfully created, will be evaded in the next provisioning session.";
        }

        private string UpgradeServer(VDSOpenStackPendingProvisioning pendingVDS, TECHNO_SERV_ReadModelInterface readModelInterface, TECHNO_SERV_ModelInterface modelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, ReadModel.CloudUser cloudUser)
        {
            var vdsOpenStackServer = readModelInterface.GetValidVDSOpenStackServerDetails(pendingVDS.ServerId);
            var clServerId = vdsOpenStackServer.CloudServerId.Value;

            int? jobId;
            VDSOpenStackJobStatus? jobStatus;
            CloudOpenStackServerDetails vdsOpenStackServerFromCloud;
            var upgSession = GetUpgradeSessionType(clServerId, pendingVDS, readModelInterface, wsAdminService, wsEndUser, cloudUser, out jobId, out jobStatus, out vdsOpenStackServerFromCloud);

            switch (upgSession) {

                //Step 1: execute server power off on cloud 
                case UpgradeSessionType.ServerPowerOff:     //POWER-OFF PATH

                    modelInterface.PowerOffCloudVDSOpenStackServer(clServerId, cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);

                    //exit step 1
                    if (jobStatus == VDSOpenStackJobStatus.Error) {//check eventual previous power-off job tries in error state on cloud, in order to log and increment the retry counter if errors
                        throw new InvalidOperationException($"The server power-off job {nv(jobId)} for cloud user {nv(cloudUser.Username)} launched on previous wf session has been terminated with error state on cloud. A new power-off job on cloud has been launched for cloud-server-id: {clServerId}. This server, if successfully stopped, will be upgraded on Cloud in the next provisioning session.");
                    }

                    return $"launched server power-off job on cloud for cloud-server-id: {clServerId} for cloud-user {nv(cloudUser.Username)}. This server, if successfully stopped, will be upgraded on Cloud in the next provisioning session.";

                //Step 2: execute update on cloud  
                case UpgradeSessionType.EvadeServerOnCloud: //CLOUD SERVER FULLFILMENT PATH

                    //Retrieve Cloud PRO OpenStack servers type from Aruba Cloud 
                    var vdsOpenstackInfo = GetVDSOpenStackInfo(pendingVDS, readModelInterface, wsAdminService, wsEndUser, cloudUser);

                    //Execute upgrade on cloud
                    var result = modelInterface.UpdateCloudVDSOpenStackServer(clServerId, vdsOpenstackInfo.ID, cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);

                    //exit step 2
                    if (jobStatus == VDSOpenStackJobStatus.Error) {//check eventual previous upgrade job error state on cloud, in order to log and increment the retry counter if errors
                        throw new InvalidOperationException($"The server upgrade job {nv(jobId)} for cloud user {nv(cloudUser.Username)} launched on previous wf session has been terminated with error state on cloud. A new server upgrade job on cloud has been launched for cloud-server-id: {clServerId}. This server, if successfully upgraded, will be evaded on Technorail in the next provisioning session.");
                    }

                    return $"launched server upgrade job on cloud for cloud-server-id: {clServerId} for cloud-user {nv(cloudUser.Username)}. This server, if successfully upgraded, will be evaded on Technorail in the next provisioning session.";

                //Step 3: evade server on technorail and start
                case UpgradeSessionType.EvadeServerOnTechnorail: //TECHNORAIL FULLFILMENT PATH (vds-server and/or cl-backup) 

                    var updatedVDS = false;
                    var updatedClBackup = false;
                    using (var trans = new TransactionScope()) {

                        //save jobid 
                        if (jobId.HasValue) {
                            TryToSet_JobId_ServerID(jobId.Value, clServerId, pendingVDS, modelInterface);
                        }

                        if (vdsOpenStackServer.FlavorId != vdsOpenStackServerFromCloud.FlavorId) {

                            updatedVDS = true;

                            //save new updated server data on cloud (new flavorid) on db
                            modelInterface.SetVDSOpenStack(new DTO.VDSOpenStackServer(vdsOpenStackServerFromCloud, pendingVDS.ServerId, cloudUser.Username));
                        }

                        //Activate the server
                        modelInterface.EvadeVDSOpenStackOrder(pendingVDS.OrderId.Value);

                        //Creates an entry in the Cloud Backup provisioning queue
                        var cloudBackup = pendingVDS.ArubaProducts.FirstOrDefault(p => p.ProductType == VDSOpenStackPendingProvisioning.ProductType.CloudBackup && !p.Rinnovo && !p.Evaso);
                        if (cloudBackup != null) {
                            updatedClBackup = true;
                            modelInterface.EnqueueNewCloudBackupProvisioning(pendingVDS.ServerId, cloudBackup.ItemId, DTO.Enums.PendingDcServiceCloudBackupProvisioningType.Activation);
                        }

                        //Set pending record in the queue as processed and cancel the pwd stored in the record
                        modelInterface.SetVDSOpenStackProvisioning_Processed(pendingVDS.PendingVDSOpenStackProvisioningId);


                        trans.Complete();
                    }

                    //start the server
                    try {
                        if (vdsOpenStackServerFromCloud.ServerStatus == CloudServerStatus.Stopped) {
                            modelInterface.StartCloudVDSOpenStackServer(clServerId, cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);
                        }
                    }
                    catch { /*intentionally suppressed */}

                    return $"pending request successfully evaded on {(updatedVDS || updatedClBackup ? "Cloud and " : "")}Technorail: {(updatedVDS ? $" Upgraded on cloud with id: {clServerId} and job {nv(jobId)} to size {nv(pendingVDS.ArubaProducts.FirstOrDefault(p => p.ProductType == VDSOpenStackPendingProvisioning.ProductType.Server)?.ProductCode)}." : "")}{(updatedClBackup ? $" Evaded upgrade for Cloud Backup product on technorail to product-code {nv(pendingVDS.ArubaProducts.FirstOrDefault(p => p.ProductType == VDSOpenStackPendingProvisioning.ProductType.CloudBackup)?.ProductCode)} and enqueued for upgrade on Cloud" : "")}";

                case UpgradeSessionType.WaitForNextShutoOffSession:
                    return $"server power-off job {nv(jobId)} for cloud user {nv(cloudUser.Username)} is in the {nv(jobStatus)} status. The cloud server {clServerId}, if successfully stopped, will be upgraded on Cloud in the next provisioning session.";
                
                case UpgradeSessionType.WaitForNextUpgradeSession:
                default:
                    return $"server upgrade job {nv(jobId)} for cloud user {nv(cloudUser.Username)} is in the {nv(jobStatus)} status. The cloud server {clServerId}, if successfully upgraded, will be evaded on Technorail in the next provisioning session.";
            }
        }

        private string DeleteServer(VDSOpenStackPendingProvisioning pendingVDS, TECHNO_SERV_ReadModelInterface readModelInterface, TECHNO_SERV_ModelInterface modelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, ReadModel.CloudUser cloudUser)
        {
            var vdsOpenStackServer = readModelInterface.GetValidVDSOpenStackServerDetails(pendingVDS.ServerId);
            var clServerId = vdsOpenStackServer.CloudServerId.Value;

            int? jobId;
            VDSOpenStackJobStatus? jobStatus;
            var upgSession = GetDeleteServerSessionType(clServerId, pendingVDS, readModelInterface, wsAdminService, wsEndUser, cloudUser, out jobId, out jobStatus);

            switch (upgSession) {

                //Step 1: execute server power off on cloud 
                case DeleteServerSessionType.ServerPowerOff:     //POWER-OFF PATH

                    modelInterface.PowerOffCloudVDSOpenStackServer(clServerId, cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);

                    //exit step 1
                    if (jobStatus == VDSOpenStackJobStatus.Error) {//check eventual previous power-off job tries in error state on cloud, in order to log and increment the retry counter if errors
                        throw new InvalidOperationException($"The server power-off job {nv(jobId)} for cloud user {nv(cloudUser.Username)} launched on previous wf session has been terminated with error state on cloud. A new power-off job on cloud has been launched for cloud-server-id: {clServerId}. This server, if successfully stopped, will be Deleted on Cloud in the next provisioning session.");
                    }

                    return $"launched server power-off job on cloud for cloud-server-id: {clServerId} and cloud-user: {nv(cloudUser.Username)}. This server, if successfully stopped, will be Deleted on Cloud in the next provisioning session.";

                //Step 2: execute delete-server on cloud  
                case DeleteServerSessionType.EvadeServerOnCloud: //CLOUD SERVER FULLFILMENT PATH

                    //set deletion status on technorail
                    modelInterface.SetVDSOpenStackDeletionStatus(pendingVDS.ServerId);

                    //Retrieve Cloud PRO OpenStack servers type from Aruba Cloud 
                    var vdsOpenstackInfo = GetVDSOpenStackInfo(pendingVDS, readModelInterface, wsAdminService, wsEndUser, cloudUser);

                    //Execute deletion on cloud
                    var result = modelInterface.DeleteCloudVDSOpenStackServer(clServerId, cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);

                    //exit step 2
                    if (jobStatus == VDSOpenStackJobStatus.Error) {//check eventual previous delete-server job tries in error state on cloud, in order to log and increment the retry counter if errors
                        throw new InvalidOperationException($"The server deletion job {nv(jobId)} for cloud user {nv(cloudUser.Username)} launched on previous wf session has been terminated with error state on cloud. A new server deletion job on cloud has been launched for cloud-server-id: {clServerId}. This server, if successfully Deleted, will be evaded on Technorail in the next provisioning session.");
                    }

                    return $"launched server deletion job on cloud for cloud-server-id: {clServerId} and cloud-user: {nv(cloudUser.Username)}. This server, if successfully Deleted, will be evaded on Technorail in the next provisioning session.";

                //Step 3: evade server on technorail and start
                case DeleteServerSessionType.EvadeServerOnTechnorail: //TECHNORAIL FULLFILMENT PATH (vds-server and/or cl-backup) 
                case DeleteServerSessionType.EvadeServerOnTechnorail_Already_Cancelled:

                    var deletedVDS = upgSession == DeleteServerSessionType.EvadeServerOnTechnorail;
                    var deletedClBackup = false;
                    using (var trans = new TransactionScope()) {

                        //save jobid 
                        if (jobId.HasValue) {
                            TryToSet_JobId_ServerID(jobId.Value, clServerId, pendingVDS, modelInterface);
                        }

                        //Creates an entry in the Cloud Backup provisioning queue
                        var cloudBackup = pendingVDS.ArubaProducts.FirstOrDefault(p => p.ProductType == VDSOpenStackPendingProvisioning.ProductType.CloudBackup);
                        if (cloudBackup != null) {
                            deletedClBackup = true;
                            modelInterface.EnqueueNewCloudBackupProvisioning(pendingVDS.ServerId, cloudBackup.ItemId, DTO.Enums.PendingDcServiceCloudBackupProvisioningType.Delete);
                        }

                        //Set pending record in the queue as processed and cancel the pwd stored in the record
                        modelInterface.SetVDSOpenStackProvisioning_Processed(pendingVDS.PendingVDSOpenStackProvisioningId, upgSession == DeleteServerSessionType.EvadeServerOnTechnorail_Already_Cancelled ? "Attention! This server was already been cancelled on Cloud systems before execute WF Provisioning-deletion process." : null);

                        trans.Complete();
                    }

                    return $"pending request successfully evaded on {(deletedVDS || deletedClBackup ? "Cloud and " : "")}Technorail: {(deletedVDS ? $" Deleted on cloud with id {clServerId} and job {nv(jobId)}." : "")}{(deletedClBackup ? $" Enqueued Cloud Backup product on technorail for deleting on Cloud" : "")}{(upgSession == DeleteServerSessionType.EvadeServerOnTechnorail_Already_Cancelled ? " Attention! This server was already been cancelled on Cloud systems before execute WF Provisioning-deletion process." : "")}";

                case DeleteServerSessionType.WaitForNextShutoOffSession:
                    return $"server power-off job {nv(jobId)} for cloud user {nv(cloudUser.Username)} is in the {nv(jobStatus)} status. The cloud server {clServerId}, if successfully stopped, will be Deleted on Cloud in the next provisioning session.";

                case DeleteServerSessionType.WaitForNextDeleteSession:
                default:
                    return $"server deletion job {nv(jobId)} for cloud user {nv(cloudUser.Username)} is in the {nv(jobStatus)} status. The cloud server {clServerId}, if successfully Deleted, will be evaded on Technorail in the next provisioning session.";
            }
        }


        #region CreateNewServer logic
        private CloudOpenStackNewServer CreateServerOnCloud(VDSOpenStackPendingProvisioning pendingVDS, CloudOpenStackInfo vdsOpenstackInfo, TECHNO_SERV_ReadModelInterface readModelInterface, TECHNO_SERV_ModelInterface modelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, ReadModel.CloudUser cloudUser)
        {
            //Retrieve Cloud PRO Operating System ids from Aruba Cloud 
            var vdsOpenstackOS = GetVDSOpenStakOSTemplate(pendingVDS, readModelInterface, wsAdminService, wsEndUser, cloudUser);

            //decrypt password
            var pwd = GetVMPassword(pendingVDS);

            //create server
            try {

                var cloudOpenStackServer = TryToCreateCloudVDSOpenStackServer(pendingVDS, vdsOpenstackInfo, vdsOpenstackOS, pwd, modelInterface, readModelInterface, wsAdminService, wsEndUser, cloudUser);

                //store JobId & ServerId 
                TryToSet_JobId_ServerID(cloudOpenStackServer.JobId, cloudOpenStackServer.ServerId, pendingVDS, modelInterface);

                return cloudOpenStackServer;
            }
            catch (DuplicatedServerCloudToBeDeletedException) {
                throw;
            }
            catch (DuplicatedServerCloudException ex) {
                //saves jobid for duplicated servers exception cases
                TryToSet_JobId_ServerID(ex.VM.JobId, ex.VM.ServerId, pendingVDS, modelInterface);
                throw ex;
            }
        }

        private CloudOpenStackNewServer TryToCreateCloudVDSOpenStackServer(VDSOpenStackPendingProvisioning pendingVDS, CloudOpenStackInfo vdsOpenstackInfo, CloudHypervisorTemplate vdsOpenstackOS, string pwd, TECHNO_SERV_ModelInterface modelInterface, TECHNO_SERV_ReadModelInterface readModelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, CloudUser cloudUser)
        {
            try {
                return modelInterface.CreateCloudVDSOpenStackServer(vdsOpenstackInfo.ID, pendingVDS.ServerName, pwd, vdsOpenstackOS.ID, cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);
            }
            catch (WorkflowOperationException ex) {
                
                if (ex.MessageCode.Code == MessageCodesVDSOpenStack.ERR_CLOUD_CREATE_SERVER_DUPLICATEVM.Code) { 
                    //handle previous server creation on cloud gone bad on dedicated sever for system errors

                    var logs = readModelInterface.GetCloudVDSOpenStackLogs(cloudUser.ID, cloudUser.Username, null, null, null, wsEndUser, wsAdminService, false, ClientIP);
                    if(logs != null && logs.Count > 0) {
                        var log = logs.FirstOrDefault(l => l.OperationName == readModelInterface.GetCloudVDSOpenStackOperationName(VDSOpenStackJobType.ServerCreation) && l.ServerName == pendingVDS.ServerName);
                        if (log != null) {
                            var vm = new CloudOpenStackNewServer {
                                JobId = log.JobId,
                                ServerId = log.ServerId.Value,
                                Name = log.ServerName,
                                CreationDate = log.LogLastUpdateDate
                            };

                            if (log.Status != ServiceReferences.CloudWsEndUser.JobStatus.Error) {
                                throw new DuplicatedServerCloudException(vm);
                            }
                            else {

                                try {//delete the server on cloud
                                    modelInterface.DeleteCloudVDSOpenStackServer(log.ServerId.Value, cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);
                                }
                                catch { /*intentionally suppressed*/}
                                throw new DuplicatedServerCloudToBeDeletedException(vm);
                            }
                        }
                    }
                }
                throw ex;
            }
        }

        private void TryToEvadeFirstPurchaseOrderOnTechnorail(CloudOpenStackServerDetails vdsOpenStackServerFromCloud, VDSOpenStackPendingProvisioning pendingVDS, TECHNO_SERV_ReadModelInterface readModelInterface, TECHNO_SERV_ModelInterface modelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, ReadModel.CloudUser cloudUser)
        {
            using (var trans = new TransactionScope()) {

                //1. Save server data, username and userid on db
                modelInterface.SetVDSOpenStack(new DTO.VDSOpenStackServer(vdsOpenStackServerFromCloud, pendingVDS.ServerId, cloudUser.Username));

                //2. Activate the server
                modelInterface.EvadeVDSOpenStackOrder(pendingVDS.OrderId.Value);

                //3. Creates an entry in the Cloud Backup provisioning queue if any
                var cloudBackup = pendingVDS.ArubaProducts.FirstOrDefault(p => p.ProductType == VDSOpenStackPendingProvisioning.ProductType.CloudBackup && !p.Evaso);
                if (cloudBackup != null) 
                {
                    modelInterface.EnqueueNewCloudBackupProvisioning(pendingVDS.ServerId, cloudBackup.ItemId, DTO.Enums.PendingDcServiceCloudBackupProvisioningType.Activation);
                }

                trans.Complete();
            }
        }

        private static string GetVMPassword(VDSOpenStackPendingProvisioning pendingVDS)
        {
            string pwd;
            try {
                if (string.IsNullOrEmpty(pendingVDS.Secret)) {
                    throw new InvalidOperationException("password missing!");
                }
                pwd = pendingVDS.Secret.Decrypt();
            }
            catch (Exception ex) {
                throw new InvalidOperationException($"VM password error: {ex.Message}", ex);
            }

            return pwd;
        }

        private void SendMailActivationServer(string customerEmail, int orderId, string login, string nomeCognomeRagSociale, string ipAddress, string nomeServer, string commLanguage)
        {
            //var bckpInfoExist = !string.IsNullOrEmpty(backupUrl) && !string.IsNullOrEmpty(backupUsername);

            var parameters = new List<NTF.Parameter> {
                new NTF.Parameter("P:LOGIN", login),
                new NTF.Parameter("IDORDINE", orderId),
                new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeRagSociale),
                new NTF.Parameter("IPSERVER", ipAddress),
                new NTF.Parameter("NOMESERVER", nomeServer),
                //new NTF.Parameter("BACKUP_SECTION", bckpInfoExist ? "TRUE" : "FALSE"),
                //new NTF.Parameter("BACKUP_URL", backupUrl),
                //new NTF.Parameter("BACKUP_USERNAME", backupUsername)
            };

            if (!NTF.NotificationsCaller.IsNotificationSent(NTF.ServiceTypes.DCSERVICE, NTF.NotificationTypes.ConfAttivazioneVDS, orderId.ToString())) {

                var recipients = new List<NTF.Recipient> {
                    new NTF.Recipient(customerEmail, NTF.AddressTypes.Mail)
                };

                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.DCSERVICE,
                    notificationType: NTF.NotificationTypes.ConfAttivazioneVDS,
                    recipients: recipients,
                    parameters: parameters,
                    additionalInfo: new NTF.AdditionalInfo {
                        OrderID = orderId.ToString()
                    },
                    languageIsoCode: commLanguage
                );
            }

            var configCopyRecipients = ConfigurationManager.AppSettings["VDSOpenStack.mail.activation.address.to"];
            if (!string.IsNullOrEmpty(configCopyRecipients)) {

                var copyRecipients = configCopyRecipients.Split(';', ',').Where(r => !string.IsNullOrEmpty(r)).Select(r => new NTF.Recipient(r, NTF.AddressTypes.Mail)).ToList();
                NTF.NotificationsCaller.SendNotification (
                    serviceType: NTF.ServiceTypes.DCSERVICE,
                    notificationType: NTF.NotificationTypes.ConfAttivazioneVDS,
                    recipients: copyRecipients,
                    parameters: parameters,
                    languageIsoCode: commLanguage
                );
            }
        }

        #endregion CreateNewServer logic

        #region UpgradeServer logic

        enum UpgradeSessionType
        {
            ServerPowerOff,
            EvadeServerOnCloud,
            EvadeServerOnTechnorail,
            WaitForNextShutoOffSession,
            WaitForNextUpgradeSession
        };

        /// <summary>
        /// Returns upgrade session type and gets last executed jobid & status
        /// </summary>
        /// <param name="cloudServerId"></param>
        /// <param name="pendingVDS"></param>
        /// <param name="readModelInterface"></param>
        /// <param name="wsAdminService"></param>
        /// <param name="wsEndUser"></param>
        /// <param name="cloudUser"></param>
        /// <param name="evadeVDSOnCloud"></param>
        /// <param name="jobId"></param>
        /// <param name="jobStatus"></param>
        /// <returns></returns>
        private UpgradeSessionType GetUpgradeSessionType(int cloudServerId, VDSOpenStackPendingProvisioning pendingVDS, TECHNO_SERV_ReadModelInterface readModelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, CloudUser cloudUser, out int? jobId, out VDSOpenStackJobStatus? jobStatus, out CloudOpenStackServerDetails vdsOpenStackServerFromCloud)
        {
            jobId = null;
            jobStatus = null;

            //check if need to evade on cloud the server 
            var evadeVDSOnCloud = CheckIfNeedToEvadeVDSOnCloud(cloudServerId, pendingVDS, readModelInterface, wsAdminService, wsEndUser, cloudUser, out vdsOpenStackServerFromCloud);

            if (evadeVDSOnCloud) {

                //check server status
                if (vdsOpenStackServerFromCloud.ServerStatus == CloudServerStatus.Running) {

                    //check if there are running shutoff jobs now
                    if (vdsOpenStackServerFromCloud.ActiveJobs != null && vdsOpenStackServerFromCloud.ActiveJobs.Any(job => job.JobType == ReadModel.WsEndUser.Enums.CloudJobType.ShutOffComputeInstance)) {
                        return UpgradeSessionType.WaitForNextShutoOffSession; //retry next session
                    }

                    //retrieve last shutoff job executed and shutdown the server
                    var pwoffJobStatusInfo = TryToGetPowerOffServerJobStatus(cloudServerId, readModelInterface, wsAdminService, wsEndUser, cloudUser);
                    jobId = pwoffJobStatusInfo.JobId;
                    jobStatus = pwoffJobStatusInfo.JobStatus;
                    return UpgradeSessionType.ServerPowerOff;
                }
                else {//not running server

                    //check if there are running upgrade jobs now
                    if (vdsOpenStackServerFromCloud.ActiveJobs != null && vdsOpenStackServerFromCloud.ActiveJobs.Any(job => job.JobType == ReadModel.WsEndUser.Enums.CloudJobType.UpgradeComputeInstance)) {
                        return UpgradeSessionType.WaitForNextUpgradeSession; //retry next session
                    }

                    //retrieve last upgrade job executed and shutdown the server
                    var upgJobStatusInfo = TryToGetUpgradeServerJobStatus(cloudServerId, readModelInterface, wsAdminService, wsEndUser, cloudUser);
                    jobId = upgJobStatusInfo.JobId;
                    jobStatus = upgJobStatusInfo.JobStatus;

                    return UpgradeSessionType.EvadeServerOnCloud;
                }
            }
            else {
                //retrieve last upgrade job executed in the last 24 hours and evade on technorail (it's important avoid to check succeded status into linq expression in order to avoid wrong job that we may have if more upgrades for a given server occur in the same day)
                var logs = readModelInterface.GetCloudVDSOpenStackLogs(cloudUser.ID, cloudUser.Username, cloudServerId, null, null, wsEndUser, wsAdminService, true, ClientIP);
                var log = logs?.OrderByDescending(l => l.LogDate).FirstOrDefault(l => l.OperationName == readModelInterface.GetCloudVDSOpenStackOperationName(VDSOpenStackJobType.ServerUpgrade));
                if (log?.Status == ServiceReferences.CloudWsEndUser.JobStatus.Completed) {
                    jobId = log.JobId;
                    jobStatus = VDSOpenStackJobStatus.Completed;
                }
                else {
                    jobStatus = VDSOpenStackJobStatus.NotFound;
                }

                return UpgradeSessionType.EvadeServerOnTechnorail;
            }
        }

        /// <summary>
        /// Checks if you need to evade the server update on the cloud system. Evaluates whether a server size upgrade was requested in the order, or whether the server upgrade was already set up on the cloud
        /// </summary>
        /// <param name="cloudServerId"></param>
        /// <param name="pendingVDS"></param>
        /// <param name="readModelInterface"></param>
        /// <param name="wsAdminService"></param>
        /// <param name="wsEndUser"></param>
        /// <param name="cloudUser"></param>
        /// <param name="jobId"></param>
        /// <param name="jobStatus"></param>
        /// <param name="vdsOpenStackServerFromCloud"></param>
        /// <returns></returns>
        private bool CheckIfNeedToEvadeVDSOnCloud(int cloudServerId, VDSOpenStackPendingProvisioning pendingVDS, TECHNO_SERV_ReadModelInterface readModelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, CloudUser cloudUser, out CloudOpenStackServerDetails vdsOpenStackServerFromCloud)
        {
            
            vdsOpenStackServerFromCloud = readModelInterface.GetCloudVDSOpenStackServerDetails(cloudServerId, cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);

            //check if doesn't need to poweroff and update on cloud (backup upgrades)
            bool evadeVDSOnCloud = pendingVDS.ArubaProducts.Any(p => p.ProductType == VDSOpenStackPendingProvisioning.ProductType.Server);

            if (evadeVDSOnCloud) {
                //check if upgrade requested was already set on cloud systems or if doesn't need to poweroff and update on cloud (repricings)
                var newFlavorIdCode = GetOpenStackFlavorIdCode(pendingVDS.ArubaProducts, readModelInterface);
                if (vdsOpenStackServerFromCloud.FlavorIdentificationCode == newFlavorIdCode) {

                    evadeVDSOnCloud = false;
                }
            }

            return evadeVDSOnCloud;
        }

        #endregion UpgradeServer logic

        #region DeleteServer logic

        enum DeleteServerSessionType
        {
            ServerPowerOff,
            EvadeServerOnCloud,
            EvadeServerOnTechnorail,
            EvadeServerOnTechnorail_Already_Cancelled,
            WaitForNextShutoOffSession,
            WaitForNextDeleteSession
        };

        /// <summary>
        /// Returns upgrade session type and gets last executed jobid & status
        /// </summary>
        /// <param name="cloudServerId"></param>
        /// <param name="pendingVDS"></param>
        /// <param name="readModelInterface"></param>
        /// <param name="wsAdminService"></param>
        /// <param name="wsEndUser"></param>
        /// <param name="cloudUser"></param>
        /// <param name="evadeVDSOnCloud"></param>
        /// <param name="jobId"></param>
        /// <param name="jobStatus"></param>
        /// <returns></returns>
        private DeleteServerSessionType GetDeleteServerSessionType(int cloudServerId, VDSOpenStackPendingProvisioning pendingVDS, TECHNO_SERV_ReadModelInterface readModelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, CloudUser cloudUser, out int? jobId, out VDSOpenStackJobStatus? jobStatus)
        {

            //retrieve the check if need to evade on cloud the server 
            CloudOpenStackServerDetails vdsOpenStackServerFromCloud = null;
            var delJobStatusInfo = TryToGetDeleteServerJobStatus(cloudServerId, readModelInterface, wsAdminService, wsEndUser, cloudUser);
            jobId = delJobStatusInfo.JobId;
            jobStatus = delJobStatusInfo.JobStatus;

            if (jobStatus == VDSOpenStackJobStatus.NotFound) {
                
                try {
                
                    vdsOpenStackServerFromCloud = readModelInterface.GetCloudVDSOpenStackServerDetails(cloudServerId, cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);
                } catch(WorkflowOperationException wfex) { //check already deleted server case
                    
                    if (wfex.MessageCode.Code == MessageCodesVDSOpenStack.ERR_CLOUD_GET_SERVER_DETAILS__VM_ALREADY_CANCELLED.Code) {

                        delJobStatusInfo = TryToGetDeleteServerJobStatus(cloudServerId, readModelInterface, wsAdminService, wsEndUser, cloudUser, false, false, true);
                        jobId = delJobStatusInfo.JobId;
                        jobStatus = delJobStatusInfo.JobStatus;
                        return DeleteServerSessionType.EvadeServerOnTechnorail_Already_Cancelled;
                    }

                    throw wfex;
                }
            }

            if (vdsOpenStackServerFromCloud != null && vdsOpenStackServerFromCloud.ServerStatus == CloudServerStatus.Running) {

                //check if there are running shutoff jobs now
                if (vdsOpenStackServerFromCloud.ActiveJobs != null && vdsOpenStackServerFromCloud.ActiveJobs.Any(job => job.JobType == ReadModel.WsEndUser.Enums.CloudJobType.ShutOffComputeInstance)) {
                    return DeleteServerSessionType.WaitForNextShutoOffSession; //retry next session
                }

                //retrieve last shutoff job executed and shutdown the server
                var pwoffJobStatusInfo = TryToGetPowerOffServerJobStatus(cloudServerId, readModelInterface, wsAdminService, wsEndUser, cloudUser, false);
                jobId = pwoffJobStatusInfo.JobId;
                jobStatus = pwoffJobStatusInfo.JobStatus;

                return DeleteServerSessionType.ServerPowerOff;
            }
            else {//not running server

                switch (jobStatus) {//check delete job status

                    case VDSOpenStackJobStatus.Error:
                    case VDSOpenStackJobStatus.NotFound:
                        return DeleteServerSessionType.EvadeServerOnCloud;

                    case VDSOpenStackJobStatus.Completed:
                        return DeleteServerSessionType.EvadeServerOnTechnorail;

                    default:
                    case VDSOpenStackJobStatus.Running:
                        return DeleteServerSessionType.WaitForNextDeleteSession;
                }
            }
        }

        #endregion DeleteServer logic


        private CloudOpenStackInfo GetVDSOpenStackInfo(VDSOpenStackPendingProvisioning pendingVDS, TECHNO_SERV_ReadModelInterface readModelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, CloudUser cloudUser)
        {
            var flavorIdCode = GetOpenStackFlavorIdCode(pendingVDS.ArubaProducts, readModelInterface);

            if (CloudOpenStackInfo == null) {
                CloudOpenStackInfo = readModelInterface.GetCloudVDSOpenStackInfo(cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);
            }

            var vdsOpenstackInfo = CloudOpenStackInfo.Where(info => info.IdentificationCode == flavorIdCode);
            if (vdsOpenstackInfo == null || vdsOpenstackInfo.Count() == 0) {
                throw new InvalidOperationException($"Error retrieving OpenStack Flavors from Cloud: the {flavorIdCode} flavor identification-code hasn't been found.");
            }

            if (vdsOpenstackInfo.Count() > 1) {
                throw new InvalidOperationException($"Error retrieving OpenStack Flavors from Cloud: there are {vdsOpenstackInfo.Count()} flavors for {flavorIdCode} identification-code, it isn't possible to choice the right one.");
            }

            return vdsOpenstackInfo.First();
        }

        private CloudHypervisorTemplate GetVDSOpenStakOSTemplate(VDSOpenStackPendingProvisioning pendingVDS, TECHNO_SERV_ReadModelInterface readModelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, CloudUser cloudUser)
        {
            var osIdCode = GetOpenStackOSTemplateIdCode(pendingVDS.ArubaProducts, readModelInterface);

            if (CloudHypervisorTemplates == null) {
                CloudHypervisorTemplates = readModelInterface.GetCloudVDSOpenStackOSTemplates(cloudUser.ID, cloudUser.Username, wsEndUser, wsAdminService, ClientIP);
            }

            var vdsOpenstackOS = CloudHypervisorTemplates?.Where(templ => templ.IdentificationCode == osIdCode);
            if (vdsOpenstackOS == null || vdsOpenstackOS.Count() == 0) {
                throw new InvalidOperationException($"Error retrieving OS templates from Cloud: the {osIdCode} template hasn't been found.");
            }

            if (vdsOpenstackOS.Count() > 1) {
                throw new InvalidOperationException($"Error retrieving OS templates from Cloud: there are {vdsOpenstackOS.Count()} templates for {osIdCode} identification-code, it isn't possible to choice the right one.");
            }

            return vdsOpenstackOS.First();
        }


        #endregion provisioning logic


        #region cloud user handling

        /// <summary>
        /// Check if exists ARUSD user and if provisioning-type is Activation, creates it if not exists, else throws exception
        /// </summary>
        /// <param name="pendingVDS"></param>
        /// <param name="readModelInterface"></param>
        /// <param name="modelInterface"></param>
        /// <param name="wsAdminService"></param>
        /// <returns></returns>
        private ReadModel.CloudUser GetValidCloudUser(ReadModel.VDSOpenStackPendingProvisioning pendingVDS, TECHNO_SERV_ReadModelInterface readModelInterface, TECHNO_SERV_ModelInterface modelInterface, WsAdminClient wsAdminService)
        {
            //Check if exists ARUSD user (returns UserName and UserId, pwd will be a token returned by a given call carried on each WSEndUser api calling)
            var cloudUser = readModelInterface.GetCloudVDSOpenStackUserByLogin(pendingVDS.ArubaLogin, wsAdminService);
            if (cloudUser == null)
            {
                //if not exists and provisioning type is Activation creates...
                if (pendingVDS.ProvisioningType == ProvisioningType.Activation)
                {
                    cloudUser = modelInterface.CreateCloudVDSOpenStackCustomer(pendingVDS.ArubaLogin, wsAdminService);
                }
                else //else throw exception
                {
                    throw new Exception($"User {pendingVDS.ArubaLogin} not found on Cloud system.");
                }
            }

            return cloudUser;
        }
        #endregion cloud user handling

        #region mappings
        private string GetOpenStackFlavorIdCode(List<VDSOpenStackPendingProvisioning.ArubaProduct> arubaProducts, TECHNO_SERV_ReadModelInterface readModelInterface)
        {
            try
            {
                var flavorIdCode = GetMappingByType(VDSOpenStackPendingProvisioning.ProductType.Server, arubaProducts, readModelInterface);
                if (string.IsNullOrEmpty(flavorIdCode))
                {
                    string orderProductCodes = null;
                    try
                    {
                        orderProductCodes = string.Concat(arubaProducts.Select(p => p.ProductCode + ", "));
                        orderProductCodes = orderProductCodes?.Remove(orderProductCodes.LastIndexOf(','));
                }
                    catch { /*intentionally suppressed*/ }
                    throw new Exception($"There isn't any matching vds server product code in the ServerDedicati_VDSOpenStack_Mappings table. This is the list of product-codes (Technorail.Articoli.Codice) in the order: [{orderProductCodes ?? "NULL"}]");
                }

                return flavorIdCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Aruba VDS and Cloud OpenStack Server mapping failed", ex);
            }
        }

        private string GetOpenStackOSTemplateIdCode(List<VDSOpenStackPendingProvisioning.ArubaProduct> arubaProducts, TECHNO_SERV_ReadModelInterface readModelInterface)
        {
            try
            {
                var osIdCode = GetMappingByType(VDSOpenStackPendingProvisioning.ProductType.OS, arubaProducts, readModelInterface);
                if (string.IsNullOrEmpty(osIdCode))
                {

                    string osCode = null;
                    try
                    {
                        osCode = EvaluateOSMappingProductCode(arubaProducts);
                }
                    catch { /*intentionally suppressed*/ }

                    if (string.IsNullOrEmpty(osCode))
                    {
                        string orderProductCodes = null;
                        try
                        {
                            orderProductCodes = string.Concat(arubaProducts.Select(p => p.ProductCode + ", "));
                            orderProductCodes = orderProductCodes?.Remove(orderProductCodes.LastIndexOf(','));
                        }
                        catch { /*intentionally suppressed*/ }
                        throw new Exception($"There isn't any OS product code in the order. This is the list of product-codes (Technorail.Articoli.Codice) in the order: [{orderProductCodes ?? "NULL"}]");
                    }

                    throw new Exception($"The following OS product-code {osCode} (Technorail.Articoli.Codice) has not been mapped to any cloud OS product code in the ServerDedicati_VDSOpenStack_Mappings table");
                }

                return osIdCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Aruba VDS and Cloud OpenStack OS Templates mapping failed", ex);
            }
        }


        private string GetMappingByType(VDSOpenStackPendingProvisioning.ProductType productType, List<VDSOpenStackPendingProvisioning.ArubaProduct> arubaProducts, TECHNO_SERV_ReadModelInterface readModelInterface)
        {

            string mapping = null;

            //check if mappings already loaded else load
            if (Mappings == null || Mappings.Count == 0)
            {
                Mappings = readModelInterface.GetVDSOpenStackMappings();
            }

            //match the right product type from aruba products
            string productCode = null;
            if (productType == VDSOpenStackPendingProvisioning.ProductType.OS) {
                
                productCode = EvaluateOSMappingProductCode(arubaProducts);
            }
            else {

            var arubaProd = arubaProducts.SingleOrDefault(ap => ap.ProductType == productType);

                productCode = arubaProd?.ProductCode;
            }

            //returns the selected product
            if (!string.IsNullOrEmpty(productCode) && Mappings.ContainsKey(productCode))
            {
                mapping = Mappings[productCode];
            }

            return mapping;
        }

        private string EvaluateOSMappingProductCode(List<VDSOpenStackPendingProvisioning.ArubaProduct> arubaProducts)
        {
            var arubaProd = arubaProducts.SingleOrDefault(ap => ap.ProductType == VDSOpenStackPendingProvisioning.ProductType.OS);

            var productCode = arubaProd?.ProductCode;

            //manages pair OS/DbLicense
                arubaProd = arubaProducts.SingleOrDefault(ap => ap.ProductType == VDSOpenStackPendingProvisioning.ProductType.DBLicense);
                if (arubaProd != null)
                {
                    productCode = $"{productCode}_{arubaProd.ProductCode}";
                }

            return productCode;
            }
        #endregion mappings

        #region api bound to job calls handling

        private readonly int apiCallsMaxRetry = 1;

        private void TryToSet_JobId_ServerID(int jobId, int cloudServerId, VDSOpenStackPendingProvisioning pendingVDS, TECHNO_SERV_ModelInterface modelInterface)
        {
            try {

                modelInterface.SetVDSOpenStackProvisioning_JobId(pendingVDS.PendingVDSOpenStackProvisioningId, jobId, cloudServerId);
            }
            catch (Exception ex) {

                throw new Exception($"TechnoServModelInterface.SetVDSOpenStackProvisioning_JobId failed - Cloud server {cloudServerId} created by job {jobId}, but errors in storing cloud server data. The rescue of these data and their storing will be retried in the next WF scheduled session.", ex);
            }
        }

        private VDSOpenStackJobStatus TryToGetCreationServerJobStatus(int cloudServerId, int jobId, TECHNO_SERV_ReadModelInterface readModelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, CloudUser cloudUser)
        {
            return TryToGetJobStatus(cloudServerId, jobId, VDSOpenStackJobType.ServerCreation, readModelInterface, wsAdminService, wsEndUser, cloudUser, false, true, false)?.JobStatus ?? VDSOpenStackJobStatus.NotFound;
        }

        private VDSOpenStackJobStatusInfo TryToGetUpgradeServerJobStatus(int cloudServerId, TECHNO_SERV_ReadModelInterface readModelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, CloudUser cloudUser, bool checkLastJobStatus = true)
        {
            return TryToGetJobStatus(cloudServerId, null, VDSOpenStackJobType.ServerUpgrade, readModelInterface, wsAdminService, wsEndUser, cloudUser, checkLastJobStatus, false);
        }

        private VDSOpenStackJobStatusInfo TryToGetDeleteServerJobStatus(int cloudServerId, TECHNO_SERV_ReadModelInterface readModelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, CloudUser cloudUser, bool checkRunningJobs = true, bool checkLastJobStatus = true, bool getLast24HoursLogs = true)
        {
            return TryToGetJobStatus(cloudServerId, null, VDSOpenStackJobType.ServerDeletion, readModelInterface, wsAdminService, wsEndUser, cloudUser, checkLastJobStatus, checkRunningJobs, getLast24HoursLogs);
        }

        /// <summary>
        /// Returns the status of last power-off job executed on cloud or not found (managing accidental restart of the server case)
        /// </summary>
        /// <param name="cloudServerId"></param>
        /// <param name="readModelInterface"></param>
        /// <param name="wsAdminService"></param>
        /// <param name="wsEndUser"></param>
        /// <param name="cloudUser"></param>
        /// <returns></returns>
        private VDSOpenStackJobStatusInfo TryToGetPowerOffServerJobStatus(int cloudServerId, TECHNO_SERV_ReadModelInterface readModelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, CloudUser cloudUser, bool checkRunningJobs = true)
        {
            var jobStatusInfo = TryToGetJobStatus(cloudServerId, null, VDSOpenStackJobType.ServerStop, readModelInterface, wsAdminService, wsEndUser, cloudUser, false, checkRunningJobs);
            return jobStatusInfo;
        }

        private VDSOpenStackJobStatusInfo TryToGetJobStatus(int cloudServerId, int? jobId, VDSOpenStackJobType? jobType, TECHNO_SERV_ReadModelInterface readModelInterface, WsAdminClient wsAdminService, WsEndUserClient wsEndUser, CloudUser cloudUser, bool checkLastJobStatus = false, bool checkRunningJobs = true, bool getLast24HoursLogs = true)
        {
            var retry = 0;
            VDSOpenStackJobStatusInfo cloudJobStatus = null;
            do {
                if (jobId.HasValue) {
                    var status = readModelInterface.GetCloudVDSOpenStackJobStatus(jobId.Value, cloudUser.ID, cloudUser.Username, cloudServerId, ClientIP, null, null, wsEndUser, wsAdminService, getLast24HoursLogs);
                    if(status.HasValue) {
                        cloudJobStatus = new VDSOpenStackJobStatusInfo {
                            JobId = jobId.Value,
                            JobStatus = status.Value
                        };
                    }
                }
                else if (jobType.HasValue) {
                    cloudJobStatus = readModelInterface.GetCloudVDSOpenStackJobStatus(cloudServerId, jobType.Value, cloudUser.ID, cloudUser.Username, ClientIP, null, null, wsEndUser, wsAdminService, checkLastJobStatus, checkRunningJobs, getLast24HoursLogs);
                }
                else {
                    throw new InvalidOperationException("TryToGetJobStatus failed: invalid jobId and jobType arguments (both are null values).");
                }

                if (cloudJobStatus == null || cloudJobStatus.JobStatus == VDSOpenStackJobStatus.Error) {
                    break;
                }
            } while (cloudJobStatus.JobStatus != VDSOpenStackJobStatus.Completed && retry++ < apiCallsMaxRetry);

            return cloudJobStatus ?? new VDSOpenStackJobStatusInfo {
                JobId = jobId,
                JobStatus = VDSOpenStackJobStatus.NotFound
            }; 
        }

        #endregion api bound to job calls handling

        #region utils/service
        private string nv(object data) => data?.ToString() ?? "NULL";
        private string nv(DateTime? data) => data?.ToString("yyy-MM-dd HH:mm:ss") ?? "NULL";

        private string GetAllExcMessage(Exception exc) {

            return $"{exc.Message}{(exc.InnerException != null ? $" - Inner exc details: {GetAllExcMessage(exc.InnerException)}" : "")}";
        }

        #endregion utils/service
    }

    [Serializable]
    internal class DuplicatedServerCloudException : Exception
    {
        public CloudOpenStackNewServer VM { get; set; }
        public DuplicatedServerCloudException(CloudOpenStackNewServer vm)
        {
            VM = vm;
        }
    }

    [Serializable]
    internal class DuplicatedServerCloudToBeDeletedException : DuplicatedServerCloudException
    {
        public DuplicatedServerCloudToBeDeletedException(CloudOpenStackNewServer vm) : base (vm)
        {
        }
    }
}
