using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.ReadModel.Aruba.Business.ReadModel;
using Aruba.Workflow.Cloud.WFCloudPleskAutomation.PleskAPI;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Cloud
{
    public class OPCloudPleskAutomationController : OperationBase<int, int, NullWorkflowOperationValidator<int>>
    {
        const string STATE_KEY = "PLESK_AUTOMATION_CONTROLLER";
        const string ResultCodeInProgress = "ERR_LICENSEPLESK_GETKEYINFO_PROCESS_OPEN";
        const string ResultMessaggeCessazioneLicenza = "terminata con errore: -178 - @DataCessazioneLicenza già valorizzata";

        const int BatchSize = 10;

        TECHNO_CLOUD_ReadModelInterface TechnoReadModel { get; set; }
        TECHNO_CLOUD_ModelInterface TechnoModel { get; set; }
        PleskLicenseManager PleskLicenseManager { get; set; }

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public OPCloudPleskAutomationController(int parameter) : base(parameter)
        {

        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            var userName = ConfigurationManager.AppSettings["WebApiCloudUser.UserName"];
            var password = ConfigurationManager.AppSettings["WebApiCloudUser.Password"];

            TechnoReadModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            TechnoModel = new TECHNO_CLOUD_ModelInterface(UserContext);
            PleskLicenseManager = new PleskLicenseManager(userName, password);

            using (var cloudState = CloudStateManager.BeginWork(STATE_KEY, ParentWorkflow?.Message?.MessageId, forceRun: false))
            {
                try
                {
                    var actual = 0;

                    for (var page = 1; ; page++)
                    {
                        var plesks = TechnoReadModel.GetRunningPleskAutomations(page, BatchSize);
                        if (!plesks.Items.Any())
                            break;

                        foreach (var plesk in plesks.Items)
                        {
                            cloudState.SetInfoMessage($"Controller: {++actual} / {plesks.TotalItems}");

                            if (plesk.AutomaticProcessType != PleskAutomationProcessType.CreateKey &&
                                plesk.AutomaticProcessType != PleskAutomationProcessType.TerminateKey)
                                throw new NotSupportedException($"AutomaticProcessType {(int)plesk.AutomaticProcessType} not supported");

                            var response = PleskLicenseManager.GetKeyPleskProcess(plesk.AutomaticProcessID);
                            if (response.Success)
                            {
                                int? idLicenza = null;
                                string codiceLicenza = null, chiaveLicenza = null;
                                if (plesk.AutomaticProcessType == PleskAutomationProcessType.CreateKey)
                                {
                                    idLicenza = response.Body.IdLicense;
                                    codiceLicenza = response.Body.LicenseCode;
                                    chiaveLicenza = response.Body.AttivationCode;
                                }

                                TechnoModel.UpdateCloudOperazioniPleskAutomation(plesk.IdCloudOperazioniPlesk,
                                    automaticProcessId: null,
                                    automaticProcessStatus: PleskAutomationProcessStatus.Completed,
                                    operatorName: null,
                                    idCloudStatusOperazioniPlesk: CloudStatusOperazioniPlesk.Elaborato,
                                    idLicenza: idLicenza,
                                    codiceLicenza: codiceLicenza,
                                    chiaveLicenza: chiaveLicenza,
                                    errorCode: null,
                                    errorMessage: null
                                );

                            }
                            else
                            {
                                if (response.ResultCode == ResultCodeInProgress)
                                {
                                    //aggiorna la AutomaticProcessLastUpdateDate
                                    TechnoModel.UpdateCloudOperazioniPleskAutomation(plesk.IdCloudOperazioniPlesk,
                                        automaticProcessId: null,
                                        automaticProcessStatus: null,
                                        operatorName: null,
                                        idCloudStatusOperazioniPlesk: null,
                                        idLicenza: null,
                                        codiceLicenza: null,
                                        chiaveLicenza: null,
                                        errorCode: null,
                                        errorMessage: null
                                    );
                                }
                                else if(response.ResultMessage.Contains(ResultMessaggeCessazioneLicenza))
                                {
                                    TechnoModel.UpdateCloudOperazioniPleskAutomation(plesk.IdCloudOperazioniPlesk,
                                        automaticProcessId: null,
                                        automaticProcessStatus: PleskAutomationProcessStatus.Completed,
                                        operatorName: null,
                                        idCloudStatusOperazioniPlesk: CloudStatusOperazioniPlesk.Elaborato,
                                        idLicenza: null,
                                        codiceLicenza: null,
                                        chiaveLicenza: null,
                                        errorCode: response.ResultCode,
                                        errorMessage: response.ResultMessage
                                    );
                                }
                                else
                                {
                                    TechnoModel.UpdateCloudOperazioniPleskAutomation(plesk.IdCloudOperazioniPlesk,
                                        automaticProcessId: null,
                                        automaticProcessStatus: PleskAutomationProcessStatus.Failed,
                                        operatorName: null,
                                        idCloudStatusOperazioniPlesk: CloudStatusOperazioniPlesk.Errato,
                                        idLicenza: null,
                                        codiceLicenza: null,
                                        chiaveLicenza: null,
                                        errorCode: response.ResultCode,
                                        errorMessage: response.ResultMessage
                                    );
                                }
                            }
                        }

                        cloudState.UpdateLastSyncDate(DateTime.UtcNow);
                    }

                    cloudState.SetInfoMessage($"Controller: Idle");
                    cloudState.UpdateLastSyncDate(DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    cloudState.SetError(ex);
                    throw;
                }
            }
        }
    }
}
