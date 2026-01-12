using System;
using System.Linq;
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
using System.ServiceModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPCreateCbaAccount : OperationBase<DTO.CustomerWithUserData, DTO.CustomerWithUserData, NullWorkflowOperationValidator<DTO.CustomerWithUserData>>
    {
        private CUST_ModelInterface customerModelInterface;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateCbaAccount(DTO.CustomerWithUserData parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                customerModelInterface = new CUST_ModelInterface(UserContext);

                var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);
                var cerbero_CompanyId = cust_ReadModelInterface.Get_CerberoCompanyId_By_CompanyCode(Parameter.CompanyCode);
                if (cerbero_CompanyId == null)
                {
                    throw new WorkflowOperationException(MessageCodesCompany.ERR_COMPANY_CERBERO_NOT_EXISTS);
                }

                var preferences = cust_ReadModelInterface.GetCustomerPreferences(Parameter.CustomerCode);
                var currencyCode_Preferences = preferences.Where(p => p.Key == "Currency").Select(p => p.Value).SingleOrDefault();

                var cba_Currency = ServiceReferences.ServiceManager.Get_CBA_Currency_From_CurrencyCode(currencyCode_Preferences);
                var cba_Holder = (Parameter.ContactData.BusinessName ?? Parameter.ContactData.LastName + " " + Parameter.ContactData.FirstName);

                var createAccount_Request = new ServiceReferences.CBA_ServiceReference.CreateAccount_Request
                {
                    Company_ID = cerbero_CompanyId.Value,
                    UserType_ID = 0,
                    User_Login = Parameter.UserName,
                    User_IPAddress = ClientIP,
                    User_Password = Parameter.CerberoToken,
                    Request_Data = new ServiceReferences.CBA_ServiceReference.CreateAccount_RequestData
                    {
                        Currency = cba_Currency,
                        Holder = cba_Holder,
                    },
                    Correlation_ID = new Guid(this.ParentWorkflow.Message.RequestID),
                };


                var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBA_ServiceClient();

                try
                {
                    cba_ServiceClient.CreateAccount(createAccount_Request);
                }
                catch (CommunicationException)
                {
                    // will created when needed

                    // TODO: logInfo
                }

                Result = Parameter;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_CBA_CREATEACCOUNT_FAILED)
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

        //private string GetLastName(DTO.CustomerInternal customer)
        //{
        //    var contactData = customer.ContactData;
        //    string lastName = contactData.BusinessName;
        //    if (customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Freelance ||
        //        customer.ContactData.SubjectLegalTypeID == (int)SubjectLegalType.Individual)
        //    {
        //        lastName = contactData.LastName;
        //    }
        //    return lastName;
        //}
    }
}
