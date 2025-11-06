/*-----------------------------------------------------------------
File Name       :  SessionHelper.cs
Created By      :  Naveen Kumar
Created on      :  2017-April-18
Revision History:  
------------------------------------------------------------------*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using BoomiWebUI.Infrastructure.Contracts.Security;
using BoomiWebUI.Infrastructure.Contracts.Helpers;

namespace BoomiWebUI.Infrastructure.FrameworkWrappers
{
    class SessionHelper : ISessionHelper
    {
        #region Properties

        public HttpContext Context { get; set; }


        /// <summary>
        /// Gets the session identifier.
        /// </summary>
        /// <value>
        /// The session identifier.
        /// </value>
        public string SessionId { get { return Session.SessionID; } }


        #endregion

        #region Methods

        /// <summary>
        /// Gets the session.
        /// </summary>
        /// <value>
        /// The session.
        /// </value>
        protected HttpSessionState Session
        {
            get
            {
                var context = Context;
                if (context == null)
                {
                    context = HttpContext.Current;
                }
                return context.Session;
            }
        }

        /// <summary>
        /// Gets or sets the value associated with the specified key.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">The key of the value to get.</param>
        /// <returns>The value associated with the specified key.</returns>
        public T Get<T>(string key)
        {
            return (T)Session[key];
        }

        /// <summary>
        /// Adds the specified key and object to the Session.
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="data">Data</param>
        /// <param name="overWrite"></param>
        public void Set(string key, object data, bool overWrite = true)
        {
            if (data == null)
                return;

            if (IsSet(key) && !overWrite)
                throw new Exception("Key already Exists");

            Session[key] = data;
        }

        /// <summary>
        /// Logs the off.
        /// </summary>
        public void LogOff()
        {
            Session.Abandon();
            Session.Clear();
            Session.RemoveAll();
            Session.SessionID.Replace(Session.SessionID, null);
            // Delete the authentication ticket and sign out.
            FormsAuthentication.SignOut();

            // Clear authentication cookie.
            HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, "Cookie" + DateTime.Now)
            {
                Expires = DateTime.Now.AddYears(-1)
            };

            // _sessionManager.Remove("UserId-" + User.UserId);
            HttpContext.Current.Response.Cookies.Add(cookie);
        }

        /// <summary>
        /// Sets the user session.
        /// </summary>
        public void SetUserSession()
        {

        }

        /// <summary>
        /// Gets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        public IUserPrincipal User
        {
            get
            {
                return Session[SessionId] as IUserPrincipal;
            }
        }


        /// <summary>
        /// Gets a value indicating whether the value associated with the specified key is Session
        /// </summary>
        /// <param name="key">key</param>
        /// <returns>Result</returns>
        public bool IsSet(string key)
        {
            var keys = Session.Keys.Cast<string>();
            var enumerable = keys as IList<string> ?? keys.ToList();
            if (!enumerable.Any())
                return false;

            return (enumerable.Contains(key));
        }

        /// <summary>
        /// Removes the value with the specified key from the Session
        /// </summary>
        /// <param name="key">/key</param>
        public void Remove(string key)
        {
            Session.Remove(key);
        }

        /// <summary>
        /// Removes items by pattern
        /// </summary>
        /// <param name="pattern">pattern</param>
        public void RemoveByPattern(string pattern)
        {

            var regex = new Regex(pattern, RegexOptions.Singleline | RegexOptions.Compiled | RegexOptions.IgnoreCase);
            var keysToRemove = (from item in Session.Keys.Cast<string>() where regex.IsMatch(item) select item).ToList();

            foreach (string key in keysToRemove)
            {
                Remove(key);
            }
        }

        /// <summary>
        /// Clear all Session data
        /// </summary>
        public void Clear()
        {
            foreach (var item in Session.Keys.Cast<string>())
                Remove(item);
        }

        #endregion

    }
}
