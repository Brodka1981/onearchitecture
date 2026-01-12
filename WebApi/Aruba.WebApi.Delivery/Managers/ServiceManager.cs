using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using Aruba.Workflow.WebApi.Common;
using Aruba.ServiceReferences.CerberoService;
using Aruba.ServiceReferences.LoginService;
using Aruba.ServiceReferences.AnagraficaService;

namespace Aruba.WebApi.Delivery.Managers
{
    public class ServiceManager
    {
        public WSCerberoClient GetCerberoService()
        {   
            var cerberoService = new WSCerberoClient();
            cerberoService.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings[Consts.CERBERO_USER_NAME];
            cerberoService.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings[Consts.CERBERO_USER_PASSWORD];

            return cerberoService;
        }

        public LoginSoapClient GetLoginService()
        {
            return new LoginSoapClient();
        }

        public AnagraficaSoapClient GetAnagraficaService()
        {
            return new AnagraficaSoapClient();
        }


    }
}