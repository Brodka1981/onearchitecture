using System.Web;
using System.Web.Mvc;

namespace Aruba.Notifications.Private
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
