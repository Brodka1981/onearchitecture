using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPUpdateCustomerDefaultLanguage : OperationBase<DTO.CustomerDefaultLanguage, bool, UpdateCustomerDefaultLanguageValidator>
    {

        private CUST_ModelInterface customerModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateCustomerDefaultLanguage(DTO.CustomerDefaultLanguage parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                customerModelInterface = new CUST_ModelInterface(UserContext);

                Result = customerModelInterface.UpdateCustomerDefaultLanguage(Parameter);
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_UPDATEDEFAULTLANGUAGE_FAILED)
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
