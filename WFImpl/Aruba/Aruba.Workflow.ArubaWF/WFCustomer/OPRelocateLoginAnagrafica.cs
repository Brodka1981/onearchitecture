using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPRelocateLoginAnagrafica : OperationBase<DTO.RelocateLoginAnagraficaInput, int?, NullWorkflowOperationValidator<DTO.RelocateLoginAnagraficaInput>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPRelocateLoginAnagrafica(DTO.RelocateLoginAnagraficaInput input) : base(input) { }

        public override void Run()
        {
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            try
            {
                using (var transation = new TransactionScope())
                {
                    var loginInfo = technoCustReadModelInterface.GetLoginByLoginId(Parameter.IdLogin);

                    technoCustReadModelInterface.UpdateIdAnagraficaLogin(loginInfo.Login, Parameter.NewIdAnagrafica);

                    Result = technoCustReadModelInterface.InsertRelocationLoginAnagrafica(loginInfo.Login, loginInfo.IDAnagrafica.Value, Parameter.NewIdAnagrafica);

                    transation.Complete();
                }
            }
            catch(WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_RELOCATE_ID_ANAGRAFICA_FAILED.AddPar(Parameter.NewIdAnagrafica, Parameter.IdLogin))
                {
                    SystemException = e
                };
            }
           
        }
        public override void Reverse()
        {

        }
    }
}
