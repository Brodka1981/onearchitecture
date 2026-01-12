using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class OPDeactivateCloudService : OperationBase<DTO.DeactivateCloudServiceRequest, ReadModel.DeactivateCloudServiceDetails, DeactivateCloudServiceValidator>
    {
        private TECHNO_CLOUD_ModelInterface technoCloudModelInterface;
        private TECHNO_CLOUD_ReadModelInterface technoCloudReadModelInterface;

        public OPDeactivateCloudService(DTO.DeactivateCloudServiceRequest parameter) : base(parameter)
        {
        }

        public override bool CanReverse => false;
        public override bool CanRetry => false;
        public override void Run()
        {
            try
            {
                technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
                technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                var cloudComputingService = technoCloudReadModelInterface.GetCloudComputingByServiceID(Parameter.CloudComputingID);
                var cloudComputingID = cloudComputingService.IDCloudComputing;
                var companyID = cloudComputingService.CompanyID ?? 1;
                var textNote = Parameter.Note.Text;
                var operatorNote = Parameter.Note.Operator;

                if(cloudComputingService.UserID.HasValue)
                    technoCloudModelInterface.DeleteCloudUser(cloudComputingService.UserID.Value, companyID);

                ReadModel.DeactivateCloudServiceDetails result = technoCloudModelInterface.DeactivateCloudService(cloudComputingID, textNote, operatorNote);

                Result = result;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_DEACTIVATE_SERVICE_GENERIC, e.ToString());
            }
        }

        public override void Reverse()
        { }
    }
}
