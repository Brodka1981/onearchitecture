using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFNotification;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class WFDcServiceCloudBackupCheckAvailableSpace : WorkflowBase<DTO.DcServiceCloudBackupCheckAvailableSpaceParameter, ReadModel.DcServiceCloudBackupCheckAvailableSpaceResult, NullWorkflowOperationValidator<DTO.DcServiceCloudBackupCheckAvailableSpaceParameter>>
    {

        public override bool CanReverse
        {
            get { return true; }
        }

        public override bool CanRetry
        {
            get { return true; }
        }

        public WFDcServiceCloudBackupCheckAvailableSpace(MessageBrokerRequest message) : base(message) { }

        public override System.Collections.ObjectModel.ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPDcServiceCloudBackupCheckAvailableSpace(operationPar));                 
            return steps;
        }
        
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}
