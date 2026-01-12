namespace Aruba
{
    public static class MessageCodesSslCertificate
    {
        public static readonly MessageCode VLD_GENERATE_SSL_CERTIFICATE_DATA_REQUIRED = new MessageCode("VLD_GENERATE_SSL_CERTIFICATE_DATA_REQUIRED", "Valid Generate SslCertificate data required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_GENERATE_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED = new MessageCode("VLD_GENERATE_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED", "Valid Generate SslCertificate DomainName required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_GENERATE_SSL_CERTIFICATE_INSTALLATION_DOMAIN_NAME_REQUIRED = new MessageCode("VLD_GENERATE_SSL_CERTIFICATE_INSTALLATION_DOMAIN_NAME_REQUIRED", "Valid Generate SslCertificate Installation DomainName required", MessageCode.enMessageType.Error);
        
        public static readonly MessageCode VLD_GENERATE_SSL_CERTIFICATE_SERVICE_NOT_EXISTS = new MessageCode("VLD_GENERATE_SSL_CERTIFICATE_SERVICE_NOT_EXISTS", "Valid Generate SslCertificateService not exists.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_GENERATE_SSL_CERTIFICATE_WRONG_STATUS = new MessageCode("VLD_GENERATE_SSL_CERTIFICATE_WRONG_STATUS", "Generate SslCertificate wrong status ( Expected: {0} - Actual: {1} ).", MessageCode.enMessageType.Error);
    
        public static readonly MessageCode VLD_REVOKE_SSL_CERTIFICATE_DATA_REQUIRED = new MessageCode("VLD_REVOKE_SSL_CERTIFICATE_DATA_REQUIRED", "Valid Revoke SslCertificate data required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_REVOKE_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED = new MessageCode("VLD_REVOKE_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED", "Valid Revoke SslCertificate DomainName required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_REVOKE_SSL_CERTIFICATE_NOT_EXISTS = new MessageCode("VLD_REVOKE_SSL_CERTIFICATE_NOT_EXISTS", "Valid Revoke SslCertificateService not exists.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_REVOKE_SSL_CERTIFICATE_WRONG_STATUS = new MessageCode("VLD_REVOKE_SSL_CERTIFICATE_WRONG_STATUS", "Revoke SslCertificate wrong status ( Expected: {0} - Actual: {1} ).", MessageCode.enMessageType.Error);
        
        public static readonly MessageCode VLD_SUSPEND_SSL_CERTIFICATE_DATA_REQUIRED = new MessageCode("VLD_SUSPEND_SSL_CERTIFICATE_DATA_REQUIRED", "Valid Suspend SslCertificate data required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_SUSPEND_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED = new MessageCode("VLD_SUSPEND_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED", "Valid Suspend SslCertificate DomainName required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_SUSPEND_SSL_CERTIFICATE_NOT_EXISTS = new MessageCode("VLD_SUSPEND_SSL_CERTIFICATE_NOT_EXISTS", "Valid Suspend SslCertificateService not exists.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_SUSPEND_SSL_CERTIFICATE_WRONG_STATUS = new MessageCode("VLD_SUSPEND_SSL_CERTIFICATE_WRONG_STATUS", "Suspend SslCertificate wrong status ( Expected: {0} - Actual: {1} ).", MessageCode.enMessageType.Error);

        public static readonly MessageCode VLD_REACTIVATE_SSL_CERTIFICATE_DATA_REQUIRED = new MessageCode("VLD_REACTIVATE_SSL_CERTIFICATE_DATA_REQUIRED", "Valid Reactivate SslCertificate data required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_REACTIVATE_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED = new MessageCode("VLD_REACTIVATE_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED", "Valid Reactivate SslCertificate DomainName required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_REACTIVATE_SSL_CERTIFICATE_NOT_EXISTS = new MessageCode("VLD_REACTIVATE_SSL_CERTIFICATE_NOT_EXISTS", "Valid Reactivate SslCertificateService not exists.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_REACTIVATE_SSL_CERTIFICATE_WRONG_STATUS = new MessageCode("VLD_REACTIVATE_SSL_CERTIFICATE_WRONG_STATUS", "Reactivate SslCertificate wrong status ( Expected: {0} - Actual: {1} ).", MessageCode.enMessageType.Error);
        
        public static readonly MessageCode VLD_INSTALL_SSL_CERTIFICATE_DATA_REQUIRED = new MessageCode("VLD_INSTALL_SSL_CERTIFICATE_DATA_REQUIRED", "Valid Install SslCertificate data required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_INSTALL_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED = new MessageCode("VLD_INSTALL_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED", "Valid Install SslCertificateInstallService DomainName required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_INSTALL_SSL_CERTIFICATE_DOMAIN_NAME_INSTALLING_REQUIRED = new MessageCode("VLD_INSTALL_SSL_CERTIFICATE_DOMAIN_NAME_INSTALLING_REQUIRED", "Valid Install SslCertificateInstallService DomainName_Installing required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_INSTALL_SSL_CERTIFICATE_SERVICE_NOT_EXISTS = new MessageCode("VLD_INSTALL_SSL_CERTIFICATE_SERVICE_NOT_EXISTS", "Valid Install SslCertificateService not exists.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_INSTALL_SSL_CERTIFICATE_SERVICE_WORKING_STATUS = new MessageCode("VLD_INSTALL_SSL_CERTIFICATE_WORKING_STATUS", "Valid Install SslCertificate is in {0} status .", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_INSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_NOT_EXISTS = new MessageCode("VLD_INSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_NOT_EXISTS", "Valid Install SslCertificateInstallService not exists.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_INSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_WRONG_STATUS = new MessageCode("VLD_INSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_WRONG_STATUS", "Install SslCertificateInstallService wrong status ( Expected: {0} - Actual: {1} ).", MessageCode.enMessageType.Error);
        
        public static readonly MessageCode VLD_UNINSTALL_SSL_CERTIFICATE_DATA_REQUIRED = new MessageCode("VLD_UNINSTALL_SSL_CERTIFICATE_DATA_REQUIRED", "Valid Uninstall SslCertificate data required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_DOMAIN_NAME_REQUIRED = new MessageCode("VLD_UNINSTALL_SSL_CERTIFICATE_DOMAIN_NAME_REQUIRED", "Valid Uninstall SslCertificateInstallService DomainName required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_DOMAIN_NAME_UNINSTALLING_REQUIRED = new MessageCode("VLD_INSTALL_SSL_CERTIFICATE_DOMAIN_NAME_UNINSTALLING_REQUIRED", "Valid Uninstall SslCertificateInstallService DomainName_Uninstalling required", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_NOT_EXISTS = new MessageCode("VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_NOT_EXISTS", "Valid Uninstall SslCertificateInstallService not exists.", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_UNINSTALL_SSL_CERTIFICATE_INSTALL_SERVICE_WRONG_STATUS = new MessageCode("VLD_UNISTALL_SSL_CERTIFICATE_INSTALL_SERVICE_WRONG_STATUS", "Uninstall SslCertificateInstallService wrong status ( Expected: {0} - Actual: {1} ).", MessageCode.enMessageType.Error);
        public static readonly MessageCode VLD_UNINSTALL_SSL_CERTIFICATE_HOSTING_TYPE_NOT_FOUND = new MessageCode("VLD_UNINSTALL_SSL_CERTIFICATE_HOSTING_TYPE_NOT_FOUND", "Valid Install SslCertificate No Hosting type found for Ip Address {0}", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_CSR_GENERATE_FAILED = new MessageCode("ERR_CSR_GENERATE_FAILED", "Error encountered while trying to generate CSR.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CSR_CREATE_DOMAIN_FAILED = new MessageCode("ERR_CSR_CREATE_DOMAIN_FAILED", "Error encountered while trying to create CSR domain{0}.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CSR_GET_FAILED = new MessageCode("ERR_CSR_GET_FAILED", "Error encountered while trying to get CSR{0}.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CSR_CREATE_FAILED = new MessageCode("ERR_CSR_CREATE_FAILED", "Error encountered while trying to create CSR{0}.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CSR_STORE_CERTIFICATE_FAILED = new MessageCode("ERR_CSR_STORE_CERTIFICATE_FAILED", "Error encountered while trying to store certificate{0}.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CSR_GET_STORED_CERTIFICATE_FAILED = new MessageCode("ERR_CSR_GET_STORED_CERTIFICATE_FAILED", "Error encountered while trying to create get stored certificate{0}.", MessageCode.enMessageType.Error);
      
        public static readonly MessageCode ERR_CA_REQUEST_FAILED = new MessageCode("ERR_CA_REQUEST_FAILED", "Error encountered while trying to CA Request {0}.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CA_VERIFY_REQUEST_FAILED = new MessageCode("ERR_CA_VERIFY_REQUEST_FAILED", "Error encountered while trying to verify CA Request. {0}", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CA_RETRIEVE_FAILED = new MessageCode("ERR_CA_RETRIEVE_FAILED", "Error encountered while trying to CA Retrieve {0}.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CA_CERTINFO_FAILED = new MessageCode("ERR_CA_CERTINFO_FAILED", "Error encountered while trying to CA CertInfo {0}.", MessageCode.enMessageType.Error);
        
        public static readonly MessageCode ERR_CA_CHANGE_STATUS_FAILED = new MessageCode("ERR_CA_CHANGE_STATUS_FAILED", "Error encountered while trying to change CA status{0}.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CA_VERIFY_STATUS_CHANGED_FAILED = new MessageCode("ERR_CA_VERIFY_STATUS_CHANGED_FAILED", "Error encountered while trying to verify CA status changed{0}.", MessageCode.enMessageType.Error);
        
        public static readonly MessageCode ERR_SET_SSL_CERTIFICATE_SERVICE_ACTIVATING_FAILED = new MessageCode("ERR_SET_SSL_CERTIFICATE_SERVICE_ACTIVATING_FAILED", "Error encountered while trying to set ssl certificate service activating.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CHANGE_SSL_CERTIFICATE_SERVICE_STATUS_FAILED = new MessageCode("ERR_CHANGE_SSL_CERTIFICATE_SERVICE_STATUS_FAILED ", "Error encountered while trying to change ssl certificate service status.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CHANGE_SSL_CERTIFICATE_TOREVOKE_STATUS_FAILED = new MessageCode("ERR_CHANGE_SSL_CERTIFICATE_TOREVOKE_STATUS_FAILED ", "Error encountered while trying to change ssl certificate to revoke status.", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED = new MessageCode("ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED", "Error encountered while trying to make ssl certificate provision. {0}", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED_PARAMETERIZED = new MessageCode("ERR_MAKE_SSL_CERTIFICATE_PROVISION_FAILED_PARAMETERIZED", "Error encountered while trying to make ssl certificate provision ({0}, {1}, {2}, {3}).", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_MAKE_SSL_CERTIFICATE_UNPROVISION_FAILED = new MessageCode("ERR_MAKE_SSL_CERTIFICATE_UNPROVISION_FAILED", "Error encountered while trying to make ssl certificate unprovision.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_VERIFY_SSL_CERTIFICATE_PROVISION_FAILED = new MessageCode("ERR_VERIFY_SSL_CERTIFICATE_PROVISION_FAILED", "Error encountered while trying to verify ssl certificate provision.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_VERIFY_SSL_CERTIFICATE_UNPROVISION_FAILED = new MessageCode("ERR_VERIFY_SSL_CERTIFICATE_UNPROVISION_FAILED", "Error encountered while trying to verify ssl certificate unprovision.", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_SET_SSL_CERTIFICATE_WINDOWS_FAILED = new MessageCode("ERR_SET_SSL_CERTIFICATE_DOMAIN_SNI_FAILED", "Error encountered while trying to set ssl certificate on windows ({0}: {1}).", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_REMOVE_SSL_CERTIFICATE_WINDOWS_FAILED = new MessageCode("ERR_SET_SSL_CERTIFICATE_WINDOWS_FAILED", "Error encountered while trying to remove ssl certificate on windows({0}: {1}).", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_WINDOWS_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_WINDOWS_FAILED", "Error encountered while trying to get ssl certificate on windows({0}: {1}).", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SET_REDIRECT_HTTP_TO_HTTPS_WINDOWS_FAILED = new MessageCode("ERR_SET_REDIRECT_HTTP_TO_HTTPS_WINDOWS_FAILED", "Error encountered while trying to set redirect http to https on windows ({0}: {1}).", MessageCode.enMessageType.Error);        
        public static readonly MessageCode ERR_REMOVE_REDIRECT_HTTP_TO_HTTPS_WINDOWS_FAILED = new MessageCode("ERR_REMOVE_REDIRECT_HTTP_TO_HTTPS_WINDOWS_FAILED", "Error encountered while trying to remove redirect http to https on windows ({0}: {1}).", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_REDIRECT_HTTP_TO_HTTPS_WINDOWS_FAILED = new MessageCode("ERR_GET_REDIRECT_HTTP_TO_HTTPS_WINDOWS_FAILED ", "Error encountered while trying to get redirect http to https on windows ({0}: {1}).", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_SET_SSL_CERTIFICATE_ARUBADRIVE_FAILED = new MessageCode("ERR_SET_SSL_CERTIFICATE_ARUBADRIVE_FAILED", "Error encountered while trying to set ssl certificate on ArubaDrive ({0}, {1}, {2}).", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SET_SSL_CERTIFICATE_LINUX_FAILED = new MessageCode("ERR_SET_SSL_CERTIFICATE_LINUX_FAILED", "Error encountered while trying to set ssl certificate on linux ({0}, {1}, {2}).", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_REMOVE_SSL_CERTIFICATE_LINUX_FAILED = new MessageCode("ERR_REMOVE_SSL_CERTIFICATE_DOMAIN_SNI_FAILED", "Error encountered while trying to remove ssl certificate on linux ({0}, {1}, {2}).", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_REMOVE_SSL_CERTIFICATE_ARUBADRIVE_FAILED = new MessageCode("ERR_REMOVE_SSL_CERTIFICATE_ARUBADRIVE_FAILED", "Error encountered while trying to remove ssl certificate on arubadrive ({0}, {1}, {2}).", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_LINUX_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_LINUX_FAILED", "Error encountered while trying to get ssl certificate on linux ({0}, {1}, {2}).", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_SET_SSL_CERTIFICATE_EPAGES_FAILED = new MessageCode("ERR_SET_SSL_CERTIFICATE_EPAGES_FAILED", "Error encountered while trying to set ssl certificate on epages ({0}, {1}, {2}).", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_REMOVE_SSL_CERTIFICATE_EPAGES_FAILED = new MessageCode("ERR_REMOVE_SSL_CERTIFICATE_DOMAIN_SNI_FAILED", "Error encountered while trying to remove ssl certificate on epages ({0}, {1}, {2}).", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GETSTATUS_SSL_CERTIFICATE_EPAGES_FAILED = new MessageCode("ERR_GETSTATUS_SSL_CERTIFICATE_EPAGES_FAILED", "Error encountered while trying to get status of ssl certificate on epages ({0}, {1}, {2}).", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_STORE_SSL_CERTIFICATE_FAILED = new MessageCode("ERR_STORE_SSL_CERTIFICATE_FAILED", "Error encountered while trying to store ssl certificate.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_STORED_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_STORED_FAILED", "Error encountered while trying to get ssl certificate stored.", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_SERVICE_STATUS_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_SERVICE_STATUS_FAILED", "Error encountered while trying to get ssl certificate service status.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_SERVICE_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_SERVICE_FAILED", "Error encountered while trying to get ssl certificate service.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_INSTALL_SERVICE_STATUS_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_INSTALL_SERVICE_STATUS_FAILED", "Error encountered while trying to get ssl certificate install service.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_SERVICE_WITH_ITEM_SEARCH_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_SERVICE_WITH_ITEM_SEARCH_FAILED", "Error encountered while trying to get ssl certificate service.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_SERVICE_BY_DOMAIN_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_SERVICE_BY_DOMAIN_FAILED", "Error encountered while trying to get ssl certificate service.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_MONTHLY_REPORT_FAILED = new MessageCode("ERR_GET_SSL_MONTHLY_REPORT_FAILED", "Error encountered while trying to get ssl monthly report.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_REPORT_GENERATED_DOMAIN_FAILED = new MessageCode("ERR_GET_SSL_REPORT_GENERATED_DOMAIN_FAILED", "Error encountered while trying to get report ssl domain certificate genereted.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_REPORT_STATUS_FAILED = new MessageCode("ERR_GET_SSL_REPORT_STATUS_FAILED", "Error encountered while trying to get report ssl domain certificate status aggregate.", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_SERVICES_REPORT_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_SERVICES_REPORT_FAILED", "Error encountered while trying to get ssl certificate services report.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_INSTALL_SERVICES_REPORT_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_INSTALL_SERVICES_REPORT_FAILED", "Error encountered while trying to get ssl certificate install services report.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_RENEW_BULK_PREVIEW_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_RENEW_BULK_PREVIEW_FAILED", "Error encountered while trying to get ssl certificate renew bulk preview.", MessageCode.enMessageType.Error);
        
        public static readonly MessageCode ERR_SET_SSL_CERTIFICATE_INSTALL_SERVICE_ACTIVATING_FAILED = new MessageCode("ERR_SET_SSL_CERTIFICATE_INSTALL_SERVICE_ACTIVATING_FAILED", "Error encountered while trying to set ssl certificate install service activating.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_INSTALL_SSL_CERTIFICATE_FAILED = new MessageCode("ERR_INSTALL_SSL_CERTIFICATE_FAILED", "Error encountered while trying to install ssl certificate async.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_CHANGE_SSL_CERTIFICATE_INSTALL_SERVICE_STATUS_FAILED = new MessageCode("ERR_CHANGE_SSL_CERTIFICATE_INSTALL_SERVICE_STATUS_FAILED ", "Error encountered while trying to change ssl certificate install service status.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SEND_MAIL_SSL_CERTIFICATE_INSTALLATION_ASYNC_FAILED = new MessageCode("ERR_SEND_MAIL_SSL_CERTIFICATE_INSTALLATION_ASYNC_FAILED", "Error encountered while trying to send sslcertificate installation mail", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_UNINSTALL_SSL_CERTIFICATE_FAILED = new MessageCode("ERR_UNINSTALL_SSL_CERTIFICATE_FAILED", "Error encountered while trying to uninstall ssl certificate async.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SEND_MAIL_SSL_CERTIFICATE_UNINSTALLATION_FAILED = new MessageCode("ERR_SEND_MAIL_SSL_CERTIFICATE_UNINSTALLATION_FAILED", "Error encountered while trying to send sslcertificate uninstallation mail", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_CHANGE_SSL_CERTIFICATE_REVOCATION_STATUS_FAILED = new MessageCode("ERR_CHANGE_SSL_CERTIFICATE_REVOCATION_STATUS_FAILED ", "Error encountered while trying to change ssl certificate revocation status.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_LOAD_DOMAIN_SSL_CERTIFICATE_REVOCATION_FAILED = new MessageCode("ERR_LOAD_DOMAIN_SSL_CERTIFICATE_REVOCATION_FAILED ", "Error encountered while trying to load domains for ssl certificate revocation.", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_SSL_CERTIFICATE_SENDMAIL_GETCUSTOMERDATA_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_SENDMAIL_GETCUSTOMERDATA_FAILED", "SslCertificate send mail, unable to retrieve customer data: {0}.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_CERTIFICATE_SENDMAIL_WRONG_NOTIFICATIONTYPE = new MessageCode("ERR_SSL_CERTIFICATE_SENDMAIL_WRONG_NOTIFICATIONTYPE", "SslCertificate send mail, wrong NotificationtType ( Expected: {0} - Actual: {1} ).", MessageCode.enMessageType.Error);
     
        public static readonly MessageCode ERR_SSL_CERTIFICATE_BASEKIT_DECRYPT_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_BASEKIT_DECRYPT_FAILED", "Error encountered while trying to decrypt private openssl key ({0}, {1})", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_CERTIFICATE_BASEKIT_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_BASEKIT_FAILED", "Error encountered while trying to provisioning basekit certificate ({0}, {1}, {2})", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_SSL_CERTIFICATE_SUPERSITE_DECRYPT_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_SUPERSITE_DECRYPT_FAILED", "Error encountered while trying to decrypt private openssl key ({0}, {1})", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_CERTIFICATE_SUPERSITE_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_SUPERSITE_FAILED", "Error encountered while trying to provisioning SuperSite Flazio certificate ({0}, {1}, {2})", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_SSL_CERTIFICATE_SUPERSITE_DELETE_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_SUPERSITE_DELETE_FAILED", "Error encountered while trying to uninstall SuperSite Flazio certificate ({0})", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_SSL_CERTIFICATE_DECRYPT_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_DECRYPT_FAILED", "Error encountered while trying to decrypt private key with openssl {0}", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_GET_CERTIFICATE_FAILED = new MessageCode("ERR_SSL_GET_CERTIFICATE_FAILED", "Error encountered while trying to get certificate with openssl ({0})", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_RENEW_BULK_PREVIEW_PAGED_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_RENEW_BULK_PREVIEW_PAGED", "Error encountered while trying to get renew bulk preview paged", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_CERTIFICATE_RENEW_BULK_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_RENEW_BULK", "Error encountered while trying to renew bulk", MessageCode.enMessageType.Error);        
        public static readonly MessageCode ERR_SSL_CERTIFICATES_CHECK_RENEW_FAILED = new MessageCode("ERR_SSL_CERTIFICATES_CHECK_RENEW_FAILED", "Error encountered while trying to check the renewal of ssl certificates", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_CERTIFICATES_RENEW_FAILED = new MessageCode("ERR_SSL_CERTIFICATES_RENEW_FAILED", "Error encountered while trying to renew ssl certificates", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_CERTIFICATES_RENEW_SINGLE_FAILED = new MessageCode("ERR_SSL_CERTIFICATES_RENEW_SINGLE_FAILED", "Error encountered while trying to renew single certificates", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_CERTIFICATE_RENEW_INSTALL_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_RENEW_INSTALL_FAILED", "Error encountered while trying to install renewed certificate", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_CERTIFICATES_RENEW_BULK_FROM_FILE_FAILED = new MessageCode("ERR_SSL_CERTIFICATES_RENEW_BULK_FROM_FILE_FAILED", "Error encountered while trying to renew bulk from file", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_ENQUEUE_SSL_CERTIFICATES_RENEW_BULK_FROM_FILE_FAILED = new MessageCode("ERR_ENQUEUE_SSL_CERTIFICATES_RENEW_BULK_FROM_FILE_FAILED ", "Error encountered while trying to enqueue ssl certificate bulk renew from file", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_GET_SSL_CERTIFICATE_INSTALLATION_BULK_PREVIEW_PAGED_FAILED = new MessageCode("ERR_GET_SSL_CERTIFICATE_INSTALLATION_BULK_PREVIEW_PAGED", "Error encountered while trying to get installation bulk preview paged", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_CERTIFICATE_INSTALLATION_BULK_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_INSTALLATION_BULK", "Error encountered while trying to installation bulk", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_SET_HTTPS_REDIRECT_FAILED = new MessageCode("ERR_SET_HTTPS_REDIRECT_FAILED", "Error encountered while trying to set https redirect.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_DOMAIN_ARUBADRIVE_FAILED = new MessageCode("ERR_GET_DOMAIN_ARUBADRIVE_FAILED ", "Error encountered while trying to get domain {0} {1} {2} {3}", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_GET_DOMAIN_LINUX_FAILED = new MessageCode("ERR_GET_DOMAIN_LINUX_FAILED ", "Error encountered while trying to get domain {0} {1} {2} {3}", MessageCode.enMessageType.Error);        
        public static readonly MessageCode ERR_EDIT_DOMAIN_LINUX_FAILED = new MessageCode("ERR_EDIT_DOMAIN_LINUX_FAILED", "Error encountered while trying to edit domain {0} {1} {2}", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_GET_CERTIFICATES_POLICIES_FAILED = new MessageCode("ERR_GET_CERTIFICATES_POLICIES_FAILED", "Error encountered while trying to get certificates policies", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_ENQUEUE_SSL_CERTIFICATE_RENOVATION_FAILED = new MessageCode("ERR_ENQUEUE_SSL_CERTIFICATE_RENOVATION_FAILED", "Error encountered while trying to enqueue ssl certificate renovation", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_ENQUEUE_SSL_CERTIFICATE_BULK_INSTALLATION_FROM_FILE_FAILED = new MessageCode("ERR_ENQUEUE_SSL_CERTIFICATE_BULK_INSTALLATION_FROM_FILE_FAILED", "Error encountered while trying to enqueue ssl certificate bulk installation from file", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_GENERATE_SSL_CERTIFICATE_FAILED = new MessageCode("ERR_GENERATE_SSL_CERTIFICATE_FAILED", "Error encountered while trying to generate ssl certificate.", MessageCode.enMessageType.Error);      
        public static readonly MessageCode ERR_SSL_CERTIFICATE_GENERATION_INSTALL_ASYNC_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_GENERATION_INSTALL_ASYNC_FAILED", "Error encountered while trying to install generated ssl certificate", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_REVOKE_SSL_CERTIFICATE_FAILED = new MessageCode("ERR_REVOKE_SSL_CERTIFICATE_FAILED", "Error encountered while trying to revoke ssl certificate.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_REVOKE_SSL_CERTIFICATE_EXPIRED_DOMAIN_FAILED = new MessageCode("ERR_REVOKE_SSL_CERTIFICATE_EXPIRED_DOMAIN_FAILED", "Error encountered while trying to revoke ssl certificate of a expired domain.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SEND_MAIL_SSL_CERTIFICATE_REVOKED_FAILED = new MessageCode("ERR_SEND_MAIL_SSL_CERTIFICATE_REVOKED_FAILED", "Error encountered while trying to send sslcertificate installation mail.", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_CONVERT_SSL_CERTIFICATE_INSTALL_SERVICE_FAILED = new MessageCode("ERR_CONVERT_SSL_CERTIFICATE_INSTALL_SERVICE_FAILED ", "Error encountered while trying to convert ssl certificate install service.", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_SSL_CERTIFICATE_DNS_RECORD_NOT_FOUND = new MessageCode("ERR_SSL_CERTIFICATE_DNS_RECORD_NOT_FOUND", "Record not found for DomainName:{0} (result:{1}, hostedName:{2}, trimmedHostedName:{3})", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_CERTIFICATE_DNS_IPADDRESS_NOT_VALID = new MessageCode("ERR_SSL_CERTIFICATE_DNS_IPADDRESS_NOT_VALID", "IpAddress {0} not valid for DomainName:{1} (result:{2}, hostedName:{3}, trimmedHostedName:{4})", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_SSL_CERTIFICATE_DNS_HOSTING_TYPE_NOT_FOUND = new MessageCode("ERR_SSL_CERTIFICATE_DNS_HOSTING_TYPE_NOT_FOUND", "Hosting type not found for {0}", MessageCode.enMessageType.Error);

        public static readonly MessageCode ERR_SSL_CERTIFICATE_INSTALL_SERVICE_GET_HOSTING_TYPE_FAILED = new MessageCode("ERR_SSL_CERTIFICATE_INSTALL_SERVICE_GET_HOSTING_TYPE_FAILED", "Error encountered while trying to get ssl certificate install service hosting type.", MessageCode.enMessageType.Error);
        public static readonly MessageCode ERR_ADMIN_SERVICE_ISLINUXINORANGEWHALE_FAILED = new MessageCode("ERR_ADMIN_SERVICE_ISLINUXINORANGEWHALE_FAILED", "Error encountered while trying call Admin.asmx - isLinuxInOrangeWhale({0}); Msg: {1}; InnerMsg: {2}", MessageCode.enMessageType.Error);
    }
}

