using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Notifications.File.Operations;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.File
{
    public class WFCleanTempAttachments
        : WorkflowBase<DTO.WFCleanTempAttachmentsInternal,
                       RM.WFCleanTempAttachmentsResult,
                       NullWorkflowOperationValidator<DTO.WFCleanTempAttachmentsInternal>>
    {
        public WFCleanTempAttachments(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCleanTempAttachments(Parameter));
            steps.Add(new OPVerifyAndCleanLocalTempAttachments(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }

        public override RM.WFCleanTempAttachmentsResult GetResult()
        {
            var op1 = GetStepOperation<OPCleanTempAttachments>();
            var op2 = GetStepOperation<OPVerifyAndCleanLocalTempAttachments>();
            var result = new RM.WFCleanTempAttachmentsResult();
            result.DeletedFiles = op1.Result.DeletedFiles.Concat(op2.Result.DeletedFiles).ToList();
            result.SkippedFiles = op1.Result.SkippedFiles.Concat(op2.Result.SkippedFiles).ToDictionary(x => x.Key, x => x.Value);
            return result;
        }
    }
}
