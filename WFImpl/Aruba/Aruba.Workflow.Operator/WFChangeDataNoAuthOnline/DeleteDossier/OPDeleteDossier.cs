using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator.WFChangeDataNoAuthOnline
{
    public class OPDeleteDossier : OperationBase<DTO.RequestChangeDataNoAuthOnlineDelete, bool, NullWorkflowOperationValidator<DTO.RequestChangeDataNoAuthOnlineDelete>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPDeleteDossier(DTO.RequestChangeDataNoAuthOnlineDelete parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                if (!Utils.ValidationHelper.IsValidGuid(null, Parameter.DossierGuid))
                    throw new ArgumentException("Invalid Guid value.", nameof(Parameter.DossierGuid));
                var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);
                var dbResponse = procedureInterne_ReadModelInterface.RequestChangeDataNoAuthOnline_GetDossier(
                    new RequestGetDossier
                    {
                        DossierGuid = Guid.Parse(Parameter.DossierGuid)
                    });
                if (dbResponse.Dossiers.Any())
                {
                    var _dossier = dbResponse.Dossiers.FirstOrDefault();

                    //  Nel caso in cui lo stato sia in "Draft" viene effettuato subito l'aggiornamento a "Canceled".
                    if (_dossier != null && Extender.Equals_IgnoreCase(_dossier.Status, ChangeDataNoAuthOnlineDossierStatus.Draft))
                        Result = ChangeDossierStatus_As_Canceled();

                    //  Nel caso in cui la pratica si trovi in "Identification pending" e se il "DossierType" è uguale a "REM"
                    //  viene effettuata una chiamata all'API POST DeleteTransaction
                    if (_dossier != null && _dossier.DossierType.ToUpper() == "REM" && Extender.Equals_IgnoreCase(_dossier.Status, ChangeDataNoAuthOnlineDossierStatus.Identification_pending))
                    {
                        var transactionDbResp = procedureInterne_ReadModelInterface.RequestChangeDataNoAuthOnline_GetTransactionId(Parameter);
                        if (transactionDbResp.IdsTransactionId == null)
                            throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_ID_TRANSACTION_NOT_FOUND);

                        var _delTransactionResp = procedureInterne_ModelInterface.RequestChangeDataNoAuthOnline_DeleteTransaction(transactionDbResp.IdsTransactionId);
                        if (_delTransactionResp.Status.ToLower() == "ok")
                        {
                            var _response = ChangeDossierStatus_As_Canceled();
                            Result = _response;
                        }
                        else
                            throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_DELETE_DOSSIER_TRANSACTION, $"{_delTransactionResp.Code} - {_delTransactionResp.Message}");


                    }
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_DELETE_DOSSIER.AddPar(e.Message), e.ToStringEx());
            }
        }
        public override void Reverse()
        {
        }

        private bool ChangeDossierStatus_As_Canceled()
        {
            var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
            var request = new RequestUpdateDossier()
            {
                DossierGuid = Parameter.DossierGuid.ToString(),
                NewStatus = ChangeDataNoAuthOnlineDossierStatus.Canceled
            };
            return procedureInterne_ModelInterface.USP_ChangeDataNoAuthOnline_UpdateDossier(request);
        }
    }

}