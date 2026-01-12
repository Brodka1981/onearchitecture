using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    public class OPCloudDcsDeletePleskLicense : OperationBase<DTO.RequestTerminateKey, ReadModel.ResponseCreateProcessPleskLicense, NullWorkflowOperationValidator<DTO.RequestTerminateKey>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCloudDcsDeletePleskLicense(DTO.RequestTerminateKey parameter) : base(parameter)
        {
        }

        public override void Reverse()
        {
        }

        public override void Run()
        {
            DoParameterValidation();

            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoPleskReadModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);
            var technoPleskModelInterface = new TECHNO_PLESK_ModelInterface(UserContext);


            ReadModel.PleskLicenseDetails licenseInfo = technoPleskReadModelInterface.GetInfoPleskLicense(Parameter.LicenseCode, 0);

            if (licenseInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_DELETEPLESKLICENSE_LICENSE_NOT_FOUND);
            }

            if (!licenseInfo.ServiceID.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_DELETEPLESKLICENSE_SERVICEID_IN_LICENSE_NOT_FOUND);
            }

            if (Parameter.IsCustomerRequest)
            {

                if (Parameter.ServiceID.Value != licenseInfo.ServiceID
                    || !UserContext.IDAnagraficaTechnorail.HasValue
                    || !technoServReadModelInterface.IsOwnerOfDedicatedServer(Parameter.ServiceID.Value, UserContext.IDAnagraficaTechnorail.Value))
                {
                    throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_DELETEPLESKLICENSE_NOT_OWNER);
                }

                var serverDetails = technoServReadModelInterface.GetDedicatedServerDetails(Parameter.ServiceID.Value);
                if (serverDetails == null || serverDetails.HasUnpaidOrder || serverDetails.HasProcessingSddPaymentOrder || serverDetails.HasUnEvadedItems || !serverDetails.IsPleskLicenseActive)
                {
                    throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_DELETEPLESKLICENSE_CANNOT_DELETE);
                }

                Parameter.NameTabService = licenseInfo.NomeTabServizio;
                Parameter.OperatorTermination = UserContext.UserName;
            }

            // se viene dalla intranet il ServiceID è già corretto  
            if (Parameter.IsCustomerRequest || (Parameter.NameTabService != null && !Parameter.NameTabService.ToLower().Equals("serverdedicati")))
            {
                Parameter.ServiceID = licenseInfo.ServiceID.Value;
            }

            DTO.CreaProcessoPlesk creaProcessoPlesk = new DTO.CreaProcessoPlesk()
            {
                IdMetodoPlesk = (int)ReadModel.Enums.PleskMethods.TerminateKey,
                ServizioChiamante = Parameter.NameTabService,
                ProcessBrokerRequest = JsonSerializer.ObjectToString(Parameter),
            };

            int id = technoPleskModelInterface.AddProcessPlesk(creaProcessoPlesk);

            Result = new ReadModel.ResponseCreateProcessPleskLicense()
            {
                IdCreateProcessPleskLicense = id
            };
        }

        private void DoParameterValidation()
        {
            if (Parameter == null)
            {
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_DELETEPLESKLICENSE_DATA_REQUIRED);
            }

            if (Parameter.IsCustomerRequest && !Parameter.ServiceID.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_DELETEPLESKLICENSE_SERVICEID_REQUIRED);
            }

            if (string.IsNullOrWhiteSpace(Parameter.LicenseCode))
            {
                throw new WorkflowOperationException(MessageCodesCloudDcs.ERR_CLOUDDCS_DELETEPLESKLICENSE_LICENSECODE_REQUIRED);
            }

        }
    }
}
