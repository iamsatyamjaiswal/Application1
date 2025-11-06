using BoomiWebUI.DataObject;
using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Infrastructure.Contracts.Helpers;
using BoomiWebUI.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BoomiWebUI.Infrastructure.Helpers
{
    public class DropDownBindingHelper : IDisposable
    {

        #region  Variable
        private bool disposed;
        private static string conString = CommonFunction.GetConnectionString();
        #endregion

        #region   Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="DropDownBindingHelper"/> class.
        /// </summary>
        public DropDownBindingHelper()
        {
            disposed = false;
        }

        #endregion

        #region Public Static Methods

        /// <summary>
        /// Method For Save Exception Detail In DB 
        /// </summary>
        public static DataTable GetHeaderDropDownUserLoginInfo()
        {

            SqlParameter[] oparams = new SqlParameter[0];
            using (SqlHelper sqlHelper = new SqlHelper(conString))
            {
                DataTable dt;
                dt=sqlHelper.ExecuteDataTable("Proc_IT_Get_Header_DropDown_User_LoginInfo", ref oparams);
                return dt;
            }
        }
        //Added By Vivek Chauhan On 07/4/2020 For User Dropdown Visibility
        public static string GetHeaderDropDownUserVisibility(string userName, string domain)
        {

            SqlParameter[] oparams = new SqlParameter[2];
            using (SqlHelper sqlHelper = new SqlHelper(conString))
            {
                DataTable dt;
                string val;
                oparams[0] = new SqlParameter("@p_UserName", userName);
                oparams[1] = new SqlParameter("@p_Domain", domain);
                dt = sqlHelper.ExecuteDataTable("Proc_IT_GetDropDownUserVisibility", ref oparams);
                if(dt.Rows.Count>0)
                {
                    val = dt.Rows[0][0].ToString();
                }
                else
                {
                    val = "0";
                }
                
                return val;
            }
        }
        public static DataTable GetUserInfo(String userName)
        {

            SqlParameter[] oparams = new SqlParameter[1];
            using (SqlHelper sqlHelper = new SqlHelper(conString))
            {
                DataTable dt;
                oparams[0] = new SqlParameter("@p_UserName", userName);
                dt = sqlHelper.ExecuteDataTable("Proc_IT_GetUserInfo", ref oparams);
                return dt;
            }
        }
       
        public static DataTable GetAllUsersList(String requestedUserName)
        {
            SqlParameter[] oParams = new SqlParameter[3];
            try
            {
                using (SqlHelper sqlHelper = new SqlHelper(conString))
                {
                    oParams[0] = new SqlParameter("@p_UserName", "sandeepkumar1");
                    oParams[1] = new SqlParameter("@p_Domain", "mind");
                    oParams[2] = new SqlParameter("@p_requestedUserName", requestedUserName);
                    DataTable dt = sqlHelper.ExecuteDataTable("Proc_IT_Get_All_Users_List", ref oParams);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DataTable GetNonRegisterUsersList(String requestedUserName)
        {
            SqlParameter[] oParams = new SqlParameter[3];
            try
            {
                using (SqlHelper sqlHelper = new SqlHelper(conString))
                {
                    oParams[0] = new SqlParameter("@p_UserName", "sandeepkumar1");
                    oParams[1] = new SqlParameter("@p_Domain", "mind");
                    oParams[2] = new SqlParameter("@p_requestedUserName", requestedUserName);
                    DataTable dt = sqlHelper.ExecuteDataTable("Proc_IT_Get_NonRegister_Users_List", ref oParams);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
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
        #endregion

        #region   DeConstructor 

        /// <summary>
        /// Finalizes an instance of the <see cref="CustomBoomiWebUI"/> class.
        /// </summary>
        ~DropDownBindingHelper()
        {
            this.Dispose();
        }
        #endregion


    }
}
