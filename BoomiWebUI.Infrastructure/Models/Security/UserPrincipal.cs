/*-----------------------------------------------------------------
File Name       :  UserPrincipal.cs
Created By      :  Rahul Adhikari
Created on      :  2017-March-01
Revision History:  
------------------------------------------------------------------*/

using System;
using System.Security.Principal;

namespace BoomiWebUI.Infrastructure.Models.Security
{
    public class UserPrincipal 
    {
        #region Properties

        /// <summary>
        /// Gets the identity.
        /// </summary>
        /// <value>
        /// The identity.
        /// </value>
        public IIdentity Identity { get; private set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>

        public string UserId { get; set; }
        /// <summary>
        /// Gets or sets the username.
        /// </summary>
        /// <value>
        /// The username.
        /// </value>
        /// 

        public string Username { get; set; }
        /// <summary>
        /// Gets a value indicating whether this instance is system admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is system admin; otherwise, <c>false</c>.
        /// </value>
        /// 
        public bool IsSysAdmin { get; private set; }

        /// <summary>
        /// Gets a value indicating whether this instance is super admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is super admin; otherwise, <c>false</c>.
        /// </value>
        /// 
        public bool IsSuperAdmin { get; private set; }


        #endregion

        #region Public Method

        /// <summary>
        /// Determines whether [is in role] [the specified role].
        /// </summary>
        /// <param name="role">The role.</param>
        /// <returns>
        ///   <c>true</c> if [is in role] [the specified role]; otherwise, <c>false</c>.
        /// </returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool IsInRole(string role)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Determines whether [is in role identifier] [the specified role].
        /// </summary>
        /// <param name="role">The role.</param>
        /// <returns>
        ///   <c>true</c> if [is in role identifier] [the specified role]; otherwise, <c>false</c>.
        /// </returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool IsInRoleId(int role)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Determines whether [has role permission] [the specified role security identifier].
        /// </summary>
        /// <param name="roleSecurityId">The role security identifier.</param>
        /// <returns>
        ///   <c>true</c> if [has role permission] [the specified role security identifier]; otherwise, <c>false</c>.
        /// </returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool HasRolePermission(int roleSecurityId)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
