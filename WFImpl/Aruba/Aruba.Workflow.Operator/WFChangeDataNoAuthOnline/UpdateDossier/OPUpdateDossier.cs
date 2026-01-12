using System;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO;
using Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common;
using Aruba.Workflow.Operator.WFChangeDataNoAuthOnline.Common;
using System.Runtime.InteropServices;
using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline;
using Aruba.Business.DTO.Enums;
using System.Linq;

namespace Aruba.Workflow.Operator.WFChangeDataNoAuthOnline
{
    public class OPUpdateDossier : OperationBase<DTO.RequestChangeDataNoAuthOnlineUpdate, DTO.ResponseChangeDataNoAuthOnline, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthOnlineUpdate>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateDossier(DTO.RequestChangeDataNoAuthOnlineUpdate parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var pdfFile = string.Empty;
                ResponseChangeDataNoAuthOnline existingDossier = null;
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                var utils = new RequestChangeDataNoAuthOnlineUtils();
                utils.UpdateDossierReq_Validate(Parameter);
                var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);
                var requestUpdateDossier = new RequestUpdateDossier()
                {
                    DossierGuid = Parameter.DossierGuid,
                    NewEmail = Parameter.NewEmail,
                    NewEmailValidationUtcDate = Parameter.NewEmailValidationUtcDate,
                    NewMobilePhone = Parameter.NewMobilePhone,
                    NewMobilePhoneValidationUtcDate = Parameter.NewMobilePhoneValidationUtcDate,
                    NewOtpSerialNumber = Parameter.NewOtpSerialNumber,
                    NewOtpValidationUtcDate = Parameter.NewOtpValidationUtcDate
                };
                //vado ad aggiornare il dossier con i nuovi dati della request
                if (procedureInterne_ModelInterface.USP_ChangeDataNoAuthOnline_UpdateDossier(requestUpdateDossier))
                {
                    //ottngo i dati aggiornati dal db per fare la transaction
                    var _response = procedureInterne_ReadModelInterface.RequestChangeDataNoAuthOnline_GetDossier(new RequestGetDossier
                                                                         { DossierGuid = Guid.Parse(Parameter.DossierGuid) }).Dossiers.FirstOrDefault();
                    Result = _response;
                }
                if (Parameter.SubmitDossier)
                {
                    existingDossier = procedureInterne_ReadModelInterface.RequestChangeDataNoAuthOnline_GetDossier(new RequestGetDossier
                                                                           { DossierGuid = Guid.Parse(Parameter.DossierGuid) }).Dossiers.FirstOrDefault();
                    //creo il pdf
                    if (existingDossier != null)
                        pdfFile = utils.FillUpPdfFile_andSave(existingDossier, existingDossier.DossierGuid.ToString());

                    //creo la transaction e salvo l'id sul db
                    var createTransactionMsg = procedureInterne_ModelInterface.CreateTransaction(Parameter, pdfFile, existingDossier);
                    //controllo lo stato della transaction
                    if (createTransactionMsg.StatusUpdate)
                    {
                        var request = new RequestUpdateDossier()
                        {
                            DossierGuid = Parameter.DossierGuid.ToString(),
                            NewStatus = ChangeDataNoAuthOnlineDossierStatus.Identification_pending
                        };

                        //vado ad aggiornare lo stato del dossier
                        if (procedureInterne_ModelInterface.USP_ChangeDataNoAuthOnline_UpdateDossier(request))
                        {
                            //ottngo i dati aggiornati dal db per response
                            var _response = procedureInterne_ReadModelInterface.RequestChangeDataNoAuthOnline_GetDossier(new RequestGetDossier
                                                                                 { DossierGuid = Guid.Parse(Parameter.DossierGuid) }).Dossiers.FirstOrDefault();
                            Result = _response;
                        }
                    }
                    else
                        throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_CREATE_TRANSACTION.AddPar("ERR_CREATE_TRANSACTION"), createTransactionMsg.TransactionRespMessage);
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_UPDATE_DOSSIER.AddPar(e.Message), e.ToStringEx());
            }
        }

        public override void Reverse()
        {
        }
    }

}