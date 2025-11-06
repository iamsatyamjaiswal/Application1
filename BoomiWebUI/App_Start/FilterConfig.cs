using BoomiWebUI.Infrastructure.Filter;
using BoomiWebUI.Infrastructure.Filters;
using System.Web;
using System.Web.Mvc;

namespace BoomiWebUI
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new SessionTimeOutFilter());            
        }
    }
}
