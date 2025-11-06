/*-----------------------------------------------------------------
File Name       :  FormsBasedSecurity.cs
Created By      :  Name of the developer who created file.
Created on      :  Created date of file in the format of ‘yyyy-MonthName-DD’ like -2017-March-18
Revision History:  
------------------------------------------------------------------*/

using System.Web;

namespace BoomiWebUI.Infrastructure
{
    class FormsBasedSecurity
    {
        #region  Constructor 

        /// <summary>
        /// Prevents a default instance of the <see cref="FormsBasedSecurity"/> class from being created.
        /// </summary>
        private FormsBasedSecurity()
        {
        }

        #endregion

        #region  Public Properties 

        /// <summary>
        /// Gets or sets the session login identifier.
        /// </summary>
        /// <value>
        /// The session login identifier.
        /// </value>
        public static string SessionLoginID
        {
            // Login ID must be set for Forms Based Authentication
            get { return (string)HttpContext.Current.Session["loginID"]; }
            set
            {
                HttpContext.Current.Session["loginID"] = value;
                HttpContext.Current.Session["user"] = value;
            }
        }

        /// <summary>
        /// Gets or sets the session domain.
        /// </summary>
        /// <value>
        /// The session domain.
        /// </value>
        public static string SessionDomain
        {
            // this parameter can be set as Blank (as defined through Security Module)
            get
            {
                string strDomain = (string)HttpContext.Current.Session["domain"];

                if (strDomain == null)
                {
                    return "";
                }
                else
                {
                    return strDomain;
                }
            }
            set { HttpContext.Current.Session["domain"] = value; }
        }

        /// <summary>
        /// Gets or sets the local database connection string.
        /// </summary>
        /// <value>
        /// The local database connection string.
        /// </value>
        public static string LocalDBConnectionString
        {
            // this parameter can be set as Blank (as defined through Security Module)
            get
            {
                string strLocalDBConnectionString = (string)HttpContext.Current.Session["LocalDBConnectionString"];

                if (strLocalDBConnectionString == null)
                {
                    return "";
                }
                else
                {
                    return strLocalDBConnectionString;
                }
            }
            set { HttpContext.Current.Session["LocalDBConnectionString"] = value; }
        }

        /// <summary>
        /// Sets the both form authentication check.
        /// </summary>
        /// <value>
        /// The both form authentication check.
        /// </value>
        public static string BothFormAuthenticationCheck
        {
            set { HttpContext.Current.Session["BOTHFormCheck"] = value; }
        }

        /// <summary>
        /// Sets the form authentication success.
        /// </summary>
        /// <value>
        /// The form authentication success.
        /// </value>
        public static string FormAuthenticationSuccess
        {
            set { HttpContext.Current.Session["FORMSUCESS"] = value; }
        }

        /// <summary>
        /// Sets the form user identifier.
        /// </summary>
        /// <value>
        /// The form user identifier.
        /// </value>
        public static string FormUserID
        {
            set { HttpContext.Current.Session["FORMUserID"] = value; }
        }
        /// <summary>
        /// Sets the forms parameters.
        /// </summary>
        public static void SetFormsParameters()
        {
            System.Web.Security.FormsAuthentication.SetAuthCookie(HttpContext.Current.Session["domain"].ToString() + "\\" + HttpContext.Current.Session["loginID"].ToString(), true);
        }

        #endregion
    }
}
