/*-----------------------------------------------------------------
File Name       :  CustomAutherizationFilter.cs
Created By      :  Naveen 
Created on      :  2017-April-15
Revision History:  
------------------------------------------------------------------*/

using BoomiWebUI.Infrastructure.Contracts.Helpers;
using BoomiWebUI.Infrastructure.Contracts.Logger;
using BoomiWebUI.Infrastructure.Enums.Logger;
using BoomiWebUI.Infrastructure.FrameworkWrappers;
using System.Web.Mvc;
using System.Web.Mvc.Filters;
using System.Web.Routing;

namespace BoomiWebUI.Infrastructure.Filter
{
    public class CustomActionFilter : ActionFilterAttribute, IActionFilter
    {
        #region Variable

        ILogger Logger;
        // IGlobalSettingsManager globalSettingsManager;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomActionFilter"/> class.
        /// </summary>
        /// <param name="Logger">The logger.</param>
        /// <param name="globalSettingsManager">The global settings manager.</param>
        //public CustomActionFilter(ILogger Logger, ISessionHelper sessionHelper)
        //{
        //    this.Logger = Logger;
        //    this.sessionHelper = sessionHelper;
        //}
        #endregion

        #region Methods

        /// <summary>
        /// Called by the ASP.NET MVC framework after the action method executes.
        /// </summary>
        /// <param name="filterContext">The filter context.</param>
        //void IActionFilter.OnActionExecuted(ActionExecutedContext filterContext)
        //{

        //    string strConname = filterContext.RequestContext.RouteData.Values["controller"].ToString();
        //    string strAction = filterContext.RequestContext.RouteData.Values["action"].ToString();
        //    Logger.LogInfo("Controller : " + strConname + " Action : " + strAction + "Clent IP : " + System.Web.HttpContext.Current.Request.UserHostAddress + "Method: " + "CustomActionFilter.OnActionExecuted finished", LogType.Information);
        //}


        /// <summary>
        /// Called by the ASP.NET MVC framework before the action method executes.
        /// </summary>
        /// <param name="filterContext">The filter context.</param>
        //void IActionFilter.OnActionExecuting(ActionExecutingContext filterContext)
        //{
        //    //string strConname = filterContext.RequestContext.RouteData.Values["controller"].ToString();
        //    //string strAction = filterContext.RequestContext.RouteData.Values["action"].ToString();
        //    //Logger.LogInfo("Controller : " + strConname + " Action : " + strAction + "Clent IP : " + System.Web.HttpContext.Current.Request.UserHostAddress + "Method: " + "CustomActionFilter.OnActionExecuting finished", LogType.Information);
        //    //var wslCookies = filterContext.HttpContext.Request.Cookies["WSL"];
        //    //var cdsid = System.Convert.ToString(filterContext.HttpContext.Session["CDSID"]);
        //    //if (string.IsNullOrEmpty(cdsid))
        //    //{
        //    //    //sessionHelper.LogOff();
        //    //    Session.Abandon();
        //    //    Session.Clear();
        //    //    Session.RemoveAll();
        //    //    Session.SessionID.Replace(Session.SessionID, null);
        //    //    filterContext.Result = new RedirectResult("~/Default/UnauthorizedAccess");
        //    //    return;
        //    //}

        //    //var wslCookies = filterContext.HttpContext.Request.Cookies["WSL"];
        //    //if (wslCookies == null)
        //    //{
        //    //    filterContext.Result = new RedirectToRouteResult(
        //    //   new RouteValueDictionary
        //    //   {
        //    //        { "controller", "Default" },
        //    //        { "action", "RedirectToWSL" }
        //    //   });
        //    //}
        //    //var cdsid = System.Convert.ToString(filterContext.HttpContext.Session["CDSID"]);
        //}

        #endregion
    }
}
