using System;
using System.Configuration;
using Aruba.Business.Entities.Mapping.Customer;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPUpdateCustomerPriceList : OperationBase<DTO.CustomerPriceList, bool, UpdateCustomerPriceListValidator>
    {

        private CUST_ModelInterface customerModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateCustomerPriceList(DTO.CustomerPriceList parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                customerModelInterface = new CUST_ModelInterface(UserContext);

                Result = customerModelInterface.UpdateCustomerPriceList(Parameter.CustomerCode, Parameter.PriceListCode, ContextUserName);
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_UPDATEPRICELIST_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            //if (Result != null)
            //{

            //}
            if (!Result)
            {

            }
        }
    }
}
