/*-----------------------------------------------------------------
File Name       :  Authentication.cs
Created By      :  Rahul Adhikari
Created on      :  2017-March-01
Revision History:  
------------------------------------------------------------------*/

using BoomiWebUI.Infrastructure.Models.Security;
using BoomiWebUI.Infrastructure.Models.Login;


namespace BoomiWebUI.Infrastructure.Contracts.Security
{
    public interface IAuthentication
    {
        #region  Public Methods

        /// <summary>
        /// Logins the specified login.
        /// </summary>
        /// <param name="login">The login.</param>
        /// <returns></returns>
        UserPrincipal Login(AuthenticationRequest login);

        #endregion
    }
}
