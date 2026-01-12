using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using NTF = Aruba.WebApi.Client.Notifications;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Enums = Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class OPElaboraServerDedicatiRichiestePleskLicenses : OperationBase<DTO.WFElaboraServerDedicatiRichiestePleskLicenses_Request, ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_Response, NullWorkflowOperationValidator<DTO.WFElaboraServerDedicatiRichiestePleskLicenses_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPElaboraServerDedicatiRichiestePleskLicenses(DTO.WFElaboraServerDedicatiRichiestePleskLicenses_Request parameter) : base(parameter)
        {
        }

        private TECHNO_PLESK_ReadModelInterface technoPleskReadModelInterface;
        private TECHNO_PLESK_ModelInterface technoPleskModelInterface;


        public override void Run()
        {
            int maxDataToProcess = 0;
            MessageCode processingResult = null;
            Result = new ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_Response();

            technoPleskReadModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);
            technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);


            try
            {
                ReadModel.PleskLicensesServerDedicatiRichiesteInfoResult dataToProcess =  GetDataToProcess();
                maxDataToProcess = dataToProcess.ServerDedicatiRichieste.Count;

                if(maxDataToProcess > 0)
                {
                    processingResult = ProcessData(dataToProcess, maxDataToProcess);
                }
            }
            catch (Exception ex)
            {
                processingResult = ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_EXCEPTION, ex);
            }

            if (processingResult != null)
            {
                throw new WorkflowOperationException(processingResult);
            }
        }

        private MessageCode ProcessData(ReadModel.PleskLicensesServerDedicatiRichiesteInfoResult dataToProcess, int maxDataToProcess)
        {
            ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed dataProcessingResult = new ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed();
            foreach (ReadModel.PleskLicensesServerDedicatiRichiesteInfo data in dataToProcess.ServerDedicatiRichieste)
            {
                dataProcessingResult = initResult(data);
                bool isRequestPleskProcessed = data.StatoRichiesta.GetValueOrDefault(false);
                bool? isDeliveryProcessed = data.StatoInvioEmail;
                bool canSendEmail = false;
                string errorRequestPleskProcessed = data.ErroreRichiesta;
                string errorDeliveryProcessed = data.ErroreInvioEmail;
                bool isOperationOk = false;
                string operationError = string.Empty;
                int IDLicenzaMadre =0;
                string CodiceLicenza = string.Empty;
                try
                {
                    /* Leggo la RichiestaPlesk e ne verifico lo stato */
                    var infoStatoProcesso = technoPleskReadModelInterface.GetProcessiLicenzePlesk(IDPleskLicense: data.IDPleskLicense).FirstOrDefault();
                    /* se è stata creata la licenza */
                    if (infoStatoProcesso != null)
                    {
                        var infoPleskLicense = new ReadModel.PleskLicenseDetails();
                        switch (infoStatoProcesso.IDStatoProcesso)
                                {
                                    case (int)Enums.PleskProcessStatus.Chiuso:
                                        infoPleskLicense = technoPleskReadModelInterface.GetInfoPleskLicense(null, infoStatoProcesso.IDLicenza);
                                        isRequestPleskProcessed = infoPleskLicense != null ? true : false;
                                        errorRequestPleskProcessed = infoPleskLicense != null ? null : MessageCodesLicensePlesk.ERR_LICENSEPLESK_PLESKLICENSE_DOES_NOT_EXIST.Message;
                                        isOperationOk = isRequestPleskProcessed;
                                        operationError = errorRequestPleskProcessed;
                                        /* solo in questo caso posso inviare l'email quando richiesto*/
                                        IDLicenzaMadre = infoPleskLicense != null ? infoPleskLicense.IDLicenzaMadre.GetValueOrDefault(infoPleskLicense.IDLicenza) : infoStatoProcesso.IDLicenza;
                                        CodiceLicenza = infoPleskLicense != null ? infoPleskLicense.CodiceLicenza : string.Empty;
                                        canSendEmail = data.InvioEMail.GetValueOrDefault(false);
                                        break;
                                    case (int)Enums.PleskProcessStatus.Errore:
                                        isRequestPleskProcessed = true;
                                        errorRequestPleskProcessed = infoStatoProcesso.MessaggioElaborazione;
                                        break;
                                    case (int)Enums.PleskProcessStatus.Aperto:
                                    default: // lo stato non può mai essere nullo
                                        operationError= MessageCodesLicensePlesk.ERR_LICENSEPLESK_GETKEYINFO_PROCESS_OPEN.Message;
                                break;
                                }
                    }
                    else
                    {
                        ///licenza non trovata
                         isRequestPleskProcessed = true;
                         errorRequestPleskProcessed = MessageCodesLicensePlesk.ERR_LICENSEPLESK_PLESKLICENSE_DOES_NOT_EXIST.Message;
                         operationError = errorRequestPleskProcessed;
                        /* se non è stata creata la licenza e c'è un errore */
                        /* aggiorno lo stato della richiesta  con l'errore */

                    }/* aggiorno lo stato della richiesta */

                    dataProcessingResult = setResult(data, isRequestPleskProcessed, errorRequestPleskProcessed, isDeliveryProcessed, errorDeliveryProcessed, isOperationOk, operationError);
                    technoPleskModelInterface.UpdateServerDedicatiRichieste(data.IDRichiesta, data.IDServizio, data.TabServizio, data.IDPleskLicense, data.IDOrdine,data.InvioEMail,data.EmailCliente,isRequestPleskProcessed,errorRequestPleskProcessed,isDeliveryProcessed,errorDeliveryProcessed);

                    /* se posso inviare l'email richiamo l'invio delll'email */

                    if (canSendEmail)
                    {
                        /* se l'email va a buon fine */
                        dataProcessingResult=TrySendEmail(data, dataProcessingResult, IDLicenzaMadre, CodiceLicenza);
                        
                        isDeliveryProcessed = dataProcessingResult.Success;
                        errorDeliveryProcessed = dataProcessingResult.ErroreInvioEmail;
                        /* aggiorno lo stato della richiesta */
                        technoPleskModelInterface.UpdateServerDedicatiRichieste(data.IDRichiesta, data.IDServizio, data.TabServizio, data.IDPleskLicense, data.IDOrdine, data.InvioEMail, data.EmailCliente, isRequestPleskProcessed, errorRequestPleskProcessed, isDeliveryProcessed, errorDeliveryProcessed);
                    }
                }
                catch (Exception ex)
                {
                    dataProcessingResult = setResult(data, isRequestPleskProcessed, errorRequestPleskProcessed, isDeliveryProcessed, errorDeliveryProcessed, false, ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_PROCESSDATA, ex).Message);
                }

                Result.DataProcessed.Add(dataProcessingResult);
            }

            if (Result.DataProcessed.Count == maxDataToProcess && Result.DataProcessed.All(data => !data.Success))
            {
                return MessageCodesLicensePlesk.ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_BLOCKING;
            }

            if (Result.DataProcessed.Any(data => !data.Success))
            {
                return MessageCodesLicensePlesk.ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_INCOMPLETE;
            }

            return null;
        }
        private ReadModel.PleskLicensesServerDedicatiRichiesteInfoResult GetDataToProcess()
        {
            var dataToProcess = new ReadModel.PleskLicensesServerDedicatiRichiesteInfoResult();

            dataToProcess = technoPleskReadModelInterface.GetServerDedicatiRichiesteLicenzePlesk(StatoRichiesta:false);

            return dataToProcess;
        }
        private ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed TrySendEmail(ReadModel.PleskLicensesServerDedicatiRichiesteInfo dataToProcess, ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed previousDataResult, int IDLicenzaMadre, string CodiceLicenza)
        {
            var operationResult = new ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed();

            bool isRequestPleskProcessed = previousDataResult.StatoRichiesta;
            bool isDeliveryProcessed = previousDataResult.StatoInvioEmail;
            string errorRequestPleskProcessed = previousDataResult.ErroreRichiesta;
            string errorDeliveryProcessed = previousDataResult.ErroreInvioEmail;
            bool isOperationOk = false;
            string operationError = string.Empty;

            DTO.PleskLicensesServerDedicatiSendEmailRequest dataRequest = new DTO.PleskLicensesServerDedicatiSendEmailRequest();
            MessageBrokerResponse result = new MessageBrokerResponse();

            operationResult =setResult(dataToProcess, isRequestPleskProcessed, errorRequestPleskProcessed, isDeliveryProcessed, errorDeliveryProcessed, isOperationOk, operationError);
            
            try
            {
                dataRequest = setDataRequest(dataToProcess, IDLicenzaMadre, CodiceLicenza);

                result = ExecuteWorkflow("Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFSendEmailPleskLicenses", dataRequest, false);

                errorDeliveryProcessed = !result.Success ? string.Format("{0} - {1}", result.Error.Message, result.Error.SystemException.ToStringEx()) : string.Empty;
                isDeliveryProcessed = result.Success;
                isOperationOk = isDeliveryProcessed;
                operationError = errorDeliveryProcessed;
                operationResult = setResult(dataToProcess, isRequestPleskProcessed, errorRequestPleskProcessed, isDeliveryProcessed, errorDeliveryProcessed, isOperationOk, operationError);


            }
            catch (Exception ex)
            {
                isDeliveryProcessed = false;
                errorDeliveryProcessed = ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_ELABORASERVERDEDICATIRICHIESTE_SENDEMAIL, ex).Message;
                operationError = errorDeliveryProcessed;
                operationResult = setResult(dataToProcess, isRequestPleskProcessed, errorRequestPleskProcessed, isDeliveryProcessed, errorDeliveryProcessed, isOperationOk, operationError);
            }

            return operationResult;

        }
        private DTO.PleskLicensesServerDedicatiSendEmailRequest setDataRequest(ReadModel.PleskLicensesServerDedicatiRichiesteInfo dataToProcess, int IDLicenzaMadre, string CodiceLicenza)
        {
            return new DTO.PleskLicensesServerDedicatiSendEmailRequest
            {
                TabServizio = dataToProcess.TabServizio,
                IDServizio = dataToProcess.IDServizio.GetValueOrDefault(),
                IDOrdine = dataToProcess.IDOrdine.GetValueOrDefault(),
                IDLicenzaMadre =IDLicenzaMadre,
                CodiceLicenza=CodiceLicenza,
                EmailCliente = dataToProcess.EmailCliente
            };
        }
 
        public override void Reverse()
        {
        }

        private ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed initResult(ReadModel.PleskLicensesServerDedicatiRichiesteInfo data)
        {
            var result = new ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed()
            {
                IDRichiesta = data.IDRichiesta,
                IDServizio = data.IDServizio.GetValueOrDefault(0),
                TabServizio = data.TabServizio,
                IDOrdine = data.IDOrdine.GetValueOrDefault(0),
                StatoRichiesta = data.StatoRichiesta.GetValueOrDefault(false),
                ErroreRichiesta =data.ErroreRichiesta,
                StatoInvioEmail =data.StatoInvioEmail.GetValueOrDefault(false),
                ErroreInvioEmail=data.ErroreInvioEmail,
                Success = false,
                Error= null
            };
            return result;
        }
        private ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed setResult(ReadModel.PleskLicensesServerDedicatiRichiesteInfo data,bool statoRichiesta, string erroreRichiesta,bool? statoInvioEmail, string erroreInvioEmail, bool isOperationOk,  string errorDescription)
        {
            var result = new ReadModel.WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed()
            {
                IDRichiesta = data.IDRichiesta,
                IDServizio = data.IDServizio.GetValueOrDefault(0),
                TabServizio = data.TabServizio,
                IDOrdine = data.IDOrdine.GetValueOrDefault(0),
                StatoRichiesta = statoRichiesta,
                ErroreRichiesta = erroreRichiesta,
                StatoInvioEmail = statoInvioEmail.GetValueOrDefault(false),
                ErroreInvioEmail = erroreInvioEmail,
                Success = isOperationOk,
                Error = isOperationOk ? null : errorDescription
            };
            
            return result;
        }
    }
}
