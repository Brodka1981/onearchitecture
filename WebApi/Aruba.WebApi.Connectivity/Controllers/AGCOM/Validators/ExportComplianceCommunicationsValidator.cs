using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.AGCOM.Validators
{
    public class ExportComplianceCommunicationsValidator : ApiControllerValidatorBase<DTO.FiberServiceComplianceExportCommunicationsParameters>
    {
        private static readonly ReadModel.Enums.ServiceNotificationsStatuses[] AllowedStatus = new ReadModel.Enums.ServiceNotificationsStatuses[]
       {
           ReadModel.Enums.ServiceNotificationsStatuses.Sent,
           ReadModel.Enums.ServiceNotificationsStatuses.SentWithErrors
       };
        public ExportComplianceCommunicationsValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceComplianceExportCommunicationsParameters request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_SENDNOTIFICATIONSPROCESSINGERRORVALIDATOR_INVALIDREQUEST);
            }

            if (request.Id <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_IDNOTVALID);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var resultDB = deliveryReadModelInterface.GetFiberServiceComplianceCommunications();
            var currentComplianceCommunication = resultDB.FirstOrDefault(fscc => fscc.FiberServiceComplianceCommunicationId == request.Id);
            if (currentComplianceCommunication == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_COMPLIANCECOMMUNICATION_NOTFOUND.AddPar(request.Id));
            }

            if (!AllowedStatus.Contains(currentComplianceCommunication.FiberServiceComplianceCommunicationStatusId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_STATUS_MISMATCH_WITH_MORE_STATUS.AddPar(AllowedStatus[0].ToString(), AllowedStatus[1].ToString(), currentComplianceCommunication.FiberServiceComplianceCommunicationStatusId.ToString()));
            }
        }
    }
}