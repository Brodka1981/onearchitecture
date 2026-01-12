using Aruba.Business.ReadModel;
using System;

namespace Aruba.Workflow.Connectivity.Metrics.Operations
{
    public class MetricOperation
    {
        public FiberServiceOperation Operation { get; }
        public Lazy<FiberServiceOperationPayloads> Payloads { get; }

        public MetricOperation(FiberServiceOperation operation, Func<FiberServiceOperationPayloads> payloadsGetter)
        {
            Operation = operation;
            Payloads = new Lazy<FiberServiceOperationPayloads>(payloadsGetter);
        }
    }
}
