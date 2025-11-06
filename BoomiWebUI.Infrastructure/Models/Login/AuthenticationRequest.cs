/*-----------------------------------------------------------------
File Name       :  AuthenticationRequest.cs
Created By      :  Rahul Adhikari
Created on      :  2017-March-2
Revision History:  
------------------------------------------------------------------*/
using BoomiWebUI.Infrastructure.Models.BaseMessages;
using BoomiWebUI.Infrastructure.Models.Security;
using System.ComponentModel.DataAnnotations;

namespace BoomiWebUI.Infrastructure.Models.Login
{
    public class AuthenticationRequest : BaseRequest
    {

        #region   Properties  

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        [Required]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        [Required]
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the domain.
        /// </summary>
        /// <value>
        /// The domain.
        /// </value>
        [Required]
        public string Domain { get; set; }

        /// <summary>
        /// Gets or sets the type of the authentication.
        /// </summary>
        /// <value>
        /// The type of the authentication.
        /// </value>
        [Required]
        public AuthenticationType AuthenticationType { get; set; }

        #endregion
    }
}
