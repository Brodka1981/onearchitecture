using Aruba.Config.Entities;
using Aruba.Config.Validation;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Aruba.Workflow.WebApi.Common.Controllers.Base
{
    public abstract class ApiControllerValidatorBase
    {   
        private static object _lockObject = new object();
        private static ValidationRulesManager _validationRulesManager;
        public static ValidationRulesManager ValidationRulesManager {
            get
            {
                if (_validationRulesManager == null)
                    LoadValidationRules();
                return _validationRulesManager;
            }
        }

        public ApiControllerBase Controller;

        public ApiControllerValidatorBase(ApiControllerBase controller)
        {
            Controller = controller;
        }

        public static ValidationResultSummary ValidateParameter(ApiControllerBase apiController, object body)
        {
            return Validator.Validate(body, ValidationRulesManager.Rules, apiController.UserContext.CompanyID);
        }

        public virtual void Validate(ApiRequest apiRequest)
        {
        }

        public static void LoadValidationRules(bool force = false)
        {
            if (force)
                _validationRulesManager = null;

            if (_validationRulesManager == null)
            {
                lock (_lockObject)
                {
                    if (_validationRulesManager == null)
                    {
                        var connectionString = ConfigurationManager.ConnectionStrings["ArubaConfig"].ToStringEx();
                        var validationRulesManager = new ValidationRulesManager(connectionString);
                        validationRulesManager.Load();
                        _validationRulesManager = validationRulesManager;
                    }
                }
            }
        }
    }

    public abstract class ApiControllerValidatorBase<Tin> : ApiControllerValidatorBase
    {
        public ApiControllerValidatorBase(ApiControllerBase controller)
            : base(controller)
        { }

        public void Validate(ApiRequest<Tin> apiRequest)
        {
            base.Validate(apiRequest);
            Validate(apiRequest.Body);
        }

        public abstract void Validate(Tin body);
    }
}