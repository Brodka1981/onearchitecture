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
    public class OPImportCustomerRegisterUser : OperationBase<DTO.ImportedCustomerInternal, DTO.CustomerWithUserData, ImportCustomerValidator>
    {
        private CUST_ModelInterface customerModelInterface;
        private CUST_ReadModelInterface customerReadInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPImportCustomerRegisterUser(DTO.ImportedCustomerInternal parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                customerModelInterface = new CUST_ModelInterface(UserContext);
                customerReadInterface = new CUST_ReadModelInterface(UserContext);

                // Process customer data before user creation
                CustomerCommonOperations.ClearCustomerUnusedFields(Parameter);
                CustomerCommonOperations.UpdateLocationCodesAndNames(customerReadInterface, Parameter);

                if (Parameter.LegaleRepresentative != null &&
                    (
                        Parameter.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business ||
                        Parameter.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Other
                    ))
                {
                    var legalRepresentativeTempCustomer = new DTO.ImportedCustomerInternal()
                    {
                        //CustomerTypeID = 1,
                        ContactData = Parameter.LegaleRepresentative
                    };
                    CustomerCommonOperations.UpdateLocationCodesAndNames(customerReadInterface, legalRepresentativeTempCustomer);
                }

                Result = customerModelInterface.RegisterUser(Parameter, ContextUserName);

                if (Result == null)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_CUSTOMER_CREATE_FAILED)
                    {
                        SystemException = new Exception("OPImportCustomerRegisterUser failed")
                    };
                }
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
                if (customerModelInterface == null)
                    customerModelInterface = new CUST_ModelInterface(UserContext);
                //customerModelInterface.DisableUser(Result.UserId);
                //customerModelInterface.DeleteUser(Result.UserId);
                customerModelInterface.SetUserAsImportingStatus(Result.UserId);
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
