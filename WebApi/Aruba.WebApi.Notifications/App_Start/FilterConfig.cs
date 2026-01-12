using System.Web;
using System.Web.Mvc;

namespace Aruba.WebApi.Notifications
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}