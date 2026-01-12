using Aruba.Business.DTO;
using Aruba.Business.DTO.BonificaTipoGiuridico;
using Aruba.Business.DTO.CompanyDirectory;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Helpers.CompanyDirectory;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPBonificaTipoGiuridico : OperationBase<
        RequestBonificaTipoGiuridico,
        ResponseBonificaTipoGiuridico,
        NullWorkflowOperationValidator<RequestBonificaTipoGiuridico>>
    {
        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return true; } }

        private readonly TECHNO_CUST_ReadModelInterface _technorailInterface;
        private readonly ConfigSettings _config;
        private readonly ProcessingLimits _limits;

        public OPBonificaTipoGiuridico(RequestBonificaTipoGiuridico parameter) : base(parameter)
        {
            _technorailInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            _config = new ConfigSettings();
            _limits = new ProcessingLimits(parameter.MaxRecords, parameter.MaxExecutionTimeMinutes);
        }

        public override void Run()
        {
            ProcessingResult result = new ProcessingResult();
            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                var items = _technorailInterface.GetBonificheTipoGiuridicoToProcess();
                foreach (var item in items)
                {
                    if (_limits.ShouldStop(result.ProcessedCount, stopwatch.Elapsed))
                        break;

                    result.ProcessItem(() => ProcessSingleItem(item));
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_OPBonificaTipoGiuridico, ex);
            }
            finally
            {
                stopwatch.Stop();
            }

            Result = result.ToResponse();
        }

        public override void Reverse()
        {
            // TODO: implementa se necessario
        }

        private void ProcessSingleItem(USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result item)
        {
            if (item == null || item.IdAnagrafica == 0) return;

            CUST_ReadModelInterface custInterface = new CUST_ReadModelInterface(UserContext);
            AnagraficaExtended anagrafica = custInterface.GetAnagraficaExtendedByIDAnagrafica(item.IdAnagrafica);

            if (anagrafica == null)
            {
                throw new WorkflowOperationException(
                    MessageCodesSales.ERR_GETVATRATE_CUSTOMERID_NOT_FOUND.AddPar(item.IdAnagrafica));
            }

            // Filtri rapidi
            if (anagrafica.Anagrafica.Stato != "IT")
            {
                UpdateAsScarto(item, _config.AnagraficaEsteraMessage, null);
                return;
            }

            if (AnagraficaUtility.IsPersonaFisica(anagrafica))
            {
                UpdateAsScarto(item, _config.AnagraficaPersonaFisicaMessage, null);
                return;
            }

            // Chiamata API
            string fiscalCode = !string.IsNullOrEmpty(anagrafica.Anagrafica.PartitaIva)
                ? anagrafica.Anagrafica.PartitaIva
                : anagrafica.Anagrafica.CodiceFiscale;

            ApiResponse apiResponse = CallCompanyDirectoryApi(fiscalCode);

            if (apiResponse == null || apiResponse.Response == null)
            {
                UpdateAsScarto(item, _config.SubjectNotFoundMessage, apiResponse != null ? apiResponse.RawResponse : null);
                return;
            }

            ProcessApiResponse(item, apiResponse.Response, anagrafica, apiResponse.RawResponse);
        }

        private void ProcessApiResponse(
            USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result item,
            CompanyDirectoryResponse response,
            AnagraficaExtended anagrafica,
            string rawResponse)
        {
            string dump = null;

            if (response.Ipa != null)
            {
                dump = JsonConvert.SerializeObject(response.Ipa);
                ProcessIpa(item, response.Ipa, anagrafica);
            }
            else if (response.Runts != null)
            {
                dump = JsonConvert.SerializeObject(response.Runts);
                ProcessRunts(item, response.Runts, anagrafica);
            }
            else if (response.Cerved != null)
            {
                dump = JsonConvert.SerializeObject(response.Cerved);
                ProcessCerved(item, response.Cerved, anagrafica, dump);
                return;
            }
            else
            {
                UpdateAsScarto(item, _config.SorgenteApiNonRiconosciutaMessage, rawResponse);
                return;
            }

            UpdateAsSuccess(item, dump);
        }

        #region Processori per Fonte

        private void ProcessIpa(USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result item, IpaData ipa, AnagraficaExtended ana)
        {
            item.IdTipoUtente = 5;
            item.Sospetto = !AnagraficaUtility.IsPubblicaAmministrazione(ana);
            item.RagioneSociale = ipa.Denomination;
            item.PartitaIva = ipa.FiscalCode;
            item.CodiceFiscale = ipa.FiscalCode;

            string nomeCognome = string.Format("{0} {1}", ipa.LegalRepName ?? "", ipa.LegalRepSurname ?? "").Trim();
            item.NomeCognome = string.IsNullOrEmpty(nomeCognome) ? null : nomeCognome;
        }

        private void ProcessRunts(USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result item, RuntsData runts, AnagraficaExtended ana)
        {
            item.IdTipoUtente = 3;
            item.Sospetto = !AnagraficaUtility.IsAzienda(ana);
            item.RagioneSociale = runts.Denomination;
            item.PartitaIva = runts.FiscalCode;
            item.CodiceFiscale = runts.FiscalCode;

            string nomeCognome = string.Format("{0} {1}", runts.LegalRepName ?? "", runts.LegalRepSurname ?? "").Trim();
            item.NomeCognome = string.IsNullOrEmpty(nomeCognome) ? null : nomeCognome;
        }

        private void ProcessCerved(
            USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result item,
            CervedData cerved,
            AnagraficaExtended ana,
            string dump)
        {
            if (cerved.Companies == null || cerved.Companies.Count != 1)
            {
                UpdateAsScarto(item, _config.CervedMultipleSubjectsMessage, dump);
                return;
            }

            CervedCompany company = cerved.Companies[0];
            CervedMasterData master = company.MasterData;
            CervedActivityData activity = company.ActivityData;
            string formClass = activity != null && activity.CompanyForm != null ? activity.CompanyForm.CompanyFormClass : "";

            switch (formClass)
            {
                case "SC":
                case "SP":
                    SetAzienda(item, master, ana);
                    break;
                case "DI":
                    SetDittaIndividuale(item, master, ana);
                    break;
                case "AL":
                    SetLiberoProfessionista(item, master, activity, ana, dump);
                    return;
                default:
                    UpdateAsScarto(item, _config.CervedNoTipoGiuridicoMessage, dump);
                    return;
            }

            UpdateAsSuccess(item, dump);
        }

        private void SetAzienda(USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result item, CervedMasterData data, AnagraficaExtended ana)
        {
            item.IdTipoUtente = 3;
            item.Sospetto = !AnagraficaUtility.IsAzienda(ana);
            item.RagioneSociale = data != null ? data.Name : null;
            item.PartitaIva = data != null ? data.VatNumber : null;
            item.CodiceFiscale = data != null ? data.TaxCode : null;
            item.NomeCognome = null;
        }

        private void SetDittaIndividuale(USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result item, CervedMasterData data, AnagraficaExtended ana)
        {
            item.IdTipoUtente = 4;
            item.Sospetto = !AnagraficaUtility.IsDittaIndividuale(ana);
            item.RagioneSociale = data != null ? data.Name : null;
            item.PartitaIva = data != null ? data.VatNumber : null;
            item.CodiceFiscale = data != null ? data.TaxCode : null;
            item.NomeCognome = null;
        }

        private void SetLiberoProfessionista(
            USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result item,
            CervedMasterData master,
            CervedActivityData activity,
            AnagraficaExtended ana,
            string dump)
        {
            string formDesc = activity != null && activity.NoReaData != null ? activity.NoReaData.FormDescription : "";
            bool isLiberoProf = !string.IsNullOrEmpty(formDesc) && formDesc.ToLower().Contains("libero professionista");

            if (isLiberoProf)
            {
                item.IdTipoUtente = 2;
                item.Sospetto = !AnagraficaUtility.IsLiberoProfessionista(ana);
                item.RagioneSociale = null;
                item.PartitaIva = master != null ? master.VatNumber : null;
                item.CodiceFiscale = master != null ? master.TaxCode : null;
                item.NomeCognome = master != null ? master.Name : null;
                UpdateAsSuccess(item, dump);
            }
            else
            {
                item.IdTipoUtente = null;
                item.Sospetto = null;
                item.RagioneSociale = null;
                item.PartitaIva = master != null ? master.VatNumber : null;
                item.CodiceFiscale = master != null ? master.TaxCode : null;
                item.NomeCognome = master != null ? master.Name : null;
                UpdateAsScarto(item, null, dump);
            }
        }

        #endregion

        #region API Call

        private ApiResponse CallCompanyDirectoryApi(string fiscalCode)
        {
            try
            {
                KeyCloakInterface keycloak = new KeyCloakInterface(_config.KeycloakTokenUrl, _config.KeyCloakClientId, _config.KeyCloakClientSecret);
                string token = keycloak.GetAccessToken();

                CompanyDirectoryInterface client = new CompanyDirectoryInterface(_config.CompanyDirectoryBaseUrl, _config.ClientId, _config.ClientSecret, token);
                string raw = client.GetCompanyByFiscalCode(fiscalCode);

                if (string.IsNullOrEmpty(raw))
                    return null;

                CompanyDirectoryResponse response = TryDeserialize<CompanyDirectoryResponse>(raw);
                return new ApiResponse { Response = response, RawResponse = raw };
            }
            catch (Exception ex)
            {
                // In produzione, usa un logger
                string errorJson = "{\"error\": \"" + ex.Message.Replace("\"", "\\\"") + "\"}";
                return new ApiResponse { RawResponse = errorJson };
            }
        }

        private T TryDeserialize<T>(string json) where T : class
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #region Update Helpers

        private void UpdateAsSuccess(USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result item, string dump)
        {
            UpdateItem(item, false, null, dump);
        }

        private void UpdateAsScarto(USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result item, string motivo, string dump)
        {
            string finalMotivo = motivo ?? _config.DefaultScartoMessage;
            UpdateItem(item, true, finalMotivo, dump);
        }

        private void UpdateItem(USP_Anagrafica_GetBonificheTipoGiuridicoToProcess_Result item, bool scarto, string motivo, string dump)
        {
            item.Processato = true;
            item.Scarto = scarto;
            item.MotivoScarto = motivo;
            item.DumpRisposta = dump;
            _technorailInterface.UpdateBonifica(item);
        }

        #endregion
    }

    #region Constants

    internal class ConfigSettings
    {
        public string ClientId { get { return Get("BonificaTipoGiuridico.ClientId"); } }
        public string ClientSecret { get { return Get("BonificaTipoGiuridico.ClientSecret"); } }
        public string CompanyDirectoryBaseUrl { get { return Get("BonificaTipoGiuridico.UrlBaseCervedV2"); } }
        public string KeycloakTokenUrl { get { return Get("BonificaTipoGiuridico.KeycloakTokenUrl"); } }
        public string KeyCloakClientId { get { return Get("BonificaTipoGiuridico.ClientId"); } }
        public string KeyCloakClientSecret { get { return Get("BonificaTipoGiuridico.ClientSecret"); } }

        public string DefaultScartoMessage { get { return Get("BonificaTipoGiuridico.DefaultScartoMessage"); } }
        public string AnagraficaEsteraMessage { get { return Get("BonificaTipoGiuridico.AnagraficaEsteraMessage"); } }
        public string AnagraficaPersonaFisicaMessage { get { return Get("BonificaTipoGiuridico.AnagraficaPersonaFisicaMessage"); } }
        public string SubjectNotFoundMessage { get { return Get("BonificaTipoGiuridico.SubjectNotFoundMessage"); } }
        public string SorgenteApiNonRiconosciutaMessage { get { return Get("BonificaTipoGiuridico.SorgenteApiNonRiconosciutaMessage"); } }
        public string CervedMultipleSubjectsMessage { get { return Get("BonificaTipoGiuridico.CervedMultipleSubjectsMessage"); } }
        public string CervedNoTipoGiuridicoMessage { get { return Get("BonificaTipoGiuridico.CervedNoTipoGiuridicoMessage"); } }

        private string Get(string key)
        {
            string value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrEmpty(value))
                throw new ConfigurationErrorsException("Missing AppSetting: " + key);
            return value;
        }
    }

    internal class ProcessingLimits
    {
        private readonly int? _maxRecords;
        private readonly int? _maxMinutes;

        public ProcessingLimits(int? maxRecords, int? maxMinutes)
        {
            _maxRecords = maxRecords;
            _maxMinutes = maxMinutes;
        }

        public bool ShouldStop(int processed, TimeSpan elapsed)
        {
            return (_maxRecords.HasValue && processed >= _maxRecords.Value) ||
                   (_maxMinutes.HasValue && elapsed.TotalMinutes >= _maxMinutes.Value);
        }
    }

    internal class ProcessingResult
    {
        public int ProcessedCount { get; private set; }
        public int SuccessCount { get; private set; }
        public int FailureCount { get; private set; }
        public List<string> ErrorMessages { get; private set; }

        public ProcessingResult()
        {
            ErrorMessages = new List<string>();
        }

        public void ProcessItem(Action action)
        {
            ProcessedCount++;
            try
            {
                action();
                SuccessCount++;
            }
            catch (Exception ex)
            {
                FailureCount++;
                ErrorMessages.Add(ex.Message);
            }
        }

        public ResponseBonificaTipoGiuridico ToResponse()
        {
            return new ResponseBonificaTipoGiuridico
            {
                Success = FailureCount == 0,
                ProcessedCount = ProcessedCount,
                SuccessCount = SuccessCount,
                FailureCount = FailureCount,
                ErrorMessages = ErrorMessages
            };
        }
    }

    #endregion
}