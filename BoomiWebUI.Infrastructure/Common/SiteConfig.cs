/*-----------------------------------------------------------------
File Name       :  SiteConfig.cs
Created By      :  Navin Kumar 
Created on      :  Sep-2017
Revision History:  
------------------------------------------------------------------*/

using System;
using System.Configuration;

namespace BoomiWebUI.Infrastructure.Common
{/// <summary>
/// site leve configuration 
/// </summary>
    public static class SiteConfig
    {
        #region Properties

        /// <summary>
        /// Gets or sets the authentication mode.
        /// </summary>
        /// <value>
        /// The authentication mode.
        /// </value>
        public static string AuthenticationMode { get; set; }

        #endregion


        #region  Methods

        /// <summary>
        /// Gets the connection string.
        /// </summary>
        /// <returns></returns>
        public static string GetConnectionString()
        {
           
            return Common.CommonFunction.GetConnectionString();
        }

        #endregion
    }

}
