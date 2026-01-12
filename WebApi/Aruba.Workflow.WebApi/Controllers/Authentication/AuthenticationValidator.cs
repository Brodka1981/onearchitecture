using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Authentication
{
    public class PostPasswordResetRequestOldArchValidator : ApiControllerValidatorBase<DTO.PasswordResetDetailsOldArch>
    {
        public PostPasswordResetRequestOldArchValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.PasswordResetDetailsOldArch body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_PASSWORD_RESET_DETAILS_REQUIRED);
            if (body.CustomerID <= 0)
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_CUSTOMERID_GT_ZERO);
        }
    }

    public class PostPasswordResetRequestValidator : ApiControllerValidatorBase<DTO.PasswordResetRequestDetails>
    {
        public PostPasswordResetRequestValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.PasswordResetRequestDetails body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_PASSWORD_RESET_DETAILS_REQUIRED);
            if (String.IsNullOrWhiteSpace(body.UserName))
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_USERNAME_NOT_PROVIDED);

            var companyID = Controller.UserContext.CompanyID;
            var authReadModelInterface = new AUTH_ReadModelInterface(Controller.UserContext);
            if (authReadModelInterface.GetUserByUsername(body.UserName, companyID) == null)
            {
                throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_RESET_PASSWORD_FAILED);
            }
        }
    }

    public class PostPasswordChangeRequestValidator : ApiControllerValidatorBase<DTO.ChangePasswordDetails>
    {
        private int _customerID;

        public PostPasswordChangeRequestValidator(ApiControllerBase controller,int customerID)
            : base(controller)
        { 
         _customerID = customerID;
        }

        public override void Validate(DTO.ChangePasswordDetails body)
        {
            try
            {
                var apiRequest = Controller.Helper.GetApiRequest();

                if (body == null)
                    throw new WorkflowOperationException(
                        MessageCodesAuthentication.VLD_AUTHENTICATION_PASSWORD_CHANGE_DETAILS_REQUIRED);

                if (string.IsNullOrEmpty(body.CustomerCode))
                    throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_CUSTOMERID_GT_ZERO);

                if (body.OldPassword == body.NewPassword)
                    throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_CHANGE_PASSWORD_SHOULD_DIFFER);

                string affectedLogin = apiRequest.ContextUsername;

                var serviceManager = new ServiceManager();
                var cerberoService = serviceManager.GetCerberoService();

                var checkLoginResponse = cerberoService.CheckLogin(new CheckLoginRequest
                {
                    UserName = affectedLogin,
                    Password = body.OldPassword,
                    IPRequest = apiRequest.ClientIP
                }, Controller.UserContext.CompanyID);

                if (checkLoginResponse.ResponseResult.Success)
                {
                    var anagraficaService = serviceManager.GetAnagraficaService();
                    var anagraficaResponse = anagraficaService.GetAnagraficaByLogin(affectedLogin);

                    if (anagraficaResponse == null || anagraficaResponse.Value == null || anagraficaResponse.Value.IDAnagrafica != _customerID)
                        throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_IDANAGRAFICA_AND_CUSTOMERID_MISMATCH);
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesAuthentication.ERR_AUTHENTICATION_LOGIN_KO);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM)
                {
                    SystemException = e
                };
            }
        }
    }

    public class PutPasswordResetValidator : ApiControllerValidatorBase<DTO.PasswordResetDetails>
    {
        private const string PASSWORD_RESET_REQUEST_VALIDITY_KEY = "PasswordResetRequestValidityInHours";

        public PutPasswordResetValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.PasswordResetDetails body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_PASSWORD_RESET_DETAILS_REQUIRED);
            if (String.IsNullOrWhiteSpace(body.RequestToken))
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_TOKEN_NOT_PROVIDED);

            var companyID = Controller.UserContext.CompanyID;
            var authReadModelInterface = new AUTH_ReadModelInterface(Controller.UserContext);

            int intHours = 0;
            var strHours = ConfigurationManager.AppSettings[PASSWORD_RESET_REQUEST_VALIDITY_KEY];
            if (String.IsNullOrWhiteSpace(strHours))
            {
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_PASSWORD_RESET_REQUEST_NOT_VALID)
                {
                    SystemException = new InvalidOperationException("Error encountered while trying to retrieve password reset request validity value.")
                };
            }
            try
            {
                intHours = Convert.ToInt32(strHours);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_PASSWORD_RESET_REQUEST_NOT_VALID)
                {
                    SystemException = e
                };
            }
            
            if (!authReadModelInterface.ValidatePasswordResetToken(body.RequestToken, intHours))
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_PASSWORD_RESET_REQUEST_NOT_VALID);
        }
    }
}