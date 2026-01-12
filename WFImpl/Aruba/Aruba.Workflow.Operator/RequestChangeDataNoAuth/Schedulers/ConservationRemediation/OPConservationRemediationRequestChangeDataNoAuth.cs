using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity.Result;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.RequestChangeDataNoAuth.Common;
using Common.Logging;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.Operator
{
    public class OPConservationRemediationRequestChangeDataNoAuth : OperationBase<int, BaseResult, NullWorkflowOperationValidator<int>>
    {
       
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPConservationRemediationRequestChangeDataNoAuth(int parameter) : base(parameter) { }

        public override void Run()
        { Result = new BaseResult();
            var procedureInterne_ModelInterface = new ProcedureInterne_ModelInterface(UserContext);
            var procedureInterne_ReadModelInterface = new ProcedureInterne_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            try
            {
                AddInformation(SeverityType.INFO, "Inizio elaborazione ConservationRemediation");

                // Log configurazioni
                string inserimentoDataConservationRemediation = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly.InserimentoDataConservationRemediation"];
                string listIdPraticheConservationRemediation = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly.ListIdPraticheConservationRemediation"];
                string numGiorniConservationRemediation = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly.numGiorniConservationRemediation"];
                string tipoRichiestaConservationRemediation = ConfigurationManager.AppSettings["RequestDataNoAuth.DocFly.TipoRichiestaConservationRemediation"];

                AddInformation(SeverityType.INFO, $"Configurazioni caricate - Data: {inserimentoDataConservationRemediation}, " +
                            $"Lista Pratiche: {listIdPraticheConservationRemediation}, " +
                            $"Num Giorni: {numGiorniConservationRemediation}, " +
                            $"Tipo Richiesta: {tipoRichiestaConservationRemediation}");

                int numGiorni = 0;
                DateTime inserimentoData;
                bool isValidGiorni = int.TryParse(numGiorniConservationRemediation, out numGiorni);
                bool isValidDate = DateTime.TryParse(inserimentoDataConservationRemediation, out inserimentoData);

                if (isValidGiorni)
                {
                    if (isValidDate)
                    {
                        inserimentoData = inserimentoData.AddDays(-numGiorni);
                        AddInformation(SeverityType.INFO, $"Data calcolata dalla configurazione: {inserimentoData.ToString("yyyy-MM-dd")}");
                    }
                    else
                    {
                        inserimentoData = DateTime.Now.AddDays(-numGiorni);
                        AddInformation(SeverityType.INFO, $"Data calcolata da oggi -{numGiorni} giorni: {inserimentoData.ToString("yyyy-MM-dd")}");
                    }
                }

                procedureInterne_ModelInterface.BeginTransaction();
                List<RequestChangeDataNoAuthCheckAndReloadDocument> documents = new List<RequestChangeDataNoAuthCheckAndReloadDocument>();

                if (isValidDate)
                {
                    AddInformation(SeverityType.INFO, $"Ricerca documenti con data {inserimentoData.ToString("yyyy-MM-dd")} e lista pratiche {listIdPraticheConservationRemediation}");
                    documents = procedureInterne_ReadModelInterface.RequestChangeDataNoAuth_CheckAndReloadDocuments(inserimentoData, listIdPraticheConservationRemediation);
                }
                else
                {
                    AddInformation(SeverityType.INFO, $"Ricerca documenti senza filtro data, solo lista pratiche {listIdPraticheConservationRemediation}");
                    documents = procedureInterne_ReadModelInterface.RequestChangeDataNoAuth_CheckAndReloadDocuments(null, listIdPraticheConservationRemediation);
                }

                AddInformation(SeverityType.INFO, $"Trovati {documents.Count} documenti da processare");

                if (documents.Count() > 0)
                {
                    if (!string.IsNullOrEmpty(tipoRichiestaConservationRemediation))
                    {
                        var tipiRichiesta = tipoRichiestaConservationRemediation.Split(',')
                                                                            .Select(s => s.Trim().ToLower())
                                                                            .ToArray();
                        AddInformation(SeverityType.INFO, $"Filtro per tipi richiesta: {string.Join(", ", tipiRichiesta)}");

                        documents = documents.Where(x => tipiRichiesta.Contains(x.PracticeId.ToLower()))
                                          .ToList();
                        AddInformation(SeverityType.INFO, $"Documenti dopo filtro: {documents.Count}");
                    }

                    var processedDocs = new List<string>();
                    foreach (var document in documents)
                    {
                        try
                        {
                            AddInformation(SeverityType.INFO, $"Elaborazione documento - ID: {document.RequestId}, PracticeId: {document.PracticeId}, PdaId: {document.PdaId}, PdvId: {document.PdvId}");

                            var docUtils = new RequestChangeDataNoAuthUtils(procedureInterne_ModelInterface);
                            docUtils.UploadInDocFly(document, false, document.PdaId, document.PdvId);

                            processedDocs.Add($"ID: {document.RequestId}, Practice: {document.PracticeId}");
                            AddInformation(SeverityType.INFO, $"Documento {document.RequestId} processato con successo");
                        }
                        catch (Exception ex)
                        {
                            AddInformation(SeverityType.ERROR, $"Errore durante l'elaborazione del documento {document.RequestId}", ex);
                            throw; // Rilancia per gestione globale
                        }
                    }

                    AddInformation(SeverityType.INFO, $"Documenti processati con successo: {string.Join("; ", processedDocs)}");
                }
                else
                {
                    AddInformation(SeverityType.INFO,"Nessun documento trovato da processare");
                }

                procedureInterne_ModelInterface.CommitTransaction();
                AddInformation(SeverityType.INFO, "Operazione completata con successo");
            }
            catch (WorkflowOperationException wfEx)
            {
                AddInformation(SeverityType.ERROR, "WorkflowOperationException durante l'elaborazione", wfEx);
                throw;
            }
            catch (Exception e)
            {
                procedureInterne_ModelInterface.RollbackTransaction();
                AddInformation(SeverityType.ERROR, "Errore durante l'elaborazione", e);

                throw new WorkflowOperationException(MessageCodesRequestChangeDataNoAuth.ERR_CONSERVATION_REMEDIATION.AddPar(e.ToString()));
            }
        }

        public override void Reverse()
        {
          
        }
        private void AddInformation(SeverityType typeSeverity, params object[] par)
        {
            System.Text.StringBuilder appender = new System.Text.StringBuilder(Result.Message);

            foreach (object item in par)
                appender.Append(item.ToString());

            if (typeSeverity > Result.Severity)
                Result.Severity = typeSeverity;

            Result.Message = appender.ToString();
        }
    }

}