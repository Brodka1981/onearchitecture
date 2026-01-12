using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Interfaces.Cloud;
using Aruba.Interfaces.Common;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CloudWsEndUser;
using Aruba.ServiceReferences.WsAdminService;
using Aruba.Technorail.DAL;
using System;
using System.Data.Entity.Core.Objects;
using System.Linq;
using ReadModels = Aruba.Business.ReadModel;
using VDSOS_CDM = Aruba.Interfaces.Helpers.VDSOpenStackConfigManager;

namespace Aruba.Interfaces.Model
{
    public partial class TECHNO_SERV_ModelInterface : ModelInterfaceBase
    {
        ArubaTechnorailDAL dal = new ArubaTechnorailDAL();
        private System.Data.Entity.DbContextTransaction _technorailTransaction;

        private Cloud.WsAdminReadInterface wsAdminInterface = new Cloud.WsAdminReadInterface();
        private Cloud.WsAdminModelInterface wsAdminModelInterface = new Cloud.WsAdminModelInterface();

        public TECHNO_SERV_ModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public TECHNO_SERV_ModelInterface(UserContext userContext, ArubaTechnorailDAL dal)
            : base(userContext)
        {
            this.dal = dal;
        }

        public void BeginTransaction()
        {
            _technorailTransaction = dal.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void RollbackTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Rollback();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }
        }

        public void CommitTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Commit();
                _technorailTransaction.Dispose();
                _technorailTransaction = null;
            }
        }

        public bool UpdateOrInsertServiziAddebitiAutomaticiTicket(ServizioAddebitoAutomaticoTicket ticket)
        {
            var success = false;
            try
            {
                if (ticket.IDServizioAddebitoAutomaticoTicket > 0)
                    UpdateServiziAddebitiAutomaticiTicket(ticket);
                else
                    AddServiziAddebitiAutomaticiTicket(ticket);

                success = true;
            }
            catch (Exception)
            {
                success = false;
            }

            return success;
        }

        private void AddServiziAddebitiAutomaticiTicket(ServizioAddebitoAutomaticoTicket ticket)
        {
            dal.ArubaTechnorailContext.USP_AddServiziAddebitiAutomaticiTickets(
                   ticket.RenewOrderAndPayQueueStatus,
                   ticket.TicketStatus,
                   ticket.RenewOrderAndPayQueueMessage,
                   ticket.NextDateToRenewRetry,
                   ticket.CreationDate,
                   ticket.EditDate,
                   ticket.AttemptsToAutoRenew,
                   ticket.MailToSendPayOK,
                   ticket.MailToSendPayKO,
                   ticket.IDServizioAddebitoAutomatico);
        }

        private void UpdateServiziAddebitiAutomaticiTicket(ServizioAddebitoAutomaticoTicket ticket)
        {
            dal.ArubaTechnorailContext.USP_UpdateServiziAddebitiAutomaticiTickets(
                   ticket.RenewOrderAndPayQueueStatus,
                   ticket.TicketStatus,
                   ticket.RenewOrderAndPayQueueMessage,
                   ticket.NextDateToRenewRetry,
                   ticket.EditDate,
                   ticket.AttemptsToAutoRenew,
                   ticket.MailToSendPayOK,
                   ticket.MailToSendPayKO,
                   ticket.IDServizioAddebitoAutomaticoTicket);
        }

        //public TransationResult InsertDedicatedServer(string serverPassword, string serverName, int? loginID, int? loginTempID, int? anagIntID, int? artBandaID, int? artSoID, bool? purchasedServer, int? articleServiceID)
        //{
        //    var transationResult = new TransationResult();
        //    var returnValue = new ObjectParameter("return", typeof(int));
        //    var descErrore = new ObjectParameter("descErrore", typeof(string));
        //    dal.ArubaTechnorailContext.USP_InserisciServerDedicato(serverPassword, serverName, loginID, loginTempID, anagIntID, artBandaID, artSoID, purchasedServer, articleServiceID, returnValue, descErrore);
        //    transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
        //    transationResult.DescErrore = descErrore.Value.ToString();
        //    return transationResult;
        //}

        /// <summary>
        /// Insert a new server dedicated raid config record
        /// </summary>
        /// <param name="serverId"></param>
        /// <param name="hddArticleId"></param>
        /// <param name="quantity"></param>
        /// <param name="raidType"></param>
        /// <param name="descArticoloHdd">opz se hddid è null</param>
        public void InsertDedicatedServerRaidConfig(int serverId, int? hddArticleId, int quantity, int raidType, string descArticoloHdd)
        {
            dal.ArubaTechnorailContext.USP_DedicatedServers_AddConfigurazioneRaid(serverId, hddArticleId, quantity, raidType, descArticoloHdd);
        }

        /// <summary>
        /// Update a server dedicated raid config record
        /// </summary>
        /// <param name="serverId"></param>
        /// <param name="hddArticleId"></param>
        /// <param name="quantity"></param>
        /// <param name="raidType"></param>
        /// <param name="descArticoloHdd">opz se hddid è null</param>
        public void UpdateDedicatedServerRaidConfig(int serverId, int? hddArticleId, int quantity, int raidType, string descArticoloHdd)
        {
            dal.ArubaTechnorailContext.USP_DedicatedServers_UpdateConfigurazioneRaid(serverId, hddArticleId, quantity, raidType, descArticoloHdd);
        }

        public TransationResult InsertHousing(int? loginID, string serverName, int? actualBandwidth, int? anagIntID, int? artBandwidthID)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_InserisciHousing(loginID, serverName, actualBandwidth, anagIntID, artBandwidthID, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public void UpdateSmsExpirationAlertAndLastUseDate(int smsMobytId, bool expirationAlert, DateTime? lastUseDate = null)
        {
            dal.ArubaTechnorailContext.USP_SmsCart_UpdateExpirationAlertAndLastUseDate(smsMobytId, expirationAlert, lastUseDate);
        }

        public void UpdateSmsCreditoResiduo(int smsMobytId, decimal residualCredit)
        {
            dal.ArubaTechnorailContext.USP_SmsMobyt_UpdateCreditoResiduo(smsMobytId, residualCredit);
        } 

        public void UpdateMailDiregistrazione(int smsMobytId, string mailRegistration)
        {
            dal.ArubaTechnorailContext.USP_SmsMobyt_UpdateMailDiregistrazione(smsMobytId, mailRegistration);
        }

        public void UpdateIsTokenCerbero(int smsMobytId)
        {
            dal.ArubaTechnorailContext.USP_SmsMobyt_UpdateIsTokenCerbero(smsMobytId);
        }

        public void UpdateSmsActivationCodeReminder(int smsMobytId)
        {
            dal.ArubaTechnorailContext.USP_SmsCart_UpdateActivationCodeReminder(smsMobytId);
        }

        public void SetTrendooProfileValid(string profileName, string utenteValidazioneProfilo, string provenienzaValidazioneProfilo)
        {
            dal.ArubaTechnorailContext.USP_SmsCart_SetProfileValid(profileName, utenteValidazioneProfilo, provenienzaValidazioneProfilo);
        }

        public void InsertTrendooProfileEvasionRequestOrder(int orderId, int itemId, string clientIP)
        {
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_SMSMobyt_RichiediEvasioneOrdine(orderId, itemId, "CustomerArea", clientIP, descErrore, returnValue);

            if (Convert.ToInt32(returnValue.Value) < 0 )
            {
                throw new InvalidOperationException(string.Format("Calling USP_SMSMobyt_RichiediEvasioneOrdine returned error: {0}.", descErrore.Value));
            }
        }

        public void ResendActivationCode(string profileName)
        {
            dal.ArubaTechnorailContext.USP_SmsCart_ResendActivationCode(profileName);
        }

        public PasswordResetTrendooProfileInfo GetTrendooProfileInfo(string usernameMobyt)
        {
            var result = dal.ArubaTechnorailContext.USP_SMS_GetPasswordMobytByUsernameMobyt(usernameMobyt).SingleOrDefault();
            if (result != null)
            {
                return new PasswordResetTrendooProfileInfo() { IDSmsMobyt = result.IDSmsMobyt, IsPwdCerbero = result.IsPwdCerbero, IsTokenCerbero = result.IsTokenCerbero };
            }
            else
            {
                return null;
            }
        }

        public int UpdateSmsPassword(string login, string usernameMobyt, string oldPassword, string newPassword, bool isNewPasswordEncrypted)
        {
            ObjectParameter descErrore = new ObjectParameter("descErrore", typeof(string));
            ObjectParameter returnCode = new ObjectParameter("return", typeof(int));

            var res = dal.ArubaTechnorailContext.USP_Sms_UpdatePasswordMobyt(login, usernameMobyt, oldPassword, newPassword, isNewPasswordEncrypted, descErrore, returnCode);
            if ((returnCode.Value != DBNull.Value) && ((int)returnCode.Value < 0))
            {
                throw new InvalidOperationException(String.Format("Error in update sms password mobyt: '{0}'.", descErrore.Value));
            }
            return res;
        }

        public void EncryptTrendooPassword(int smsMobytId, string encryptedPassword)
        {
            dal.ArubaTechnorailContext.USP_SmsMobyt_EncryptTrendooPassword(smsMobytId, encryptedPassword);
        }

        public bool SaveAutomaticRenewalOrderId(int orderId, int idServizioAddebitoAutomatico)
        {
            var result = dal.ArubaTechnorailContext.USP_Insert_ServiziAddebitiAutomaticiOrdini(orderId, idServizioAddebitoAutomatico);

            return result > 0;
        }

        public void SaveFiberServiziAddebitiAutomaticiOrdini(int orderId, int idServizioAddebitoAutomatico)
        {
            dal.ArubaTechnorailContext.USP_Fiber_SaveServiziAddebitiAutomaticiOrdini(orderId, idServizioAddebitoAutomatico);
        }

        public void DisableFiberAutoPayDevice(int serviceId)
        {
            dal.ArubaTechnorailContext.USP_Fiber_DisableAutoPayDevice(serviceId);
        }

        public bool SetOrderIDAndBlockRenew(ServizioAddebitoAutomatico saa)
        {
            bool success = false;
            try
            {
                dal.ArubaTechnorailContext.USP_SetOrderIDAndBlockRenew(saa.OrderID, saa.IDServizioAddebitoAutomatico, saa.ServiceType);
                success = true;
            }
            catch
            {
                success = false;
            }

            return success;
        }

        public bool UpdateAutomaticConfig(int idAutomaticConfig, DateTime lastAllServiceExecution)
        {
            int result = dal.ArubaTechnorailContext.USP_UpdateAutomaticConfig(idAutomaticConfig, lastAllServiceExecution);
            return result > 0;
        }

        public int SMSTarget_EvadiOrdine(int ordine)
        {
            var descErrore = new ObjectParameter("descErrore", typeof(String));
            var ret = new ObjectParameter("return", typeof(int));

            return dal.ArubaTechnorailContext.USP_SMSTarget_EvadiOrdine(ordine, descErrore, ret);
        }

        public int SMSMobyt_RichiediEvasioneOrdine_Intranet(int ordine, int IDItems, string operatoreLogin, string operatoreIP)
        {
            var descErrore = new ObjectParameter("descErrore", typeof(String));
            var ret = new ObjectParameter("return", typeof(int));

            return dal.ArubaTechnorailContext.USP_SMSMobyt_RichiediEvasioneOrdine_Intranet(ordine, IDItems, operatoreLogin, operatoreIP, descErrore, ret);
        }

        public bool SetDataDisattivazione(int idSmsMobyt, DateTime dataDisattivazione)
        {
            var result = dal.ArubaTechnorailContext.USP_SmsMobyt_SetDataDisattivazione(idSmsMobyt, dataDisattivazione);

            return result > 0;
        }

        public void SetAutoRenewFrequencyDurationDcService(Business.DTO.Enums.DcServiceType dcServiceType, int serviceId, int? frequencyDuration)
        {
            dal.ArubaTechnorailContext.USP_DcService_SetAutoRenewFrequencyDuration((int)dcServiceType, serviceId, frequencyDuration);
        }

        public bool SmsMobyt_UpdateAutoRenewDetail(int smsMobytID, int? IdVarianteArticolo, int? autoRenewLimit)
        {
            int result = dal.ArubaTechnorailContext.USP_SmsMobyt_UpdateAutoRenewDetail(smsMobytID, IdVarianteArticolo, autoRenewLimit);
            return result > 0;
        }

        public void SetServiziAddebitiAutomaticiTicket(ServizioAddebitoAutomaticoTicket ticket)
        {
            if (ticket.IDServizioAddebitoAutomaticoTicket > 0)
                UpdateServiziAddebitiAutomaticiTicket(ticket);
            else
                AddServiziAddebitiAutomaticiTicket(ticket);
        }

        public void SetAutoRenewFrequencyAdsl(int serviceId, int? frequencyDuration)
        {
            dal.ArubaTechnorailContext.USP_Adsl_SetAutoRinnovo(serviceId, frequencyDuration);
        }

        public void SetPendingDcServiceCloudBackupProvisionings(int PendingDcServiceCloudBackupProvisioningId, bool processed, DateTime? executionDate, string error)
        {
            dal.ArubaTechnorailContext.USP_SetPendingDcServiceCloudBackupProvisioning(PendingDcServiceCloudBackupProvisioningId, processed, executionDate, error);                
        }

        public void SetDedicatedServerCloudBackup(int dedicatedServerId, int? cloudBackupArticleId, int? cloudBackupAccountId, string cloudBackupUsername, string cloudBackupUrl)
        {
            dal.ArubaTechnorailContext.USP_SetDedicatedServerCloudBackup(dedicatedServerId, cloudBackupArticleId, cloudBackupAccountId, cloudBackupUsername, cloudBackupUrl);
        }

        public void SetServerPositionArticleId(int? dedicatedServerId, int? serverPositionArticleId)
        {
            dal.ArubaTechnorailContext.USP_DedicatedServers_SetServerPositionArticleId(dedicatedServerId, serverPositionArticleId);

        }

        public void EnqueueNewCloudBackupProvisioning(int dedicatedServerId, int idItems, PendingDcServiceCloudBackupProvisioningType provisioningType, DateTime? dateToRun = null)
        {
            dal.ArubaTechnorailContext.USP_DedicatedServers_EnqueueNewCloudBackupProvisioning(dedicatedServerId, idItems, dateToRun, (int)provisioningType);
        }


        #region VDSOpenStack

        #region Cloud Web Api interface
        public WsAdminClient GetCloudVDSOpenStackWsAdminInstance(WsAdminClient wsAdminService = null)
        {
            if (wsAdminService == null || VDSOS_CDM.ValidateAdminToken)
            {
                wsAdminService = new ServiceManager().GetWsAdminServiceByConfigSection(VDSOS_CDM.CfgKeyPrefix, true, wsAdminService?.ClientCredentials.UserName.Password);
            }

            return wsAdminService;
        }

        public WsEndUserClient GetCloudVDSOpenStackWsEndUserInstance(int customerUserId, string customerUsername, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            return new ServiceManager().GetWsEndUserServiceByWsAdmin(wsAdminService, customerUserId, customerUsername, null, VDSOS_CDM.CfgKeyPrefix, wsAdminService?.ClientCredentials.UserName.Password, VDSOS_CDM.ValidateAdminToken, ipAddress);
        }

        public ReadModels.CloudUser CreateCloudVDSOpenStackCustomer(string arubaLogin, WsAdminClient wsAdminService = null)
        {
            wsAdminService = GetCloudVDSOpenStackWsAdminInstance(wsAdminService);
            return wsAdminModelInterface.CreateCloudCustomerUser(wsAdminService, arubaLogin, VDSOS_CDM.CompanyId, 0, VDSOS_CDM.CurrencyCode);
        }

        public ReadModels.CloudOpenStackNewServer CreateCloudVDSOpenStackServer(int openstackFlavorId, string serverName, string adminPwd, int osTemplateId, int? customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            return wsEndUserInterface.CreateOpenStackServer(openstackFlavorId, serverName, adminPwd, osTemplateId);
        }

        public bool UpdateCloudVDSOpenStackServer(int serverId, int flavorId, int? customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            return wsEndUserInterface.UpdateOpenStackServerFlavor(serverId, flavorId);
        }

        //DeleteServer  
        public bool DeleteCloudVDSOpenStackServer(int serverId, int? customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            return wsEndUserInterface.DeleteServer(serverId);
        }

        //StartServer
        public bool StartCloudVDSOpenStackServer(int serverId, int? customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            return wsEndUserInterface.StartServer(serverId);
        }

        //StopServer --> shutdown 
        public bool StopCloudVDSOpenStackServer(int serverId, int? customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            return wsEndUserInterface.StopServer(serverId);
        }

        //PowerOffServer --> forces to halt the server 
        public bool PowerOffCloudVDSOpenStackServer(int serverId, int? customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            return wsEndUserInterface.PowerOffServer(serverId);
        }

        //RenameServer  - to be tested
        //public bool RenameCloudVDSOpenStackServer(int serverId, string serverName, int? customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        //{
        //    if (string.IsNullOrEmpty(serverName)) {
        //        throw new ArgumentException("RenameCloudVDSOpenStackServer - Invalid argument \"serverName\": the argument is null or empty!");
        //    }

        //    var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

        //    return wsEndUserInterface.RenameServer(serverId, serverName);
        //}
        #endregion Cloud Web Api interface

        public void EnqueueNewVDSOpenStackProvisioning(int serverId, int? orderId, string terces, DateTime? dateToRun, Business.DTO.Enums.VDSOpenStackPendingsProvisioningType provisioningType)
        {
            dal.ArubaTechnorailContext.USP_DedicatedServers_EnqueueNewVDSOpenStackProvisioning(serverId, orderId, terces, dateToRun, (int)provisioningType);
        }

        public void CreateNewVDSOpenStack(int serverId)
        {
            dal.ArubaTechnorailContext.USP_DedicatedServers_CreateNewVDSOpenStack(serverId);
        }

        public void SetVDSOpenStack(Business.DTO.VDSOpenStackServer vdsOpenStackServer)
        {
            SetVDSOpenStack(vdsOpenStackServer.ServerId, vdsOpenStackServer.CloudDatacenterId, vdsOpenStackServer.CloudServerId, vdsOpenStackServer.CloudServerName, vdsOpenStackServer.CloudServerUniqueName, vdsOpenStackServer.CloudServerIPAddress, vdsOpenStackServer.CloudUsername, vdsOpenStackServer.CloudUserId, vdsOpenStackServer.IDArtFlavor);
        }

        public void SetVDSOpenStack(int serverId, int? cloudDatacenterId, int? cloudServerId, string cloudServerName, string cloudServerUniqueName, string cloudServerIPAddress, string cloudUsername, int? cloudUserid, int? iDArtFlavor)
        {
            var rowsAffected = dal.ArubaTechnorailContext.USP_DedicatedServers_SetVDSOpenStack(serverId, cloudDatacenterId, cloudServerId, cloudServerName, cloudServerUniqueName, cloudServerIPAddress, cloudUsername, cloudUserid, iDArtFlavor);
            if (rowsAffected == 0) {
                throw new InvalidOperationException($"USP_DedicatedServers_SetVDSOpenStack failed with server-id {serverId}: no rec updated.");
            }
        }

        public void EvadeVDSOpenStackOrder(int orderId)
        {
            try {
                var rowsAffected = dal.ArubaTechnorailContext.USP_DedicatedServers_EvadeVDSOpenStackOrder(orderId);
            }
            catch(Exception ex) {
                throw new InvalidOperationException($"USP_DedicatedServers_EvadeVDSOpenStackOrder failed for the order {orderId}: {ex.Message}", ex);
            }
        }

        public void SetVDSOpenStackProvisioning_JobId(int provisioningId, int? jobId, int? cloudServerId)
        {
            var rowsAffected = dal.ArubaTechnorailContext.USP_DedicatedServers_SetVDSOpenStackProvisioning_JobId(provisioningId, jobId, cloudServerId);
            if (rowsAffected == 0) {
                throw new InvalidOperationException($"USP_DedicatedServers_SetVDSOpenStackProvisioning_JobId failed with provisioningId {provisioningId} and jobId {jobId}: no rec updated.");
            }
        }

        public void SetVDSOpenStackProvisioning_Processed(int provisioningId, string note = null)
        {
            var rowsAffected = dal.ArubaTechnorailContext.USP_DedicatedServers_SetVDSOpenStackProvisioning_Processed(provisioningId, note);
            if (rowsAffected == 0) {
                throw new InvalidOperationException($"USP_DedicatedServers_SetVDSOpenStackProvisioning_Processed failed with provisioningId {provisioningId}: no rec updated.");
            }
        }

        public void SetVDSOpenStackProvisioning_LogError(int provisioningId, string error)
        {
            dal.ArubaTechnorailContext.USP_DedicatedServers_SetVDSOpenStackProvisioning_LogError(provisioningId, error);
        }

        public void SetVDSOpenStackProvisioning_IncrementNumRetry(int provisioningId)
        {
            dal.ArubaTechnorailContext.USP_DedicatedServers_SetVDSOpenStackProvisioning_IncrementNumRetry(provisioningId);
        }

        public void SetVDSOpenStackOfflineStatus(int serverId)
        {
            var rowsAffected = dal.ArubaTechnorailContext.USP_DedicatedServers_SetVDSOpenStackOfflineStatus(serverId);
            if (rowsAffected == 0) {
                throw new InvalidOperationException($"USP_DedicatedServers_SetVDSOpenStackOfflineStatus failed with serverId {serverId}: no rec updated.");
            }
        }

        public void SetVDSOpenStackDeletionStatus(int serverId)
        {
            var rowsAffected = dal.ArubaTechnorailContext.USP_DedicatedServers_SetVDSOpenStackDeletionStatus(serverId);
            if (rowsAffected == 0) {
                throw new InvalidOperationException($"USP_DedicatedServers_SetVDSOpenStackDeletionStatus failed with serverId {serverId}: no rec updated.");
            }
        }

        #endregion VDSOpenStack
    }
}