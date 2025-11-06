using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Models;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace BoomiWebUI.BusinessLogics
{
   public interface ITransactionSummaryBusinessLogic
    {
        List<string> GetTransactionSummary(string sFromDate, string sToDate);
        List<TransactionDetails> GetTransactionDetails(Boolean bInitFlag, String sProjectName, String sInterfaceId, String sRequiredAction, string sFromDate, string sToDate, int fromRecord, int toRecord, string Orderby);
        List<TransactionAlertInfo> GetTransactionAlertInfo(String sProjectName, String sInterfaceId, String sExceptionCode, String sExceptionName, String sExceptionDescription, string sFromDate, string sToDate, int fromRecord, int toRecord, string Orderby);
        List<TransactionReprocessInfo> GetTransactionReprocessInfo(string sProjectName, string sInterfaceId, string sRequiredAction, string sFromDate, string sToDate, int fromRecord, int toRecord, string Orderby);
        List<CMSFRUN_EAI_REPROCESS_LOG> GetProjectKey(string fromdate, string todate, int info);
        List<CMSFRUN_EAI_REPROCESS_LOG> GetInterface(string fromdate, string todate, int info);
        Dictionary<string, string> LoadDropdowns(string sFromDate, string sToDate);
    }
   public class TransactionSummaryBusinessLogic : ITransactionSummaryBusinessLogic
    {
        public List<TransactionDetails> GetTransactionDetails(Boolean bInitFlag, String sProjectName, String sInterfaceId, String sRequiredAction, string sFromDate, string sToDate, int fromRecord, int toRecord, string Orderby)
        {
            List<TransactionDetails> transactionDetails = new List<TransactionDetails>();
            try
            {
                string _formQuery = formQuery(bInitFlag, sProjectName, sInterfaceId, sRequiredAction, sFromDate, sToDate);
                _formQuery = _formQuery+" " + Orderby;
                string _countQuery = countQuery(bInitFlag, sProjectName, sInterfaceId, sRequiredAction, sFromDate, sToDate);                
                _formQuery = _formQuery.Replace("SELECT", "SELECT (" + _countQuery + ") rcount ,");
                string sqlPagingQuery = "SELECT* FROM(SELECT A.*, rownum rn FROM(" + _formQuery + ") A WHERE rownum <= " + toRecord + ") WHERE rn >= " + fromRecord;
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                OracleConnection conn = new OracleConnection(ConnectionString);
                conn.Open();
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;
                cmd.CommandText = sqlPagingQuery;
                using(OracleDataReader odr=cmd.ExecuteReader())
                {
                    while(odr.Read())
                    {
                        TransactionDetails transaction = new TransactionDetails();
                        transaction.Rcount = Convert.ToInt32(odr.GetValue(0));
                        transaction.PROJECT = Convert.ToString(odr.GetValue(1));
                        transaction.INTERFACE_ID= Convert.ToString(odr.GetValue(2));
                        transaction.SOURCE_SYSTEM = Convert.ToString(odr.GetValue(3));
                        transaction.SOURCE_APPLICATION = Convert.ToString(odr.GetValue(4));
                        transaction.TARGET_SYSTEM = Convert.ToString(odr.GetValue(5));
                        transaction.LOGWARN = Convert.ToString(odr.GetValue(6));
                        transaction.LOG_INFO = Convert.ToString(odr.GetValue(7));
                        transaction.WARN_INFO = Convert.ToString(odr.GetValue(8));
                        transaction.PROCESS_START_TIME = Convert.ToString(odr.GetValue(9));
                        transaction.PROCESS_END_TIME = Convert.ToString(odr.GetValue(10));
                        transaction.ELAPSED_TIME = Convert.ToString(odr.GetValue(11));
                        transaction.IDENTIFIER = Convert.ToString(odr.GetValue(12));
                        transactionDetails.Add(transaction);
                    }
                }              
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return transactionDetails;
        }

        //public List<string> GetTransactionSummary(string sFromDate,string sToDate)
        //{
        //    List<string> summaryList = new List<string>();
        //    try
        //    {
        //        string ConnectionString = CommonFunction.GetOracleConnectionString();
        //        OracleConnection conn = new OracleConnection(ConnectionString);
        //        conn.Open();
        //        OracleCommand cmd = new OracleCommand();
        //        cmd.Connection = conn;
        //        string sqlQuery = "(SELECT COUNT(*) FROM (SELECT DISTINCT KEY FROM eaicmsf01.cmsfrun_cme_log WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD'))) as Result, ";
        //            sqlQuery += "(SELECT COUNT(*) FROM (SELECT DISTINCT KEY FROM eaicmsf01.cmsfrun_cme_log WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time, 0, 10), 'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "', 'YYYY-MM-DD') AND TO_DATE('" + sToDate + "', 'YYYY-MM-DD') AND LOG_WARN_ALERT = 'ALERT')) as Result2, ";
        //        sqlQuery += "(SELECT COUNT(*) FROM eaicmsf01.cmsfrun_cme_log WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD')) as Result3, ";
        //        sqlQuery += "(SELECT COUNT(*) FROM eaicmsf01.cmsfrun_cme_log WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND LOG_WARN_ALERT='LOG') as Result4, ";
        //        sqlQuery += "(SELECT COUNT(*) FROM eaicmsf01.cmsfrun_cme_log WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND LOG_WARN_ALERT='WARN') as Result5, ";
        //        sqlQuery += "(SELECT COUNT(*) FROM eaicmsf01.cmsfrun_cme_log WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND LOG_WARN_ALERT='ALERT') as Result6, ";
        //        sqlQuery += "(SELECT COUNT(*) FROM eaicmsf01.CMSFRUN_EAI_REPROCESS_LOG WHERE TO_DATE(SUBSTR(CREATE_DATE_TIME,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD')) as Result7";
        //        sqlQuery = "Select "+ sqlQuery+" From Dual";
        //        cmd.CommandText = sqlQuery;
        //        using(OracleDataReader odr=cmd.ExecuteReader())
        //        {
        //            while(odr.Read())
        //            {
        //                var interfaceRunCount = Convert.ToString(odr.GetValue(0));
        //                var interfaceFailureCount = Convert.ToString(odr.GetValue(1));
        //                var iTransactionCount = Convert.ToInt32(odr.GetValue(2));
        //                var iSuccessCount = Convert.ToInt32(odr.GetValue(3));
        //                var iWarnCount = Convert.ToInt32(odr.GetValue(4));
        //                var iAlertCount = Convert.ToInt32(odr.GetValue(5));
        //                var multiplier = Math.Pow(10, 2);
        //               var dPercentage1 = Math.Ceiling(((double)iSuccessCount / iTransactionCount * 100)*multiplier)/multiplier;
        //               var dPercentage2 = Math.Ceiling(((double)iWarnCount / iTransactionCount * 100) * multiplier)/ multiplier;
        //               var dPercentage3 = Math.Ceiling(((double)iAlertCount / iTransactionCount * 100) * multiplier)/ multiplier; 
        //                var reprocessCount = Convert.ToString(odr.GetValue(6));
        //                summaryList.Add(interfaceRunCount);
        //                summaryList.Add(interfaceFailureCount);
        //                summaryList.Add(iTransactionCount.ToString());

        //                summaryList.Add(iSuccessCount.ToString());
        //                summaryList.Add(dPercentage1.ToString());

        //                summaryList.Add(iWarnCount.ToString());
        //                summaryList.Add(dPercentage2.ToString());

        //                summaryList.Add(iAlertCount.ToString());
        //                summaryList.Add(dPercentage3.ToString());
        //                summaryList.Add(reprocessCount);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return summaryList;
        //}
        public List<string> GetTransactionSummary(string sFromDate, string sToDate)
        {
            List<string> summaryList = new List<string>();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                OracleConnection conn = new OracleConnection(ConnectionString);
                conn.Open();
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;
                string sqlQuery = "(SELECT COUNT(*) FROM " + ConfigurationManager.AppSettings["JCAPS_INTERFACE_INFO"] + ") as Result, ";
                sqlQuery += "(SELECT COUNT(*) FROM (SELECT DISTINCT KEY FROM " + ConfigurationManager.AppSettings["CMSFRUN_CME_LOG"] + " WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD'))) as Result1, ";
                sqlQuery += "(SELECT COUNT(*) FROM (SELECT DISTINCT KEY FROM " + ConfigurationManager.AppSettings["CMSFRUN_CME_LOG"] + " WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time, 0, 10), 'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "', 'YYYY-MM-DD') AND TO_DATE('" + sToDate + "', 'YYYY-MM-DD') AND LOG_WARN_ALERT = 'ALERT')) as Result2, ";
                sqlQuery += "(SELECT COUNT(*) FROM " + ConfigurationManager.AppSettings["CMSFRUN_CME_LOG"] + " WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD')) as Result3, ";
                sqlQuery += "(SELECT COUNT(*) FROM " + ConfigurationManager.AppSettings["CMSFRUN_CME_LOG"] + " WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND LOG_WARN_ALERT='LOG') as Result4, ";
                sqlQuery += "(SELECT COUNT(*) FROM " + ConfigurationManager.AppSettings["CMSFRUN_CME_LOG"] + " WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND LOG_WARN_ALERT='WARN') as Result5, ";
                sqlQuery += "(SELECT COUNT(*) FROM " + ConfigurationManager.AppSettings["CMSFRUN_CME_LOG"] + " WHERE TO_DATE(SUBSTR(cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND LOG_WARN_ALERT='ALERT') as Result6, ";
                sqlQuery += "(SELECT COUNT(*) FROM " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + " WHERE TO_DATE(SUBSTR(CREATE_DATE_TIME,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD')) as Result7";
                sqlQuery = "Select " + sqlQuery + " From Dual";
                cmd.CommandText = sqlQuery;
                using (OracleDataReader odr = cmd.ExecuteReader())
                {
                    while (odr.Read())
                    {
                        var interfaceTotalCount = Convert.ToString(odr.GetValue(0));
                        var interfaceRunCount = Convert.ToString(odr.GetValue(1));
                        var interfaceFailureCount = Convert.ToString(odr.GetValue(2));
                        var iTransactionCount = Convert.ToInt32(odr.GetValue(3));
                        var iSuccessCount = Convert.ToInt32(odr.GetValue(4));
                        var iWarnCount = Convert.ToInt32(odr.GetValue(5));
                        var iAlertCount = Convert.ToInt32(odr.GetValue(6));
                        var multiplier = Math.Pow(10, 2);
                        var dPercentage1 = Math.Ceiling(((double)iSuccessCount / iTransactionCount * 100) * multiplier) / multiplier;
                        var dPercentage2 = Math.Ceiling(((double)iWarnCount / iTransactionCount * 100) * multiplier) / multiplier;
                        var dPercentage3 = Math.Ceiling(((double)iAlertCount / iTransactionCount * 100) * multiplier) / multiplier;
                        var reprocessCount = Convert.ToString(odr.GetValue(7));
                        summaryList.Add(interfaceTotalCount);
                        summaryList.Add(interfaceRunCount);
                        summaryList.Add(interfaceFailureCount);
                        summaryList.Add(iTransactionCount.ToString());



                        summaryList.Add(iSuccessCount.ToString());
                        summaryList.Add(dPercentage1.ToString() == "0" ? "0.00" : dPercentage1.ToString());



                        summaryList.Add(iWarnCount.ToString());
                        summaryList.Add(dPercentage2.ToString() == "0" ? "0.00" : dPercentage2.ToString());



                        summaryList.Add(iAlertCount.ToString());
                        summaryList.Add(dPercentage3.ToString() == "0" ? "0.00" : dPercentage3.ToString());
                        summaryList.Add(reprocessCount);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return summaryList;
        }

        public List<CMSFRUN_EAI_REPROCESS_LOG> GetInterface(string fromdate, string todate,int info)
        {
            List<CMSFRUN_EAI_REPROCESS_LOG> lstInterface = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                OracleConnection conn = new OracleConnection(ConnectionString);
                conn.Open();
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;

                string sSQLQuery = formDropdownQuery(false, fromdate, todate,info).Replace("<Field_Replace>", "DISTINCT(A.KEY)");
                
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
                        KEY = Dt.Rows[i]["KEY"].ToString(),

                    });
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return lstInterface;
        }
        public List<CMSFRUN_EAI_REPROCESS_LOG> GetProjectKey(string fromdate, string todate,int info)
        {
            List<CMSFRUN_EAI_REPROCESS_LOG> lstprojectkey = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                OracleConnection conn = new OracleConnection(ConnectionString);
                conn.Open();
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;
                string sSQLQuery = formDropdownQuery(false, fromdate, todate,info).Replace("<Field_Replace>", info == 3? "DISTINCT(NVL(B.PROJECT,'UNKNOWN')) as PROJECT" : "DISTINCT(NVL(C.PROJECT,'UNKNOWN')) as PROJECT");
               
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
            catch (Exception ex)
            {
                throw ex;
            }

            return lstprojectkey;
        }
        private String countQuery(Boolean bInitFlag, String sProjectName, String sInterfaceId, String sRequiredAction,string sFromDate,string sToDate) 
        {
            String sSqlQuery = "SELECT COUNT(NVL(C.PROJECT,'UNKNOWN')) Rcount  FROM " + ConfigurationManager.AppSettings["CMSFRUN_CME_LOG"] + " a, " + ConfigurationManager.AppSettings["CMSFRUN_LOGGING_LOG"] + " b," + ConfigurationManager.AppSettings["JCAPS_INTERFACE_INFO"] + " C";
            if (bInitFlag)
            {
                sSqlQuery = sSqlQuery + " WHERE ROWNUM<100";
            }
            else
            {
                sSqlQuery = sSqlQuery + " WHERE a.identifier=b.identifier AND TO_DATE(SUBSTR(a.cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND A.KEY=C.INTERFACE_KEY(+)";
            }
            if (!string.IsNullOrEmpty(sInterfaceId))
            {
                sSqlQuery = sSqlQuery + " AND a.key='" + sInterfaceId + "'";
            }
            if (!string.IsNullOrEmpty(sRequiredAction))
            {
                sSqlQuery = sSqlQuery + " AND a.log_warn_alert='" + sRequiredAction + "'";
            }
            if (!string.IsNullOrEmpty(sProjectName))
            {
                sSqlQuery = sSqlQuery + " AND NVL(C.PROJECT,'UNKNOWN')='" + sProjectName + "'";
            }
            return sSqlQuery;
        }
        private String formQuery(Boolean bInitFlag, String sProjectName, String sInterfaceId, String sRequiredAction, string sFromDate, string sToDate)
        {
            String sSqlQuery = "SELECT NVL(C.PROJECT,'UNKNOWN') PROJECT,a.key,a.source_system,a.source_application,a.destination_system,a.log_warn_alert,SUBSTR(b.log_information,0,30) log_information,SUBSTR(b.warn_information,0,30) warn_information,b.transaction_in_time,b.transaction_out_time,b.transaction_elapsed_time2,a.identifier FROM " + ConfigurationManager.AppSettings["CMSFRUN_CME_LOG"] + " a, " + ConfigurationManager.AppSettings["CMSFRUN_LOGGING_LOG"] + " b," + ConfigurationManager.AppSettings["JCAPS_INTERFACE_INFO"] + " C";
            if (bInitFlag)
            {
                sSqlQuery = sSqlQuery + " WHERE ROWNUM<100";
            }
            else
            {
                sSqlQuery = sSqlQuery + " WHERE a.identifier=b.identifier AND TO_DATE(SUBSTR(a.cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND A.KEY=C.INTERFACE_KEY(+)";
            }
            if (!string.IsNullOrEmpty(sInterfaceId))
            {
                sSqlQuery = sSqlQuery + " AND a.key='" + sInterfaceId + "'";
            }
            if (!string.IsNullOrEmpty(sRequiredAction))
            {
                sSqlQuery = sSqlQuery + " AND a.log_warn_alert='" + sRequiredAction + "'";
            }
            if (!string.IsNullOrEmpty(sProjectName))
            {
                sSqlQuery = sSqlQuery + " AND NVL(C.PROJECT,'UNKNOWN')='" + sProjectName + "'";
            }
            return sSqlQuery;
        }


        private String countQueryAlertInfo(String sProjectName, String sInterfaceId, String sExceptionCode, String sExceptionName, String sExceptionDescription, string sFromDate, string sToDate)
        {
            String sSqlQuery = "SELECT COUNT(NVL(C.PROJECT,'UNKNOWN')) PROJECT FROM " + ConfigurationManager.AppSettings["CMSFRUN_CME_LOG"] + " a, " + ConfigurationManager.AppSettings["CMSFRUN_ALERT_LOG"] + " b," + ConfigurationManager.AppSettings["JCAPS_INTERFACE_INFO"] + " C";
           
                sSqlQuery = sSqlQuery + " WHERE a.identifier=b.identifier AND TO_DATE(SUBSTR(a.cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND A.KEY=C.INTERFACE_KEY(+)";
            if (!string.IsNullOrEmpty(sInterfaceId))
            {
                sSqlQuery = sSqlQuery + " AND a.key='" + sInterfaceId + "'";
            }
            if (!string.IsNullOrEmpty(sExceptionCode))
            {
                sSqlQuery = sSqlQuery + " AND b.exception_code='" + sExceptionCode + "'";
            }
            if (!string.IsNullOrEmpty(sExceptionName))
            {
                sSqlQuery = sSqlQuery + " AND b.exception_name='" + sExceptionName + "'";
            }
            if (!string.IsNullOrEmpty(sExceptionDescription))
            {
                sSqlQuery = sSqlQuery + " AND b.exception_description='" + sExceptionDescription + "'";
            }
            if (!string.IsNullOrEmpty(sProjectName))
            {
                sSqlQuery = sSqlQuery + " AND NVL(C.PROJECT,'UNKNOWN')='" + sProjectName + "'";
            }
            return sSqlQuery;
        }
        private String formQueryAlertInfo(String sProjectName, String sInterfaceId, String sExceptionCode, String sExceptionName, String sExceptionDescription, string sFromDate, string sToDate)
        {
            String sSqlQuery = "SELECT NVL(C.PROJECT,'UNKNOWN') PROJECT,a.key,a.source_system,a.source_application,a.destination_system,b.exception_code,b.exception_name,b.exception_description,SUBSTR(b.exception_message,0,150) exception_message,a.cmsfapi_create_date_time,a.identifier FROM " + ConfigurationManager.AppSettings["CMSFRUN_CME_LOG"] + " a, " + ConfigurationManager.AppSettings["CMSFRUN_ALERT_LOG"] + " b," + ConfigurationManager.AppSettings["JCAPS_INTERFACE_INFO"] + " C";
           
                sSqlQuery = sSqlQuery + " WHERE a.identifier=b.identifier AND TO_DATE(SUBSTR(a.cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND A.KEY=C.INTERFACE_KEY(+)";
           
            if (!string.IsNullOrEmpty(sInterfaceId))
            {
                sSqlQuery = sSqlQuery + " AND a.key='" + sInterfaceId + "'";
            }
            if (!string.IsNullOrEmpty(sExceptionCode))
            {
                sSqlQuery = sSqlQuery + " AND b.exception_code='" + sExceptionCode + "'";
            }
            if (!string.IsNullOrEmpty(sExceptionName))
            {
                sSqlQuery = sSqlQuery + " AND b.exception_name='" + sExceptionName + "'";
            }
            if (!string.IsNullOrEmpty(sExceptionDescription))
            {
                sSqlQuery = sSqlQuery + " AND b.exception_description='" + sExceptionDescription + "'";
            }
            if (!string.IsNullOrEmpty(sProjectName))
            {
                sSqlQuery = sSqlQuery + " AND NVL(C.PROJECT,'UNKNOWN')='" + sProjectName + "'";
            }
            return sSqlQuery;
        }

        private String countQueryReprocessInfo(String sProjectName, String sInterfaceId, String sRequiredAction, string sFromDate, string sToDate)
        {
            String sSqlQuery = "SELECT COUNT(IDENTIFIER) as Rcount FROM " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + " A," + ConfigurationManager.AppSettings["JCAPS_INTERFACE_INFO"] + " B";

            sSqlQuery = sSqlQuery + " WHERE  TO_DATE(SUBSTR(A.CREATE_DATE_TIME,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND A.KEY=B.INTERFACE_KEY(+)";

            if (!string.IsNullOrEmpty(sInterfaceId))
            {
                sSqlQuery = sSqlQuery + " AND A.key='" + sInterfaceId + "'";
            }
            if (!string.IsNullOrEmpty(sProjectName))
            {
                sSqlQuery = sSqlQuery + " AND NVL(B.PROJECT,'UNKNOWN')='" + sProjectName + "'";
            }
            if (!string.IsNullOrEmpty(sRequiredAction))
            {
                if (sRequiredAction.ToUpper() == "EMPTY")
                    sSqlQuery = sSqlQuery + " AND REQUIRED_ACTION IS NULL";
                else
                    sSqlQuery = sSqlQuery + " AND REQUIRED_ACTION='" + sRequiredAction + "'";
            }
            return sSqlQuery;
        }
        private String formQueryReprocessInfo(String sProjectName, String sInterfaceId, String sRequiredAction, string sFromDate, string sToDate)
        {
            String sSqlQuery = "SELECT NVL(B.PROJECT,'UNKNOWN') PROJECT,KEY,IDENTIFIER,CREATE_DATE_TIME,COMPONENT_NAME,SUBSTR(REPROCESS_CONTEXTS,0,100) REPROCESS_CONTEXTS,SUBSTR(REPROCESS_CONTEXT_DESCRIPTIONS,0,100) REPROCESS_CONTEXT_DESCRIPTIONS,REQUIRED_ACTION,TAKEN_ACTION_STATUS,TAKEN_ACTION_DATE_TIME FROM " + ConfigurationManager.AppSettings["CMSFRUN_EAI_REPROCESS_LOG"] + " A," + ConfigurationManager.AppSettings["JCAPS_INTERFACE_INFO"] + " B";

            sSqlQuery = sSqlQuery + " WHERE  TO_DATE(SUBSTR(A.CREATE_DATE_TIME,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD') AND A.KEY=B.INTERFACE_KEY(+)";

            if (!string.IsNullOrEmpty(sInterfaceId))
            {
                sSqlQuery = sSqlQuery + " AND A.key='" + sInterfaceId + "'";
            }
            if (!string.IsNullOrEmpty(sProjectName))
            {
                sSqlQuery = sSqlQuery + " AND NVL(B.PROJECT,'UNKNOWN')='" + sProjectName + "'";
            }
            if (!string.IsNullOrEmpty(sRequiredAction))
            {
                if(sRequiredAction.ToUpper()=="EMPTY")
                    sSqlQuery = sSqlQuery + " AND REQUIRED_ACTION IS NULL";
                else
                sSqlQuery = sSqlQuery + " AND REQUIRED_ACTION='" + sRequiredAction + "'";
            }
            return sSqlQuery;
        }

        private String formDropdownQuery(Boolean bInitFlag, string sFromDate, string sToDate,int info)
        {
            String sSqlQuery = string.Empty;
            if (info==1)
                sSqlQuery = countQuery(false,null,null,null,sFromDate,sToDate).Replace("COUNT(NVL(C.PROJECT,'UNKNOWN')) Rcount", "<Field_Replace>");
            else if (info == 2)
                sSqlQuery = countQueryAlertInfo(null, null, null, null, null, sFromDate, sToDate).Replace("COUNT(NVL(C.PROJECT,'UNKNOWN')) PROJECT", "<Field_Replace>");
            else if (info == 3)
                sSqlQuery = countQueryReprocessInfo(null, null, null, sFromDate, sToDate).Replace("COUNT(IDENTIFIER) as Rcount", "<Field_Replace>");           

            return sSqlQuery;
        }

        public List<TransactionAlertInfo> GetTransactionAlertInfo(String sProjectName, String sInterfaceId, String sExceptionCode, String sExceptionName, String sExceptionDescription, string sFromDate, string sToDate, int fromRecord, int toRecord, string Orderby)
        {
            List<TransactionAlertInfo> transactionAlertInfos = new List<TransactionAlertInfo>();
            try
            {
                string _formQuery = formQueryAlertInfo(sProjectName, sInterfaceId, sExceptionCode, sExceptionName, sExceptionDescription, sFromDate, sToDate);
                _formQuery = _formQuery+" " + Orderby;
                string _countQuery = countQueryAlertInfo(sProjectName, sInterfaceId, sExceptionCode, sExceptionName, sExceptionDescription, sFromDate, sToDate); ;
                _formQuery = _formQuery.Replace("SELECT", "SELECT (" + _countQuery + ") rcount ,");
                string sqlPagingQuery = "SELECT* FROM(SELECT A.*, rownum rn FROM(" + _formQuery + ") A WHERE rownum <= " + toRecord + ") WHERE rn >= " + fromRecord;
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                OracleConnection conn = new OracleConnection(ConnectionString);
                conn.Open();
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;
                cmd.CommandText = sqlPagingQuery;
                using (OracleDataReader odr = cmd.ExecuteReader())
                {
                    while (odr.Read())
                    {
                        TransactionAlertInfo transaction = new TransactionAlertInfo();
                        transaction.Rcount = Convert.ToInt32(odr.GetValue(0));
                        transaction.PROJECT = Convert.ToString(odr.GetValue(1));
                        transaction.INTERFACE_ID = Convert.ToString(odr.GetValue(2));
                        transaction.SOURCE_SYSTEM = Convert.ToString(odr.GetValue(3));
                        transaction.SOURCE_APPLICATION = Convert.ToString(odr.GetValue(4));
                        transaction.TARGET_SYSTEM = Convert.ToString(odr.GetValue(5));
                        transaction.EXCEPTION_CODE = Convert.ToString(odr.GetValue(6));
                        transaction.EXCEPTION_NAME = Convert.ToString(odr.GetValue(7));
                        transaction.EXCEPTION_DESCRIPTION = Convert.ToString(odr.GetValue(8));
                        transaction.EXCEPTION_MESSAGE = Convert.ToString(odr.GetValue(9));
                        transaction.CMSFAPI_CREATE_DATE_TIME = Convert.ToString(odr.GetValue(10));
                        transaction.IDENTIFIER = Convert.ToString(odr.GetValue(11));
                        transactionAlertInfos.Add(transaction);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return transactionAlertInfos;
        }

        public Dictionary<string,string> LoadDropdowns(string sFromDate, string sToDate)
        {
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            keyValuePairs["Exception_Code"] = getDropdownList(sFromDate, sToDate, "exception_code");
            keyValuePairs["Exception_Name"] = getDropdownList(sFromDate, sToDate, "exception_name");
            keyValuePairs["Exception_Description"] = getDropdownList(sFromDate, sToDate, "exception_description");
            return keyValuePairs;
        }
        private string getDropdownList(string sFromDate, string sToDate,string field)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                string sqlQuery = "SELECT DISTINCT b."+ field + " FROM " + ConfigurationManager.AppSettings["CMSFRUN_CME_LOG"] + " a, " + ConfigurationManager.AppSettings["CMSFRUN_ALERT_LOG"] + " b WHERE a.identifier=b.identifier AND a.log_warn_alert='ALERT' AND TO_DATE(SUBSTR(cmsfapi_create_date_time,0,10),'YYYY-MM-DD') BETWEEN TO_DATE('" + sFromDate + "','YYYY-MM-DD') AND TO_DATE('" + sToDate + "','YYYY-MM-DD')";
               
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                OracleConnection conn = new OracleConnection(ConnectionString);
                conn.Open();
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;
                cmd.CommandText = sqlQuery;
                using (OracleDataReader odr = cmd.ExecuteReader())
                {
                    while (odr.Read())
                    {
                        sb.Append("<option value='" + Convert.ToString(odr.GetValue(0)) + "'>" + Convert.ToString(odr.GetValue(0)) + "</option>");
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return sb.ToString();
        }

        public List<TransactionReprocessInfo> GetTransactionReprocessInfo(string sProjectName, string sInterfaceId, string sRequiredAction, string sFromDate, string sToDate, int fromRecord, int toRecord, string Orderby)
        {
            List<TransactionReprocessInfo> transactionReprocessInfos = new List<TransactionReprocessInfo>();
            try
            {
                string _formQuery = formQueryReprocessInfo(sProjectName, sInterfaceId, sRequiredAction, sFromDate, sToDate);
                _formQuery = _formQuery+" " + Orderby;
                string _countQuery = countQueryReprocessInfo(sProjectName, sInterfaceId, sRequiredAction, sFromDate, sToDate); 
                _formQuery = _formQuery.Replace("SELECT", "SELECT (" + _countQuery + ") rcount ,");
                string sqlPagingQuery = "SELECT* FROM(SELECT A.*, rownum rn FROM(" + _formQuery + ") A WHERE rownum <= " + toRecord + ") WHERE rn >= " + fromRecord;
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                OracleConnection conn = new OracleConnection(ConnectionString);
                conn.Open();
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;
                cmd.CommandText = sqlPagingQuery;
                using (OracleDataReader odr = cmd.ExecuteReader())
                {
                    while (odr.Read())
                    {
                        TransactionReprocessInfo transaction = new TransactionReprocessInfo();
                        transaction.Rcount = Convert.ToInt32(odr.GetValue(0));
                        transaction.PROJECT = Convert.ToString(odr.GetValue(1));
                        transaction.INTERFACE_ID = Convert.ToString(odr.GetValue(2));
                        transaction.IDENTIFIER = Convert.ToString(odr.GetValue(3));
                        transaction.CREATED_DATE_TIME = Convert.ToString(odr.GetValue(4));                                             
                        transaction.COMPONENT_NAME = Convert.ToString(odr.GetValue(5));
                        transaction.REPROCESS_CONTEXT = Convert.ToString(odr.GetValue(6));
                        transaction.REPROCESS_CONTEXT_DESC = Convert.ToString(odr.GetValue(7));
                        transactionReprocessInfos.Add(transaction);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return transactionReprocessInfos;
        }
    }
}
