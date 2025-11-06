/*-----------------------------------------------------------------
File Name       :  CustomAuthentication.cs
Created By      :  Naveen Kumar
Created on      :  2017-April-11
Revision History:  
------------------------------------------------------------------*/

using System;
using System.Web;
//using Security.Infrastructure.Contracts.Services;
using Ninject;

namespace BoomiWebUI.Infrastructure.Security
{
    public class CustomAuthentication : IDisposable
    {
        #region   Variable

        private string errormessage;
        private string usercode;
        private string domain;
        private int userid;
        private string formid;
        private bool windowsUserExist = false;
        private string logerrormessage;
        private bool disposed;

        //IAuthenticationServiceController authenticationService;//= kernel.Get<IAuthenticationServiceController>(LifeTimeManager.Online.ToString());
         IKernel kernel;

        #endregion

        #region  Constractor 
    
        /// <summary>
        /// Prevents a default instance of the <see cref="CustomAuthentication"/> class from being created.
        /// </summary>
        private CustomAuthentication()
        {
            disposed = false;
        //    kernel = new StandardKernel();
           // this.authenticationService = kernel.Get<IAuthenticationServiceController>(LifeTimeManager.Online.ToString());

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomAuthentication"/> class.
        /// </summary>
        /// <param name="contextUserID">The context user identifier.</param>
        public CustomAuthentication(string contextUserID) : this()
        {
            try
            {
                usercode = contextUserID.Substring(contextUserID.IndexOf('\\') + 1);
                domain = contextUserID.Substring(0, contextUserID.IndexOf('\\'));
                formid = HttpContext.Current.Request.PhysicalPath.Remove(0, HttpContext.Current.Request.PhysicalPath.LastIndexOf("\\") + 1);
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        #endregion

        #region  Properties 

        /// <summary>
        /// Gets the error message.
        /// </summary>
        /// <value>
        /// The error message.
        /// </value>
        public string ErrorMessage
        {
            get { return errormessage; }
        }

        /// <summary>
        /// Gets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        public string User
        {
            get { return usercode; }
        }

        /// <summary>
        /// Gets the domain.
        /// </summary>
        /// <value>
        /// The domain.
        /// </value>
        public string Domain
        {
            get { return domain; }
        }

        /// <summary>
        /// Gets the l user ids.
        /// </summary>
        /// <value>
        /// The l user ids.
        /// </value>
        public int LUserIds
        {
            get { return userid; }
        }

        /// <summary>
        /// Gets the form identifier.
        /// </summary>
        /// <value>
        /// The form identifier.
        /// </value>
        public string FormId
        {
            get { return formid; }
        }

        /// <summary>
        /// Gets a value indicating whether [windows user exist].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [windows user exist]; otherwise, <c>false</c>.
        /// </value>
        public bool WindowsUserExist
        {
            get { return windowsUserExist; }
        }

        /// <summary>
        /// Gets the log error message.
        /// </summary>
        /// <value>
        /// The log error message.
        /// </value>
        public string LogErrorMessage
        {
            get { return logerrormessage; }
        }


        #endregion

          #region  IDisposable Implementation 

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            if (disposed)
            {
                return;
            }
            disposed = true;
            GC.SuppressFinalize(this);
        }


        /// <summary>
        /// Finalizes an instance of the <see cref="CustomAuthentication"/> class.
        /// </summary>
        ~CustomAuthentication()
        {

            this.Dispose();

        }

        #endregion

    }
}
