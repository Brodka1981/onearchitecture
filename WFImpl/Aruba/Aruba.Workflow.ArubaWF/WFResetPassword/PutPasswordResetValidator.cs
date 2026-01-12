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
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFResetPassword
{

    public class PutPasswordResetValidator : WorkflowOperationValidatorBase<DTO.PasswordResetDetailsSecure>
    {
        private const string PASSWORD_RESET_REQUEST_VALIDITY_KEY = "PasswordResetRequestValidityInHours";              

        public override void Validate(DTO.PasswordResetDetailsSecure body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_PASSWORD_RESET_DETAILS_REQUIRED);
            if (String.IsNullOrWhiteSpace(body.RequestToken))
                throw new WorkflowOperationException(MessageCodesAuthentication.VLD_AUTHENTICATION_TOKEN_NOT_PROVIDED);

            var companyID = UserContext.CompanyID;
            var authReadModelInterface = new AUTH_ReadModelInterface(UserContext);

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