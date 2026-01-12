using System;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFSales;
using DTO = Aruba.Business.DTO;
using System.Configuration;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class OPDeleteCreditCard : OperationBase<DeleteCreditCardInternal, bool, DeleteCreditCardValidator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPDeleteCreditCard(DeleteCreditCardInternal parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var cust_ReadModelInterface = new CUST_ReadModelInterface(UserContext);  
                var cba_CompanyId = cust_ReadModelInterface.Get_CerberoCompanyId_By_CompanyCode(UserContext.CompanyCode);
                if (cba_CompanyId == null)
                {
                    throw new WorkflowOperationException(MessageCodesCompany.ERR_COMPANY_CERBERO_NOT_EXISTS);
                }

                var cba_ServiceClient = ServiceReferences.ServiceManager.Get_CBA_ServiceClient();
                var deleteDevice_Request = new ServiceReferences.CBA_ServiceReference.DeleteDevice_Request
                {
                    Company_ID = cba_CompanyId.Value,
                    User_IPAddress = this.ClientIP,
                    User_Login = this.ContextUserName,
                    UserType_ID = 0,
                    User_Password = this.Parameter.CerberoToken,
                    Request_Data = new ServiceReferences.CBA_ServiceReference.DeleteDevice_RequestData()
                    {
                        Device_ID = this.Parameter.CreditCardID,
                        Device = ServiceReferences.CBA_ServiceReference.Device.CREDITCARD,
                        Provider = ServiceReferences.CBA_ServiceReference.Provider.SELLA
                    }
                };

                var deleteCard_Response = cba_ServiceClient.DeleteDevice(deleteDevice_Request);
                if (!deleteCard_Response.Result_Data.Success)
                {
                    throw new WorkflowOperationException(MessageCodesPayment.ERR_CBA_DELETECARD_FAILED);
                }

                this.Result = true;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }            
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_DELETECREDITCARD_FAILED)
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
