using BoomiWebUI.Models;
using BoomiWebUI.Infrastructure.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;
using System.DirectoryServices;
using System.Configuration;

namespace BoomiWebUI.BusinessLogics
{
    public interface IWebUiAdminUserRoleMasterBusinessLogics
    {
        List<AdminUserMaster> GetAllAdminUserRoles();
        List<RoleMaster> GetRoleMaster();

        ResultSet ValidateUser(string cdsid);
        ResultSet AddUser(string cdsid, string role_id, string submitterCDSID, string opt, int ID);
        ResultSet DeleteUser(string cdsid);
        DataTable DB_GetMasterReport();
        UserRights GetUserRoleRights(string cdsid);
    }
    public class WebUiAdminUserRoleMasterBusinessLogics : IWebUiAdminUserRoleMasterBusinessLogics
    {
        string connectionString = CommonFunction.GetConnectionString();
        static string sDomain = ConfigurationManager.AppSettings["sDomain"];  //AD IP replacement 136.18.20.109 
        static string sDefaultRootOU = ConfigurationManager.AppSettings["sDefaultRootOU"];
        static string sServiceUser = ConfigurationManager.AppSettings["AdUserName"];
        static string sServicePassword = CommonFunction.DecryptString(ConfigurationManager.AppSettings["AdUserPassword"]);

        /*----Get All Admin User Master---*/
        public List<AdminUserMaster> GetAllAdminUserRoles()
        {
            List<AdminUserMaster> lstAdminUserMaster = new List<AdminUserMaster>();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";
                    sSQLQuery = "Select Ums.CDSID ,Rbl.ROLE_Name,Rbl.Role_Id,Ums.ID from EAICMSF01.Silas_RoleMaster_Boomi Rbl, EAICMSF01.Silas_UserMaster_BOOMI Ums Where Rbl.Role_Id = Ums.Role_Id";


                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    DataTable Dt = myDS.Tables[0];
                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {
                        lstAdminUserMaster.Add(new AdminUserMaster
                        {

                            ID = Convert.ToInt32(Dt.Rows[i]["ID"]),
                            CDSID = Convert.ToString(Dt.Rows[i]["CDSID"]),
                            Role_Name = Convert.ToString(Dt.Rows[i]["Role_Name"]),
                            Role_Id = Convert.ToInt32(Dt.Rows[i]["Role_Id"]),


                        });
                    }
                }
            }

            catch (Exception ex)
            {

                throw ex;
            }

            return lstAdminUserMaster;
        }

        /*----Get All Role Master---*/
        public List<RoleMaster> GetRoleMaster()
        {
            List<RoleMaster> lstRoleMaster = new List<RoleMaster>();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";
                    sSQLQuery = "select * from EAICMSF01.Silas_RoleMaster_Boomi";


                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    DataTable Dt = myDS.Tables[0];
                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {
                        lstRoleMaster.Add(new RoleMaster
                        {
                            Role_Id = Convert.ToInt32(Dt.Rows[i]["Role_Id"]),
                            Role_Name = Convert.ToString(Dt.Rows[i]["Role_Name"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return lstRoleMaster;
        }


        public ResultSet ValidateUser(string cdsid)
        {
            ResultSet objResultSet = new ResultSet();
            objResultSet.Result = "N";
            if (CheckCDSIDAD(cdsid))
            {
                var dt = DB_ValidateUser(cdsid);
                if (dt.Rows.Count > 0)
                {
                    objResultSet.Message = "User already exists";
                    objResultSet.Result = "Y";
                }
            }

            else
            {
                objResultSet.Message = "Please Enter Valid CDSID";
                objResultSet.Result = "Y";
            }

            return objResultSet;
        }

        /*----Add User---*/
        public ResultSet AddUser(string cdsid, string role_id, string submitterCDSID, string opt, int ID)
        {
            bool flag;
            ResultSet objResultSet = new ResultSet();
            objResultSet.Result = "N";
            DataTable dt;
            if (opt == "adduser")
            {
                ResultSet objResultSet1 = new ResultSet();

                objResultSet1 = ValidateUser(cdsid);
                if (objResultSet1.Message != "User already exists" && objResultSet1.Message != "Please Enter Valid CDSID")
                {
                    flag = DB_AddUser(cdsid, role_id, submitterCDSID, opt, ID);
                    if (flag = true && opt == "adduser")
                    {
                        objResultSet.Result = "Y";
                        objResultSet.Message = "User records saved successfully";
                    }
                }
                else
                {
                    objResultSet = objResultSet1;
                }
            }
            else
            {
                flag = DB_AddUser(cdsid, role_id, submitterCDSID, opt, ID);
                if (flag = true && opt == "updateuser")
                {
                    objResultSet.Result = "Y";
                    objResultSet.Message = "User records updated successfully";
                }
            }
            int boomiroleID = (int)CommonFunction.AdminRoles.Boomi_Support;
            if (Convert.ToInt32(role_id) == boomiroleID)
            {
                AssignInterfaceBoomiSupport(cdsid);
            }
            return objResultSet;
        }

        /*----Delete User---*/
        public ResultSet DeleteUser(string cdsid)
        {
            ResultSet objResultSet = new ResultSet();
            objResultSet.Result = "N";
            int result = DB_DeleteUser(cdsid);
           int result1=  DeleteInterface(cdsid);
            if (result > 0 && result1>0)
            {
                objResultSet.Result = "Y";
                objResultSet.Message = "User records deleted successfully";
            }
            return objResultSet;
        }


        /*----Add User---*/
        public ResultSet UpdateUser(string cdsid, string role_id, string buildingCode, string submitterCDSID)
        {
            ResultSet objResultSet = new ResultSet();
            objResultSet.Result = "N";
            //int result = DB_AddUser(cdsid, role_id, buildingCode, submitterCDSID, "update");
            //if (result > 0)
            //{
            //    objResultSet.Result = "Y";
            //    objResultSet.Message = "User records updated successfully";
            //}
            return objResultSet;
        }


        /*----Validate User From DB---*/
        private DataTable DB_ValidateUser(string cdsid)
        {
            DataTable dt = new DataTable();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";
                    sSQLQuery = "Select * from EAICMSF01.Silas_UserMaster_BOOMI  Where CDSID='" + cdsid + "'";


                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    dt = myDS.Tables[0];

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return dt;
        }

        /*----Add and Update Records From DB---*/
        private bool DB_AddUser(string cdsid, string role_id, string submitterCDSID, string opt, int ID)
        {
            bool Flag = false;
            DataTable dt = new DataTable();
            string ConnectionString = CommonFunction.GetOracleConnectionString();
            try
            {
                if (opt == "adduser")
                {
                    using (OracleConnection con = new OracleConnection(ConnectionString))
                    {
                        con.Open();
                        using (OracleCommand command = con.CreateCommand())
                        {
                            using (OracleTransaction tran = con.BeginTransaction(IsolationLevel.ReadCommitted))
                            {
                                command.Transaction = tran;
                                try
                                {
                                    string insert_query = "INSERT INTO EAICMSF01.Silas_UserMaster_BOOMI (Id, Role_Id ,CDSID ,Created_Date , Update_Date ,Submitter_CDSID) VALUES (EAICMSF01.SILAS_USERMASTERID_BOOMI_SEQ.NEXTVAL,'" + role_id + "' ,'" + Convert.ToString(cdsid).ToUpper() + "' ,SYSDATE ,SYSDATE , '" + Convert.ToString(submitterCDSID).ToUpper() + "')";
                                    command.CommandText = insert_query;
                                    command.Connection = con;
                                    command.ExecuteNonQuery();
                                    tran.Commit();
                                    Flag = true;

                                }
                                catch (Exception ex)
                                {
                                    tran.Rollback();
                                    throw ex;
                                }
                            }
                        }
                    }
                }
                else
                {
                    using (OracleConnection con = new OracleConnection(ConnectionString))
                    {
                        con.Open();
                        using (OracleCommand command = con.CreateCommand())
                        {
                            using (OracleTransaction tran = con.BeginTransaction(IsolationLevel.ReadCommitted))
                            {
                                command.Transaction = tran;
                                try
                                {
                                    string update_query = "Update EAICMSF01.Silas_UserMaster_BOOMI  SET Role_Id='" + role_id + "' ,Update_Date=SYSDATE ,  Submitter_CDSID='" + submitterCDSID + "'  WHERE  CDSID='" + cdsid + "'";
                                    command.CommandText = update_query;
                                    command.Connection = con;
                                    command.ExecuteNonQuery();
                                    tran.Commit();
                                    Flag = true;
                                }
                                catch (Exception ex)
                                {
                                    tran.Rollback();
                                    throw ex;
                                }
                            }
                        }
                    }
                }

                return Flag;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /*----Validate User From DB---*/
        private int DB_DeleteUser(string cdsid)
        {
            int result = 0;
            string ConnectionString = CommonFunction.GetOracleConnectionString();
            using (OracleConnection con = new OracleConnection(ConnectionString))
            {
                con.Open();
                using (OracleCommand command = con.CreateCommand())
                {
                    using (OracleTransaction tran = con.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        command.Transaction = tran;
                        try
                        {
                            string delete_query = "DELETE FROM EAICMSF01.Silas_UserMaster_BOOMI  WHERE CDSID = '" + cdsid + "'";
                            command.CommandText = delete_query;
                            command.Connection = con;
                            command.ExecuteNonQuery();
                            tran.Commit();
                            result = 1;

                          
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            return result;
        }

        /*----Get All Role Master From DB---*/


        public DataTable DB_GetMasterReport()
        {
            DataTable dt = new DataTable();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";
                    sSQLQuery = "Select Ums.CDSID ,Rbl.ROLE_Name,Rbl.Role_Id,Ums.ID from EAICMSF01.Silas_RoleMaster_Boomi Rbl, EAICMSF01.Silas_UserMaster_BOOMI Ums Where Rbl.Role_Id = Ums.Role_Id";


                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    dt = myDS.Tables[0];
                }
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }

        public bool CheckCDSIDAD(string CDSID)
        {
            bool ISExist = false;
            try
            {
                string sPath = "LDAP://" + sDomain + "/" + sDefaultRootOU;
                DirectoryEntry de = new DirectoryEntry(sPath, sServiceUser, sServicePassword, AuthenticationTypes.Secure);
                //  DirectorySearcher ds = new DirectorySearcher(de); string qry = string.Format("(&(objectCategory=person)(sAMAccountName={0}))", CDSID);
                System.DirectoryServices.DirectorySearcher mySearcher1 = new System.DirectoryServices.DirectorySearcher(de);
                mySearcher1 = new System.DirectoryServices.DirectorySearcher(de);

                mySearcher1.Filter = "(samaccountname=" + CDSID + ")";
           
                mySearcher1.Sort.PropertyName = "CN";
                SearchResult sr = mySearcher1.FindOne();

                if (sr != null)
                {
                    ISExist = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ISExist;
        }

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
            DataTable dt = new DataTable();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";
                    sSQLQuery = "Select * from EAICMSF01.Silas_UserMaster_BOOMI  Where CDSID='" + Convert.ToString(cdsid).ToUpper() + "'";


                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    dt = myDS.Tables[0];

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return dt;
        }

        public void AssignInterfaceBoomiSupport(string cdsid)
        {
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";
                    cmd.CommandText = "INSERT INTO EAICMSF01.user_interface(INTERFACEID,CDSID) SELECT ID,'" + cdsid + "' FROM EAICMSF01.InterfaceMaster";
                    cmd.ExecuteNonQuery();
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
      

        private int DeleteInterface(string cdsid)
        {
            int result = 0;
            string ConnectionString = CommonFunction.GetOracleConnectionString();
            using (OracleConnection con = new OracleConnection(ConnectionString))
            {
                con.Open();
                using (OracleCommand command = con.CreateCommand())
                {
                    using (OracleTransaction tran = con.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        command.Transaction = tran;
                        try
                        {
                            string delete_query = "DELETE FROM EAICMSF01.user_interface where CDSID='" + cdsid + "'";
                            command.CommandText = delete_query;
                            command.Connection = con;
                            command.ExecuteNonQuery();
                            tran.Commit();
                            result = 1;


                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            return result;
        }
    }
}
