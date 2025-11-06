/*-----------------------------------------------------------------
File Name       :  DomainType.cs
Created By      :  Rahul Adhikari
Created on      :  2017-March-01
Revision History:  
------------------------------------------------------------------*/

namespace BoomiWebUI.Infrastructure.Models.Security
{
    #region   Enumeration Classes         
    /// <summary>
    /// Create Enum for Domain Type 
    /// </summary>
    public enum AuthenticationType
    {
        StarOffice = 0,
        Ldap = 1,
        Forms = 2
    }

    #endregion
}