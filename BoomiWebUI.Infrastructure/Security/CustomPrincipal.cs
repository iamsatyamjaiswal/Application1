/*-----------------------------------------------------------------
File Name       :  CustomPrincipal.cs
Created By      :  
Created on      :  
Revision History:  
------------------------------------------------------------------*/

using System.Security.Principal;

namespace BoomiWebUI.Infrastructure.Security
{
    public class CustomPrincipal : IPrincipal
    {
        #region Variable 

        private CustomIdentity userInfo;
        private string programId;

        #endregion

        #region   Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomPrincipal"/> class.
        /// </summary>
        /// <param name="userIdentity">The user identity.</param>
        /// <param name="programID">The program identifier.</param>
        public CustomPrincipal(IIdentity userIdentity, string programID)
        {
            programId = programID;
            userInfo = new CustomIdentity(userIdentity);
        }



        /// <summary>
        /// Initializes a new instance of the <see cref="CustomPrincipal"/> class.
        /// </summary>
        /// <param name="userName">The username.</param>
        /// <param name="programID">The program identifier.</param>
        /// <param name="role">The role.</param>
        /// <param name="machineName">Name of the machine.</param>
        /// <param name="ipAddress">The ip address.</param>
        public CustomPrincipal(string userName, string programID, string role, string machineName, string ipAddress)
        {
            // this.Identity = new GenericIdentity(Username);
            programId = ProgramID;
            userInfo = new CustomIdentity(new GenericIdentity(userName), role, programID, machineName, ipAddress);
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="CustomPrincipal"/> class.
        /// </summary>
        /// <param name="userIdentity">The user identity.</param>
        /// <param name="programId">The program identifier.</param>
        /// <param name="role">The role.</param>
        public CustomPrincipal(IIdentity userIdentity, string programId, string role)
        {
            this.programId = programId;
            userInfo = new CustomIdentity(userIdentity, role);
        }



        /// <summary>
        /// Initializes a new instance of the <see cref="CustomPrincipal"/> class.
        /// </summary>
        /// <param name="userIdentity">The user identity.</param>
        /// <param name="programId">The program identifier.</param>
        /// <param name="role">The role.</param>
        /// <param name="machineName">Name of the machine.</param>
        /// <param name="ipAddress">The ip address.</param>
        public CustomPrincipal(IIdentity userIdentity, string programId, string role, string machineName, string ipAddress)
        {
            this.programId = programId;
            userInfo = new CustomIdentity(userIdentity, role, programId, machineName, ipAddress);
        }

        #endregion

        #region Properties 

        /// <summary>
        /// Gets the user information.
        /// </summary>
        /// <value>
        /// The user information.
        /// </value>
        public CustomIdentity UserInfo
        {
            get { return userInfo; }
        }


        /// <summary>
        /// Gets the program identifier.
        /// </summary>
        /// <value>
        /// The program identifier.
        /// </value>
        public string ProgramID
        {
            get { return programId; }
        }




        #endregion

        #region IPrincipal Members 

        /// <summary>
        /// Gets the identity of the current principal.
        /// </summary>
        public IIdentity Identity
        {
            get { return userInfo; }
        }

        /// <summary>
        /// Determines whether the current principal belongs to the specified role.
        /// </summary>
        /// <param name="role">The name of the role for which to check membership.</param>
        /// <returns>
        /// true if the current principal is a member of the specified role; otherwise, false.
        /// </returns>
        public bool IsInRole(string role)
        {
            return false;
        }

        #endregion

    }
}
