using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPUpdatePreferences : OperationBase<DTO.CustomerPreferences, bool, UpdatePreferencesValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdatePreferences(DTO.CustomerPreferences parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var customerModel = new CUST_ModelInterface(UserContext);

                customerModel.InsertOrUpdateCustomerPreferences(Parameter);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_PREFERENCES_UPDATE_FAILED)
                {
                    SystemException = ex
                };
            }
        }

        public override void Reverse()
        {
        }
    }
}
