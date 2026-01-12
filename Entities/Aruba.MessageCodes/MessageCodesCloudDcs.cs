using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesCloudDcs
    {
        /* GENERIC ERRORS */
        public static MessageCode ERR_CLOUDDCS_GENERIC = new MessageCode("ERR_CLOUDDCS_GENERIC", "An error has occurred", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_USERNAME_MISSING = new MessageCode("ERR_CLOUDDCS_USERNAME_MISSING", "Username is missing", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_LOGINID_MISSING = new MessageCode("ERR_CLOUDDCS_LOGINID_MISSING", "LoginId is missing", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SERVICE_NOTFOUND = new MessageCode("NOT_FOUND", "Service {0} not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_PRICELIST_NOTFOUND = new MessageCode("PRICELIST_NOT_FOUND", "Current pricelist not found for User", MessageCode.enMessageType.Error);

        /* CROSS SERVICE */
        public static MessageCode ERR_CLOUDDCS_SETCUSTOMNAME_INVALID_LENGTH = new MessageCode("ERR_CLOUDDCS_SETCUSTOMNAME_INVALID_LENGTH", "Invalid lenght of customName", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_REVERSEDNS_NOTFOUND = new MessageCode("ERR_CLOUDDCS_REVERSEDNS_NOTFOUND", "Unable to find Reverse Dns entry for the service {0}", MessageCode.enMessageType.Error);

        /* SERVER */
        public static MessageCode ERR_CLOUDDCS_SERVER_NOTFOUND = new MessageCode("NOT_FOUND", "Server {0} is inactive or doesn't exist", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SERVER_INVALID_PARAMETERS = new MessageCode("ERR_CLOUDDCS_INVALID_PARAMETERS", "Parameter [{0}] value is invalid: {1}", MessageCode.enMessageType.Error);

        /* FIREWALL */
        public static MessageCode ERR_CLOUDDCS_FIREWALL_NOTFOUND = new MessageCode("NOT_FOUND", "Firewall {0} is inactive or doesn't exist", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_FIREWALL_INVALID_PARAMETERS = new MessageCode("ERR_CLOUDDCS_INVALID_PARAMETERS", "Parameter [{0}] value is invalid: {1}", MessageCode.enMessageType.Error);

        /* SWITCH */
        public static MessageCode ERR_CLOUDDCS_SWITCH_NOTFOUND = new MessageCode("NOT_FOUND", "Switch {0} is inactive or doesn't exist", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWITCH_INVALID_PARAMETERS = new MessageCode("ERR_CLOUDDCS_INVALID_PARAMETERS", "Parameter [{0}] value is invalid: {1}", MessageCode.enMessageType.Error);

        /* SWAAS */
        public static MessageCode ERR_CLOUDDCS_SWAAS_NOTFOUND = new MessageCode("NOT_FOUND", "SWAAS {0} is inactive or doesn't exist", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SERVICE_INACTIVE = new MessageCode("ERR_CLOUDDCS_SERVICE_INACTIVE", "The requested service {0} of type {1} is not active or does not exist.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_FRIENDLYNAME_LENGTH = new MessageCode("ERR_CLOUDDCS_SWAAS_FRIENDLYNAME_LENGTH", "The friendly name requested is too long", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_INVALID_PARAMETERS = new MessageCode("ERR_CLOUDDCS_INVALID_PARAMETERS", "Parameter [{0}] value is invalid: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_GETVIRTUALNETWORKS = new MessageCode("ERR_CLOUDDCS_SWAAS_GETVIRTUALNETWORKS", "Error when trying to get virtual networks for switch: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_NOTSWAAS = new MessageCode("ERR_CLOUDDCS_SWAAS_NOTSWAAS", "Switch {0} is not a SWAAS", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_POSTVIRTUALNETWORK = new MessageCode("ERR_CLOUDDCS_SWAAS_POSTVIRTUALNETWORK", "Error when trying to create virtual network '{0}' from switch: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_UPDATEVIRTUALNETWORK_FRIENDLYNAME = new MessageCode("ERR_CLOUDDCS_SWAAS_UPDATEVIRTUALNETWORK_FRIENDLYNAME", "Error when trying to update virtual network '{0}' friendlyName:'{1}' from switch: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_DELETEVIRTUALNETWORK = new MessageCode("ERR_CLOUDDCS_SWAAS_DELETEVIRTUALNETWORK", "Error when trying to delete virtual network '{0}' from switch: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_GETALLRESOURCES = new MessageCode("ERR_CLOUDDCS_SWAAS_GETALLRESOURCES", "Error when trying to get all resources from switch: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_VIRTUALNETWORKLOCKED = new MessageCode("ERR_CLOUDDCS_SWAAS_VIRTUALNETWORKLOCKED", "Error trying to delete or create a resource from virtual network {0} and from switch {1}. At least one resource is in a transitory status", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_POSTVIRTUALNETWORKRESOURCE = new MessageCode("ERR_CLOUDDCS_SWAAS_POSTVIRTUALNETWORKRESOURCE", "Error when trying to create a resource '{0}' from virtual network {1} and from switch: {2} and dedicated server: {3}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_DELETEVIRTUALNETWORKRESOURCE = new MessageCode("ERR_CLOUDDCS_SWAAS_DELETEVIRTUALNETWORKRESOURCE", "Error when trying to delete resource '{0}' from virtual network {1} and from switch: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_GETSERVICESWITHREGION = new MessageCode("ERR_CLOUDDCS_SWAAS_GETSERVICESWITHREGION", "Error when trying to get services with region for login {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_VIRTUALNETWORKNOTEXISTS = new MessageCode("ERR_CLOUDDCS_SWAAS_VIRTUALNETWORKNOTEXISTS", "Error when trying to retrieve virtual network {0}, from switch {1}. Virtual network does not exist or not active", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_FRIENDLYNAME_ALREADYUSED = new MessageCode("ERR_CLOUDDCS_SWAAS_FRIENDLYNAME_ALREADYUSED", "friendly name {0} already used for switch {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_MAXAVAILABILITYREACHED = new MessageCode("ERR_CLOUDDCS_SWAAS_MAXAVAILABILITYREACHED", "Max availability reached for switch {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_RESOURCEFRIENDLYNAME_ALREADYUSED = new MessageCode("ERR_CLOUDDCS_SWAAS_RESOURCEFRIENDLYNAME_ALREADYUSED", "Resource friendly name {0} already used for switch {1} in virtual network {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SWAAS_PODFAILS = new MessageCode("ERR_CLOUDDCS_SWAAS_PODFAILS", "Error getting POD for server {0}", MessageCode.enMessageType.Error);

        /* SMART STORAGE */
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_NOTFOUND = new MessageCode("NOT_FOUND", "Switch {0} is inactive or doesn't exist", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_INVALID_PARAMETERS = new MessageCode("ERR_CLOUDDCS_INVALID_PARAMETERS", "Parameter [{0}] value is invalid: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_COMMUNICATION = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_COMMUNICATION", "Cannot reach internal interface for service {0}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_GETSERVICES_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_GETSERVICES_FAILED", "Cannot retrieve box storage services status.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_GETCONFIGURATION_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_GETCONFIGURATION_FAILED", "Cannot retrieve box storage configuration.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_GETDISKINFO_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_GETDISKINFO_FAILED", "Cannot retrieve box storage disk information.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_GETSMARTFOLDERS_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_GETSMARTFOLDERS_FAILED", "Cannot retieve box storage Smart folders", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_GETSNAPSHOTSINFO_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_GETSNAPSHOTSINFO_FAILED", "Cannot retieve box storage Snapshots data", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_GETSNAPSHOTS_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_GETSNAPSHOTS_FAILED", "Cannot retieve box storage Snapshots", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_GETSNAPSHOTTASKS_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_GETSNAPSHOTTASKS_FAILED", "retieve box storage Snapshot Tasks", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_CREATESMARTFOLDER_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_CREATESMARTFOLDER_FAILED", "Cannot create new Smart folder", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_DELETESMARTFOLDER_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_DELETESMARTFOLDER_FAILED", "Cannot delete the Smart folder requested", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_CREATESNAPSHOT_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_CREATESNAPSHOT_FAILED", "Cannot create new snapshot", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_RESTORESNAPSHOT_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_RESTORESNAPSHOT_FAILED", "Cannot restore the snapshot requested", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_CREATESNAPSHOTTASK_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_CREATESNAPSHOTTASK_FAILED", "Cannot create new snapshot task", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_DELETESNAPSHOT_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_DELETESNAPSHOT_FAILED", "Cannot delete the snapshot requested", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_DELETESNAPSHOTTASK_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_DELETESNAPSHOTTASK_FAILED", "Cannot delete the snapshot task requested", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_ENABLESNAPSHOTTASK_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_ENABLESNAPSHOTTASK_FAILED", "Cannot enable the snapshot task requested", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_SETPASSWORD_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_SETPASSWORD_FAILED", "Unable to set the new password", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_SETPASSWORD_INVALID = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_SETPASSWORD_INVALID", "The password complexity doesn't match the minimum requirement", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_DETAIL_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_DETAIL_FAILED", "Cannot retrieve box storage details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_GETSTATS_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_GETSTATS_FAILED", "Cannot retrieve box storage stats.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_REVOKE_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_REVOKE_FAILED", "Unable to revoke - spianare the service {0}, type {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_ENABLESERVICE_FAILED = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_ENABLESERVICE_FAILED", "Error encountered while enabling or disabling box storage service.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_ENABLESERVICE_INPROGRESS = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_ENABLESERVICE_INPROGRESS", "Another operation currently in progress", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_DELETESMARTFOLDER_BUSY = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_DELETESMARTFOLDER_BUSY", "Delete Smart folder failed: currently busy (probably WEBDAV not disabled)", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_CREATESMARTFOLDER_OUTOFSPACE = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_CREATESMARTFOLDER_OUTOFSPACE", "Create Smart folder failed: out of space", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SMARTSTORAGE_CREATESNAPSHOT_OUTOFSPACE = new MessageCode("ERR_CLOUDDCS_SMARTSTORAGE_CREATESNAPSHOT_OUTOFSPACE", "Create snapshot failed: out of space", MessageCode.enMessageType.Error);


        /*** WFCloudDcsServerPostReboot ***/
        public static MessageCode ERR_CLOUDDCS_SERVER_REBOOT_MANAGED = new MessageCode("ERR_CLOUDDCS_SERVER_REBOOT_MANAGED", "Managed Server cannot be rebooted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SERVER_REBOOT_WEBMATRIX = new MessageCode("ERR_CLOUDDCS_SERVER_REBOOT_WEBMATRIX", "WebMatrix Server cannot be rebooted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SERVER_REBOOT_OFFLINE = new MessageCode("ERR_CLOUDDCS_SERVER_REBOOT_OFFLINE", "Offline Server cannot be rebooted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SERVER_REBOOT_REBOOT_IN_PROGRESS = new MessageCode("ERR_CLOUDDCS_SERVER_REBOOT_REBOOT_IN_PROGRESS", "Server is already rebooting.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SERVER_REBOOT_SERVICE_EXPIRED = new MessageCode("ERR_CLOUDDCS_SERVER_REBOOT_SERVICE_EXPIRED", "Expired server cannot be rebooted.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SERVER_REBOOT_CLIENTIP_MISSING = new MessageCode("ERR_CLOUDDCS_SERVER_REBOOT_CLIENTIP_MISSING", "Client IP has not been specified", MessageCode.enMessageType.Error);

        /*** WFCloudDcsActivateARU ***/
        public static MessageCode ERR_CLOUDDCS_ACTIVATE_ARU = new MessageCode("ERR_CLOUDDCS_ACTIVATE_ARU", "Workflow failed to check multiorders and activate ARU in CloudComputing with error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_CHECKANDMAP_LOGIN_TO_ARU = new MessageCode("ERR_CLOUDDCS_CHECKANDMAP_LOGIN_TO_ARU", "Workflow failed to check and create ARU record in CloudComputing with error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SETCLOUDDCSUSERNAME = new MessageCode("ERR_CLOUDDCS_SETCLOUDDCSUSERNAME", "Workflow failed with error: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_SERVICENOTMAPPED = new MessageCode("ERR_CLOUDDCS_SERVICENOTMAPPED", "Service {0} with IdArticolo {1},  is not mapped for the update field CloudDcsUsername procedure", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_USERNOTACTIVEINCLOUDCOMPUTING = new MessageCode("ERR_CLOUDDCS_USERNOTACTIVEINCLOUDCOMPUTING", "Username in CloudComputing starting from IdMultiOrdine {0} is empty of null", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_CLOUDCOMPUTINGNOTCREATED = new MessageCode("ERR_CLOUDDCS_CLOUDCOMPUTINGNOTCREATED", "Workflow failed to insert new record in CloudComputing starting from MultiOrder:{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_CLOUDCOMPUTINGFAILED = new MessageCode("ERR_CLOUDDCS_CLOUDCOMPUTINGFAILED", "Workflow failed to insert new record in CloudComputing starting from account:{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_CHECKORDERFAILS = new MessageCode("ERR_CLOUDDCS_CHECKORDERFAILS", "Workflow failed to check if Multiorder {0} is eligible to trigger ARU creation with error: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_LOGINNOTFOUND = new MessageCode("ERR_CLOUDDCS_LOGINNOTFOUND", "Account {0} has not a record in Login table", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_ARU_WRONGSTATUS = new MessageCode("ERR_CLOUDDCS_ARU_WRONGSTATUS", "Cloud Computing record found is in IdStato different from 2 or 6. Login:{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_ARU_ACTIVE_BUTNOTUSERNAME = new MessageCode("ERR_CLOUDDCS_ARU_ACTIVE_BUTNOTUSERNAME", "Cloud Computing record found with idstato = 2 but without username. Idlogin:{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_CLOUDOWNER_NULL = new MessageCode("ERR_CLOUDDCS_CLOUDOWNER_NULL", "OwnerData record is null for CloudComputing id:{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_USERNAME_NULL = new MessageCode("ERR_CLOUDDCS_USERNAME_NULL", "Username is null after Cloud Create method, login:{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_UPDATE_SERVICEUSERNAMEFAILED = new MessageCode("ERR_CLOUDDCS_UPDATE_SERVICEUSERNAMEFAILED", "Update services username failed, login:{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_CLOUDUSER_NOTCREATED = new MessageCode("ERR_CLOUDDCS_CLOUDUSER_NOTCREATED", "Cloud user could not be created, login:{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_ACTIVATIONFAILS = new MessageCode("ERR_CLOUDDCS_ACTIVATIONFAILS", "Cloud user could not be activated, login:{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_NOLOGIN_TOMIGRATE = new MessageCode("ERR_CLOUDDCS_NOLOGIN_TOMIGRATE", "login array to migrate empty or null", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_ARU_MULTIPLERECORDS = new MessageCode("ERR_CLOUDDCS_ARU_MULTIPLERECORDS", "Multiple records found in Cloud Computing for login:{0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_CUSTOMERID_NOT_FOUND = new MessageCode("ERR_CLOUDDCS_CUSTOMERID_NOT_FOUND", "CustomerId: {0} not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_OWNER_DATA_INSERT_FAILED = new MessageCode("ERR_CLOUDDCS_OWNER_DATA_INSERT_FAILED", "Insert error owner data with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_CORRELATION_SERVICE_DATA_INSERT_FAILED = new MessageCode("ERR_CLOUDDCS_CORRELATION_SERVICE_DATA_INSERT_FAILED", "Insert error correlation service data data with message '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_BILLING_DATA_INSERT_FAILED = new MessageCode("ERR_CLOUDDCS_BILLING_DATA_INSERT_FAILED", "Insert error billing data with message '{0}'", MessageCode.enMessageType.Error);


        /*** WFCloudDcsDeletePleskLicense ***/
        public static MessageCode ERR_CLOUDDCS_DELETEPLESKLICENSE_DATA_REQUIRED = new MessageCode("ERR_CLOUDDCS_DELETEPLESKLICENSE_DATA_REQUIRED", "LicensePlesk data is required.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_DELETEPLESKLICENSE_SERVICEID_REQUIRED = new MessageCode("ERR_CLOUDDCS_DELETEPLESKLICENSE_SERVICEID_REQUIRED", "ID type license is required.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_DELETEPLESKLICENSE_LICENSECODE_REQUIRED = new MessageCode("ERR_CLOUDDCS_DELETEPLESKLICENSE_LICENSECODE_REQUIRED", "License Code id required.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_DELETEPLESKLICENSE_LICENSE_NOT_FOUND = new MessageCode("ERR_CLOUDDCS_DELETEPLESKLICENSE_LICENSE_NOT_FOUND", "Can't obtain plesk license info by license code.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_DELETEPLESKLICENSE_SERVICEID_IN_LICENSE_NOT_FOUND = new MessageCode("ERR_CLOUDDCS_DELETEPLESKLICENSE_SERVICEID_IN_LICENSE_NOT_FOUND", "ServiceID is missing in Plesk license info.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_DELETEPLESKLICENSE_NOT_OWNER = new MessageCode("ERR_CLOUDDCS_DELETEPLESKLICENSE_NOT_OWNER", "Server does not belongs to customer.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_CLOUDDCS_DELETEPLESKLICENSE_CANNOT_DELETE = new MessageCode("ERR_CLOUDDCS_DELETEPLESKLICENSE_CANNOT_DELETE", "Cannot delete the license. Order in pending or server not found", MessageCode.enMessageType.Error);


        public static MessageCode ERR_CLOUDDCS_INVALID_AUTORENEW_INPUT_DATA = new MessageCode("ERR_CLOUDDCS_INVALID_AUTORENEW_INPUT_DATA", "The input data are not valid: [{0}]", MessageCode.enMessageType.Error);
    }
}
