using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class MessageCodesLicensePlesk
    {
        public static MessageCode VLD_LICENSEPLESK_GENERIC_INVALIDREQUEST = new MessageCode("VLD_LICENSEPLESK_GENERIC_INVALIDREQUEST", "Passed request is not valid.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_LICENSEPLESK_DATA_REQUIRED = new MessageCode("VLD_LICENSEPLESK_DATA_REQUIRED", "LicensePlesk data is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_LICENSEPLESK_IDTYPELICENSE_REQUIRED = new MessageCode("VLD_LICENSEPLESK_IDTYPELICENSE_REQUIRED", "ID type license is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_LICENSEPLES_LICENSECODE_REQUIRED = new MessageCode("VLD_LICENSEPLES_LICENSECODE_REQUIRED", "License Code id required.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_LICENSEPLESK_NAMETABSERVICE_REQUIRED = new MessageCode("VLD_LICENSEPLESK_NAMETABSERVICE_REQUIRED", "Name tab service is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_LICENSEPLESK_OPERATORASSIGNMENT_REQUIRED = new MessageCode("VLD_LICENSEPLESK_OPERATORASSIGNMENT_REQUIRED", "Operator assignment is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_LICENSEPLESK_ASSIGNEDTO_REQUIRED = new MessageCode("VLD_LICENSEPLESK_ASSIGNEDTO_REQUIRED", "AssignedTo is required.", MessageCode.enMessageType.Error);
        
        public static MessageCode VLD_LICENSEPLESK_NAMETABSERVICE_MAXLENGTH = new MessageCode("VLD_LICENSEPLESK_NAMETABSERVICE_MAXLENGTH", "Name tab service accepts a maximum of 100 characters.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_LICENSEPLESK_OPERATORASSIGNMENT_MAXLENGTH = new MessageCode("VLD_LICENSEPLESK_OPERATORASSIGNMENT_MAXLENGTH", "Operator assignment accepts a maximum of 100 characters.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_LICENSEPLESK_ASSIGNEDTO_MAXLENGTH = new MessageCode("VLD_LICENSEPLESK_ASSIGNEDTO_MAXLENGTH", "AssignedTo accepts a maximum of 20 characters.", MessageCode.enMessageType.Error);

        public static MessageCode VLD_LICENSEPLESK_SERVICEID_REQUIRED= new MessageCode("VLD_LICENSEPLESK_SERVICEID_REQUIRED", "LicensePlesk Service Id is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_LICENSEPLESK_IDPLESKREQUEST_REQUIRED= new MessageCode("VLD_LICENSEPLESK_IDPLESKREQUEST_REQUIRED", "LicensePlesk Plesk Process ID is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_LICENSEPLESK_ORDERID_REQUIRED= new MessageCode("VLD_LICENSEPLESK_ORDERID_REQUIRED", "LicensePlesk Order Id is required.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_LICENSEPLESK_EMAILADDRESS_REQUIRED= new MessageCode("VLD_LICENSEPLESK_EMAILADDRESS_REQUIRED", "LicensePlesk Customer Email Address is required.", MessageCode.enMessageType.Error);
       
        public static MessageCode ERR_LICENSEPLESK_PROCESS_CREATION_FAILED = new MessageCode("ERR_LICENSEPLESK_PROCESS_CREATION_FAILED", "Process creation failed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_PROCESS_TERMINATE_FAILED = new MessageCode("ERR_LICENSEPLESK_PROCESS_TERMINATE_FAILED", "Process terminate failed.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_TERMINATE_REMOVEITEM_FAILED = new MessageCode("ERR_LICENSEPLESK_TERMINATE_REMOVEITEM_FAILED", "Remove Plesk from ServerScheda table failed.", MessageCode.enMessageType.Error);
        public static MessageCode VLD_LICENSEPLESK_TERMINATE_SERVICEID_REQUIRED = new MessageCode("VLD_LICENSEPLESK_TERMINATE_SERVICEID_REQUIRED", "ServiceID is required.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_LICENSEPLESK_EXECPROCESSPLESKLICENSE_EXCEPTION = new MessageCode("ERR_LICENSEPLESK_EXECPROCESSPLESKLICENSE_EXCEPTION", "Error encountered while execute process plesk.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_EXECPROCESSPLESKLICENSE_INCOMPLETE = new MessageCode("ERR_LICENSEPLESK_EXECPROCESSPLESKLICENSE_INCOMPLETE", "Error encountered while processing one of the step. See Result for more details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_EXECPROCESSPLESKLICENSE_BLOCKING = new MessageCode("ERR_LICENSEPLESK_EXECPROCESSPLESKLICENSE_BLOCKING", "All step process restricted by limit clause were processed with errors preventing other step process from being done. See Result for more details and fix errors to restore execution.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_LICENSEPLESK_PLESKLICENSE_DOES_NOT_EXIST = new MessageCode("ERR_LICENSEPLESK_PLESKLICENSE_DOES_NOT_EXIST", "Error encountered while getting not existing license", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_GETKEYPLESKPROCESS_FAILED = new MessageCode("ERR_LICENSEPLESK_GETKEYPLESKPROCESS_FAILED ", "Error encountered while getting Key Plesk.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_GETKEYINFO_PROCESS_OPEN = new MessageCode("ERR_LICENSEPLESK_GETKEYINFO_PROCESS_OPEN", "Error encountered while getting Key Plesk process action is still open", MessageCode.enMessageType.Info);
        public static MessageCode ERR_LICENSEPLESK_GENERIC_PROCESSING_MESSAGE = new MessageCode("ERR_LICENSEPLESK_GENERIC_PROCESSING_MESSAGE", "Error encountered while execute process", MessageCode.enMessageType.Info);
        public static MessageCode ERR_LICENSEPLESK_PLESKMETHODDOESNOTEXIST=new MessageCode("ERR_LICENSEPLESK_PLESKMETHODDOESNOTEXIST","Plesk Method Does Not Exist.",MessageCode.enMessageType.Warning);
        public static MessageCode ERR_LICENSEPLESK_EXECMETHOD_STEP_MAXATTEMPTSEXCEEDED = new MessageCode("ERR_LICENSEPLESK_EXECMETHOD_STEP_MAXATTEMPTSEXCEEDED", "Error while executing  phase. Maximum retries exceeded", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_EXECMETHOD_STEP_NOTINITIALIZED = new MessageCode("ERR_LICENSEPLESK_EXECMETHOD_STEP_NOTINITIALIZED", "Error while initializing phase.", MessageCode.enMessageType.Error);

        public static MessageCode INF_LICENSEPLESK_GETKEYINFO_PROCESS_CLOSE = new MessageCode("INF_LICENSEPLESK_GETKEYINFO_PROCESS_CLOSE", "Process completed successfully", MessageCode.enMessageType.Info);
        
        public static MessageCode ERR_LICENSEPLESK_GETCODANDDESCRBYIDSERVER_FAILED = new MessageCode("ERR_LICENSEPLESK_GETCODANDDESCRBYIDSERVER_FAILED", "Error encountered while getting plesk license infos", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_GETPLESKLICENSEINFOWITHADDSON_FAILED = new MessageCode("ERR_LICENSEPLESK_GETPLESKLICENSEINFOWITHADDSON_FAILED", "Error encountered while getting plesk license children's infos", MessageCode.enMessageType.Error);
        
        public static MessageCode ERR_LICENSEPLESK_INSERTSERVERDEDICATIRICHIESTE_FAILED = new MessageCode("ERR_LICENSEPLESK_INSERTSERVERDEDICATIRICHIESTE_FAILED", "Error encountered while insert Plesk Request for ServerDedicati.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_GET_SERVER_DEDICATI_RICHIESTE = new MessageCode("ERR_LICENSEPLESK_GET_SERVER_DEDICATI_RICHIESTE", "Error encountered while getting Plesk Request for ServerDedicati.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_PROCESSDATA = new MessageCode("ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_PROCESSDATA", "Error while processing one or more Plesk Request for ServerDedicati.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_EXCEPTION = new MessageCode("ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_EXCEPTION", "Error encountered while processing Plesk Request for ServerDedicati.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_INCOMPLETE = new MessageCode("ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_INCOMPLETE", "Error encountered while processing one of the request. See Result for more details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_BLOCKING = new MessageCode("ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_BLOCKING", "All request restricted by limit clause were processed with errors preventing other request from being processed. See Result for more details and fix errors to restore execution.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_SENDEMAIL = new MessageCode("ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_SENDEMAIL", "Error while Try to send email to customer on Plesk Request for ServerDedicati.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_GET_COMUNICAZIONI_LICENZE = new MessageCode("ERR_LICENSEPLESK_GET_COMUNICAZIONI_LICENZE", "Error encountered while getting Communication for Plesk Licenses.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_SYNCPLESKCOMUNICAZIONILICENZE_EXCEPTION = new MessageCode("ERR_LICENSEPLESK_SYNCPLESKCOMUNICAZIONILICENZE_EXCEPTION", "Error encountered while sync plesk communications.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_SYNCPLESKCOMUNICAZIONILICENZE_INCOMPLETE = new MessageCode("ERR_LICENSEPLESK_SYNCPLESKCOMUNICAZIONILICENZE_INCOMPLETE", "Error encountered while processing one of the communication. See Result for more details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_SYNCPLESKCOMUNICAZIONILICENZE_BLOCKING = new MessageCode("ERR_LICENSEPLESK_SYNCPLESKCOMUNICAZIONILICENZE_BLOCKING", "All communications restricted by limit clause were processed with errors preventing other communications from being sync. See Result for more details and fix errors to restore sync.", MessageCode.enMessageType.Error);

        public static MessageCode ERR_LICENSEPLESK_NOTIFICATIONTEMPLATEINFO_EXCEPTION = new MessageCode("ERR_LICENSEPLESK_NOTIFICATIONTEMPLATEINFO_EXCEPTION", "Error encountered while getting Notification Template details.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_ELSLICENSESMISSING_EXCEPTION = new MessageCode("ERR_LICENSEPLESK_ELSLICENSESMISSING_EXCEPTION", "Error encountered while getting ELS Licenses from Plesk Server. No ELS licenses found on environment.", MessageCode.enMessageType.Error);
        public static MessageCode ERR_LICENSEPLESK_ELSLICENSERETRIEVAL_EXCEPTION = new MessageCode("ERR_LICENSEPLESK_ELSLICENSERETRIEVAL_EXCEPTION", "Error encountered while getting ELS Licenses from Plesk Server. An exception occurred. See the attached log for details:", MessageCode.enMessageType.Error);

    }
}
