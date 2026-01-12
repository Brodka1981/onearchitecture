using System;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class OPInsertServerDedicatiRichiestePleskLicenses : OperationBase<DTO.ServerDedicatiRichiesteLicenzePlesk, ReadModel.PleskLicensesServerDedicatiRichiesteResult, InsertServerDedicatiRichiesteValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPInsertServerDedicatiRichiestePleskLicenses(DTO.ServerDedicatiRichiesteLicenzePlesk parameter) : base(parameter) { }

        public override void Run()
        {
            DTO.ServerDedicatiRichiesteLicenzePlesk richiesta = Parameter;
            var modelInterface = new TECHNO_PLESK_ModelInterface(UserContext);

            try
            {

                var iDRichiesta = modelInterface.InsertServerDedicatiRichieste(richiesta.IDServizio, richiesta.TabServizio, richiesta.IDPleskLicense, richiesta.IDOrdine, richiesta.InvioEMail,richiesta.EmailCliente);

                Result = new ReadModel.PleskLicensesServerDedicatiRichiesteResult
                {
                    IDRichiesta = iDRichiesta
                };
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesLicensePlesk.ERR_LICENSEPLESK_INSERTSERVERDEDICATIRICHIESTE_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {

        }
    }
}
