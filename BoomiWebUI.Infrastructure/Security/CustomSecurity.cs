/*-----------------------------------------------------------------
File Name       :  CustomSecurity.cs
Created By      :  Naveen Kumar
Created on      :  2017-April-11
Revision History:  
------------------------------------------------------------------*/

using BoomiWebUI.DataObject;
using BoomiWebUI.Infrastructure.Common;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BoomiWebUI.Infrastructure.Security
{
    public class CustomSecurity : IDisposable
    {

        #region  Variable

        private bool disposed;
        private static string conString = CommonFunction.GetConnectionString();//System.Configuration.ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
        #endregion

        #region   Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomSecurity"/> class.
        /// </summary>
        public CustomSecurity()
        {
            disposed = false;
        }

        #endregion

        #region   Methods 
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomSecurity"/> class.
        /// </summary>
        
        public static string SetUserSession(string LoginName, string DomainName)
        {
            DataTable dtResult = new DataTable();
            SqlParameter[] oparams = new SqlParameter[4];
            using (SqlHelper sqlHelper = new SqlHelper(conString))
            {
                oparams[0] = new SqlParameter("@LoginName", LoginName);
                oparams[1] = new SqlParameter("@DomainName", DomainName);
                oparams[2] = new SqlParameter("@SessionID", "");
                oparams[2].Direction = ParameterDirection.InputOutput;
                oparams[2].Size = 200;
                oparams[3] = new SqlParameter("@ROLE_ID", "");
                oparams[3].Direction = ParameterDirection.InputOutput;
                oparams[3].Size = 100;

                var str = sqlHelper.ExecuteNonQuery("SP_AUTH_JOBS", ref oparams);

            }
            return oparams[2].Value.ToString();
        }

        public static DataTable GetUserInfo(string sessionID, string Group_cd)
        {
            DataTable dtResult = new DataTable();
            using (SqlHelper sqlHelper = new SqlHelper(conString))
            {
                SqlParameter[] oparams = new SqlParameter[2];
                oparams[0] = new SqlParameter("@p_WinId", sessionID);
                oparams[1] = new SqlParameter("@p_Group_cd", Group_cd);

                dtResult = sqlHelper.ExecuteDataTable("Spr_GetRoleandUserId", ref oparams);

            }
            return dtResult;
        }

        #endregion

        #region IDisposable Implementation 

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            GC.SuppressFinalize(this);
        }


        /// <summary>
        /// Finalizes an instance of the <see cref="CustomSecurity"/> class.
        /// </summary>
        ~CustomSecurity()
        {
            this.Dispose();
        }


        #endregion

    }
}
