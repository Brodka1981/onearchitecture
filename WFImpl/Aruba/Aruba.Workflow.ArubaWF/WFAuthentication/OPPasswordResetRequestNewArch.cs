using System;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFAuthentication
{
    public class OPPasswordResetRequestNewArch : OperationBase<DTO.PasswordResetRequestDetails, ReadModel.CustomerInfo, NullWorkflowOperationValidator<DTO.PasswordResetRequestDetails>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPasswordResetRequestNewArch(DTO.PasswordResetRequestDetails parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                //if (Parameter.UserName.ToLowerInvariant() != ContextUserName.ToLowerInvariant())
                //{
                //    throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_USERNAME_NOT_MATCH);
                //}

                var authReadModelInterface = new AUTH_ReadModelInterface(UserContext);
                var user = authReadModelInterface.GetUserByUsername(Parameter.UserName, UserContext.CompanyID);
                string companyCode = new CUST_ReadModelInterface(UserContext).GetCompanyCodeById(user.CompanyId);
                if (user == null)
                {
                    throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_RESET_PASSWORD_FAILED);
                }
                var customerReadModelInterface = new CUST_ReadModelInterface(UserContext);
                string customerCode = customerReadModelInterface.GetCustomerCodeByLogin(companyCode, Parameter.UserName);
                if (string.IsNullOrEmpty(customerCode))
                {
                    throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_RESET_PASSWORD_FAILED);
                }
                var customer = customerReadModelInterface.GetCustomer(companyCode, null, customerCode);
                if (customer == null)
                {
                    throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_RESET_PASSWORD_FAILED);
                }
                var authModelInterface = new AUTH_ModelInterface(UserContext);
                //var requestToken = authModelInterface.GeneratePasswordResetRequest(user.UserId, ContextUserName);
                var requestToken = authModelInterface.GeneratePasswordResetRequest(user.UserId, Parameter.UserName);
                
                SetObjectState(requestToken);

                Result = customer;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_RESET_PASSWORD_FAILED)
                {
                    SystemException = ex
                };
            }
        }

        public override void Reverse()
        {
            if (Result != null)
            {
                try
                {
                    var modelInterface = new AUTH_ModelInterface(UserContext);
                    var requestToken = GetObjectState<string>();

                    if (!String.IsNullOrWhiteSpace(requestToken))
                    {
                        throw new InvalidOperationException("RequestToken is empty. Cannot reverse operation.");
                    }

                    modelInterface.DeletePasswordResetToken(requestToken);
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_CHANGE_PASSWORD_FAILED)
                    {
                        SystemException = ex
                    };
                }
            }
        }
    }
}