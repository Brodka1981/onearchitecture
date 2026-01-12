using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using NTF = Aruba.WebApi.Client.Notifications;
using CC = Aruba.WebApi.Operator.Controllers.CommercialContract;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Operator
{
    public class WFCommercialContractSAPPreparaUpdate : WorkflowBase<DTO.CommercialContractSAPPreparaUpdate, ReadModel.CommercialContract, NullWorkflowOperationValidator<DTO.CommercialContractSAPPreparaUpdate>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFCommercialContractSAPPreparaUpdate(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;
            steps.Add(new OPCommercialContractSAPPreparaUpdate(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
