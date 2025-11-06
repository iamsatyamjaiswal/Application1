/*-----------------------------------------------------------------
File Name       :  CustomResultFilter.cs
Created By      :  Naveen 
Created on      :  2017-April-14
Revision History:  
------------------------------------------------------------------*/

using BoomiWebUI.Infrastructure.Contracts.Helpers;
using BoomiWebUI.Infrastructure.Contracts.Logger;
using System.Web.Mvc;

namespace BoomiWebUI.Infrastructure.Filter
{
    public class CustomResultFilter : ActionFilterAttribute, IResultFilter
    {
        #region Variable

        ILogger Logger;
       // IAuthenticationServiceController authenticationService;
//IGlobalSettingsManager globalSettingsManager;
        #endregion


        #region Constructor
       
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomResultFilter"/> class.
        /// </summary>
        /// <param name="Logger">The logger.</param>
        /// <param name="globalSettingsManager">The global settings manager.</param>
        public CustomResultFilter(ILogger Logger)
        {
            this.Logger = Logger;
           // this.globalSettingsManager = globalSettingsManager;
            //this.authenticationService = kernel.Get<IAuthenticationServiceController>(LifeTimeManager.Online.ToString());
        }

        #endregion
        #region Methods

        /// <summary>
        /// Called by the ASP.NET MVC framework after the action result executes.
        /// </summary>
        /// <param name="filterContext">The filter context.</param>
        //void IResultFilter.OnResultExecuted(ResultExecutedContext filterContext)
        //{
        //    string strConname = filterContext.RequestContext.RouteData.Values["controller"].ToString();
        //    string strAction = filterContext.RequestContext.RouteData.Values["action"].ToString();
        //    Logger.LogInfo("Controller : " + strConname + " Action : " + strAction + "Clent IP : " + System.Web.HttpContext.Current.Request.UserHostAddress + "Method: " + "CustomResultFilter.OnActionExecuted finished", Enums.Logger.LogType.Information);

        //}


        ///// <summary>
        ///// Called by the ASP.NET MVC framework before the action result executes.
        ///// </summary>
        ///// <param name="filterContext">The filter context.</param>
        //void IResultFilter.OnResultExecuting(ResultExecutingContext filterContext)
        //{
        //    string strConname = filterContext.RequestContext.RouteData.Values["controller"].ToString();
        //    string strAction = filterContext.RequestContext.RouteData.Values["action"].ToString();
        //  //  Logger.CreateLogEntry("WebFW", "CustomResultFilter.OnResultExecuting", "", "", System.Web.HttpContext.Current.Request.UserHostAddress, LogType.LogDebug, "CustomResultFilter.OnResultExecuting start execution.", "Controller : " + strConname + " Action : " + strAction);
        //}

        #endregion

    }
}
