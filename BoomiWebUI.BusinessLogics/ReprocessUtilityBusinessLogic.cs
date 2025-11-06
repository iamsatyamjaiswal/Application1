using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Models;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Net.Http;
using System.Xml;
using System.Web;
using System.Configuration;

namespace BoomiWebUI.BusinessLogics
{

    public interface IReprocessUtilityBusinessLogic
    {
        List<CMSFRUN_EAI_REPROCESS_LOG> GetProject(string identifier, string reprocess_context, string reprocess_context_Desc, string reprocess_Req_Msg, string fromdate, string todate, string action, string interfacekey, string project, int fromRecord, int toRecord, string orderby, string LoginCDSID);
        List<CMSFRUN_EAI_REPROCESS_LOG> GetInterface(string fromdate, string todate, string CDSID, string Reqaction);
        List<CMSFRUN_EAI_REPROCESS_LOG> GetProjectKey(string fromdate, string todate);
        bool Reprocess_identifier(string Identifiers);
        bool Ignore_identifier(string Identifiers);
        DataTable GetDataSetToExport(int SiteId);
        string ValidIdentifier(string Identifiers);
        List<MesDetails> GetMesDetails(string mesid);
    }
    public class ReprocessUtilityBusinessLogic : IReprocessUtilityBusinessLogic
    {
        public List<CMSFRUN_EAI_REPROCESS_LOG> GetProject(string identifier, string reprocess_context, string reprocess_context_Desc, string reprocess_Req_Msg, string fromdate, string todate, string action, string interfacekey, string project, int fromRecord, int toRecord, string orderby, string LoginCDSID)
        {
            List<CMSFRUN_EAI_REPROCESS_LOG> lstProject = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            try
            {
               
                if (!string.IsNullOrEmpty(identifier) || !string.IsNullOrEmpty(reprocess_context) || !string.IsNullOrEmpty(reprocess_context_Desc) || !string.IsNullOrEmpty(reprocess_Req_Msg) || !string.IsNullOrEmpty(fromdate) || !string.IsNullOrEmpty(todate) || !string.IsNullOrEmpty(action) || !string.IsNullOrEmpty(interfacekey) || !string.IsNullOrEmpty(project))
                {
                    string ConnectionString = CommonFunction.GetOracleConnectionString();
                    //OracleConnection conn = new OracleConnection(ConnectionString);
                    using (OracleConnection conn = new OracleConnection(ConnectionString))
                    {

                        string AccessQuery = "( select INTERFACE from EAICMSF01.user_interface Infr ,EAICMSF01.InterfaceMaster  Infm where Infr.CDSID='" + LoginCDSID + "' and  Infr.Interfaceid = Infm.ID(+))";
                        conn.Open();
                        OracleCommand cmd = new OracleCommand();
                        cmd.Connection = conn;

                        string query = getWhereClause(identifier, reprocess_context, reprocess_context_Desc, reprocess_Req_Msg, fromdate, todate, action, interfacekey, project, LoginCDSID);
                        query = query + " AND KEY IN  " + AccessQuery + " " + orderby;

                        string queryCount = getWhereCount(identifier, reprocess_context, reprocess_context_Desc, reprocess_Req_Msg, fromdate, todate, action, interfacekey, project, LoginCDSID);
                        queryCount = queryCount + " AND KEY IN  " + AccessQuery;


                        query = query.Replace("SELECT", "SELECT(" + queryCount + ") rcount ,");
                       
                        

                        string sqlPagingQuery = "SELECT * FROM (SELECT A.*, rownum rn FROM (" + query + ") A WHERE rownum <= " + toRecord + ") WHERE  rn >= " + fromRecord;

                        cmd.CommandText = sqlPagingQuery;
                        OracleDataAdapter da = new OracleDataAdapter(cmd);
                        DataSet myDS = new DataSet();
                        da.Fill(myDS);
                        string cnt = myDS.Tables.Count.ToString();
                            DataTable Dt = myDS.Tables[0];



                        for (int i = 0; i < Dt.Rows.Count; i++)
                        {
                            var fListObject = new CMSFRUN_EAI_REPROCESS_LOG();
                            fListObject.IDENTIFIER = Convert.ToInt32(Dt.Rows[i]["IDENTIFIER"]);
                            fListObject.REPROCESSED_BY = Dt.Rows[i]["REPROCESSED_BY"].ToString();
                            fListObject.KEY = Dt.Rows[i]["KEY"].ToString();
                            fListObject.CREATE_DATE_TIME = Dt.Rows[i]["CREATE_DATE_TIME"].ToString();
                            fListObject.REQUIRED_ACTION = Dt.Rows[i]["REQUIRED_ACTION"].ToString();
                            if (!string.IsNullOrEmpty(Dt.Rows[i]["REPROCESS_CONTEXT_DESCRIPTIONS"].ToString()))
                            {
                                var REPROCESS_CONTEXT_DESCRIPTIONS = Dt.Rows[i]["REPROCESS_CONTEXT_DESCRIPTIONS"].ToString();
                                if (REPROCESS_CONTEXT_DESCRIPTIONS.Length < 20)
                                    fListObject.REPROCESS_CONTEXT_DESCRIPTIONS = REPROCESS_CONTEXT_DESCRIPTIONS + @"<a class='btn btn-primary' style='float:right' href=""javascript:fn_ShowLargeText('REPROCESS CONTEXT DESCRIPTIONS','" + REPROCESS_CONTEXT_DESCRIPTIONS?.Replace("'", "`").Replace("\"", "`") + @"')"" />View more...</a>";
                                else
                                    fListObject.REPROCESS_CONTEXT_DESCRIPTIONS = REPROCESS_CONTEXT_DESCRIPTIONS.Substring(0, 20) + @"<a class='btn btn-primary' style='float:right' href=""javascript:fn_ShowLargeText('REPROCESS CONTEXT DESCRIPTIONS','" + REPROCESS_CONTEXT_DESCRIPTIONS?.Replace("'", "`").Replace("\"", "`") + @"')"" />View more...</a>";

                            }

                            if (!string.IsNullOrEmpty(Dt.Rows[i]["REPROCESS_CONTEXTS"].ToString()))
                            {
                                var Reporcess_Context = Dt.Rows[i]["REPROCESS_CONTEXTS"].ToString();
                                if (Reporcess_Context.Length < 15)
                                    fListObject.REPROCESS_CONTEXTS = Reporcess_Context + @"<a type='button'class='btn btn-primary' style='float:right' href=""javascript:fn_ShowLargeText('REPROCESS CONTEXTS','" + Reporcess_Context?.Replace("'", "`").Replace("\"", "`") + @"')"" />View more...</a>";
                                //fListObject.REPROCESS_CONTEXTS = Reporcess_Context + @"<a type='button'class='btn btn-primary' style='float:right' href=""javascript:fn_ShowLargeText('REPROCESS CONTEXTS','" + Reporcess_Context + @"')"" />View more...</a>";
                                else
                                    fListObject.REPROCESS_CONTEXTS = Reporcess_Context.Substring(0, 15) + @"<a type='button'class='btn btn-primary' style='float:right' href=""javascript:fn_ShowLargeText('REPROCESS CONTEXTS','" + Reporcess_Context?.Replace("'", "`").Replace("\"", "`") + @"')"" />View more...</a>";
                                //fListObject.REPROCESS_CONTEXTS = Reporcess_Context.Substring(0, 15) + @"<a type='button'class='btn btn-primary' style='float:right' href=""javascript:fn_ShowLargeText('REPROCESS CONTEXTS','" + Reporcess_Context + @"')"" />View more...</a>";
                            }


                            fListObject.TAKEN_ACTION_STATUS = Dt.Rows[i]["TAKEN_ACTION_STATUS"].ToString();
                            fListObject.TAKEN_ACTION_DATE_TIME = Dt.Rows[i]["TAKEN_ACTION_DATE_TIME"].ToString();
                            fListObject.REPROCESS_REQUEST_MESSAGE = Dt.Rows[i]["REPROCESS_REQUEST_MESSAGE"].ToString();
                            fListObject.Project = string.IsNullOrEmpty(Dt.Rows[i]["PROJECT"].ToString()) ? "UNKNOWN" : Dt.Rows[i]["PROJECT"].ToString();
                            fListObject.Rcount = Convert.ToInt32(Dt.Rows[i]["rcount"]);
                            fListObject.MES_ID = Dt.Rows[i]["MES_ID"].ToString();
                            if(!string.IsNullOrEmpty(fListObject.MES_ID))
                            {
                                fListObject.MES_ID = @"<a type='button'class='btn btn-primary' style='float:right' href=""javascript:fn_MesDetails('" + fListObject.MES_ID + @"')"" />  More Details...</a>";
                            }
                            else
                            {
                                fListObject.MES_ID = "";
                            }
                            lstProject.Add(fListObject);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }



            return lstProject;
        }
        public List<CMSFRUN_EAI_REPROCESS_LOG> GetInterface(string fromdate, string todate, string CDSID, string Reqaction)
        {
            List<CMSFRUN_EAI_REPROCESS_LOG> lstInterface = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            try
            {

                WebUiAdminUserRoleMasterBusinessLogics objAdmin = new WebUiAdminUserRoleMasterBusinessLogics();

                UserRights objAdminUserMaster = new UserRights();
                objAdminUserMaster= objAdmin.GetUserRoleRights(CDSID);
                int bussroleID = (int)CommonFunction.AdminRoles.Business_user;
                int boomiroleID = (int)CommonFunction.AdminRoles.Boomi_Support;
                int AdminroleID = (int)CommonFunction.AdminRoles.WebUI_Administrators;

                if (string.IsNullOrEmpty(Reqaction)|| Reqaction== "EMPTY")
                {
                    Reqaction = "A.REQUIRED_ACTION  IS NULL";
                }
                else
                {
                    Reqaction = "A.REQUIRED_ACTION= '"+ Reqaction + "'";
                }
                string ConnectionString = CommonFunction.GetOracleConnectionString();
          
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";
                  //  sSQLQuery = "select * from EAICMSF01.user_interface Infr ,EAICMSF01.InterfaceMaster  Infm where Infr.CDSID='" + CDSID + "' and  Infr.Interfaceid = Infm.ID(+)";
                 
                   sSQLQuery = "SELECT DISTINCT(A.KEY) INTERFACE  FROM " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + " A, EAICMSF01.user_interface  B , EAICMSF01.InterfaceMaster  C Where TO_DATE(SUBSTR(CREATE_DATE_TIME,0,10),'YYYY-MM-DD')  BETWEEN TO_DATE('" + fromdate + "','YYYY-MM-DD') AND TO_DATE('" + todate + "','YYYY-MM-DD') AND B.INTERFACEID=C.Id And  A.KEY=C.INTERFACE and B.CDSID='" + CDSID + "' and " + Reqaction + "";


                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    DataTable Dt = myDS.Tables[0];
                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {
                        lstInterface.Add(new CMSFRUN_EAI_REPROCESS_LOG
                        {
                            KEY = Dt.Rows[i]["INTERFACE"].ToString(),
                            // KEY = Dt.Rows[i]["KEY"].ToString(),
                        });
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return lstInterface;
        }
        public List<CMSFRUN_EAI_REPROCESS_LOG> GetProjectKey(string fromdate, string todate)
        {
            List<CMSFRUN_EAI_REPROCESS_LOG> lstprojectkey = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                //OracleConnection conn = new OracleConnection(ConnectionString);
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";

                    sSQLQuery = "SELECT DISTINCT(B.PROJECT)  FROM " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + " A, " + ConfigurationManager.AppSettings["JCAPS_INTERFACE_INFO"] + " B Where TO_DATE(SUBSTR(CREATE_DATE_TIME,0,10),'YYYY-MM-DD')  BETWEEN TO_DATE('" + fromdate + "','YYYY-MM-DD') AND TO_DATE('" + todate + "','YYYY-MM-DD') AND A.KEY = B.INTERFACE_KEY(+)";
                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    DataTable Dt = myDS.Tables[0];
                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {
                        if (string.IsNullOrEmpty(Dt.Rows[i]["PROJECT"].ToString()))
                        {
                            lstprojectkey.Add(new CMSFRUN_EAI_REPROCESS_LOG
                            {
                                Project = "UNKNOWN",

                            });
                        }
                        else
                        {
                            lstprojectkey.Add(new CMSFRUN_EAI_REPROCESS_LOG
                            {
                                Project = Dt.Rows[i]["PROJECT"].ToString(),

                            });
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return lstprojectkey;
        }

        public string getWhereClause(string identifier, string reprocess_context, string reprocess_context_Desc, string reprocess_Req_Msg, string fromdate, string todate, string action, string interfacekey, string project, string LoginCDSID)
        {
            string ConnectionString = CommonFunction.GetOracleConnectionString();
            OracleConnection conn = new OracleConnection(ConnectionString);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;

            string sSQLQuery = "";


            sSQLQuery = "SELECT B.PROJECT, A.IDENTIFIER ,(select MES_ID from EAICMSF01.MES_REQ_RES_DATA_BOOMI_BKP Where IDENTIFIER=A.IDENTIFIER)MES_ID, A.REPROCESSED_BY, A.KEY, A.CREATE_DATE_TIME , A.REQUIRED_ACTION , A.REPROCESS_CONTEXT_DESCRIPTIONS , A.REPROCESS_CONTEXTS , A.TAKEN_ACTION_STATUS , A.TAKEN_ACTION_DATE_TIME, A.REPROCESS_REQUEST_MESSAGE FROM " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + " A, " + ConfigurationManager.AppSettings["JCAPS_INTERFACE_INFO"] + " B";
            if (string.IsNullOrEmpty(fromdate) || string.IsNullOrEmpty(todate))
            {
                fromdate = DateTime.Now.ToString("yyyy-MM-dd");
                todate = DateTime.Now.ToString("yyyy-MM-dd");
            }
            if (!string.IsNullOrEmpty(identifier))
            {
                sSQLQuery = sSQLQuery + " Where  A.KEY=B.INTERFACE_KEY(+) AND identifier in( " + identifier + ")";
            }
            //else if (action == "IGNORE" || action == "REPROCESS")
            //{
            //    sSQLQuery = sSQLQuery + " Where TO_DATE(SUBSTR(TAKEN_ACTION_DATE_TIME,0,10),'YYYY-MM-DD')  BETWEEN TO_DATE('" + fromdate + "','YYYY-MM-DD') AND TO_DATE('" + todate + "','YYYY-MM-DD') AND A.KEY=B.INTERFACE_KEY(+)";
            //}
            else
            {
                sSQLQuery = sSQLQuery + " Where TO_DATE(SUBSTR(CREATE_DATE_TIME,0,10),'YYYY-MM-DD')  BETWEEN TO_DATE('" + fromdate + "','YYYY-MM-DD') AND TO_DATE('" + todate + "','YYYY-MM-DD') AND A.KEY=B.INTERFACE_KEY(+)";

            }

            if (!string.IsNullOrEmpty(reprocess_context))
            {
                sSQLQuery += " AND reprocess_contexts like '%" + reprocess_context + "%'";
            }

            if (!string.IsNullOrEmpty(reprocess_context_Desc))
            {
                sSQLQuery += " AND reprocess_context_Descriptions like '%" + reprocess_context_Desc + "%'";
            }
            if (!string.IsNullOrEmpty(reprocess_Req_Msg))
            {
                sSQLQuery += "AND  REPROCESS_REQUEST_MESSAGE like '%" + reprocess_Req_Msg + "%'";
            }
            if (string.IsNullOrEmpty(action) || action == "EMPTY")
            {
                sSQLQuery += " and REQUIRED_Action IS NULL";
            }
            else
            {
                sSQLQuery += " and REQUIRED_Action ='" + action + "'";
            }
            if (!string.IsNullOrEmpty(interfacekey))
            {
                sSQLQuery += " and KEY ='" + interfacekey + "'";
            }
            if (!string.IsNullOrEmpty(project))
            {
                if (project == "UNKNOWN")
                {
                    sSQLQuery += " and B.PRoject IS NULL";
                }
                else
                {
                    sSQLQuery += " and B.PRoject ='" + project + "'";
                }

            }
            return sSQLQuery;

        }

        public string getWhereCount(string identifier, string reprocess_context, string reprocess_context_Desc, string reprocess_Req_Msg, string fromdate, string todate, string action, string interfacekey, string project, string LoginCDSID)
        {
            string ConnectionString = CommonFunction.GetOracleConnectionString();
            OracleConnection conn = new OracleConnection(ConnectionString);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;

            string sSQLQuery = "";

            sSQLQuery = "SELECT Count(A.IDENTIFIER) FROM " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + " A, " + ConfigurationManager.AppSettings["JCAPS_INTERFACE_INFO"] + " B";
            if (string.IsNullOrEmpty(fromdate) || string.IsNullOrEmpty(todate))
            {
                fromdate = DateTime.Now.ToString("yyyy-MM-dd");
                todate = DateTime.Now.ToString("yyyy-MM-dd");
            }
            if (!string.IsNullOrEmpty(identifier))
            {
                sSQLQuery = sSQLQuery + " Where  A.KEY=B.INTERFACE_KEY(+) AND identifier in( " + identifier + ")";
            }
            //else if (action == "IGNORE" || action == "REPROCESS")
            //{
            //    sSQLQuery = sSQLQuery + " Where TO_DATE(SUBSTR(TAKEN_ACTION_DATE_TIME,0,10),'YYYY-MM-DD')  BETWEEN TO_DATE('" + fromdate + "','YYYY-MM-DD') AND TO_DATE('" + todate + "','YYYY-MM-DD') AND A.KEY=B.INTERFACE_KEY(+)";
            //}
            else
            {
                sSQLQuery = sSQLQuery + " Where TO_DATE(SUBSTR(CREATE_DATE_TIME,0,10),'YYYY-MM-DD')  BETWEEN TO_DATE('" + fromdate + "','YYYY-MM-DD') AND TO_DATE('" + todate + "','YYYY-MM-DD') AND A.KEY=B.INTERFACE_KEY(+)";


            }

            if (!string.IsNullOrEmpty(reprocess_context))
            {
                sSQLQuery += " AND reprocess_contexts like '%" + reprocess_context + "%'";

            }

            if (!string.IsNullOrEmpty(reprocess_context_Desc))
            {
                sSQLQuery += " AND reprocess_context_Descriptions like '%" + reprocess_context_Desc + "%'";

            }
            if (!string.IsNullOrEmpty(reprocess_Req_Msg))
            {
                sSQLQuery += "AND  REPROCESS_REQUEST_MESSAGE like '%" + reprocess_Req_Msg + "%'";

            }
            if (string.IsNullOrEmpty(action) || action == "EMPTY")
            {
                sSQLQuery += " and REQUIRED_Action IS NULL";
            }
            else
            {
                sSQLQuery += " and REQUIRED_Action ='" + action + "'";
            }

            if (!string.IsNullOrEmpty(interfacekey))
            {
                sSQLQuery += " and KEY ='" + interfacekey + "'";

            }
            if (!string.IsNullOrEmpty(project))
            {
                if (project == "UNKNOWN")
                {
                    sSQLQuery += " and B.PRoject IS NULL";
                }
                else
                {
                    sSQLQuery += " and B.PRoject ='" + project + "'";
                }

            }
            return sSQLQuery;

        }

        public string webServiceResponceAsync()
        {
            string result = "";
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    //this webservice (Dellboomi) is running for QA reprocessing process
                    client.Timeout = TimeSpan.FromSeconds(50);
                  
                    HttpResponseMessage response = client.GetAsync(System.Configuration.ConfigurationManager.AppSettings["ReprocessUrl"]).Result;
                    int Httpcode = Convert.ToInt32(response.StatusCode);
                    result = (Httpcode == 200) ? "OK" : "ERROR";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public bool Reprocess_identifier(string Identifiers)
        {
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                string identy = Identifiers.Replace("/", "").Replace(", ", ",");
                String[] Identifiers_array = identy.Split(',');

                if (Identifiers_array.Length > 0)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("IDENTIFIER");
                    dt.Columns.Add("REPROCESSED_BY");

                    for (int i = 0; i < Identifiers_array.Length; i++)
                    {
                        DataRow dr = dt.NewRow();
                        dr["IDENTIFIER"] = Identifiers_array[i];
                        dr["REPROCESSED_BY"] = Convert.ToString(HttpContext.Current.Session["CDSID"]);
                        dt.Rows.Add(dr);
                    }

                    using (OracleConnection con = new OracleConnection(ConnectionString))
                    {
                        con.Open();
                        int[] ids = new int[dt.Rows.Count];
                        string[] cdsids = new string[dt.Rows.Count];


                        for (int j = 0; j < dt.Rows.Count; j++)
                        {
                            ids[j] = Convert.ToInt32(dt.Rows[j]["IDENTIFIER"]);
                            cdsids[j] = Convert.ToString(dt.Rows[j]["REPROCESSED_BY"]);

                        }

                        OracleParameter identifier = new OracleParameter();
                        identifier.OracleDbType = OracleDbType.Int32;
                        identifier.Value = ids;

                        OracleParameter reprocessed_by = new OracleParameter();
                        reprocessed_by.OracleDbType = OracleDbType.Varchar2;
                        reprocessed_by.Value = cdsids;

                        using (OracleCommand command = con.CreateCommand())
                        {
                            using (OracleTransaction tran = con.BeginTransaction(IsolationLevel.ReadCommitted))
                            {
                                command.Transaction = tran;
                                try
                                {
                                    string insert_query = "INSERT INTO " + ConfigurationManager.AppSettings["ReprocessIdentifier_temp"] + " (IDENTIFIER, REPROCESSED_BY) VALUES (:1, :2)";
                                    command.CommandText = insert_query;
                                    command.ArrayBindCount = ids.Length;
                                    command.Parameters.Add(identifier);
                                    command.Parameters.Add(reprocessed_by);
                                    command.Connection = con;
                                    command.ExecuteNonQuery();

                                    string update_reprocess_query = "Update " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + " a SET a.REQUIRED_ACTION ='REPROCESS' ,a.REPROCESSED_BY='" + Convert.ToString(HttpContext.Current.Session["CDSID"]) + "'  where EXISTS (select 1 from " +
                                                                 "" + ConfigurationManager.AppSettings["ReprocessIdentifier_temp"] + " b where a.IDENTIFIER = b.IDENTIFIER and b.REPROCESSED_BY = '" + Convert.ToString(HttpContext.Current.Session["CDSID"]) + "') ";
                                    command.CommandText = update_reprocess_query;
                                    command.Connection = con;
                                    command.ExecuteNonQuery();



                                    string update_message_id_query = "Update " + ConfigurationManager.AppSettings["QAD_TIMEOUT_ERRORS"] + " SET JCAPS_REPROCESSED_FLAG = 'R' where message_id in (select " +
                                      "Distinct(extract(xmltype(" + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] +".REPROCESS_REQUEST_MESSAGE), 'ServiceInterface/*:Payload/*:Envelope/*:Header/*:MessageID/text()'," +
                                      "'xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:qcom=\"urn:schemas-qad-com:xml-services:common\" xmlns:wsa=\"http://www.w3.org/2005/08/addressing\" xmlns:tns=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:tns1=\"urn:schemas-qad-com:xml-services\"').getStringVal()) as MessageID from " +
                                       "" + ConfigurationManager.AppSettings["ReprocessIdentifier_temp"] + " inner join " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + "  on " + ConfigurationManager.AppSettings["ReprocessIdentifier_temp"] + ".IDENTIFIER = " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + ".IDENTIFIER) ";
                                    command.CommandText = update_message_id_query;
                                    command.Connection = con;
                                    command.ExecuteNonQuery();
 

                                    string delete_query = "DELETE FROM " + ConfigurationManager.AppSettings["ReprocessIdentifier_temp"] + " WHERE REPROCESSED_BY = '" + Convert.ToString(HttpContext.Current.Session["CDSID"]) + "'";
                                    command.CommandText = delete_query;
                                    command.Connection = con;
                                    command.ExecuteNonQuery();
                                    tran.Commit();
                                    //Commented on 3/10/2023 as Disucssed with Shivam
                                    // calling web service from Del Boomi
                                    //if (webServiceResponceAsync() != "OK")
                                    //{
                                    //    return false;
                                    //}
                                
                                    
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
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return true;
        }

        public bool Ignore_identifier(string Identifiers)
        {
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                string identy = Identifiers.Replace("/", "").Replace(", ", ",");
                String[] Identifiers_array = identy.Split(',');

                if (Identifiers_array.Length > 0)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("IDENTIFIER");
                    dt.Columns.Add("REPROCESSED_BY");

                    for (int i = 0; i < Identifiers_array.Length; i++)
                    {
                        DataRow dr = dt.NewRow();
                        dr["IDENTIFIER"] = Identifiers_array[i];
                        dr["REPROCESSED_BY"] = Convert.ToString(HttpContext.Current.Session["CDSID"]);
                        dt.Rows.Add(dr);
                    }

                    using (OracleConnection con = new OracleConnection(ConnectionString))
                    {
                        con.Open();
                        int[] ids = new int[dt.Rows.Count];
                        string[] cdsids = new string[dt.Rows.Count];


                        for (int j = 0; j < dt.Rows.Count; j++)
                        {
                            ids[j] = Convert.ToInt32(dt.Rows[j]["IDENTIFIER"]);
                            cdsids[j] = Convert.ToString(dt.Rows[j]["REPROCESSED_BY"]);

                        }

                        OracleParameter identifier = new OracleParameter();
                        identifier.OracleDbType = OracleDbType.Int32;
                        identifier.Value = ids;

                        OracleParameter reprocessed_by = new OracleParameter();
                        reprocessed_by.OracleDbType = OracleDbType.Varchar2;
                        reprocessed_by.Value = cdsids;

                        using (OracleCommand command = con.CreateCommand())
                        {
                            using (OracleTransaction tran = con.BeginTransaction(IsolationLevel.ReadCommitted))
                            {
                                command.Transaction = tran;
                                try
                                {
                                    string insert_query = "INSERT INTO " + ConfigurationManager.AppSettings["ReprocessIdentifier_temp"] + " (IDENTIFIER, REPROCESSED_BY) VALUES (:1, :2)";
                                    command.CommandText = insert_query;
                                    command.ArrayBindCount = ids.Length;
                                    command.Parameters.Add(identifier);
                                    command.Parameters.Add(reprocessed_by);
                                    command.Connection = con;
                                    command.ExecuteNonQuery();

                                    string update_ignore_query = "Update " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + " a SET a.REQUIRED_ACTION ='IGNORE' ,a.REPROCESSED_BY='" + Convert.ToString(HttpContext.Current.Session["CDSID"]) + "'  where EXISTS (select 1 from " +
                                                                 "" + ConfigurationManager.AppSettings["ReprocessIdentifier_temp"] + " b where a.IDENTIFIER = b.IDENTIFIER and b.REPROCESSED_BY = '" + Convert.ToString(HttpContext.Current.Session["CDSID"]) + "') ";
                                    command.CommandText = update_ignore_query;
                                    command.Connection = con;
                                    command.ExecuteNonQuery();


                                    string update_message_id_query = "Update " + ConfigurationManager.AppSettings["QAD_TIMEOUT_ERRORS"] + " SET JCAPS_REPROCESSED_FLAG = 'I' where message_id in (select " +
                                      "Distinct(extract(xmltype(" +ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"]+".REPROCESS_REQUEST_MESSAGE), 'ServiceInterface/*:Payload/*:Envelope/*:Header/*:MessageID/text()'," +
                                      "'xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:qcom=\"urn:schemas-qad-com:xml-services:common\" xmlns:wsa=\"http://www.w3.org/2005/08/addressing\" xmlns:tns=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:tns1=\"urn:schemas-qad-com:xml-services\"').getStringVal()) as MessageID from " +
                                       "" + ConfigurationManager.AppSettings["ReprocessIdentifier_temp"] + " inner join " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + "  on " + ConfigurationManager.AppSettings["ReprocessIdentifier_temp"] + ".IDENTIFIER = " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + ".IDENTIFIER) ";
                                    command.CommandText = update_message_id_query;
                                    command.Connection = con;
                                    command.ExecuteNonQuery();





                                    string delete_query = "DELETE FROM " + ConfigurationManager.AppSettings["ReprocessIdentifier_temp"] + " WHERE REPROCESSED_BY = '" + Convert.ToString(HttpContext.Current.Session["CDSID"]) + "'";
                                    command.CommandText = delete_query;
                                    command.Connection = con;
                                    command.ExecuteNonQuery();
                                    tran.Commit();
                                    //Commented on 3/10/2023 as Disucssed with Shivam
                                    //calling web service from Del Boomi
                                    //if (webServiceResponceAsync() != "OK")
                                    //{
                                    //    return false;
                                    //}
                                  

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
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return true;
        }

        public DataTable GetDataSetToExport(int SiteId)
        {
            DataTable dt = new DataTable();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection con = new OracleConnection(ConnectionString))
                {
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = con;
                    con.Open();
                    cmd.CommandText = "select  * from EAIDATA01.JCAPS_ERR_RPT_BACKFLUSH_VW where SITE='" + SiteId + "' AND ROWNUM<=50";
                    OracleDataAdapter oda = new OracleDataAdapter(cmd);
                    oda.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dt;
        }

        public string ValidIdentifier(string Identifiers)
        {

            string newIdentifiers = "";
            string ConnectionString = CommonFunction.GetOracleConnectionString();
            OracleConnection conn = new OracleConnection(ConnectionString);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;

            string sSQLQuery = "";

            sSQLQuery = "SELECT Identifier FROM " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + " where Identifier in(" + Identifiers + ") and (REQUIRED_ACTION is null OR  REQUIRED_ACTION='')";
            cmd.CommandText = sSQLQuery;
            OracleDataAdapter da = new OracleDataAdapter(cmd);
            DataSet myDS = new DataSet();
            da.Fill(myDS);
            string cnt = myDS.Tables.Count.ToString();
            DataTable Dt = myDS.Tables[0];
            for (int i = 0; i < Dt.Rows.Count; i++)
            {
                newIdentifiers += Convert.ToString(Dt.Rows[i]["Identifier"] + ",");
            }
            if (!string.IsNullOrEmpty(newIdentifiers))
            {
                newIdentifiers= newIdentifiers.Remove(newIdentifiers.Length - 1);
            }
            return newIdentifiers;
        }

        public string webServiceResponce_ConcureGBC_Async()
        {
            string result = "";
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    //this webservice (Dellboomi) is running for QA reprocessing process

                    HttpResponseMessage response = client.GetAsync(System.Configuration.ConfigurationManager.AppSettings["GBCWebeserviceUrl"]).Result;
                    int Httpcode = Convert.ToInt32(response.StatusCode);
                    result = (Httpcode == 200) ? "OK" : "ERROR";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public List<MesDetails> GetMesDetails(string mesid)
        {
            List<MesDetails> lstMesDetails = new List<MesDetails>();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";
                    sSQLQuery = "select IDENTIFIER, KEY,MES_PAYLOAD,STATUS from EAICMSF01.MES_REQ_RES_DATA_BOOMI_BKP where mes_id = '"+ mesid + "' Order by IDENTIFIER desc";


                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    DataTable Dt = myDS.Tables[0];
                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {
                        lstMesDetails.Add(new MesDetails
                        {

                            IDENTIFIER = Convert.ToInt32(Dt.Rows[i]["IDENTIFIER"]),
                            KEY = Convert.ToString(Dt.Rows[i]["KEY"]),
                            MES_PAYLOAD = Convert.ToString(Dt.Rows[i]["MES_PAYLOAD"]),
                            STATUS = Convert.ToString(Dt.Rows[i]["STATUS"]),


                        });
                    }
                }
            }

            catch (Exception ex)
            {

                throw ex;
            }

            return lstMesDetails;
        }


    }
}
