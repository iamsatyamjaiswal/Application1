/*-----------------------------------------------------------------
File Name       :  BaseController.cs
Created By      :  Naveen Kumar
Created on      :  2017-April-12
Revision History:  
------------------------------------------------------------------*/

using BoomiWebUI.Infrastructure.Security;
using System.Web.Mvc;

namespace BoomiWebUI.Infrastructure.Framework
{
    public class BaseController : Controller
    {

        #region  Public Properties 
        //public BaseController()
        //{
        //    this.Logger = BoomiWebUI.Infrastructure.Logger.LoggerFactory.GetLogger();
        //}

       //protected ILogger Logger { get; private set; }
        /// <summary>
        /// Gets the user BoomiWebUI information for the current HTTP request.
        /// </summary>
        public new CustomPrincipal User
        {
            get
            {
                return HttpContext.User as CustomPrincipal;
            }
        }

        #endregion

    }
}
