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

namespace Aruba.Workflow.Connectivity
{
    public class WFSendMailForConnectivityProvideMigrationCode : WorkflowBase<DTO.SendMailForConnectivityProvideMigrationCodeRequest, bool, NullWorkflowOperationValidator<DTO.SendMailForConnectivityProvideMigrationCodeRequest>>
    {

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFSendMailForConnectivityProvideMigrationCode(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPSendMailForConnectivityProvideMigrationCode(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
