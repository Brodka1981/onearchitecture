using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Sms
{
    public class OpSetSmsOrderToProvision : OperationBase<SetSmsOrderToProvisionResult, SetSmsOrderToProvisionResult, NullWorkflowOperationValidator<SetSmsOrderToProvisionResult>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;


        public OpSetSmsOrderToProvision(SetSmsOrderToProvisionResult parameter) : base(parameter)
        {
            this._technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            var technoModelInterface = new TECHNO_SERV_ModelInterface(UserContext);

            this.Result = new SetSmsOrderToProvisionResult();

            foreach (var item in Parameter.Orders)
            {
                if (item.IDArticolo.HasValue)
                {
                    var IDArticolo = Decimal.ToInt32(item.IDArticolo.Value);
                    switch (IDArticolo)
                    {
                        case 607:
                            technoModelInterface.SetTrendooProfileValid(item.UsernameMobyt, ContextUserName, "Customer");
                            technoModelInterface.SMSMobyt_RichiediEvasioneOrdine_Intranet(item.IDOrdine, item.IDItems, "WFSetSmsFirstOrdersToBeProvisioned", this.ClientIP);

                            break;
                        default:
                            break;
                    }


                }

            }


            this.Result.Orders = this.Parameter.Orders;
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
