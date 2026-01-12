using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFRevokeFiberXboxGamePassVoucher : WorkflowBase<DTO.RevokeFiberXboxGamePassVoucherRequest, ReadModel.RevokeFiberXboxGamePassVoucherResult, NullWorkflowOperationValidator<DTO.RevokeFiberXboxGamePassVoucherRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFRevokeFiberXboxGamePassVoucher(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.RevokeFiberXboxGamePassVoucherRequest operationParameter = Parameter;

            steps.Add(new OPPrepareFiberXboxGamePassVoucherRevocation(operationParameter));

            steps.Add(new OPProvisionFiberXboxGamePassVoucher(new DTO.ProvisionFiberXboxGamePassVoucherRequest {
                VoucherId = Parameter.VoucherId,
                IsAborted = true
            }));

            steps.Add(new OPFinalizeFiberXboxGamePassVoucherRevocation(new DTO.FinalizeFiberXboxGamePassVoucherRevocationRequest()));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            if (operation is OPProvisionFiberXboxGamePassVoucher)
            {
                ReadModel.PrepareFiberXboxGamePassVoucherRevocationResult output = GetStepOperation<OPPrepareFiberXboxGamePassVoucherRevocation>().Result;
                DTO.ProvisionFiberXboxGamePassVoucherRequest input = ((OPProvisionFiberXboxGamePassVoucher)operation).Parameter;

                input.ProcessingJobId = output.ProcessingJobId;
                input.Mode = (DTO.ProvisionFiberXboxGamePassVoucherRequest.ProvisioningMode)output.ProvisioningMode;
            }
            else if (operation is OPFinalizeFiberXboxGamePassVoucherRevocation)
            {
                ReadModel.PrepareFiberXboxGamePassVoucherRevocationResult output = GetStepOperation<OPPrepareFiberXboxGamePassVoucherRevocation>().Result;
                DTO.FinalizeFiberXboxGamePassVoucherRevocationRequest input = ((OPFinalizeFiberXboxGamePassVoucherRevocation)operation).Parameter;

                input.VoucherOrderId = output.VoucherOrderId;
                input.FiberServiceId = output.FiberServiceId;
            }
        }

        public override ReadModel.RevokeFiberXboxGamePassVoucherResult GetResult()
        {
            ReadModel.RevokeFiberXboxGamePassVoucherResult finalizationResult = GetStepOperation<OPFinalizeFiberXboxGamePassVoucherRevocation>()?.Result;

            return finalizationResult ?? new ReadModel.RevokeFiberXboxGamePassVoucherResult { IsRevoked = CurrentStepNumber > 2 };
        }
    }
}