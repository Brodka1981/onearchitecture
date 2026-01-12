using System.Web.Mvc;

namespace Aruba.WebApi.ESecurity.Areas.OneWadl
{
    public class OneWadlAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "OneWadl";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "OneWadl_default",
                "OneWadl/{action}/{apiId}",
                new { controller = "Wadl", action = "Index", apiId = UrlParameter.Optional }
            );
        }
    }
}