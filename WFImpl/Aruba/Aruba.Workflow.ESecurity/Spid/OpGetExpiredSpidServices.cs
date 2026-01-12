using Aruba.Business.DTO;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class OpGetExpiredSpidServices : OperationBase<RevokeSpidServices, List<RevokeSpidResult>, NullWorkflowOperationValidator<RevokeSpidServices>>
    {
        private readonly ISpidBusinessLayer _spidBl;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        public override void Reverse() { }

        public OpGetExpiredSpidServices(ISpidBusinessLayer spidBusinessLayer, RevokeSpidServices parameter) : base(parameter)
        {
            if (spidBusinessLayer == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(nameof(OpGetExpiredSpidServices), "ISpidBusinessLayer"));

            _spidBl = spidBusinessLayer;
        }

        public override void Run()
        {
            if (!Parameter.OrderPaymentDeadlineDays.HasValue)            
                throw new ArgumentNullException("Parameter.OrderPaymentDeadlineDays");            

            if (!Parameter.StartingDateTime.HasValue)            
                throw new ArgumentNullException("Parameter.StartingDateTime");
            
            var t = _spidBl.GetExpiredSpidServicesFromDate(Parameter.StartingDateTime);

            if (t != null)                          
                Result = new List<RevokeSpidResult>(t.ToList());
            
        }
    }
}
