using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using RS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Sms
{
    public class OPGetSubaccount : OperationBase<DTO.SmsMobytUpdateTrendooSubentro, Subaccount, NullWorkflowOperationValidator<DTO.SmsMobytUpdateTrendooSubentro>>
    {
        private readonly INVOICE_ReadModelInterface _invoiceReadModelInterface;

        public OPGetSubaccount(DTO.SmsMobytUpdateTrendooSubentro parameter) : base(parameter)
        {
            _invoiceReadModelInterface = new INVOICE_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            Subaccount subaccount = technoReadModelInterface.GetSubaccountData(Parameter.IdSmsMobyt);
            if (subaccount.IsPasswordEncrypted)
            {
                subaccount.Password = subaccount.Password.Decrypt();
            }

            Result = subaccount;
        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
