using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesMyDatacenter
    {
        public static MessageCode ERR_MYDC_NO_ORDERELEMENTS = new MessageCode("ERR_MYDC_NO_ORDERELEMENTS", "Input parameters are not valid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_TOO_MANY_ORDERELEMENTS = new MessageCode("ERR_MYDC_TOO_MANY_ORDERELEMENTS", "Input parameters are not valid.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_ARTICLE_DOWNGRADE = new MessageCode("ERR_MYDC_ARTICLE_DOWNGRADE", "New article is cheaper than the current article", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_ARTICLEID_MAPPING_NOT_FOUND = new MessageCode("ERR_MYDC_ARTICLEID_MAPPING_NOT_FOUND", "Error while trying to get mapping of article; productCode: '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_PRODUCT_CODE_MAPPING_NOT_FOUND = new MessageCode("ERR_MYDC_PRODUCT_CODE_MAPPING_NOT_FOUND", "Error while trying to get mapping of product; articleID: '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_INVALID_DURATION = new MessageCode("ERR_MYDC_INVALID_DURATION", "Cannot upgrade a service with no duration", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_FIREWALL_NO_UPGRADE = new MessageCode("ERR_MYDC_FIREWALL_NO_UPGRADE", "Cannot upgrade a firewall service", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWITCH_NO_UPGRADE = new MessageCode("ERR_MYDC_SWITCH_NO_UPGRADE", "Cannot upgrade a switch service", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_EXPIRING_DATE_MISSING = new MessageCode("ERR_MYDC_EXPIRING_DATE_MISSING", "Expiring date missing, cannot calculate price difference", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_RENT_PRICE_MISSING = new MessageCode("ERR_MYDC_RENT_PRICE_MISSING", "Missing rent price for article: '{0}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWITCH_NOT_FOUND = new MessageCode("ERR_MYDC_SWITCH_NOT_FOUND", "Switch not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_FIREWALL_NOT_FOUND = new MessageCode("ERR_MYDC_FIREWALL_NOT_FOUND", "Firewall not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_CLOUDBACKUP_NOT_FOUND = new MessageCode("ERR_MYDC_CLOUDBACKUP_NOT_FOUND", "Cloud Backup not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_DATACENTER_NOT_FOUND = new MessageCode("ERR_MYDC_DATACENTER_NOT_FOUND", "Datacenter not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_NO_ORDERS = new MessageCode("ERR_MYDC_NO_ORDERS", "No Module orders have been created", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_NO_MODULES = new MessageCode("ERR_MYDC_NO_MODULES", "No Modules have been specified", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_PROJECT_NAME_MISSING = new MessageCode("ERR_MYDC_PROJECT_NAME_MISSING", "Missing project name", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_PROJECT_NOT_FOUND = new MessageCode("ERR_MYDC_PROJECT_NOT_FOUND", "Cannot find a projectID '{0}' for the loginID '{1}'", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_IDLOGIN_MISSING = new MessageCode("ERR_MYDC_IDLOGIN_MISSING", "IDLogin not found", MessageCode.enMessageType.Error);
        public static MessageCode SET_MYDC_SERVICETYPE_NOT_VALID = new MessageCode("SET_MYDC_SERVICETYPE_NOT_VALID", "The parameter ServiceType is invalid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_IDANAGRAFICA_MISSING = new MessageCode("ERR_MYDC_IDANAGRAFICA_MISSING", "IDAnagrafica not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_DELETEPROJECT_MISSINGID = new MessageCode("ERR_MYDC_DELETEPROJECT_MISSINGID", "MyDatacenterProjectID not specified", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_DELETEPROJECTMODULE_MISSINGID = new MessageCode("ERR_MYDC_DELETEPROJECTMODULE_MISSINGID", "Missing ID in request", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_GENERIC = new MessageCode("ERR_MYDC_GENERIC", "An error has occurred", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_MISSING_DATA = new MessageCode("ERR_MYDC_MISSING_DATA", "Data is missing", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_FASTRENEW_GETMODULES_FAILED = new MessageCode("ERR_MYDC_FASTRENEW_GETMODULES_FAILED", "Error in Get FastRenew Modules", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_AUTORENEW_OWNERINFO_NOTFOUND = new MessageCode("ERR_MYDC_AUTORENEW_OWNERINFO_NOTFOUND", "Set AutoRenew Failed, OwnerInfo not found", MessageCode.enMessageType.Error);
        public static MessageCode SET_MYDC_AUTORENEW_SERVICETYPE_NOT_ASSIGNED = new MessageCode("SET_MYDC_AUTORENEW_SERVICETYPE_NOT_ASSIGNED", "SetAutorenew Failed, ServiceType not assigned", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_INVALID_AUTORENEW_INPUT_DATA = new MessageCode("ERR_MYDC_INVALID_AUTORENEW_INPUT_DATA", "The input data is not valid", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_INVALID_AUTORENEW_MODULE_DURATION = new MessageCode("ERR_MYDC_INVALID_AUTORENEW_MODULE_DURATION", "The module duration is not valid. ModuleID: {0}; ModuleType: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_MODULE_AUTORENEW_ACTIVATION_FAIL= new MessageCode("ERR_MYDC_MODULE_AUTORENEW_ACTIVATION_FAIL", "Unable to activate autorenew to new modules on projectID: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_GET_CUSTOMER_STATE_INFO = new MessageCode("ERR_MYDC_GET_CUSTOMER_STATE_INFO", "Error during get customer state", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SEND_MAIL_PAR_NOT_VALID = new MessageCode("ERR_MYDC_SEND_MAIL_PAR_NOT_VALID", "Error while sending email for order", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_IDLOGIN_NOT_VALID = new MessageCode("ERR_MYDC_IDLOGIN_NOT_VALID", "Cannot find IDLogin: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SAVEORDER_FAILED = new MessageCode("ERR_MYDC_SAVEORDER_FAILED", "An error was occured during saving order.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_CLOUDBACKUP_PROVISIONING = new MessageCode("ERR_MYDC_CLOUDBACKUP_PROVISIONING", "Error while provisioning Cloud Backup", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_PRODUCTS_OUT_OF_CATALOG = new MessageCode("ERR_MYDC_PRODUCTS_OUT_OF_CATALOG", "There are one or more products out of catalog.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SERVICE_INACTIVE = new MessageCode("ERR_MYDC_SERVICE_INACTIVE", "The requested service {0} of type {1} is not active or does not exist.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SERVICE_EXPIRED_ORDER_NOT_ALLOWED = new MessageCode("ERR_MYDC_SERVICE_EXPIRED_ORDER_NOT_ALLOWED", "Order not allowed, because service {0} of type {1} is expired.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_UPGRADE_ORDER_NOT_ALLOWED = new MessageCode("ERR_MYDC_UPGRADE_ORDER_NOT_ALLOWED", "Upgrade Order not allowed, because service {0} of type {1} has another order pending.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SERVER_DELETE_PASSWORD = new MessageCode("ERR_MYDC_SERVER_DELETE_PASSWORD", "Error deleting password for service {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SERVER_DELETE_PASSWORD_REMOTEERROR = new MessageCode("ERR_MYDC_SERVER_DELETE_PASSWORD_REMOTEERROR", "Cannot delete password for service {0}; Response success: {1}; error occurred: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_MODULETYPE_NOT_VALID = new MessageCode("ERR_MYDC_MODULETYPE_NOT_VALID", "This Module type is not supported", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SERVICE_SUSPENDED = new MessageCode("ERR_MYDC_SERVICE_SUSPENDED", "The requested service is suspended. Dispositive actions are not allowed", MessageCode.enMessageType.Error);

        public static MessageCode ERR_MYDC_CLOUDRSCST_WALLETPAYMENT_ERRORS = new MessageCode("ERR_MYDC_CLOUDRSCST_WALLETPAYMENT_ERRORS", "Errors on payment with Wallet device by a user who is customer of Aruba Cloud Reseller: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_CUSTOMPRICELIST_POLICY_VIOLATION = new MessageCode("ERR_MYDC_CUSTOMPRICELIST_POLICY_VIOLATION", "A custom-pricelist policy violation occurred: {0}", MessageCode.enMessageType.Error);

        #region SWAAS

        public static MessageCode ERR_MYDC_SWAAS_PROVISIONING = new MessageCode("ERR_MYDC_SWAAS_PROVISIONING", "Error while provisioning Switch as a Service (SWAAS)", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_GETVIRTUALNETWORKS = new MessageCode("ERR_MYDC_SWAAS_GETVIRTUALNETWORKS", "Error when trying to get virtual networks for switch: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_GETVIRTUALNETWORK = new MessageCode("ERR_MYDC_SWAAS_GETVIRTUALNETWORK", "Error when trying to get virtual network {0} from switch: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_OWNERMISMATCH = new MessageCode("ERR_MYDC_SWAAS_OWNERMISMATCH", "Switch login and context login mismatch", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_NOTSWAAS = new MessageCode("ERR_MYDC_SWAAS_NOTSWAAS", "Switch {0} is not a SWAAS", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_POSTVIRTUALNETWORK = new MessageCode("ERR_MYDC_SWAAS_POSTVIRTUALNETWORK", "Error when trying to create virtual network '{0}' from switch: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_UPDATEVIRTUALNETWORK_FRIENDLYNAME = new MessageCode("ERR_MYDC_SWAAS_UPDATEVIRTUALNETWORK_FRIENDLYNAME", "Error when trying to update virtual network '{0}' friendlyName:'{1}' from switch: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_DELETEVIRTUALNETWORK = new MessageCode("ERR_MYDC_SWAAS_DELETEVIRTUALNETWORK", "Error when trying to delete virtual network '{0}' from switch: {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_GETALLRESOURCES = new MessageCode("ERR_MYDC_SWAAS_GETALLRESOURCES", "Error when trying to get all resources from switch: {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_POSTVIRTUALNETWORKRESOURCE = new MessageCode("ERR_MYDC_SWAAS_POSTVIRTUALNETWORKRESOURCE", "Error when trying to create a resource '{0}' from virtual network {1} and from switch: {2} and dedicated server: {3}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_DELETEVIRTUALNETWORKRESOURCE = new MessageCode("ERR_MYDC_SWAAS_DELETEVIRTUALNETWORKRESOURCE", "Error when trying to delete resource '{0}' from virtual network {1} and from switch: {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_GETDEDICATEDSERSVERWITHREGION = new MessageCode("ERR_MYDC_SWAAS_GETDEDICATEDSERSVERWITHREGION", "Error when trying to get services with region for login {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_VIRTUALNETWORKNOTEXISTS = new MessageCode("ERR_MYDC_SWAAS_VIRTUALNETWORKNOTEXISTS", "Error when trying to retrieve virtual network {0}, from switch {1}. Virtual network does not exist or not active", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_PODFAILS = new MessageCode("ERR_MYDC_SWAAS_PODFAILS", "Error getting POD for server {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_FRIENDLYNAME_ALREADYUSED = new MessageCode("ERR_MYDC_SWAAS_FRIENDLYNAME_ALREADYUSED", "friendly name {0} already used for switch {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_FRIENDLYNAME_LENGTH = new MessageCode("ERR_MYDC_SWAAS_FRIENDLYNAME_LENGTH", "The friendly name requested is too long", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_MAXAVAILABILITYREACHED = new MessageCode("ERR_MYDC_SWAAS_MAXAVAILABILITYREACHED", "Max availability reached for switch {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_AVAILABILITY_LT0 = new MessageCode("ERR_MYDC_SWAAS_AVAILABILITY_LT0", "Swaas Availability less than zero for switch {0}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_MISSINGCONFIGURATION = new MessageCode("ERR_MYDC_SWAAS_MISSINGCONFIGURATION", "One or more config is missing or empty", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_RETRYFAILED = new MessageCode("ERR_MYDC_SWAAS_RETRYFAILED", "Error retrying the creation of virtual network {0}, switch {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_VIRTUALNETWORKRESOURCENOTEXISTS = new MessageCode("ERR_MYDC_SWAAS_VIRTUALNETWORKRESOURCENOTEXISTS", "Error when trying to retrieve resource {2} in virtual network {0}, from switch {1}. Resource not found", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_RETRYRESOURCEFAILED = new MessageCode("ERR_MYDC_SWAAS_RETRYRESOURCEFAILED", "Error retrying the creation of resource {2} for virtual network {0}, switch {1}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_RETRYRESOURCEFAILEDTOCREATE = new MessageCode("ERR_MYDC_SWAAS_RETRYRESOURCEFAILEDTOCREATE", "Error retrying the creation of resource after delete it {2} for virtual network {0}, switch {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_MYDC_SWAAS_VIRTUALNETWORK_MAXLENGTH = new MessageCode("ERR_MYDC_SWAAS_VIRTUALNETWORK_MAXLENGTH", "Error when trying to create virtual network '{0}' from switch: {1} friendlyName too long ", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_RESOURCEFRIENDLYNAME_ALREADYUSED = new MessageCode("ERR_MYDC_SWAAS_RESOURCEFRIENDLYNAME_ALREADYUSED", "Resource friendly name {0} already used for switch {1} in virtual network {2}", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_VIRTUALNETWORKHASRESACTIVE = new MessageCode("ERR_MYDC_SWAAS_VIRTUALNETWORKHASRESACTIVE", "Error when trying to delete virtual network '{0}' from switch: {1} 1 or more resources are in activating, active or deactivating status", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_VIRTUALNETWORKLOCKED = new MessageCode("ERR_MYDC_SWAAS_VIRTUALNETWORKLOCKED", "Error trying to delete or create a resource from virtual network {0} and from switch {1}. At least one resource is in a transitory status", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_SWAAS_SWITCHINFOEMPTY = new MessageCode("ERR_MYDC_SWAAS_SWITCHINFOEMPTY", "Error getting Switch Info for server dedicato {0}", MessageCode.enMessageType.Error);

        #endregion SWAAS

        #region Box Storage

        public static MessageCode ERR_MYDC_BOXSTORAGE_GETSERVICES_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_GETSERVICES_FAILED", "Cannot retrieve box storage services status.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_GETCONFIGURATION_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_GETCONFIGURATION_FAILED", "Cannot retrieve box storage configuration.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_GETDISKINFO_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_GETDISKINFO_FAILED", "Cannot retrieve box storage disk information.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_GETDATASETS_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_GETDATASETS_FAILED", "Cannot retieve box storage Datasets", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_GETSNAPSHOTSINFO_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_GETSNAPSHOTSINFO_FAILED", "Cannot retieve box storage Snapshots data", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_GETSNAPSHOTS_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_GETSNAPSHOTS_FAILED", "Cannot retieve box storage Snapshots", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_GETSNAPSHOTTASKS_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_GETSNAPSHOTTASKS_FAILED", "retieve box storage Snapshot Tasks", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_CREATEDATASET_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_CREATEDATASET_FAILED", "Cannot create new dataset", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_DELETEDATASET_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_DELETEDATASET_FAILED", "Cannot delete the dataset requested", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_CREATESNAPSHOT_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_CREATESNAPSHOT_FAILED", "Cannot create new snapshot", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_RESTORESNAPSHOT_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_RESTORESNAPSHOT_FAILED", "Cannot restore the snapshot requested", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_CREATESNAPSHOTTASK_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_CREATESNAPSHOTTASK_FAILED", "Cannot create new snapshot task", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_DELETESNAPSHOT_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_DELETESNAPSHOT_FAILED", "Cannot delete the snapshot requested", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_DELETESNAPSHOTTASK_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_DELETESNAPSHOTTASK_FAILED", "Cannot delete the snapshot task requested", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_ENABLESNAPSHOTTASK_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_ENABLESNAPSHOTTASK_FAILED", "Cannot enable the snapshot task requested", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_SETPASSWORD_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_SETPASSWORD_FAILED", "Unable to set the new password", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_SETPASSWORD_INVALID = new MessageCode("ERR_MYDC_BOXSTORAGE_SETPASSWORD_INVALID", "The password complexity doesn't match the minimum requirement", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_DETAIL_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_DETAIL_FAILED", "Cannot retrieve box storage details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_GETSTATS_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_GETSTATS_FAILED", "Cannot retrieve box storage stats.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_REVOKE_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_REVOKE_FAILED", "Unable to revoke - spianare the service {0}, type {1}", MessageCode.enMessageType.Error);

        public static MessageCode ERR_MYDC_BOXSTORAGE_PROVISIONING = new MessageCode("ERR_MYDC_BOXSTORAGE_PROVISIONING", "Error while processing requests for Box Storages provisioning", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_PROVISIONING_CALLBACK_ENQUEUER = new MessageCode("ERR_MYDC_BOXSTORAGE_PROVISIONING_CALLBACK_ENQUEUER", "Error while processing a request from Box Storage callback for enqueing a provisioning fulfillment request: {0}.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_DEPROVISIONING = new MessageCode("ERR_MYDC_BOXSTORAGE_DEPROVISIONING", "Error while processing requests for Box Storages deprovisioning", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_USEDSPACE_HISTORY = new MessageCode("ERR_MYDC_BOXSTORAGE_USEDSPACE_HISTORY", "Error generating box storage used space history: {0}.", MessageCode.enMessageType.Error);

        //Errors from boxStorage service (trueNAS)
        public static MessageCode ERR_MYDC_BOXSTORAGE_ENABLESERVICE_FAILED = new MessageCode("ERR_MYDC_BOXSTORAGE_ENABLESERVICE_FAILED", "Error encountered while enabling or disabling box storage service.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_ENABLESERVICE_INPROGRESS = new MessageCode("ERR_MYDC_BOXSTORAGE_ENABLESERVICE_INPROGRESS", "Another operation currently in progress", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_DELETEDATASET_BUSY = new MessageCode("ERR_MYDC_BOXSTORAGE_DELETEDATASET_BUSY", "Delete dataset failed: currently busy (probably WEBDAV not disabled)", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_CREATEDATASET_OUTOFSPACE = new MessageCode("ERR_MYDC_BOXSTORAGE_CREATEDATASET_OUTOFSPACE", "Create dataset failed: out of space", MessageCode.enMessageType.Error);
        public static MessageCode ERR_MYDC_BOXSTORAGE_CREATESNAPSHOT_OUTOFSPACE = new MessageCode("ERR_MYDC_BOXSTORAGE_CREATESNAPSHOT_OUTOFSPACE", "Create snapshot failed: out of space", MessageCode.enMessageType.Error);


        #endregion Box Storage
    }

}
