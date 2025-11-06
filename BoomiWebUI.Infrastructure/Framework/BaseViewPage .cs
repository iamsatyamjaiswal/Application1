/*-----------------------------------------------------------------
File Name       :  BaseViewPage.cs
Created By      :  Naveen Kumar
Created on      :  2017-April-13
Revision History:  
------------------------------------------------------------------*/

using BoomiWebUI.Infrastructure.Security;
using System.Web.Mvc;


namespace BoomiWebUI.Infrastructure.Framework
{
    public abstract class BaseViewPage : WebViewPage
    {
        #region Properties

        /// <summary>
        /// Gets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        public virtual new CustomPrincipal User
        {
            get { return base.User as CustomPrincipal; }
        }

        #endregion

    }
    public abstract class BaseViewPage<TModel> : WebViewPage<TModel>
    {
        #region Properties

        /// <summary>
        /// Gets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        public virtual new CustomPrincipal User
        {
            get { return base.User as CustomPrincipal; }
        }

        #endregion
    }

}
