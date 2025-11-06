/*-----------------------------------------------------------------
File Name       :  IUserPrincipal.cs
Created By      :  Rahul Adhikari
Created on      :  2017-March-01
Revision History:  
------------------------------------------------------------------*/

using System.Security.Principal;

namespace BoomiWebUI.Infrastructure.Contracts.Security
{
    public interface IUserPrincipal : IPrincipal
    {
        #region  “   Properties  Or  Dependency Properties     ”

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int UserId { get; set; }
        /// <summary>
        /// Gets or sets the username.
        /// </summary>
        /// <value>
        /// The username.
        /// </value>
        string Username { get; set; }
        /// <summary>
        /// Gets a value indicating whether this instance is system admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is system admin; otherwise, <c>false</c>.
        /// </value>
        bool IsSysAdmin { get; }
        /// <summary>
        /// Gets a value indicating whether this instance is super admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is super admin; otherwise, <c>false</c>.
        /// </value>
        bool IsSuperAdmin { get; }

        #endregion

        #region  “    Public / Abstract / Static Methods       ”

        /// <summary>
        /// Determines whether [is in role identifier] [the specified role].
        /// </summary>
        /// <param name="role">The role.</param>
        /// <returns>
        ///   <c>true</c> if [is in role identifier] [the specified role]; otherwise, <c>false</c>.
        /// </returns>
        bool IsInRoleId(int role);

        /// <summary>
        /// Determines whether [has role permission] [the specified role security identifier].
        /// </summary>
        /// <param name="roleSecurityId">The role security identifier.</param>
        /// <returns>
        ///   <c>true</c> if [has role permission] [the specified role security identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool HasRolePermission(int roleSecurityId);

        #endregion
    }
}
