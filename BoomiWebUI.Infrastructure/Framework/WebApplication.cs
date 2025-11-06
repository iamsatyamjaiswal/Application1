/*-----------------------------------------------------------------
File Name       :  WebApplication.cs
Created By      :  Naveen
Created on      :  2017-April-11
Revision History:  
------------------------------------------------------------------*/

using System;
using System.Web;
using System.Web.Mvc;
using System.Collections;
using System.Data;
using System.Collections.Specialized;
using BoomiWebUI.Infrastructure.Contracts.Logger;
using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Infrastructure.Contracts.Helpers;
using BoomiWebUI.Infrastructure.FrameworkWrappers;
using BoomiWebUI.Infrastructure.Framework;
using BoomiWebUI.Infrastructure.Helpers;
using System.Web.UI;

namespace BoomiWebUI.Infrastructure.Framework
{
    public class WebApplication : System.Web.HttpApplication
    {
        #region  Private Members 
        private static DataSet currentUsers;
        ISessionHelper sessionHelper;
        #endregion

        #region Application Events

        /// <summary>
        /// Applications the start.
        /// </summary>
        protected void Application_Start()
        {
            string strServerpath = HttpContext.Current.Server.MapPath("");
            ResourceHelper.LoadAppResources();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            ServerInformation.HttpServer = Server;
            ServerInformation.ApplicationName = ConfigurationHelper.GetFWConfiguration("MIND.Web.Application.Name");
            ServerInformation.ApplicationDebug = Convert.ToBoolean(ConfigurationHelper.GetFWConfiguration("MIND.Web.Application.Debug"));
            ServerInformation.SessionFlag = Convert.ToBoolean(ConfigurationHelper.GetFWConfiguration("MIND.Web.Application.KeepDatabaseInfoInSession"));
            ServerInformation.LogFolder = ConfigurationHelper.GetFWConfiguration("MIND.Web.FilePath.LogFolder");
            ServerInformation.TempFolder = ConfigurationHelper.GetFWConfiguration("MIND.Web.FilePath.TempFolder");
            ServerInformation.ReportFolder = ConfigurationHelper.GetFWConfiguration("MIND.Web.FilePath.ReportFolder");
            ApplicationDate.BaseDateFormat = ConfigurationHelper.GetFWConfiguration("MIND.Web.Application.DateFormat");

        }

        /// <summary>
        /// Applications the request completed.
        /// </summary>
        protected void Application_RequestCompleted()
        {


        }

        /// <summary>
        /// Applications the begin request.
        /// </summary>
        protected void Application_BeginRequest()
        {

        }

        /// <summary>
        /// Handles the Start event of the Session control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void Session_Start(object sender, EventArgs e)
        {


        }
        /// <summary>
        /// Handles the Session_End event of the Application control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void Session_End(object sender, EventArgs e)
        {

            //code here sandeep for user log 
        }


        /// <summary>
        /// Handles the End event of the Application control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void Application_End(object sender, EventArgs e)
        {
            // Fires when the application ends
            ConfigurationHelper.fwConfigList = null;
            ConfigurationHelper.configList = null;
            ResourceHelper.fwResourceList = null;
            ResourceHelper.resourceList = null;
            //messageList = null;
            currentUsers.Dispose();
            currentUsers = null;
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        /// <summary>
        /// Handles the Error event of the Application control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void Application_Error(object sender, EventArgs e)
        {
            // Fires when an error occurs
            Exception exception = Server.GetLastError();
            ExceptionHelper.SaveExceptionDetailInDB(exception);

            if (exception.GetType() == typeof(HttpException))
            {
                var urlHelper = new UrlHelper(HttpContext.Current.Request.RequestContext).Action("NotFound", "Home");
                if (!Response.IsRequestBeingRedirected)
                {
                    Response.Redirect(urlHelper, true);
                }
            }
            else
            {
                var urlHelper = new UrlHelper(HttpContext.Current.Request.RequestContext).Action("InternalServer", "Home");

                if (!Response.IsRequestBeingRedirected)
                {
                    Response.Redirect(urlHelper, true);
                }
            }
            Server.ClearError();
        }

        #endregion
    }
}
