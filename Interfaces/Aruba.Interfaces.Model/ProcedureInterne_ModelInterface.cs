using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ProcedureInterne;
using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline;
using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Procedure_Interne.DAL;
using Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;

namespace Aruba.Interfaces.Model
{
    public class ProcedureInterne_ModelInterface : ModelInterfaceBase
    {
        #region Private Member
        private ArubaProcedure_InterneDAL _dalpi;
        private DbContextTransaction _piTransaction;
        private const string patternDateDal = "yyyy-MM-dd hh:mm:ss";
        private static readonly string _redirectTransactionUrl = ConfigurationManager.AppSettings["ChangeDataNoAuthOnline.redirectTransactionUrl"];
        #endregion Private Member

        #region Public Method
        public ProcedureInterne_ModelInterface(UserContext userContext) : base(userContext)
        {
            if (_dalpi == null)
                _dalpi = new ArubaProcedure_InterneDAL();
        }

        /// <summary>
        /// Insert in Procedure_Interne Database the informations of Delivery OTP SPID Services
        /// </summary>
        /// <param name="spedizione"></param>
        /// <returns></returns>
        public int InserisciSpedizione(Spedizione spedizione)
        {
            // Check input
            if (spedizione == null)
                throw new ArgumentNullException(nameof(spedizione));

            int idSpedizione = 0;

            try
            {
                // Init Transaction
                BeginTransaction();

                // Execute
                idSpedizione = InsertSpedizione(spedizione);

                if (idSpedizione > 0)
                {
                    spedizione.SpedizioniOrdini.ForEach(item => {
                        item.IDSpedizione = idSpedizione;
                        InsertSpedizioniOrdini(item);
                    });

                    //  Commit Transaction
                    CommitTransaction();
                }
            }
            catch (Exception ex)
            {
                //  Rollback Transaction
                RollbackTransaction();
                throw new Exception("Error occured on InserisciSpidSpedizioni - Error :" + ex.Message);
            }

            return idSpedizione;
        }

        /// <summary>
        /// Update in Procedure_Interne Database the informations of Delivery OTP SPID Services
        /// </summary>
        /// <param name="input">List<SpedizioneOrdine> </param>
        /// <returns>bool</returns>
        public bool UpdateSpedizioni(List<SpedizioneOrdine> input)
        {
            // Check input
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            try
            {
                // Init Transaction
                BeginTransaction();

                // Execute
                foreach (SpedizioneOrdine item in input)
                {
                    if (UpdateSpedizioniOrdini(item))
                        throw new Exception("Error occured on update SpedizioniOrdine with ID " + item.IDSpedizione);
                }

                //  Commit Transaction
                CommitTransaction();
            }
            catch (Exception ex)
            {
                //  Rollback Transaction
                RollbackTransaction();
                throw new Exception("Error occured on InserisciSpidSpedizioni - Error :" + ex.Message);
            }

            return true;
        }

        public bool IsValidPasswordResetToken(string token)
        {
            // Check input
            if (token == null)
                throw new Exception("Error occured in IsValidPasswordResetToken - Error no token found:");

            try
            {
                ObjectParameter isValidToken = new ObjectParameter("IsValidToken", typeof(bool));
                _dalpi.ArubaProcedure_InterneContext.USP_IsPasswordResetTokenValid(token, isValidToken);
                return ((bool)isValidToken.Value);

            }
            catch (Exception ex)
            {
                throw new Exception("Error occured in IsValidPasswordResetToken - Error :" + ex.Message);
            }
        }

        public bool UpdatePasswordResetTokenStatus(string MailBoxName, string Token)
        {
            // Check input
            if (MailBoxName == null)
                throw new Exception("Error occured in UpdatePasswordResetTokenStatus - Error no MailBoxName found:");

            try
            {
                ObjectParameter isValidToken = new ObjectParameter("Email", typeof(string));
                var _UspResult = _dalpi.ArubaProcedure_InterneContext.USP_UpdatePasswordResetTokenStatus(MailBoxName, Token);
                return true;

            }
            catch (Exception ex)
            {
                throw new Exception("Error occured in IsValidPasswordResetToken - Error :" + ex.Message);
            }
        }

        public Guid? RequestChangeDataNoAuth_CreateOrUpdateRequestDraft(RequestChangeDataNoAuthDraft value)
        {
            ObjectParameter idRichiestaRet = new ObjectParameter("IdRichiestaRet", typeof(Guid));

            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_CreateOrUpdateRequestDraft(
                idRichiesta: value.RequestId,
                tipoRichiesta: (byte?)value.RequestType,
                nome: value.FirstName,
                cognome: value.LastName,
                codiceFiscale: value.FiscalCode,
                nazione: value.Country,
                codiceNazione: value.CountryCode,
                provincia: value.Province,
                codiceProvincia: value.ProvinceCode,
                comune: value.City,
                codiceComune: value.CityCode,
                indirizzo: value.Address,
                cAP: value.ZipCode,
                tipoUtente: (byte?)value.UserType,
                partitaIVA: value.VatNumber,
                ragioneSociale: value.BusinessName,
                cellulare: value.MobilePhone,
                pEC: value.PEC,
                email: value.Email,
                iPClient: value.IPClient,
                userAgentClient: value.UserAgentClient,
                username: value.UserName,
                idRichiestaRet: idRichiestaRet,
                oTPDisplaySerialNumber: value.OTPDisplaySerialNumber);

            if (idRichiestaRet != null)
            {
                return new Guid(idRichiestaRet.Value.ToString());
            }
            else
            {
                return (Guid?)null;
            }
        }

        public int RequestChangeDataNoAuth_AddRequestAttachment(Business.DTO.RequestChangeDataNoAuthAttachment value)
        {
            var requestChangeDataNoAuthAttachmentTempPath = ConfigurationManager.AppSettings["RequestChangeDataNoAuthAttachmentTempPath"];
            string pathShare = null;
            //string pathShare = RequestChangeDataNoAuth_UploadAttachmentFile(requestChangeDataNoAuthAttachmentTempPath, value);

            ObjectParameter idAllegatoRet = new ObjectParameter("IdAllegatoRet", typeof(int));

            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_AddRequestAttachment(
                idRichiesta: value.RequestId,
                nome: value.Name,
                dimensione: value.Size,
                pathShare: pathShare,
                idAllegatoRet: idAllegatoRet,
                iDObjectStorage: value.IdObjectStorage);

            if (idAllegatoRet != null)
            {
                return Convert.ToInt32(idAllegatoRet.Value);
            }
            else
            {
                return 0;
            }
        }

        public string GetIdObject(Guid requestId, string name)
        {
            var attachment = _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_GetRequestAttachment(
                idRichiesta: requestId,
                nome: name
                ).Select(a => new Business.ReadModel.RequestChangeDataNoAuthAttachment()
                {
                    IdObjectStorage = a.IDObjectStorage
                }).FirstOrDefault().IdObjectStorage;
            //inserire qui la get
            return attachment;
        }
        public string RequestChangeDataNoAuth_UploadAttachmentFile(string networkShareLocation, Business.DTO.RequestChangeDataNoAuthAttachment value)
        {
            if (string.IsNullOrEmpty(networkShareLocation))
                return null;

            var detail = _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_GetRequestDetail(value.RequestId).FirstOrDefault();

            string filePath = Path.Combine(networkShareLocation, detail.IdPratica, value.Name);
            if (!Directory.Exists(Path.GetDirectoryName(filePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            }

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            File.WriteAllBytes(filePath, value.SecureContent.SecureData);

            return filePath;
        }

        public bool RequestChangeDataNoAuth_DeleteAttachmentFileInShare(RequestChangeDataNoAuthAttachmentDeleteRequest value)
        {
            var requestChangeDataNoAuthAttachmentTempPath = ConfigurationManager.AppSettings["RequestChangeDataNoAuthAttachmentTempPath"];

            if (string.IsNullOrEmpty(requestChangeDataNoAuthAttachmentTempPath))
                throw new Exception(MessageCodesCustomer.ERR_CUSTOMER_DOCUMENT_PATH_NULL.Message);

            var detail = _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_GetRequestDetail(value.RequestId).FirstOrDefault();

            if (detail != null)
            {
                string filePath = Path.Combine(requestChangeDataNoAuthAttachmentTempPath, detail.IdPratica, value.Name);

                return RequestChangeDataNoAuth_DeleteAttachmentFileInShare(filePath);
            }
            return false;
        }

        public bool RequestChangeDataNoAuth_DeleteAttachmentFileInShare(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            var directoryPath = Path.GetDirectoryName(filePath);

            if (Directory.Exists(directoryPath))
            {
                var files = Directory.GetFiles(directoryPath);
                if (files == null || !files.Any())
                {
                    Directory.Delete(directoryPath);
                }
            }

            return true;
        }

        public bool RequestChangeDataNoAuth_UpdateRequestAttachment(Guid requestId, string name, string pathShare, string pdaId, string docNodeRef, string IdObjectStorage = null)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_UpdateRequestAttachment(requestId, name, pathShare, pdaId, docNodeRef, IdObjectStorage);
            return true;
        }

        public void RequestChangeDataNoAuth_RemoveRequestAttachment(RequestChangeDataNoAuthAttachmentDeleteRequest value)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_RemoveRequestAttachment(
                idRichiesta: value.RequestId,
                nome: value.Name);

            RequestChangeDataNoAuth_DeleteAttachmentFileInShare(value);
        }

        public void RequestChangeDataNoAuth_SetOtpValidation(RequestChangeDataNoAuthOTPValidation value)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_SetOtpValidation(
                idRichiesta: value.RequestId,
                dataInsOTPSMSValido: value.InsOTPSMSValidDate,
                iPInsOTPSMSValido: value.InsOTPSMSValidIP,
                dataInsOTPEmailValido: value.InsOTPEmailValidDate,
                iPInsOTPEmailValido: value.InsOTPEmailValidIP
                );
        }

        public void RequestChangeDataNoAuth_SetState(RequestChangeDataNoAuthSetState value)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_SetRequestState(
                idRichiesta: value.RequestId,
                stato: (byte)value.State
                );
        }

        public void RequestChangeDataNoAuth_TakeOverRequest(RequestChangeDataNoAuthTakeOver value)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_TakeOverRequest(
                idRichiesta: value.RequestId,
                operatore: value.Operator,
                societaOperatore: value.OperatorCompany
                );
        }

        public void RequestChangeDataNoAuth_AddNote(Business.DTO.RequestChangeDataNoAuthNote value)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_AddNote(
                idRichiesta: value.RequestId,
                testo: value.Text,
                operatore: value.Operator,
                operatoreSocieta: value.OperatorCompany
                );
        }

        public void RequestChangeDataNoAuth_SetEscalationFlag(RequestChangeDataNoAuthEscalationFlag value)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_SetEscalationFlag(
                idRichiesta: value.RequestId,
                flagEscalation: value.EscalationFlag
                );
        }

        public void RequestChangeDataNoAuth_SetRequestRejected(RequestChangeDataNoAuthRejected value)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_SetRequestRejected(
                idRichiesta: value.RequestId,
                ragioneRifiuto: value.ReasonRefusal
                );
        }

        public void RequestChangeDataNoAuth_SubmitRequest(RequestChangeDataNoAuthSubmitRequest value)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_SubmitRequest(
                idRichiesta: value.RequestId,
                dataInsOTPEmailValido: value.InsOTPEmailValidDate,
                dataInsOTPSMSValido: value.InsOTPSMSValidDate,
                iPInsOTPEmailValido: value.InsOTPEmailValidIP,
                iPInsOTPSMSValido: value.InsOTPSMSValidIP,
                insOTPDisplaylValidDate: value.InsOTPDisplayValidDate,
                insOTPDisplayValidIP: value.InsOTPDisplayValidIP
                );
        }
        public void RequestChangeDataNoAuth_AddCustomerIds(RequestChangeDataNoAuthCustomerIds value)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_AddCustomerIds(
                idRichiesta: value.RequestId,
                idAnagrafica: value.CustomerId,
                idLogin: value.LoginId,
                login: value.Login
                );
        }

        public void RequestChangeDataNoAuth_ResetExpiredRequestsInProgress(int numMinutesMax)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_ResetExpiredRequestsInProgress(numMinutesMax);
        }

        public void RequestChangeDataNoAuth_DeleteRequest(Guid requestId)
        {
            _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_DeleteRequest(requestId);
        }

        public Guid? RequestChangeDataNoAuthOnline_CreateNewDossier(RequestChangeDataNoAuthOnline value)
        {
            ObjectParameter DossierGuidRet = new ObjectParameter("DossierGuidRet", typeof(Guid));

            _dalpi.ArubaProcedure_InterneContext.USP_ChangeDataNoAuthOnline_CreateDossier(
                dossierType: value.DossierType
                , email: value.Email
                , mobilePhone: value.MobilePhone
                , newEmail: value.NewEmail
                , newEmailValidationUtcDate: value.NewEmailValidationUtcDate
                , newMobilePhone: value.NewMobilePhone
                , newMobilePhoneValidationUtcDate: value.NewMobilePhoneValidationUtcDate
                , newOtpSerialNumber: value.NewOtpSerialNumber
                , newOtpValidationUtcDate: value.NewOtpValidationUtcDate
                , pec: value.Pec
                , pecHolderIdentified: value.PecHolderIdentified
                , salesChannel: value.SalesChannel
                , businessName: value.Subject.BusinessName
                , firstName: value.Subject.FirstName
                , fiscalCode: value.Subject.FiscalCode?.ToUpper()
                , lastName: value.Subject.LastName
                , subjectType: value.Subject.SubjectType
                , vatCode: value.Subject.VatCode
                , dossierGuidRet: DossierGuidRet
                );
            if (DossierGuidRet != null)
            {
                return new Guid(DossierGuidRet.Value.ToString());
            }
            else
            {
                return (Guid?)null;
            }
        }
        /// <summary>
        /// creo la transaction tramite il servizio
        /// aggiungo l'id transaction sul db
        /// </summary>
        /// <param name="dossieUpdateData"></param>
        /// <param name="pdfFile"></param>
        /// <param name="existingDossier"></param>
        /// <returns></returns>
        public ResponsseChangeDataNoAuthOnlineUpdate CreateTransaction(RequestChangeDataNoAuthOnlineUpdate dossieUpdateData, string pdfFile, RequestChangeDataNoAuthOnline existingDossier)
        {
            var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);

            ChangeDataNoAuthOnline_TransactionInterface cdna_HttpClient_Interface = GetTransactionInterface();

            CreateTransactionReq createTransactionReq = Get_CreateTransactionReq(existingDossier, pdfFile);
            var createTransactionResp = cdna_HttpClient_Interface.CreateTransaction(createTransactionReq);
            if (createTransactionResp.Status == "OK")
            {
                //  add 1 row in ChangeDataNotAuthenticatedIdsTransactions
                Guid? DossierGuid = Guid.Parse(dossieUpdateData.DossierGuid);
                procedureInterne_ModelInterface.USP_ChangeDataNoAuthOnline_Add_SetIdsTransaction(createTransactionResp.TransactionId, "Active", createTransactionResp.RedirectUrl, null, DossierGuid);
                return new ResponsseChangeDataNoAuthOnlineUpdate() { StatusUpdate = true };
            }
            else
                return new ResponsseChangeDataNoAuthOnlineUpdate() { StatusUpdate = false, TransactionRespMessage = createTransactionResp.Message };

        }

        public List<ResponseChangePEC_Dossier> RequestChangeDataNoAuthOnline_ChangePEC()
        {

            List<ResponseChangePEC_Dossier> list = new List<ResponseChangePEC_Dossier>();
            var dossiersList = GetDossiersList(ChangeDataNoAuthOnlineDossierStatus.Processing);
            var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);

            foreach (var dossier in dossiersList)
            {
                try
                {
                    List<CambioDatiPecError> errors = null;
                    var statusChanged = false;

                    ChangeDataNoAuthOnline_ciamInterface cdna_HttpClient_Interface = GetCiamInterface();

                    //var oldContact = cdna_HttpClient_Interface.Get_Contact(new RequestChangeContactGet
                    //{
                    //    username = dossier.Pec
                    //});

                    RequestChangeDataPEC changeDataRequest = new RequestChangeDataPEC();
                    changeDataRequest = new RequestChangeDataPEC
                    {
                        mail = String.IsNullOrWhiteSpace(dossier.NewEmail) ? null : dossier.NewEmail,
                        mailStatus = String.IsNullOrWhiteSpace(dossier.NewEmail) ? null : "CONFERMATO",
                        otpMailSentTs = null,
                        mobile = String.IsNullOrWhiteSpace(dossier.NewMobilePhone) ? null : dossier.NewMobilePhone,
                        mobileStatus = String.IsNullOrWhiteSpace(dossier.NewMobilePhone) ? null : "CONFERMATO",
                        otpMobileSentTs = null,
                        username = dossier.Pec
                    };

                    ResponseCambioDatiPEC responseCiamSetContact = cdna_HttpClient_Interface.Set_Contact(changeDataRequest);
                    PECOTPResponse responseOtp = null;
                    if (responseCiamSetContact.Success && dossier.NewOtpSerialNumber != null)
                    {
                        responseOtp = AssocNewOtpDisplay(dossier.Pec, true, "DISPLAY", dossier.NewOtpSerialNumber);
                    }
                    else
                    {
                        errors = responseCiamSetContact.Errors;
                    }
                    if ((responseCiamSetContact.Success && dossier.NewOtpSerialNumber == null) ||
                        (responseCiamSetContact.Success && responseOtp != null && responseOtp.errors?.Count < 1))
                    {
                        var request = new RequestUpdateDossier()
                        {
                            DossierGuid = dossier.DossierGuid.ToString(),
                            NewStatus = ChangeDataNoAuthOnlineDossierStatus.Completed
                        };

                        procedureInterne_ModelInterface.USP_ChangeDataNoAuthOnline_UpdateDossier(request);
                        statusChanged = true;
                    }

                    //if (oldContact.Success && responseCiamSetContact.Success &&
                    //    oldContact?.Data != null && responseCiamSetContact?.Data != null)
                    //{
                    //    emailChanged = oldContact.Data.Mail != responseCiamSetContact.Data.Mail;
                    //}

                    list.Add(new ResponseChangePEC_Dossier
                    {
                        PEC = changeDataRequest.username,
                        NewEmail = dossier.NewEmail,
                        OldEmail = dossier.Email,
                        EmailChanged = !String.IsNullOrWhiteSpace(dossier.NewEmail),
                        NewMobile = dossier.NewMobilePhone,
                        OldMobile = dossier.MobilePhone,
                        MobileChanged = !String.IsNullOrWhiteSpace(dossier.NewMobilePhone),
                        StatusChanged = statusChanged,
                        OtpSerialNumber = dossier.NewOtpSerialNumber,
                        OtpChanged = !String.IsNullOrWhiteSpace(dossier.NewOtpSerialNumber),
                        ErrMsgs = errors
                    });
                }
                catch (Exception ex)
                {
                    list.Add(new ResponseChangePEC_Dossier
                    {
                        PEC = "",
                        NewEmail = dossier.NewEmail,
                        OldEmail = dossier.Email,
                        EmailChanged = !String.IsNullOrWhiteSpace(dossier.NewEmail),
                        NewMobile = dossier.NewMobilePhone,
                        OldMobile = dossier.MobilePhone,
                        MobileChanged = !String.IsNullOrWhiteSpace(dossier.NewMobilePhone),
                        StatusChanged = false,
                        OtpSerialNumber = dossier.NewOtpSerialNumber,
                        OtpChanged = !String.IsNullOrWhiteSpace(dossier.NewOtpSerialNumber),
                        ErrMsgs = new List<CambioDatiPecError> { new CambioDatiPecError { Code = MessageCodesRequestChangeDataNoAuth.ERR_CAMBIO_DATI_PEC_DOSSIER.Code, DetailedMessage = ex.Message } }
                    });

                }
            }
            return list;
        }

        public PECOTPResponse AssocNewOtpDisplay(string username, bool status2fa, string type2fa, string deviceName)
        {
            try
            {
                string pecV1ApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.PecV1.ApiBaseUrl"];
                string pecV2ApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.PECCore.ApiBaseUrl"];

                var access_token = GetKeyKloakAccessToken();
                if (access_token != null)
                {
                    var pecCoreV1Interface = new PECCoreInterface(pecV1ApiUrlBase, access_token);
                    var pecCoreV2Interface = new PECCoreInterface(pecV2ApiUrlBase, access_token);

                    PecOTPDisplayAssoc pecOTPDisplayAssoc = new PecOTPDisplayAssoc();
                    pecOTPDisplayAssoc.deviceName = deviceName;
                    pecOTPDisplayAssoc.username = username;
                    pecOTPDisplayAssoc.type2fa = type2fa;

                    PECOTPResponse assocOTPFalse = null;
                    OTPUsernameResponse usernameOTPResponse = new OTPUsernameResponse();
                    usernameOTPResponse.username = username;
                    var getOtp = pecCoreV2Interface.GetOTPInfo(usernameOTPResponse);
                    if (getOtp == null)
                    {
                        throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.DISPLAY_GET_OTP_ERROR.AddPar(deviceName));
                    }
                    if (getOtp.data == null)
                    {
                        throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.DISPLAY_GET_OTP_ERROR.AddPar(deviceName, string.Join(", ", getOtp.errors.Select(o => o.ToString()))));
                    }
                    if (getOtp.data.status2fa.Value && String.Equals(getOtp.data.type2fa, "DISPLAY", StringComparison.InvariantCultureIgnoreCase))
                    {
                        pecOTPDisplayAssoc.status2fa = false;
                        assocOTPFalse = pecCoreV1Interface.AssocOTP(pecOTPDisplayAssoc);
                    }
                    else if (getOtp.data.status2fa.Value && !String.Equals(getOtp.data.type2fa, "DISPLAY", StringComparison.InvariantCultureIgnoreCase))
                    {
                        throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.DISPLAY_TRUE_OTP_ERROR.AddPar(deviceName));
                    }

                    if (getOtp.data.status2fa.Value == false || (assocOTPFalse != null && assocOTPFalse.errors?.Count == 0))
                    {

                        pecOTPDisplayAssoc.status2fa = status2fa;
                        var assocOTP = pecCoreV1Interface.AssocOTP(pecOTPDisplayAssoc);
                        if (assocOTP == null)
                        {
                            throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.DISPLAY_OTP_ERROR.AddPar(deviceName, "assocOTP = null"));
                        }
                        else if (assocOTP.errors?.Count > 0)
                        {
                            throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.DISPLAY_OTP_ERROR.AddPar(deviceName, assocOTP.errors.Select(o => o.ToString())));
                        }
                        return assocOTP;
                    }

                    return assocOTPFalse;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return null;
        }
        public List<Guid?> USP_ChangeDataNoAuthOnline_EliminateDossier(int hoursElapsed)
        {
            var detail = _dalpi.ArubaProcedure_InterneContext.USP_ChangeDataNoAuthOnline_EliminateDossier(hoursElapsed);
            return detail.ToList();
        }

        public bool USP_ChangeDataNoAuthOnline_SetIdsTransactionStatus(RequestIdsTransactionStatus request)
        {
            ObjectParameter SuccessRet = new ObjectParameter("SuccessRet", typeof(bool));
            var dbResponse = _dalpi.ArubaProcedure_InterneContext.USP_ChangeDataNoAuthOnline_SetIdsTransactionStatus(request.TransactionId, request.TransactionStatus, request.TransactionType, SuccessRet);
            return SuccessRet.Value.ToBool();
        }

        public bool USP_ChangeDataNoAuthOnline_Add_SetIdsTransaction(int? idsTransactionId, string transactionStatus, string idsIdentificationUrl, string transactionType, Guid? dossierGuid)
        {
            ObjectParameter SuccessRet = new ObjectParameter("SuccessRet", typeof(bool));
            var dbResponse = _dalpi.ArubaProcedure_InterneContext.USP_ChangeDataNoAuthOnline_Add_SetIdsTransaction(idsTransactionId, transactionStatus, idsIdentificationUrl, transactionType, dossierGuid, SuccessRet);
            return SuccessRet.Value.ToBool();
        }

        public DeleteTransactionResp RequestChangeDataNoAuthOnline_DeleteTransaction(int? transactionId)
        {
            ChangeDataNoAuthOnline_TransactionInterface cdna_TransactionInterface = GetTransactionInterface();
            var _DeleteTransactionReq = new DeleteTransactionReq { transactionId = transactionId };
            return cdna_TransactionInterface.DeleteTransaction(_DeleteTransactionReq);
        }

        public bool USP_ChangeDataNoAuthOnline_UpdateDossier(RequestUpdateDossier request)
        {
            ObjectParameter SuccessRet = new ObjectParameter("SuccessRet", typeof(bool));
            var dbResponse = _dalpi.ArubaProcedure_InterneContext.USP_ChangeDataNoAuthOnline_UpdateDossier(
                                                                                                           request.DossierGuid,
                                                                                                           request.NewEmail,
                                                                                                           request.NewEmailValidationUtcDate,
                                                                                                           request.NewMobilePhone,
                                                                                                           request.NewMobilePhoneValidationUtcDate,
                                                                                                           request.NewOtpSerialNumber,
                                                                                                           request.NewOtpValidationUtcDate,
                                                                                                           request.NewStatus, SuccessRet);
            return SuccessRet.Value.ToBool();
        }
        public bool USP_ChangeDataNoAuthOnline_UpdateChangeDataNotAuthenticatedDossiers(string dossierGuid, string newLastSentCommunication)
        {
            ObjectParameter SuccessRet = new ObjectParameter("SuccessRet", typeof(bool));
            var dbResponse = _dalpi.ArubaProcedure_InterneContext.USP_ChangeDataNoAuthOnline_UpdateChangeDataNotAuthenticatedDossiers(dossierGuid, newLastSentCommunication, SuccessRet);
            return SuccessRet.Value.ToBool();
        }

        #endregion Public Method

        #region Private Method
        /// <summary>
        /// Instance transaction 
        /// </summary>
        public void BeginTransaction()
        {
            _piTransaction = _dalpi.ArubaProcedure_InterneContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        /// <summary>
        /// Rollback transaction if exists
        /// </summary>
        public void RollbackTransaction()
        {
            if (_piTransaction != null)
            {
                _piTransaction.Rollback();
                _piTransaction.Dispose();
                _piTransaction = null;
            }
        }

        /// <summary>
        /// Commit transaction if exists
        /// </summary>
        public void CommitTransaction()
        {
            if (_piTransaction != null)
            {
                _piTransaction.Commit();
                _piTransaction.Dispose();
                _piTransaction = null;
            }
        }
        private ChangeDataNoAuthOnline_TransactionInterface GetTransactionInterface()
        {
            ChangeDataNoAuthOnline_TransactionInterface transactionInterface = null;
            var access_token = GetKeyKloakAccessToken();
            if (access_token != null)
            {
                var apiBaseURL = ConfigurationManager.AppSettings["ChangeDataNoAuthOnline.Domain.ApiBaseUrl"];
                transactionInterface = new ChangeDataNoAuthOnline_TransactionInterface(apiBaseURL, access_token);
            }
            return transactionInterface;
        }

        private ChangeDataNoAuthOnline_ciamInterface GetCiamInterface()
        {
            ChangeDataNoAuthOnline_ciamInterface _interface = null;
            var access_token = GetKeyKloakAccessToken();
            if (access_token != null)
            {
                var apiBaseURL = ConfigurationManager.AppSettings["ChangeDataNoAuthOnline.ApiGatewayContact.BaseUrl"];
                _interface = new ChangeDataNoAuthOnline_ciamInterface(apiBaseURL, access_token);
            }
            return _interface;
        }

        /// <summary>
        /// Create ID Elaboration in Spedizioni table
        /// </summary>
        /// <param name="spedizione">ElaborazioneSpedizioni</param>
        /// <returns>int</returns>
        private int InsertSpedizione(Spedizione spedizione)
        {
            // Check input
            if (spedizione == null)
                throw new ArgumentNullException(nameof(spedizione));

            int idNewShip = 0;

            try
            {
                ObjectParameter returnValue = new ObjectParameter("ReturnValue", typeof(int));
                ObjectParameter descError = new ObjectParameter("DescError", typeof(string));

                // Execute
                _dalpi.ArubaProcedure_InterneContext.USP_InsertSpedizioni(
                                  spedizione.Operatore
                                , spedizione.Note
                                , spedizione.DataElaborazione
                                , returnValue
                                , descError);

                int.TryParse(returnValue.Value.ToString(), out idNewShip);

                if ((returnValue.Value.Equals(DBNull.Value) || idNewShip <= 0)
                    && !string.IsNullOrEmpty(descError.Value.ToString()))
                    throw new Exception(
                        string.Concat(
                          "An error occured on execution USP_InsertSpedizioni : ErrorCode : "
                        , returnValue.Value.ToString()
                        , " ErrorMessage : "
                        , descError.Value.ToString()));
            }
            catch (Exception ex)
            {
                throw new Exception("Error on InsertSpedizione - Message : " + ex.Message);
            }

            return idNewShip;
        }

        /// <summary>
        /// Insert Delivery information ( must execution after InsertSpedizione)
        /// </summary>
        /// <param name="spedizioneOrdine"></param>
        /// <returns>int</returns>
        private int InsertSpedizioniOrdini(SpedizioneOrdine spedizioneOrdine)
        {
            // Check input
            if (spedizioneOrdine == null)
                throw new ArgumentNullException(nameof(spedizioneOrdine));


            int idNewShipOrder = 0;

            try
            {
                ObjectParameter returnValue = new ObjectParameter("ReturnValue", typeof(int));
                ObjectParameter descError = new ObjectParameter("DescError", typeof(string));

                // Execute
                _dalpi.ArubaProcedure_InterneContext.USP_InsertSpedizioniOrdini(
                                    spedizioneOrdine.IDSpedizione
                                  , spedizioneOrdine.IDStato
                                  , spedizioneOrdine.IDOrdine
                                  , spedizioneOrdine.IDMultiOrdine
                                  , spedizioneOrdine.DataInserimento
                                  , returnValue
                                  , descError);

                int.TryParse(returnValue.Value.ToString(), out idNewShipOrder);

                if ((returnValue.Value.Equals(DBNull.Value) || idNewShipOrder <= 0)
                    && !string.IsNullOrEmpty(descError.Value.ToString()))
                    throw new Exception(
                        string.Concat(
                          "An error occured on execution USP_InsertSpedizioniOrdini : ErrorCode : "
                        , idNewShipOrder
                        , " ErrorMessage : "
                        , descError.Value.ToString()));

            }
            catch (Exception ex)
            {
                throw new Exception("Error on InsertSpedizioneOrdine - Message : " + ex.Message);
            }

            return idNewShipOrder;
        }


        /// <summary>
        /// Update Delivery information
        /// </summary>
        /// <param name="input">SpedizioneOrdine</param>
        /// <returns>int</returns>
        private bool UpdateSpedizioniOrdini(SpedizioneOrdine input)
        {
            // Check input
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            try
            {

                ObjectParameter returnValue = new ObjectParameter("ReturnValue", typeof(int));
                ObjectParameter descError = new ObjectParameter("DescError", typeof(string));

                // Execute
                int checkUpdate = _dalpi.ArubaProcedure_InterneContext.USP_UpdateSpedizioneOrdini(
                                    input.IDSpedizione
                                  , input.IDStato
                                  , input.DataAggiornamento
                                  , input.NumeroSpedizione
                                  , input.Annullato
                                  , returnValue
                                  , descError);

                if ((returnValue.Value.Equals(DBNull.Value) || (int)returnValue.Value < 0)
                    && !string.IsNullOrEmpty(descError.Value.ToString()))
                    throw new Exception(
                        string.Concat(
                          "An error occured on execution USP_UpdateSpedizioneOrdini : ErrorCode : "
                        , returnValue.Value.ToString()
                        , " ErrorMessage : "
                        , descError.Value.ToString()));

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error on InsertSpedizioneOrdine - Message : " + ex.Message);
            }

        }

        private string GetKeyKloakAccessToken()
        {
            string keyCloakApiUrlBase = ConfigurationManager.AppSettings["ChangeDataNoAuthOnline.KeyCloak.LoginUrl"];
            string keyCloakClientId = ConfigurationManager.AppSettings["ChangeDataNoAuthOnline.KeyCloak.ClientId"];
            string keyCloakClientSecret = ConfigurationManager.AppSettings["ChangeDataNoAuthOnline.KeyCloak.ClientSecret"];
            var keykloakInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);

            return keykloakInterface.GetAccessToken();
        }

        private CreateTransactionReq Get_CreateTransactionReq(RequestChangeDataNoAuthOnline request, string pdfPath)
        {
            var _IdentificationMethodList = new List<IdentificationMethod>();

            _IdentificationMethodList.Add(new IdentificationMethod { transactionType = "SPID", transactionTypeVisualizationOrder = 1 });
            _IdentificationMethodList.Add(new IdentificationMethod { transactionType = "Smart Card", transactionTypeVisualizationOrder = 2 });
            _IdentificationMethodList.Add(new IdentificationMethod { transactionType = "Remote Signature", transactionTypeVisualizationOrder = 3 });
            _IdentificationMethodList.Add(new IdentificationMethod { transactionType = "CIE", transactionTypeVisualizationOrder = 4 });
            _IdentificationMethodList.Add(new IdentificationMethod { transactionType = "TS-CNS", transactionTypeVisualizationOrder = 5 });

            string stringActiveDVO = ConfigurationManager.AppSettings["ChangeDataNoAuthOnline.ActiveDVO"];

            Boolean ActiveDVO = false;

            if (!String.IsNullOrEmpty(stringActiveDVO))
            {
                Boolean.TryParse(stringActiveDVO, out ActiveDVO);
            }

            if (ActiveDVO)
            {
                _IdentificationMethodList.Add(new IdentificationMethod { transactionType = "DVO", transactionTypeVisualizationOrder = 6 });
            }

            string salesChannel;
            switch (request.SalesChannel.ToLower().Replace(" ", "_"))
            {
                case "carrello":
                    salesChannel = "SPA";
                    break;
                case "pannello_partner":
                    salesChannel = "PannelloPartner";
                    break;
                case "actalis":
                    salesChannel = "Actalis";
                    break;
                default:
                    throw new ArgumentException("Sales channel ${request.SalesChannel} not managed.");
            }

            CreateTransactionReq transactionReq = new CreateTransactionReq
            {
                constraints = null,
                file = GetFileBytes_As_Base64String(pdfPath),
                identificationMethodList = _IdentificationMethodList,
                dataStorageMandatory = "true",
                identificationSubjectType = request.Subject.SubjectType == "AZ" ? "PG" : request.Subject.SubjectType,
                identificationSubjectInfo = null,
                callbackUrl = ConfigurationManager.AppSettings["ChangeDataNoAuthOnline.callbackUrl"],
                responseType = "URL",
                saleChannel = salesChannel
            };
            RequestValues_GetValues_BY_SubjectType(request, ref transactionReq);
            return transactionReq;
        }

        public static string GetFileBytes_As_Base64String(string filePath)
        {
            //return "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ZSAvQWRvYmUtSWRlbnRpdHktVUNTIGRlZiAvQ01hcFR5cGUgMiBkZWYgMSBiZWdpbmNvZGVzcGFjZXJhbmdlIDwwMDAwPiA8RkZGRj4gZW5kY29kZXNwYWNlcmFuZ2UgMyBiZWdpbmJmY2hhciA8MDA4Mz4gPDAwNjE+IDwwMDg0PiA8MDA2Mj4gPDAwODU+IDwwMDYzPiBlbmRiZmNoYXIgZW5kY21hcCBDTWFwTmFtZSBjdXJyZW50ZGljdCAvQ01hcCBkZWZpbmVyZXNvdXJjZSBwb3AgZW5kIGVuZCAKZW5kc3RyZWFtCmVuZG9iago5IDAgb2JqClsgMTMxIDEzMSA1NDkgMTMyIDEzMiA1NDkgMTMzIDEzMyA1NDkgXQplbmRvYmoKNiAwIG9iagpbIC01NDkgLTI1MCA1NDkgOTE5IF0KZW5kb2JqCjcgMCBvYmoKNTQ5CmVuZG9iagoyIDAgb2JqCjw8Ci9Db3VudCAxCi9LaWRzIFsgMyAwIFIgXQovVHlwZSAvUGFnZXMKPj4KZW5kb2JqCjEgMCBvYmoKPDwKL1BhZ2VzIDIgMCBSCi9UeXBlIC9DYXRhbG9nCj4+CmVuZG9iagoxNCAwIG9iago8PAovQXV0aG9yIChSYXNoaWQgS2hhbikKL0NyZWF0aW9uRGF0ZSAoRDoyMDI0MDUxNTA3NTQwNyswMicwMCcpCi9Nb2REYXRlIChEOjIwMjQwNTE1MDc1NDA3KzAyJzAwJykKL1Byb2R1Y2VyIChNaWNyb3NvZnQ6IFByaW50IFRvIFBERikKL1RpdGxlIChBcHBsaWNhbnRzIERldGFpbCAtIEJsb2NjbyBub3RlKQo+PgplbmRvYmoKeHJlZgowIDE1DQowMDAwMDAwMDAwIDY1NTM1IGYNCjAwMDAwMzU1MTEgMDAwMDAgbg0KMDAwMDAzNTQ1MiAwMDAwMCBuDQowMDAwMDM0NzQ0IDAwMDAwIG4NCjAwMDAwMDAwMDkgMDAwMDAgbg0KMDAwMDAwMDAzNSAwMDAwMCBuDQowMDAwMDM1Mzk2IDAwMDAwIG4NCjAwMDAwMzU0MzMgMDAwMDAgbg0KMDAwMDAwMDA1OCAwMDAwMCBuDQowMDAwMDM1MzQxIDAwMDAwIG4NCjAwMDAwMzQ5MjMgMDAwMDAgbg0KMDAwMDAzNDAzMyAwMDAwMCBuDQowMDAwMDM0NTA1IDAwMDAwIG4NCjAwMDAwMzQ2OTkgMDAwMDAgbg0KMDAwMDAzNTU2MCAwMDAwMCBuDQp0cmFpbGVyCjw8Ci9JbmZvIDE0IDAgUgovUm9vdCAxIDAgUgovU2l6ZSAxNQo+PgpzdGFydHhyZWYKMzU3NTcKJSVFT0YK";

            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException("The specified file does not exist.", filePath);

            var fileBytes = File.ReadAllBytes(filePath);
            return Convert.ToBase64String(fileBytes);

        }

        private void RequestValues_GetValues_BY_SubjectType(RequestChangeDataNoAuthOnline value, ref CreateTransactionReq req)
        {
            var _constraintList = new List<Constraint>();

            var subject = value.Subject;

            var _IdentificationSubjectInfo = new IdentificationSubjectInfo()
            {
                subjectAccounts = new List<SubjectAccount> {
                    new SubjectAccount
                    {
                        accountName = value.Pec,
                        active2Fa = true
                    }
                }
            };

            // Helper method to add constraints (local function not available in C# 6)
            Action<string, string, string> AddConstraint = (type, name, val) =>
            {
                if (!string.IsNullOrWhiteSpace(val))
                {
                    _constraintList.Add(new Constraint
                    {
                        constraintType = type,
                        constraintName = name,
                        constraintValue = val
                    });
                }
            };

            switch (subject.SubjectType)
            {
                case "PF":
                case "LP":
                case "DI":
                    AddConstraint("DIGITAL CERTIFICATE", "SerialNumber", subject.FiscalCode);

                    _IdentificationSubjectInfo.name = subject.FirstName;
                    _IdentificationSubjectInfo.surname = subject.LastName;
                    _IdentificationSubjectInfo.tin = subject.FiscalCode;

                    if (subject.SubjectType != "PF")
                    {
                        _IdentificationSubjectInfo.vatNumber = subject.VatCode;
                    }

                    if (subject.SubjectType == "DI")
                    {
                        _IdentificationSubjectInfo.companyTin = subject.FiscalCode;
                        _IdentificationSubjectInfo.redirectTransactionUrl = _redirectTransactionUrl;
                    }
                    break;

                case "PA":
                case "NP":
                    _IdentificationSubjectInfo.companyName = subject.BusinessName;

                    AddConstraint("LEGALCOMPANY", "CompanyName", subject.BusinessName);
                    AddConstraint("LEGALCOMPANY", "VatNumber", subject.VatCode);
                    AddConstraint("LEGALCOMPANY", "CompanyFiscalCode", subject.FiscalCode);

                    if (!string.IsNullOrEmpty(subject.VatCode)) _IdentificationSubjectInfo.vatNumber = subject.VatCode;
                    if (!string.IsNullOrEmpty(subject.FiscalCode)) _IdentificationSubjectInfo.companyTin = subject.FiscalCode;
                    break;

                case "AZ":
                case "PG":
                    _IdentificationSubjectInfo.companyName = subject.BusinessName;
                    _IdentificationSubjectInfo.vatNumber = subject.VatCode;
                    _IdentificationSubjectInfo.companyTin = subject.FiscalCode;

                    AddConstraint("LEGALCOMPANY", "CompanyName", subject.BusinessName);
                    AddConstraint("LEGALCOMPANY", "VatNumber", subject.VatCode);
                    AddConstraint("LEGALCOMPANY", "CompanyFiscalCode", subject.FiscalCode);
                    break;
            }

            req.constraints = _constraintList;
            req.identificationSubjectInfo = _IdentificationSubjectInfo;
        }

        #endregion Private Method
        private List<ResponseChangeDataNoAuthOnline> GetDossiersList(string status, string dossierType = "REM")
        {
            List<ResponseChangeDataNoAuthOnline> _dossiersList = new List<ResponseChangeDataNoAuthOnline>();
            Aruba.Business.DTO.RequestGetDossier request = new RequestGetDossier()
            {
                Status = status,
                DossierType = dossierType
            };
            var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);
            _dossiersList = procedureInterne_ReadModelInterface.RequestChangeDataNoAuthOnline_GetDossier(request).Dossiers;
            return _dossiersList;

        }

        public List<ResponseJobCommunications> GetDossiersList_Communications(string status, string dossierType, int? idsStatusElapsedHours, int? lastSentCommunicationElapsedDays)
        {
            List<ResponseJobCommunications> _dossiersList = new List<ResponseJobCommunications>();
            var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);
            _dossiersList = procedureInterne_ReadModelInterface.RequestChangeDataNoAuthOnline_GetAllDossiers_for_Communications(dossierType, status, idsStatusElapsedHours, lastSentCommunicationElapsedDays);
            return _dossiersList;

        }

    }
}
