using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO.ESecurity.DocFly;

namespace Aruba.Workflow.ESecurity.DocFly
{
    public class WFDisableSubConservationServicesDocFlyImport : WorkflowBase<DTO.DisableSubConservationServicesDocFlyImportRequest, DTO.DisableSubConservationServicesDocFlyImportResponse, NullWorkflowOperationValidator<DTO.DisableSubConservationServicesDocFlyImportRequest>>
    {
        DELIVERY_ModelInterface _deliveryModelInterface;
        public override bool CanRetry
        {
            get
            {
                return false;
            }
        }

        public override bool CanReverse
        {
            get
            {
                return false;
            }
        }

        public WFDisableSubConservationServicesDocFlyImport(MessageBrokerRequest message): base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            _deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPDisableSubConservationServicesDocFlyImport(Parameter, _deliveryModelInterface));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }



        public override DTO.DisableSubConservationServicesDocFlyImportResponse GetResult()
        {
            var disableSubConservationServicesDocFlyImport = GetStepOperation<OPDisableSubConservationServicesDocFlyImport>();

            return disableSubConservationServicesDocFlyImport.Result;
        }
    }
}
