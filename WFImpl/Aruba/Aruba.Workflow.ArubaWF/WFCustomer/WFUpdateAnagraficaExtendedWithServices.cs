using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;


namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class WFUpdateAnagraficaExtendedWithServices : WorkflowBase<DTO.AnagraficaExtendedWithServices, ReadModel.UpdateAnagraficaExtendedWithServicesResult, NullWorkflowOperationValidator<DTO.AnagraficaExtendedWithServices>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFUpdateAnagraficaExtendedWithServices(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPUpdateAnagraficaExtendedWithServices(Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
