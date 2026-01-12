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
    public class SendNotificationsProcessingErrorValidator : ApiControllerValidatorBase<DTO.FiberServiceComplianceSendNotificationsErrorRequest>
    {
        public SendNotificationsProcessingErrorValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.FiberServiceComplianceSendNotificationsErrorRequest request)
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


            var currentComplianceCommunication = resultDB.FirstOrDefault(X => X.FiberServiceComplianceCommunicationId == request.Id);

            if (currentComplianceCommunication == null) 
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_COMPLIANCECOMMUNICATION_NOTFOUND.AddPar(request.Id));
            }

            if (currentComplianceCommunication.FiberServiceComplianceCommunicationStatusId != ReadModel.Enums.ServiceNotificationsStatuses.ProcessedWithErrors)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_STATUS_MISMATCH.AddPar(ReadModel.Enums.ServiceNotificationsStatuses.ProcessedWithErrors.ToString(),currentComplianceCommunication.FiberServiceComplianceCommunicationStatusId.ToString()));
            }

            if (currentComplianceCommunication.Year != DateTime.Now.Year) 
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_AGCOM_COMPLIANCECOMMUNICATION_INVALIDYEAR.AddPar(DateTime.Now.Year.ToString(),currentComplianceCommunication.Year));
            }            
        }
    }
}