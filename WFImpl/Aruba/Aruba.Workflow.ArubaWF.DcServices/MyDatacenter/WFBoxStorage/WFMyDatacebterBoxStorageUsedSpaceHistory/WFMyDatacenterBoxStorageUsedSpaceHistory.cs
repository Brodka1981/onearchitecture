using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class WFMyDatacenterBoxStorageUsedSpaceHistory : WorkflowBase<DTO.MyDatacenterBoxStorageUsedSpaceHistoryParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageUsedSpaceHistoryParameter>>
    {
        private TECHNO_SERV_ModelInterface _technoServModelInterface;
        private TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;

        public WFMyDatacenterBoxStorageUsedSpaceHistory(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {

            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPMyDatacenterBoxStorageUsedSpaceHistory(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
