using BoomiWebUI.DataObject;
using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.BusinessLogics
{
    public interface IDefaultBusiness
    {
        UserRights GetUserRoleRights(string cdsid);

        string getFullName(string CDSID);
    }
    public class DefaultBusiness : IDefaultBusiness
    {
        string connectionString = CommonFunction.GetConnectionString();

        /*----Get All Admin User Master---*/
        public UserRights GetUserRoleRights(string cdsid)
        {
            UserRights objAdminUserMaster = new UserRights();
            var dt = DB_UserRoleRightsDetails(cdsid);
            foreach (DataRow row in dt.Rows)
            {
                objAdminUserMaster.role_id = Convert.ToInt32(row["Role_Id"]);
            }
            return objAdminUserMaster;
        }

        /*----Get All Building Code From DB---*/
        private DataTable DB_UserRoleRightsDetails(string cdsid)
        {
            DataTable dt;
            using (SqlHelper con = new SqlHelper(connectionString))
            {
                SqlParameter[] oParams = new SqlParameter[1];
                oParams[0] = new SqlParameter("@p_cdsid", cdsid);
                dt = con.ExecuteDataTable("SPR_GetUserRoleRight", ref oParams);
            }
            return dt;
        }

        /*----Get Fullname From DB---*/
        public string getFullName(string CDSID)
        {
            string FullName = "";
            try
            {
                string sDomain = ConfigurationManager.AppSettings["sDomain"];
                string sDefaultRootOU = ConfigurationManager.AppSettings["sDefaultRootOU"];
                string sServiceUser = ConfigurationManager.AppSettings["AdUserName"];
                string sServicePassword = CommonFunction.DecryptString(ConfigurationManager.AppSettings["AdUserPassword"]);
                string sPath = "LDAP://" + sDomain + "/" + sDefaultRootOU;



                DirectoryEntry de = new DirectoryEntry(sPath, sServiceUser, sServicePassword, AuthenticationTypes.Secure);
                DirectorySearcher ds = new DirectorySearcher(de);



                ds.Filter = "(sAMAccountName=" + CDSID + ")";
                ds.PropertiesToLoad.Add("givenName");
                ds.PropertiesToLoad.Add("sn");



                SearchResult sr = ds.FindOne();
                if (sr != null)
                {
                    DirectoryEntry userobj = sr.GetDirectoryEntry();
                    string firstName = Convert.ToString(userobj.Properties["givenName"].Value);
                    string lastName = Convert.ToString(userobj.Properties["sn"].Value);
                    if (!string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(lastName))
                    {
                        FullName = char.ToUpper(firstName[0]) + firstName.Substring(1) + " " + char.ToUpper(lastName[0]) + lastName.Substring(1);
                    }
                    }
                //if (!string.IsNullOrEmpty(CDSID))
                //{
                //    using (SqlHelper con = new SqlHelper(connectionString))
                //    {
                //        SqlParameter[] oParams = new SqlParameter[2];
                //        oParams[0] = new SqlParameter("@P_Option", 4);
                //        oParams[1] = new SqlParameter("@CDSID", CDSID);
                //        DataTable dt = con.ExecuteDataTable("SPR_ValidateCDSID", ref oParams);
                //        if (dt.Rows.Count > 0)
                //        {
                //            string dbCdsid = Convert.ToString(dt.Rows[0]["CDSID"]);
                //            if (string.Equals(CDSID, dbCdsid, StringComparison.OrdinalIgnoreCase))
                //            {
                //                string firstName = Convert.ToString(dt.Rows[0]["LEGFNAME"]).ToLower();
                //                string lastName= Convert.ToString(dt.Rows[0]["LEGLNAME"]).ToLower();
                //                FullName = char.ToUpper(firstName[0]) + firstName.Substring(1) + " " + char.ToUpper(lastName[0]) + lastName.Substring(1);
                //            }

                //        }
                //    }
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return FullName;
        }
    }
}
