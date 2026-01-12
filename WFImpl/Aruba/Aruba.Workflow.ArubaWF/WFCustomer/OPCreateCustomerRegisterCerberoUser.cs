using System;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.Business.DTO.Enums;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPCreateCustomerRegisterCerberoUser : OperationBase<DTO.CustomerWithUserData, DTO.CustomerWithUserData, NullWorkflowOperationValidator<DTO.CustomerWithUserData>>
    {
        private CUST_ModelInterface customerModelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateCustomerRegisterCerberoUser(DTO.CustomerWithUserData parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                customerModelInterface = new CUST_ModelInterface(UserContext);
                Result = customerModelInterface.RegisterUserInCerbero(Parameter, ClientIP);
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_CREATE_FAILED)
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

        private string GetLastName(DTO.CustomerInternal customer)
        {
            var contactData = customer.ContactData;
            string lastName = contactData.BusinessName;
            if (customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Freelance ||
                customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Individual)
            {
                lastName = contactData.LastName;
            }
            return lastName;
        }
    }
}
