using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Configuration;
using BoomiWebUI.Infrastructure.Contracts.Logger;
using BoomiWebUI.Infrastructure.Contracts.Helpers;
using BoomiWebUI.Infrastructure.FrameworkWrappers;
using BoomiWebUI.Infrastructure.Helpers;
using System.Web.Routing;

namespace BoomiWebUI.Infrastructure.Filter
{
    public class CustomExceptionFilter : FilterAttribute, IExceptionFilter
    {
        #region Variable
        ILogger Logger;
        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomExceptionFilter"/> class.
        /// </summary>
        /// <param name="Logger">The logger.</param>
        /// <param name="globalSettingsManager">The global settings manager.</param>
        public CustomExceptionFilter(ILogger Logger)
        {
            this.Logger = Logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when an exception occurs.
        /// </summary>
        /// <param name="filterContext">The filter context.</param>
        void IExceptionFilter.OnException(ExceptionContext filterContext)
        {
            Exception ex = filterContext.Exception;
            filterContext.ExceptionHandled = true;
            string strName = HttpContext.Current.User.Identity.Name;
            string errExc = ex.Message + "  Code:" + ex.HResult;
            //string strArea= filterContext.RequestContext.RouteData.DataTokens["area"].ToString();
            string strController = ((System.Web.Mvc.Controller)filterContext.Controller).Url.RequestContext.RouteData.Values["controller"].ToString();
            string strAction = ((System.Web.Mvc.Controller)filterContext.Controller).Url.RequestContext.RouteData.Values["action"].ToString();
            //Logger.LogError("Controller : " + strController + " Action : " + strAction + "Clent IP : " + System.Web.HttpContext.Current.Request.UserHostAddress + "Method: " + "CustomActionFilter.OnActionExecuted", Enums.Logger.LogType.Error);
            Logger.LogError(/*"Area : " + strArea +*/ " Controller : " + strController + " Action : " + strAction + " Clent IP : " + System.Web.HttpContext.Current.Request.UserHostAddress + " " + errExc, Enums.Logger.LogType.Error);
            var wslCookies = filterContext.HttpContext.Request.Cookies["WSL"];
            var cdsid = System.Convert.ToString(filterContext.HttpContext.Session["CDSID"]);
            //sessionHelper.Get<string>("Userid")


            filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
            {
                action = "Error",
                controller = "Default",
                area = ""
            }));




        }

        #endregion
    }
}
