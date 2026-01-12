using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Controllers;

namespace Aruba.WebApi.Notifications.Areas.HelpPage
{
    public interface IApiResponseDescription
    {
        string GetResponseDocumentation(HttpActionDescriptor actionDescriptor);
    }
}