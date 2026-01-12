using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.WFMonitor
{
    public class OPPing : OperationBase<string, bool, NullWorkflowOperationValidator<string>>
    {

        public override bool CanReverse
        {
            get { return false; }
        }

        public override bool CanRetry
        {
            get { return false; }
        }

        public OPPing(string parameter) : base(parameter) { }

        public override void Run()
        {
            Result = true;
        }

        public override void Reverse()
        {
            
        }
    }
}
