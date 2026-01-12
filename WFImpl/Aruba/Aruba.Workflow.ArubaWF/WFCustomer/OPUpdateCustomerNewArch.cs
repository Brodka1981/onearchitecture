using System;
using System.Configuration;
using Aruba.Business.Entities.Mapping.Customer;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Aruba.Interfaces.Model;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPUpdateCustomerNewArch : OperationBase<DTO.CustomerInternal, ReadModel.CustomerInfo, UpdateCustomerValidator>
    {
        private CUST_ModelInterface customerModelInterface;
        private CUST_ReadModelInterface customerReadInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateCustomerNewArch(DTO.CustomerInternal parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var serviceManager = new ServiceManager();
                customerReadInterface = new CUST_ReadModelInterface(UserContext);
                customerModelInterface = new CUST_ModelInterface(UserContext);
                CustomerInfo customerInfo = customerReadInterface.GetCustomer(UserContext.CompanyCode, ContextUserName, Parameter.CustomerCode);

                if (customerInfo == null)
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_LOGIN_NOT_EXIST.AddPar(ContextUserName));

                Result = customerModelInterface.UpdateCustomerData(Parameter, customerInfo, ContextUserName);

            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_UPDATE_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            if (Result != null)
            {

            }
        }
    }
}
