namespace Aruba
{
    public class MessageCodesVDSOpenStack
    {

        public static MessageCode VDSOPENSTACK_DATA_REQUIRED = new MessageCode("VDSOPENSTACK_DATA_REQUIRED", "data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VDSOPENSTACK_SERVERID_REQUIRED = new MessageCode("VDSOPENSTACK_SERVERID_REQUIRED", "Service id is required.", MessageCode.enMessageType.Error);
        public static MessageCode VDSOPENSTACK_INVALID_SERVER = new MessageCode("VDSOPENSTACK_INVALID_SERVER", "VDSOpenStack server {0} doesn't exist or not evaded.", MessageCode.enMessageType.Error);
        public static MessageCode VDSOPENSTACK_UNAUTHORIZED_USER = new MessageCode("VDSOPENSTACK_UNAUTHORIZED_USER", "Unhoutorized access to VDSOpenStack server {0} for UserId {1}.", MessageCode.enMessageType.Error);
        public static MessageCode VDSOPENSTACK_SERVERNAME_REQUIRED = new MessageCode("VDSOPENSTACK_SERVERNAME_REQUIRED", "Cloud server name is required.", MessageCode.enMessageType.Error);
        public static MessageCode VDSOPENSTACK_INVALID_DATETIME = new MessageCode("VDSOPENSTACK_INVALID_DATETIME", "End date cannot be lower than start date.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_VDSOPENSTACK_API_START_SERVER = new MessageCode("ERR_VDSOPENSTACK_API_START_SERVER", "Error while trying to trigger WF to start openstack server {0} on Cloud VM", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_API_STOP_SERVER = new MessageCode("ERR_VDSOPENSTACK_API_STOP_SERVER", "Error while trying to trigger WF to shutdown openstack server {0} on Cloud VM", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_API_POWEROFF_SERVER = new MessageCode("ERR_VDSOPENSTACK_API_POWEROFF_SERVER", "Error while trying to trigger WF to force shutdown openstack server {0} on cloud VM", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_API_RENAME_SERVER = new MessageCode("ERR_VDSOPENSTACK_API_RENAME_SERVER", "Error while trying to trigger WF to rename openstack server {0} on cloud VM", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_API_GET_NET_METRICS = new MessageCode("ERR_VDSOPENSTACK_API_GET_NET_METRICS", "Error while trying to get net metrics of openstack server {0} on cloud VM in the interval from {1} to {2} ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_API_REQUEST_REMOTE_ACCESS_URL = new MessageCode("ERR_VDSOPENSTACK_API_REQUEST_REMOTE_ACCESS_URL", "Error while trying to submit a request in order to get remote access url of openstack server {0} on cloud VM", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_API_GET_REMOTE_ACCESS_URL = new MessageCode("ERR_VDSOPENSTACK_API_GET_REMOTE_ACCESS_URL", "Error while trying to get remote access url of openstack server {0} on cloud VM", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_API_GET_SERVER_DETAILS = new MessageCode("ERR_VDSOPENSTACK_API_GET_SERVER_DETAILS", "Error while trying to get server details of openstack server {0} on cloud VM", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_API_GET_SERVER_STATUS = new MessageCode("ERR_VDSOPENSTACK_API_GET_SERVER_STATUS", "Error while trying to get status of openstack server {0} on cloud VM", MessageCode.enMessageType.Error);

        public static MessageCode ERR_VDSOPENSTACK_WF_PROVISIONING = new MessageCode("ERR_VDSOPENSTACK_WF_PROVISIONING", "Error while provisioning VDS OpenStack server", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_WF_DEPROVISIONING = new MessageCode("ERR_VDSOPENSTACK_WF_DEPROVISIONING", "Error while evaluating if expired VDS OpenStack server has to be deprovisioned", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_WF_CANCELPASSWORD = new MessageCode("ERR_VDSOPENSTACK_WF_CANCELPASSWORD", "Error trying to cancel password for VDS OpenStack servers activation pending requests", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_WF_CANCELPASSWORD_DETAIL = new MessageCode("ERR_VDSOPENSTACK_WF_CANCELPASSWORD_DETAIL", "Error trying to clear Terces field and removing VDS OpenStack server {0} activation pending request from queue (see cancelled order {1}). Reason: {2}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_VDSOPENSTACK_WF_STARTSERVER = new MessageCode("ERR_VDSOPENSTACK_WF_STARTSERVER", "Error while starting VDS OpenStack server on Cloud VM", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_WF_POWEROFFSERVER = new MessageCode("ERR_VDSOPENSTACK_WF_POWEROFFSERVER", "Error while forcing shutodown VDS OpenStack server on Cloud VM", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_WF_RENAMESERVER = new MessageCode("ERR_VDSOPENSTACK_WF_RENAMESERVER", "Error while renaming VDS OpenStack server on Cloud VM", MessageCode.enMessageType.Error);
        public static MessageCode ERR_VDSOPENSTACK_WF_STOPSERVER = new MessageCode("ERR_VDSOPENSTACK_WF_STOPSERVER", "Error while shutdown VDS OpenStack server on Cloud VM", MessageCode.enMessageType.Error);

        #region Cloud Web Api messages
        public static MessageCode ERR_CLOUD_CREATE_CUSTOMER_USER = new MessageCode("ERR_CLOUD_CREATE_CUSTOMER_USER", "Error while creating a new customer with Aruba login {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_OPENSTACK_FLAVOR = new MessageCode("ERR_CLOUD_GET_OPENSTACK_FLAVOR", "Error while getting Cloud OpenStack flavors with languageId {0} and flavorId {1}. Details: '{2}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_HYPERVISOR_TEMPLATES = new MessageCode("ERR_CLOUD_GET_HYPERVISOR_TEMPLATES", "Error while getting Cloud Hypervisor templates with tags {0} and HypervisorType {1}. Details: '{2}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_HYPERVISOR_DETAILS = new MessageCode("ERR_CLOUD_GET_HYPERVISOR_DETAILS", "Error while getting Cloud Hypervisor details with HypervisorType {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CREATE_SERVER = new MessageCode("ERR_CLOUD_CREATE_SERVER", "Error while creating new Cloud server with openstackFlavorId {0} and serverName {1}. Details: '{2}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_CREATE_SERVER_DUPLICATEVM = new MessageCode("ERR_CLOUD_CREATE_SERVER_DUPLICATEVM", "Error while creating new Cloud server with openstackFlavorId {0} and serverName {1}. Details: '{2}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_DELETE_SERVER = new MessageCode("ERR_CLOUD_DELETE_SERVER", "Error while deleting a Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_REMOVE_IPADDRESS = new MessageCode("ERR_CLOUD_REMOVE_IPADDRESS", "Error while removing an ip address resource with Id {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_START_SERVER = new MessageCode("ERR_CLOUD_START_SERVER", "Error while starting a Cloud server with serverId  {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_START_SERVER_ALREADY_RUNNING = new MessageCode("ERR_CLOUD_START_SERVER_ALREADY_RUNNING", "Error while starting a Cloud server with serverId  {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_START_SERVER_ALREADY_ENQUEUED = new MessageCode("ERR_CLOUD_START_SERVER_ALREADY_ENQUEUED", "Error while starting a Cloud server with serverId  {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_START_SERVER_STOPPINGJOB_ALREADY_ENQUEUED = new MessageCode("ERR_CLOUD_START_SERVER_STOPPINGJOB_ALREADY_ENQUEUED", "Error while starting a Cloud server with serverId  {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_STOP_SERVER = new MessageCode("ERR_CLOUD_STOP_SERVER", "Error while shutdown a Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_STOP_SERVER_ALREADY_STOPPED = new MessageCode("ERR_CLOUD_STOP_SERVER_ALREADY_STOPPED", "Error while shutdown a Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_STOP_SERVER_ALREADY_ENQUEUED = new MessageCode("ERR_CLOUD_STOP_SERVER_ALREADY_ENQUEUED", "Error while shutdown a Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_STOP_SERVER_STARTINGJOB_ALREADY_ENQUEUED = new MessageCode("ERR_CLOUD_STOP_SERVER_STARTINGJOB_ALREADY_ENQUEUED", "Error while shutdown a Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_POWEROFF_SERVER = new MessageCode("ERR_CLOUD_POWEROFF_SERVER", "Error while forcing a shutdown of a Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_POWEROFF_SERVER_ALREADY_STOPPED = new MessageCode("ERR_CLOUD_POWEROFF_SERVER_ALREADY_STOPPED", "Error while forcing a shutdown of a Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_POWEROFF_SERVER_ALREADY_ENQUEUED = new MessageCode("ERR_CLOUD_POWEROFF_SERVER_ALREADY_ENQUEUED", "Error while forcing a shutdown of a Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_POWEROFF_SERVER_STARTINGJOB_ALREADY_ENQUEUED = new MessageCode("ERR_CLOUD_POWEROFF_SERVER_STARTINGJOB_ALREADY_ENQUEUED", "Error while forcing a shutdown of a Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_RENAME_SERVER = new MessageCode("ERR_CLOUD_RENAME_SERVER", "Error while renaming a Cloud server with serverId {0} and server name {1}. Details: '{2}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_SERVER_NETMETRICS = new MessageCode("ERR_CLOUD_GET_SERVER_NETMETRICS", "Error while getting net metrics for Cloud server with serverId {0} in the interval from {1} to {2}. Details: '{3}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_REQUEST_REMOTE_ACCESS_URL = new MessageCode("ERR_CLOUD_REQUEST_REMOTE_ACCESS_URL", "Error while requesting remote access url for Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_REMOTE_ACCESS_URL = new MessageCode("ERR_CLOUD_GET_REMOTE_ACCESS_URL", "Error while getting remote access url for Cloud server with requestId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_SERVER_DETAILS = new MessageCode("ERR_CLOUD_GET_SERVER_DETAILS", "Error while getting server details for Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_SERVER_DETAILS__EXCEPTION = new MessageCode("ERR_CLOUD_GET_SERVER_DETAILS", "Error while getting server details for Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_SERVER_DETAILS__VM_ALREADY_CANCELLED = new MessageCode("ERR_CLOUD_GET_SERVER_DETAILS__VM_ALREADY_CANCELLED", "Error while getting server details for Cloud server with serverId {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_CURRENT_JOBS = new MessageCode("ERR_CLOUD_GET_CURRENT_JOBS", "Error while getting currently executing jobs list for Cloud user {0}. Details: '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUD_GET_LOGS = new MessageCode("ERR_CLOUD_GET_LOGS", "Error while logs list for Cloud user {0}, serverId {1} and date from {2} to {3}. Details: '{4}'", MessageCode.enMessageType.Error);
        #endregion Cloud Web Api messages
    }
}