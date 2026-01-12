using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFPostReconciliation : WorkflowBase<DTO.PaymentReconciliation, DTO.PaymentReconciliation_Result, NullWorkflowOperationValidator<DTO.PaymentReconciliation>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFPostReconciliation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPPostReconciliation(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            //switch (CurrentStepNumber)
            //{
            //    case 1:
            //        break;
            //    case 2:
            //        var currOp = operation as OPCreateDummy2;
            //        var prevOp = previousOperation as OPCreateDummy;

            //        currOp.Parameter.DummyID = prevOp.Result.DummyID;

            //        break;
            //}
        }

        // ExecuteNextWorkflowAsync is called at the end of Workflow if is success
        //  if you have to call another workflow in async at the end you can override ExecuteNextWorkflowAsync
        //  tipical example is sendmail after save order
        //public override void ExecuteNextWorkflowAsync()
        //{
        //    // Eventually get results from executed operations for construct new parameter
        //    var step1 = Steps[0] as OPCreateDummy;
        //    var step2 = Steps[1] as OPCreateDummy2;

        //    var x = step1.Result;
        //    var y = step2.Result;

        //    // prepare parameter and call ExecuteNextWorkflowAsync
        //    var parameter = new DTO.Dummy() { DummyID = 1, Name = "test next mail async", PrefixCode = "xyz" };
        //    base.ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFDummy.WFCreateDummyMail", parameter);
        //}

    }

}
