using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Client;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Configuration;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.System
{
    public class SystemController : ApiController
    {
        public bool ReloadCatalogCache(string authKey, bool force)
        {
            if (authKey != ConfigurationManager.AppSettings["SystemCtrlAuthKey"])
                return false;

            COMM_ReadModelInterface.RefreshCatalogCache();
            return true;
        }

        public bool ReloadConfigCache(string authKey, bool force)
        {
            if (authKey != ConfigurationManager.AppSettings["SystemCtrlAuthKey"])
                return false;

            Producer.ReloadConfigCache(force);
            return true;
        }

        public bool ReloadValidationCache(string authKey)
        {
            if (authKey != ConfigurationManager.AppSettings["SystemCtrlAuthKey"])
                return false;

            ApiControllerValidatorBase.ValidationRulesManager.Load();
            return true;
        }
    }
}
