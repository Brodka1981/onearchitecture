using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;


namespace Aruba.Workflow.ESecurity.WFOrder
{
    public class WFUpdateDocFlyCustomerData : WorkflowBase<DTO.ESecurity.DocFlyAllineaAnagraficaRequest, DTO.ESecurity.DocFlyAllineaAnagraficaResponse, NullWorkflowOperationValidator<DTO.ESecurity.DocFlyAllineaAnagraficaRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFUpdateDocFlyCustomerData(MessageBrokerRequest message): base(message)
        { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            var operationPar = Parameter;
            steps.Add(new OPUpdateDocFlyCustomerData(operationPar));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }
    }
}