using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.ReadModel;
using System.Configuration;

namespace Aruba.Workflow.Operator
{
    public class WFAutoSetCustomerServicesContractsOFACTS : WorkflowBase<DTO.AutoSetCustomerServicesContractsOFACTSRequest, ReadModel.AutoSetCustomerServicesContractsOFACTSResponse, NullWorkflowOperationValidator<DTO.AutoSetCustomerServicesContractsOFACTSRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFAutoSetCustomerServicesContractsOFACTS(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPAutoSetCustomerServicesContractsOFACTS(operationPar));
            
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }

        

        public override void ExecuteNextWorkflowAsync()
        {
            
        }

    }
}
