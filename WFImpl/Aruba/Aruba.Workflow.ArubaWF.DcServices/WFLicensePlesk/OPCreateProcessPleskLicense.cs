using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class OPCreateProcessPleskLicense : OperationBase<DTO.RequestCreateProcessPleskLicense, ReadModel.ResponseCreateProcessPleskLicense, NullWorkflowOperationValidator<DTO.RequestCreateProcessPleskLicense>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateProcessPleskLicense(DTO.RequestCreateProcessPleskLicense parameter) : base(parameter) { }

        public override void Reverse()
        {
            //throw new NotImplementedException();
        }

        public override void Run()
        {
            
            var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);

            DTO.CreaProcessoPlesk creaProcessoPlesk = new DTO.CreaProcessoPlesk();

            switch (Parameter.PleskMethods)
            {
                case PleskMethods.CreateKey:
                    creaProcessoPlesk = new DTO.CreaProcessoPlesk()
                    {
                        IdMetodoPlesk = (int)Parameter.PleskMethods,
                        ServizioChiamante = Parameter.RequestCreateKey.NameTabService,
                        ProcessBrokerRequest = JsonSerializer.ObjectToString<DTO.RequestCreateKey>(Parameter.RequestCreateKey)

                    };
                    break;
                case PleskMethods.TerminateKey:
                    creaProcessoPlesk = new DTO.CreaProcessoPlesk()
                    {
                        IdMetodoPlesk = (int)Parameter.PleskMethods,
                        ServizioChiamante = Parameter.RequestTerminateKey.NameTabService,
                        ProcessBrokerRequest = JsonSerializer.ObjectToString<DTO.RequestTerminateKey>(Parameter.RequestTerminateKey)
                        
                    };
                    break;
                default:
                    break;
            }
            

            var id = technoPleskModelInterface.AddProcessPlesk(creaProcessoPlesk);

            Result = new ReadModel.ResponseCreateProcessPleskLicense()
            {
                IdCreateProcessPleskLicense = id
            };

        }
    }
}
