using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFAuth
{
    public class OPPasswordResetRequest : OperationBase<PasswordResetDetails, bool, PasswordResetRequestValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPasswordResetRequest(PasswordResetDetails parameter) : base(parameter) { }

        public override void Run()
        {
            
        }

        public override void Reverse()
        {
            if (Result != false)
            {

            }
        }
    }
}
