using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using NTF = Aruba.WebApi.Client.Notifications;
using CC = Aruba.WebApi.Operator.Controllers.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class WFUpdateCommercialContractFlexible : WorkflowBase<DTO.CommercialContractUpdate, ReadModel.CommercialContract, NullWorkflowOperationValidator<DTO.CommercialContractUpdate>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFUpdateCommercialContractFlexible(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;
            steps.Add(new OPUpdateCommercialContractFlexible(operationPar));
           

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