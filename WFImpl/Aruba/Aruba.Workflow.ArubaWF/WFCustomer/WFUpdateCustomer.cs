using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFUpdateCustomer : WFCustomerBase<UpdateCustomerValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFUpdateCustomer(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPUpdateCustomer(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        public override void ExecuteNextWorkflowAsync()
        {
            base.InsertContractSignatures();
            base.SendMailGDPR();
        }

        public override int GetCustomerIdLoginTechnorail()
        {
            return UserContext.IDLoginTechnorail.Value;
        }

        public override int GetCustomerIdAnagraficaTechnorail()
        {
            return UserContext.IDAnagraficaTechnorail.Value;
        }
    }
}
