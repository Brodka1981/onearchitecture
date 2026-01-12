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
    public class OPCloudPleskAutomationEnqueuer : OperationBase<int, int, NullWorkflowOperationValidator<int>>
    {
        const string STATE_KEY = "PLESK_AUTOMATION_ENQUEUER";

        const string NameTabService = "Cloud";
        const string OperatorAssignment = "CloudPleskAutomation";
        const string AssignedTo = "Aruba";
        
        const int BATCH_SIZE = 10;

        TECHNO_CLOUD_ReadModelInterface TechnoReadModel { get; set; }
        TECHNO_CLOUD_ModelInterface TechnoModel { get; set; }
        PleskLicenseManager PleskLicenseManager { get; set; }

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public OPCloudPleskAutomationEnqueuer(int parameter) : base(parameter)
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

                    while (true)
                    {
                        var plesks = TechnoReadModel.GetPleskLicensesToCreateOrTerminate(BATCH_SIZE);
                        if (!plesks.Items.Any())
                            break;

                        foreach (var plesk in plesks.Items)
                        {
                            cloudState.SetInfoMessage($"Enqueuer: {++actual} / {plesks.TotalItems}");

                            if (plesk.CloudTipoOperazioniPlesk == CloudTipoOperazioniPlesk.Attivazione)
                            {
                                EnqueueActivation(plesk);
                            }
                            else if (plesk.CloudTipoOperazioniPlesk == CloudTipoOperazioniPlesk.Cancellazione)
                            {
                                EnqueueDeletion(plesk);
                            }
                        }

                        cloudState.UpdateLastSyncDate(DateTime.UtcNow);
                    }

                    cloudState.SetInfoMessage($"Enqueuer: Idle");
                    cloudState.UpdateLastSyncDate(DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    cloudState.SetError(ex);
                    throw;
                }
            }
        }

        void EnqueueActivation(CloudOperazioniPlesk plesk)
        {
            var request = new RequestCreateKey
            {
                IdTypeLicense = plesk.IDTipoLicenza,
                IdTypeLicenseAddon = plesk.IDTipoLicenzaAddOn.ToArray(),
                NameTabService = NameTabService,
                OperatorAssignment = OperatorAssignment,
                AssignedTo = AssignedTo,
            };

            var createKeyResponse = PleskLicenseManager.CreateKeyPlesk(request);

            TechnoModel.InsertCloudOperazioniPleskAutomation(plesk.IDCloudOperazioniPlesk, PleskAutomationProcessType.CreateKey);

            if (createKeyResponse.Success)
            {
                TechnoModel.UpdateCloudOperazioniPleskAutomation(
                    plesk.IDCloudOperazioniPlesk, 
                    createKeyResponse.Body.IdCreateProcessPleskLicense,
                    PleskAutomationProcessStatus.Running,
                    OperatorAssignment,
                    CloudStatusOperazioniPlesk.InElaborazione,
                    idLicenza: null,
                    codiceLicenza:null,
                    chiaveLicenza: null,
                    errorCode: null,
                    errorMessage: null
                );
            }
            else
            {
                TechnoModel.UpdateCloudOperazioniPleskAutomation(
                    plesk.IDCloudOperazioniPlesk,
                    null,
                    PleskAutomationProcessStatus.Failed,
                    OperatorAssignment,
                    CloudStatusOperazioniPlesk.Errato,
                    idLicenza: null,
                    codiceLicenza: null,
                    chiaveLicenza: null,
                    errorCode: createKeyResponse.ResultCode,
                    errorMessage: createKeyResponse.ExceptionMessage
                );
            }
        }

        void EnqueueDeletion(CloudOperazioniPlesk plesk)
        {
            var request = new RequestTerminateKey
            {
                LicenseCode  = plesk.CodiceLicenza,
                NameTabService = NameTabService,
                OperatorTermination = OperatorAssignment
            };

            var createKeyResponse = PleskLicenseManager.TerminateKeyPlesk(request);

            TechnoModel.InsertCloudOperazioniPleskAutomation(plesk.IDCloudOperazioniPlesk, PleskAutomationProcessType.TerminateKey);

            if (createKeyResponse.Success)
            {
                TechnoModel.UpdateCloudOperazioniPleskAutomation(
                    plesk.IDCloudOperazioniPlesk,
                    createKeyResponse.Body.IdCreateProcessPleskLicense,
                    PleskAutomationProcessStatus.Running,
                    OperatorAssignment,
                    CloudStatusOperazioniPlesk.InElaborazione,
                    idLicenza: null,
                    codiceLicenza: null,
                    chiaveLicenza: null,
                    errorCode: null,
                    errorMessage: null
                );
            }
            else
            {                
                TechnoModel.UpdateCloudOperazioniPleskAutomation(
                    plesk.IDCloudOperazioniPlesk,
                    null,
                    PleskAutomationProcessStatus.Failed,
                    OperatorAssignment,
                    CloudStatusOperazioniPlesk.Errato,
                    idLicenza: null,
                    codiceLicenza: null,
                    chiaveLicenza: null,
                    errorCode: createKeyResponse.ResultCode,
                    errorMessage: createKeyResponse.ExceptionMessage
                );
            }
        }

        
    }
}
