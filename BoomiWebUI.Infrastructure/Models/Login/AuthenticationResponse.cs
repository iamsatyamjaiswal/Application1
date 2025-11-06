/*-----------------------------------------------------------------
File Name       :  AuthenticationResponse.cs
Created By      :  Rahul Adhikari
Created on      :  2017-March-02
Revision History:  
------------------------------------------------------------------*/

using BoomiWebUI.Infrastructure.Models.BaseMessages;
using BoomiWebUI.Infrastructure.Models.Security;
namespace BoomiWebUI.Infrastructure.Models.Login
{
    public class AuthenticationResponse : BaseResponse
    {
        #region   Properties 

        /// <summary>
        /// Gets or sets the user principal.
        /// </summary>
        /// <value>
        /// The user principal.
        /// </value>
        public UserPrincipal UserPrincipal { get; set; }

        #endregion
    }
}