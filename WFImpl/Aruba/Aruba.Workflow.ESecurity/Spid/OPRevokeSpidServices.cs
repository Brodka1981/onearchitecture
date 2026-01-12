using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.TECHNORAIL.ESecurity.Spid;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.ExentricaSignUpService;
using Aruba.Workflow.ESecurity.Spid.OPValidators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OPRevokeSpidServices : OperationBase<RevokeSpidServicesRequest, RevokedExentricaServiceResult, OPRevokeSpidServicesValidator>
    {
        private readonly ISpidBusinessLayer _spidBl;
        private readonly ISpidProvisioningProvider _spidProvider;
        private readonly bool PermitDelete;
        private StringBuilder _sb;

        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return false; } }
        public override void Reverse() { }

        public OPRevokeSpidServices(
            ISpidBusinessLayer spidBl,
            ISpidProvisioningProvider spidProvider,
            RevokeSpidServicesRequest parameter) : base(parameter)
        {
            if (spidBl == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(nameof(OPRevokeSpidServices), "ISpidBusinessLayer"));
            _spidBl = spidBl;

            if (spidProvider == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(nameof(OPRevokeSpidServices), "ISpidProvisioningProvider"));
            _spidProvider = spidProvider;

            PermitDelete = parameter.PermitDelete;
        }

        public override void Run()
        {
            Result = new RevokedExentricaServiceResult();
            bool revokeSuccess, revokeSkipped, isIdentity;
            int externalId;
            string aidp;
            DateTime today = DateTime.Now.Date;
            DateTime? updatedExpirationDate;
            ServiceStatus? updatedStatus;
            GetSpidServiceDetailResult spidServiceDetail;
            Business.DTO.ExternalServices.Exentrica.Spid spidExternalData;
            Business.DTO.ExternalServices.Response.Excentrica.RevokeIdentityConfirmResponse revokeIdentityConfirmResponse;
            Business.DTO.ExternalServices.Response.Excentrica.RevokeIdentityCredentialResponse revokeIdentityCredentialResponse;
            IList<UpdatedExentricaService> updatedResult;
            UpdatedExentricaService updated;

            SpidServicesToRevokeEnumerator serviceToRevokeEnumerator = null;

            try
            {
                var revokeConservationFile = _spidBl.GetRevokeSpidConservationFile();
                if (revokeConservationFile == null)
                    throw new Exception("Unable to retrieve the file {0} needed to revoke identity");

                serviceToRevokeEnumerator = new SpidServicesToRevokeEnumerator(
                    _spidBl, 
                    Parameter.StartingDateTime, 
                    Parameter.OrderGraceDays , 
                    Parameter.MaxServicesToRevoke,
                    Parameter.DayFromNoteToSkip
                    );

                foreach (var serviceIdToRevoke in serviceToRevokeEnumerator)
                {
                    // reset
                    _sb = new StringBuilder();
                    revokeSkipped = false;
                    revokeSuccess = false;
                    isIdentity = false;
                    externalId = default(int);
                    aidp = null;
                    updatedExpirationDate = null;
                    updatedStatus = null;
                    spidExternalData = null;
                    spidServiceDetail = null;
                    revokeIdentityConfirmResponse = null;
                    revokeIdentityCredentialResponse = null;
                    updatedResult = null;

                    try
                    {
                        serviceToRevokeEnumerator.SetOffSet(serviceIdToRevoke);

                        // get data
                        spidServiceDetail = _spidBl.GetSpidServiceDetail(serviceIdToRevoke);

                        // if not found on ArubaDelivery
                        if (spidServiceDetail == null)
                            throw new Exception(string.Format("Unable to get details for service {0}", serviceIdToRevoke));

                        isIdentity = spidServiceDetail.SpidIdentityTypesId.HasValue;

                        // Get AIDP or CredentialID
                        aidp = isIdentity ? spidServiceDetail.SpidID : _spidBl.GetSpidIdentityIdFromServiceId(serviceIdToRevoke);

                        // Get data from SPID BE
                        // use Personal because the identification is not important to retrieve
                        if (!string.IsNullOrEmpty(aidp))
                        {
                            try
                            {
                                spidExternalData = _spidProvider.GetEntireSpidService(aidp, SpidDevisuType.SpidPersonal);
                            }
                            // catch only this error, other go to external Exception
                            catch (InvalidOperationException spidInvEx)
                            {
                                ComposeString($"Fail when retrieve data from SPID BE for ServiceID {serviceIdToRevoke}. Skip Revoke and Apply Delete Status - Message: {spidInvEx.Message} - StackTrace: {spidInvEx.StackTrace}");
                            }
                        }
                        else
                            // log missing aidp
                            ComposeString(string.Format("AIDP not found for ServiceID {0}.", serviceIdToRevoke));

                        // service not found on spid be, then delete on ArubaDelivery
                        if (spidExternalData == null)
                        {
                            // if not permit delete
                            if (!PermitDelete)
                            {
                                // add log
                                ComposeString("Config 'PermitDelete' is false.");
                                Result.RevokeResult.Add(new RevokedExentricaService
                                {
                                    SuccessRevoke = false,
                                    RevokeSkipped = true,
                                    ServiceID = serviceIdToRevoke,
                                    ErrorMessage = _sb.ToString(),
                                });
                                // set to get next                                
                                continue;
                            }

                            // set to delete
                            revokeSkipped = true;
                            updatedStatus = ServiceStatus.Deleted;
                            updatedExpirationDate = spidServiceDetail.ExpiresOnUtc;
                        }
                        else
                            // get data from provider
                            GetDataUpdated(spidServiceDetail,
                                           spidExternalData,
                                           out externalId,
                                           out updatedExpirationDate,
                                           out updatedStatus);

                        // check if has expire date
                        if (!updatedExpirationDate.HasValue)
                            throw new Exception(string.Format("Unable to revoke service {0}. Expire Date from provider not found", spidServiceDetail.ServiceID));

                        // Section Revoke on Spid BE - if not necessary or the expire date is after today
                        if (   !revokeSkipped 
                            && updatedExpirationDate.Value.Date < today.Date 
                            && PermitDelete 
                            && !updatedStatus.Equals(ServiceStatus.Deleted)
                        )
                        {
                            // revoke identity with aidp and send fake document
                            if (isIdentity)
                            {
                                // if missing aidp
                                if (string.IsNullOrWhiteSpace(aidp))
                                {
                                    // log missing
                                    ComposeString("AIDP not found , revokeSkipped = true.");
                                    // and sign skip revoke
                                    revokeSkipped = true;
                                }
                                else
                                {
                                    // request revoke entire identity - delete related services
                                    revokeIdentityConfirmResponse = _spidProvider.RevokeIdentityConfirm(
                                    new Business.DTO.ExternalServices.Request.Exentrica.RevokeIdentityConfirmRequest(
                                        aidp,
                                        tipoCausaStatoIdentitaEnum.REVOCATA_SCADENZA_CONTRATTUALE,
                                        revokeConservationFile.FileName,
                                        revokeConservationFile.Content)
                                    );

                                    if (revokeIdentityConfirmResponse == null)
                                        throw new Exception(string.Format("Unable to revoke identity {0}. Error from provider: no response", aidp));

                                    if (!revokeIdentityConfirmResponse.Success)
                                        throw new Exception(string.Format("Unable to revoke identity {0}. Error from provider: {1} Code: {2}", aidp, revokeIdentityConfirmResponse.ErrorMessage , revokeIdentityConfirmResponse.ErrorCode));

                                    revokeSuccess = true;
                                }
                            }
                            // revoke credential
                            else
                            {
                                // if missing externalid
                                if (externalId.Equals(default(int)))
                                {
                                    // sign skip revoke
                                    revokeSkipped = true;
                                    // add log
                                    ComposeString("externalId not found , revokeSkipped = true.");
                                }
                                else
                                {
                                    // request revoke only credential
                                    revokeIdentityCredentialResponse = _spidProvider.RevokeIdentityCredential(aidp, externalId);

                                    if (revokeIdentityCredentialResponse == null)
                                        throw new Exception(string.Format("Unable to revoke serviceId {0}. Error from provider: no response", serviceIdToRevoke));

                                    if (!revokeIdentityCredentialResponse.Success)
                                        throw new Exception(string.Format("Unable to revoke serviceId {0}. Error from provider: {1} Code: {2}", serviceIdToRevoke, revokeIdentityCredentialResponse.ErrorMessage, revokeIdentityCredentialResponse.ErrorCode));

                                    revokeSuccess = true;
                                }
                            }

                            // set deleted status 
                            updatedStatus = ServiceStatus.Deleted;

                            // if revoke is executed, then sign to revoked
                            if (revokeSuccess && !Result.RevokedServices.Contains(serviceIdToRevoke))
                                Result.RevokedServices.Add(serviceIdToRevoke);
                        }
                        else
                        {
                            // if skip is true, then the service is not found. So revoke is completed on SPID BE
                            if (revokeSkipped)
                                revokeSuccess = true;

                            revokeSkipped = true;

                            if (!PermitDelete)
                                ComposeString("Config 'PermitDelete' is false.");
                            else if (!revokeSuccess)
                                // store when expireddate is major than today
                                ComposeString(
                                    string.Format("Service {0} ({1}) was not expired ({2}) on Exentrica systems, revoke was skipped.",
                                        serviceIdToRevoke,
                                        aidp,
                                        updatedExpirationDate?.ToShortDateString()
                                    )
                                );
                        }

                        try
                        {
                            // add note when revoke has requestd and applied
                            if (revokeSuccess && !revokeSkipped)
                                _spidBl.InsertNotDuplicatedNote(
                                    serviceIdToRevoke,
                                    $"The revocation request was successful on {DateTime.Now.Date.ToShortDateString()} for ExpireDate: {updatedExpirationDate}.",
                                    nameof(OPRevokeSpidServices));
                        }
                        catch (Exception ex3)
                        {
                            // insert note isn't important
                            ComposeString($"Error on insert note for Serviceid: {serviceIdToRevoke} Message: {ex3.Message} Stacktrace: {ex3.StackTrace}.");
                        }

                        if (!UpdateDeliveryData(serviceIdToRevoke, spidServiceDetail.ServiceStatusID, updatedStatus.Value, updatedExpirationDate.Value))
                            ComposeString($"Failed update Serviceid: {serviceIdToRevoke} with status: Deleted.");

                        // update credentials when revoke not happens
                        if (isIdentity)
                        {
                            // if revoked, then set status deleted on all services related at identity
                            if (revokeSuccess)
                            {
                                // delete child accounts and services
                                DeleteChildCredentials(serviceIdToRevoke);
                                DeleteSubAccounts(aidp);
                            }
                            else
                            {
                                updatedResult = new List<UpdatedExentricaService>();

                                // loop for update all credentials with provider's data
                                foreach (var credentialServiceId in _spidBl.GetSpidChildServices(serviceIdToRevoke))
                                {
                                    updated = new UpdatedExentricaService()
                                    {
                                        ServiceID = credentialServiceId.ServiceID,
                                        SuccessUpdate = false,
                                        ErrorMessage = null,
                                    };

                                    try
                                    {
                                        spidServiceDetail = _spidBl.GetSpidServiceDetail(credentialServiceId.ServiceID);
                                        if (spidServiceDetail == null)
                                            updated.ErrorMessage = $"Error updating service {credentialServiceId.ServiceID} (ParentServiceID: {serviceIdToRevoke}) - Error: no service data found";
                                        else
                                        {
                                            GetDataUpdated(spidServiceDetail,
                                                           spidExternalData,
                                                           out externalId,
                                                           out updatedExpirationDate,
                                                           out updatedStatus);

                                            if (!updatedExpirationDate.HasValue)
                                                updated.ErrorMessage = $"Error updating service {credentialServiceId.ServiceID} (ParentServiceID: {serviceIdToRevoke}) - Error: no data found from provider";
                                            else
                                            {
                                                updated.SuccessUpdate = UpdateDeliveryData(credentialServiceId.ServiceID, spidServiceDetail.ServiceStatusID, updatedStatus.Value, updatedExpirationDate.Value);

                                                // if retrieved status Deleted , then add on deleted
                                                if (updated.SuccessUpdate)
                                                {
                                                    if (updatedStatus.Value.Equals(ServiceStatus.Deleted))
                                                        AddToDeletedChildServices(credentialServiceId.ServiceID);
                                                }
                                                else
                                                    ComposeString($"Failed update Serviceid: {serviceIdToRevoke} with status: {updatedStatus.Value}.");
                                            }
                                        }
                                    }
                                    catch (Exception ex2)
                                    {
                                        updated.SuccessUpdate = false;
                                        updated.ErrorMessage = $"Error updating service {credentialServiceId.ServiceID} (ParentServiceID: {serviceIdToRevoke}) - Error: {ex2.Message} - StackTrace: {ex2.StackTrace}";
                                    }

                                    updatedResult.Add(updated);
                                }
                            }
                        }

                        // if not permit delete
                        if (!PermitDelete)
                        {
                            // add log
                            ComposeString("Data from SPID BE found , then some items are updated.");
                        }
                    }
                    catch (Exception ex)
                    {
                        _spidBl.RollBackDeliveryModelTran();

                        try
                        {
                            // add note when ERROR has throw
                            _spidBl.InsertNotDuplicatedNote(serviceIdToRevoke, $"REVOKE_ERROR : {ex.Message}", nameof(OPRevokeSpidServices));
                        }
                        catch (Exception exNote)
                        {
                            // insert note isn't important
                            ComposeString($"Error on insert REVOKE_ERROR note for Serviceid: {serviceIdToRevoke} Message: {exNote.Message} Stacktrace: {exNote.StackTrace}.");
                        }

                        ComposeString($"Error on revoke Serviceid: {serviceIdToRevoke} (ExpireDate :  {updatedExpirationDate}) Message: {ex.Message} Stacktrace: {ex.StackTrace} .");
                    }

                    Result.RevokeResult.Add(new RevokedExentricaService
                    {
                        SuccessRevoke = revokeSuccess,
                        RevokeSkipped = revokeSkipped,
                        ServiceID = serviceIdToRevoke,
                        UpdatedResult = updatedResult,
                        ErrorMessage = _sb.ToString(),
                    });
                }
            }
            catch (Exception err)
            {
                _spidBl.RollBackDeliveryModelTran();
                _sb.AppendLine();
                ComposeString(string.Concat(" Exception Error : ", err.Message));
                if (serviceToRevokeEnumerator  != null)
                    ComposeString(string.Concat(" with ServiceID : ", serviceToRevokeEnumerator.Current, " at Cycle : ", serviceToRevokeEnumerator.LeftOver));
                ComposeString(string.Concat(" StackTrace : ", err.StackTrace));
                Result.ErrorExecution = _sb.ToString();
            }
        }

        /// <summary>
        /// Delete all credential related on serviceid ( identity )
        /// </summary>
        /// <param name="serviceId"></param>
        private void DeleteChildCredentials(int serviceId)
        {
            if (serviceId <= default(int))
                return;

            var credentials = _spidBl.GetSpidChildServices(serviceId);

            if (credentials == null || !credentials.Any())
                return;

            foreach (var cred in credentials)
                if (UpdateDeliveryData(cred.ServiceID, cred.ServiceStatusID, ServiceStatus.Deleted))
                    AddToDeletedChildServices(cred.ServiceID);                    
        }

        /// <summary>
        /// Delete all SubAccount related at AIDP
        /// </summary>
        /// <param name="aidp"></param>
        private void DeleteSubAccounts(string aidp)
        {
            if (string.IsNullOrWhiteSpace(aidp))
                return;

            var childAccounts = _spidBl.GetSpidChildAccounts(aidp);

            if (childAccounts == null || childAccounts.ChildAccounts == null || !childAccounts.ChildAccounts.Any())
                return;

            int oldStat;
            foreach (var childAccount in childAccounts.ChildAccounts)
            {
                oldStat = 0;
                // set "deleted" on account's childerns
                DeleteChildCredentials(childAccount.ServiceId);
                oldStat = _spidBl.GetSpidServiceDetail(childAccount.ServiceId).ServiceStatusID;
                if (UpdateDeliveryData(childAccount.ServiceId, oldStat, ServiceStatus.Deleted)) //  ServiceStatus.Active is fake
                    AddToDeletedChildServices(childAccount.ServiceId);
            }          
        }

        /// <summary>
        /// add to deleted services list
        /// </summary>
        /// <param name="serviceid"></param>
        private void AddToDeletedChildServices(int serviceid)
        {
            if (!Result.DeletedChildServices.Contains(serviceid))
                Result.DeletedChildServices.Add(serviceid);
        }

        /// <summary>
        /// Update data to ArubaDelivery
        /// </summary>
        /// <param name="serviceId"></param>
        /// <param name="status"></param>
        /// <param name="expireDate"></param>
        private bool UpdateDeliveryData(int serviceId, int oldStatus, ServiceStatus newStatus, DateTime? expireDate = null)
        {
            bool success;
            int errorCode;
            string errorMessage;
            _spidBl.BeginDeliveryModelTran();
            try
            {
                // if new state is delete, then use alternative store procedure
                if (!oldStatus.Equals((int)ServiceStatus.Deleted) && newStatus.Equals(ServiceStatus.Deleted))
                {
                    if (!_spidBl.DeleteSpidServices(serviceId, out errorCode, out errorMessage))
                        throw new Exception(errorMessage);
                }
                else
                    _spidBl.UpdateSpidService(new UpdateSpidService
                    {
                        ServiceId = serviceId,
                        Status = (int)newStatus,
                        ExpirationDateUtc = expireDate,
                    });

                _spidBl.CommitDeliveryModelTran();
                success = true;
            }
            catch (Exception ex) 
            {
                success = false;
                _spidBl.RollBackDeliveryModelTran();
                ComposeString($"Error on update serviceId: {serviceId} with status : {newStatus} [Old: {oldStatus}] and expire date : {expireDate?.ToShortDateString()} Error : {ex.Message}");
            }

            return success;
        }

        /// <summary>
        /// Compose string for log
        /// </summary>
        /// <param name="sb"></param>
        /// <param name="message"></param>
        private void ComposeString(string message)
        {
            if (_sb == null)
                _sb = new StringBuilder();

            _sb.Append($"- {message}");
        }

        /// <summary>
        ///  Merge data with provider's informations
        /// </summary>
        /// <param name="spidServiceDetail"></param>
        /// <param name="spidExternalData"></param>
        /// <param name="externalId"></param>
        /// <param name="updatedExpirationDate"></param>
        /// <param name="updatedStatus"></param>
        private void GetDataUpdated(
            GetSpidServiceDetailResult spidServiceDetail,
            Business.DTO.ExternalServices.Exentrica.Spid spidExternalData,
            out int externalId,
            out DateTime? updatedExpirationDate,
            out ServiceStatus? updatedStatus)
        {

            externalId = 0;
            updatedExpirationDate = spidServiceDetail.ExpiresOnUtc;
            updatedStatus = ServiceStatus.Deleted;

            if (spidServiceDetail == null || spidExternalData == null)
                return;

            Business.DTO.ExternalServices.Exentrica.SpidOTPDetails otp = null;
            Business.DTO.ExternalServices.Exentrica.SpidL3Details l3 = null;

            if (spidServiceDetail.SpidIdentityTypesId.HasValue)
            {
                if (spidExternalData.Identity == null)
                    throw new Exception(string.Format("No data found from provider for ServiceID : {0}", spidServiceDetail.ServiceID));

                updatedStatus = _spidBl.ToArubaDeliveryIdentityStateID(spidExternalData.Identity.Status);
                if (spidExternalData.Identity.ExpireUtcTime > DateTime.MinValue)
                    updatedExpirationDate = spidExternalData.Identity.ExpireUtcTime;
            }
            else if (spidServiceDetail.OTPServiceTypeId.HasValue)
            {
                if (!spidServiceDetail.OTPExternatID.HasValue)
                    return;

                otp = spidExternalData.OTPs.Where(o => o.CredentialID.Equals(spidServiceDetail.OTPExternatID.Value)).SingleOrDefault();

                if (otp == null)
                    throw new Exception(string.Format("No data found from provider for ServiceID : {0}", spidServiceDetail.ServiceID));

                externalId = otp.CredentialID;
                updatedStatus = _spidBl.ToArubaDeliveryCredentialStateID(_spidBl.ToServiceState(spidServiceDetail.ServiceStatusID), otp.DeviceType, otp.Status);
                if (otp.ExpireUtcTime > DateTime.MinValue)
                    updatedExpirationDate = otp.ExpireUtcTime;
            }
            else if (spidServiceDetail.L3ServiceTypeId.HasValue)
            {
                if (!spidServiceDetail.L3ExternalId.HasValue)
                    return;

                l3 = spidExternalData.L3s.Where(o => o.CredentialID.Equals(spidServiceDetail.L3ExternalId.Value)).SingleOrDefault();

                if (l3 == null)
                    throw new Exception(string.Format("No data found from provider for ServiceID : {0}", spidServiceDetail.ServiceID));

                externalId = l3.CredentialID;
                updatedStatus = _spidBl.ToArubaDeliveryCredentialStateID(_spidBl.ToServiceState(spidServiceDetail.ServiceStatusID), l3.DeviceType, l3.Status);
                if (l3.ExpireUtcTime > DateTime.MinValue)
                    updatedExpirationDate = l3.ExpireUtcTime;
            }
        }

    }

}
