using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
namespace Aruba.Workflow.Operator
{


    public class WFCommercialContractSAPPreparaExport:WorkflowBase<DTO.CommercialContractSAPPreparaExportRequest,ReadModel.CommercialContractSAPPreparaExportResponse, NullWorkflowOperationValidator<DTO.CommercialContractSAPPreparaExportRequest>>
    {
        //CommercialContractSAPPreparaExportResponse
    public override bool CanReverse { get { return true; } }
    public override bool CanRetry { get { return true; } }
        public WFCommercialContractSAPPreparaExport(MessageBrokerRequest message) : base(message) { }
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            if(Parameter.IsToPrepare.GetValueOrDefault(false)) 
                steps.Add(new OPCommercialContractSAPPrepara(operationPar));
            else if (Parameter.IsToExport.GetValueOrDefault(false) && Parameter.IsCloudServices.GetValueOrDefault(false))
                steps.Add(new OPCommercialContractSAPExportCloud(operationPar));
            else if (Parameter.IsToExport.GetValueOrDefault(false))
                steps.Add(new OPCommercialContractSAPExport(operationPar));
            else
                steps.Add(new OPCommercialContractSAPExport(operationPar));
            //errore nessuna operazione richiesta


            return steps;
        }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
