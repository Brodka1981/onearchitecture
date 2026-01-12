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
    public class OPSetIdsTransactionStatus : OperationBase<DTO.RequestIdsTransactionStatus, bool, NullWorkflowOperationValidator<DTO.RequestIdsTransactionStatus>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSetIdsTransactionStatus(RequestIdsTransactionStatus parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                string lowerInputTransactionStatus = Parameter.TransactionStatus.Trim().ToLower();

                var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);

                var existingTransactionIdS = procedureInterne_ReadModelInterface.USP_ChangeDataNoAuthOnline_GetTransactionIdsStatus(Parameter.TransactionId);

                if (existingTransactionIdS != null && existingTransactionIdS.IdsTransactionId > 0 &&
                    Enum.GetValues(typeof(IdsManagedStatuses)).Cast<IdsManagedStatuses>().Select(i => i.ToString().ToLower()).ToList().Contains(lowerInputTransactionStatus) &&
                    !String.Equals(existingTransactionIdS.IdsStatus.Trim(), lowerInputTransactionStatus, StringComparison.InvariantCultureIgnoreCase))
                {
                    var existingDossiers = procedureInterne_ReadModelInterface.RequestChangeDataNoAuthOnline_GetDossier(new RequestGetDossier
                    {
                        IdsTransactionId = Parameter.TransactionId.Value
                    });

                    if (existingDossiers == null || !existingDossiers.Dossiers.Any())
                    {
                        throw new Exception($"Dossier not found with transaction id {Parameter.TransactionId.Value}");
                    }

                    var existingDossier = existingDossiers.Dossiers.Single();
                    if (!existingDossier.Status.Equals(ChangeDataNoAuthOnlineDossierStatus.Identification_pending, StringComparison.InvariantCultureIgnoreCase) &&
                        !existingDossier.Status.Equals(ChangeDataNoAuthOnlineDossierStatus.Canceled, StringComparison.InvariantCultureIgnoreCase))
                    {
                        throw new Exception($"Invalid dossier status {existingDossier.Status.ToString()} with transaction id {Parameter.TransactionId.Value}");
                    }

                    string newDossierStatus = null;

                    if (Extender.Equals_IgnoreCase(lowerInputTransactionStatus, ChangeDataNoAuthOnlineIdsStatus.Completed))
                    {
                        newDossierStatus = ChangeDataNoAuthOnlineDossierStatus.Processing;
                    }

                    else if (Extender.Equals_IgnoreCase(lowerInputTransactionStatus, ChangeDataNoAuthOnlineIdsStatus.Canceled))
                    {
                        if (existingDossier.Status.Equals(ChangeDataNoAuthOnlineDossierStatus.Identification_pending, StringComparison.InvariantCultureIgnoreCase))
                        {
                            newDossierStatus = ChangeDataNoAuthOnlineDossierStatus.Rejected;
                        }
                    }

                    else if (Extender.Equals_IgnoreCase(lowerInputTransactionStatus, ChangeDataNoAuthOnlineIdsStatus.Expired))
                    {
                        newDossierStatus = ChangeDataNoAuthOnlineDossierStatus.Expired;

                    }

                    var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
                    Result = procedureInterne_ModelInterface.USP_ChangeDataNoAuthOnline_SetIdsTransactionStatus(Parameter);

                    if (newDossierStatus != null)
                    {
                        // Aggiornamento dello stato del dossier con il valore della variabile "newDossierStatus"
                        var request = new RequestUpdateDossier()
                        {
                            DossierGuid = existingDossier.DossierGuid.ToString(),
                            NewStatus = newDossierStatus
                        };
                        Result = procedureInterne_ModelInterface.USP_ChangeDataNoAuthOnline_UpdateDossier(request);
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_SET_IDS_TRANSACTION_STATUS.AddPar(e.Message));
            }
        }

        public override void Reverse()
        {
        }
    }

}