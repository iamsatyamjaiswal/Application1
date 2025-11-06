/*-----------------------------------------------------------------
File Name       :  CustomAutherizationFilter.cs
Created By      :  Naveen 
Created on      :  2017-April-14
Revision History:  
------------------------------------------------------------------*/

using BoomiWebUI.Infrastructure.Contracts.Helpers;
using BoomiWebUI.Infrastructure.Contracts.Logger;
using BoomiWebUI.Infrastructure.Security;
using System;
using System.Linq;
using System.Web.Configuration;
using System.Web.Mvc;

namespace BoomiWebUI.Infrastructure.Filter
{

    public class CustomAuthorizationFilter : ActionFilterAttribute/*, IAuthorizationFilter*/
    {
        #region Variable

        ILogger Logger;
        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomAuthorizationFilter"/> class.
        /// </summary>
        /// <param name="Logger">The logger.</param>
        /// <param name="globalSettingsManager">The global settings manager.</param>
        public CustomAuthorizationFilter( ILogger Logger)
        {
            this.Logger = Logger;
        }

        #endregion


        #region Methods

        ///// <summary>
        ///// Checks the allow anonymous.
        ///// </summary>
        ///// <param name="filterContext">The filter context.</param>
        ///// <returns></returns>
        //private bool CheckAllowAnonymous(AuthorizationContext filterContext)
        //{
        //    bool isAuthenticAttribute =
        //        (filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true) ||
        //        filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true));
        //    return isAuthenticAttribute;
        // }


        ///// <summary>
        ///// Called when authorization is required.
        ///// </summary>
        ///// <param name="filterContext">The filter context.</param>
        //public void OnAuthorization(AuthorizationContext filterContext)
        //{
          
        //    Logger.LogInfo("WebFW " + "Clent IP : " + System.Web.HttpContext.Current.Request.UserHostAddress + "Method: " + "CustomAutherizationFilter.OnAuthorization started", Enums.Logger.LogType.Information);

         
        //    Logger.LogInfo("WebFW "+"Clent IP : " + System.Web.HttpContext.Current.Request.UserHostAddress + "Method: " + "CustomAutherizationFilter.OnAuthorization finished", Enums.Logger.LogType.Information);
        //}

        #endregion
    }
}
