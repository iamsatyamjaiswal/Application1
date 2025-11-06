/*-----------------------------------------------------------------
File Name       :  ISessionHelper.cs
Created By      :  Kuldeep Sharma
Created on      :  2017-March-17
Revision History:  
------------------------------------------------------------------*/


using System.Web;
using BoomiWebUI.Infrastructure.Contracts.Security;
namespace BoomiWebUI.Infrastructure.Contracts.Helpers
{
    public interface ISessionHelper : IStateManager
    {
        #region   Methods  

        /// <summary>
        /// Gets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        IUserPrincipal User { get; }

        /// <summary>
        /// Gets the session identifier.
        /// </summary>
        /// <value>
        /// The session identifier.
        /// </value>
        string SessionId { get; }

        //string UserName { get; set; }
        //string Domain { get; set; }

        HttpContext Context { get; set; }

        /// <summary>
        ///     Adds the specified key and object to the Session.
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="data">Data</param>
        /// <param name="overWrite"></param>
        void Set(string key, object data, bool overWrite = true);

        /// <summary>
        /// Logs the off.
        /// </summary>
        void LogOff();

        /// <summary>
        /// Sets the user session.
        /// </summary>
        void SetUserSession();

        #endregion
    }
}
