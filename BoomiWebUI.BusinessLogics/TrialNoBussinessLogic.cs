using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Models;
using Oracle.DataAccess.Client;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.BusinessLogics
{

    public interface ITrialNoBussinessLogic
    {
       List<TrialNo> GetTrailNoData(string identifier);

    }
    public class TrialNoBussinessLogic : ITrialNoBussinessLogic
    {
        public List<TrialNo> GetTrailNoData(string identifier)
        {
            //List<CDSFields> lstFields = new List<CDSFields>();
            List<TrialNo> lstTrialNo = null;
            try
            {
                //Check a AD account 


                lstTrialNo = new List<TrialNo>();
                //when you want to check any perticlur interface key just comment line no from 27 to 62 and uncomment line no 26
                //lstInterface.Add(new MesReprting { InterfaceKey = "Morocco_Tetouan_Backflush_IPG" });

                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    OracleCommand cmd1 = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";
                    string whereclause = returnwhereclause(identifier);
                    sSQLQuery = "select IDENTIFIER,KEY,TRANSACTION_ID,MES_ID,TRANSACTION_IN_TIME,MES_PAYLOAD from  EAICMSF01.MES_REQ_RES_DATA_BOOMI_BKP where identifier like " + whereclause;

                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    DataTable Dt = myDS.Tables[0];
                    if (Dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < Dt.Rows.Count; i++)
                        {
                            var fListObject = new TrialNo();
                            fListObject.IDENTIFIER = Convert.ToInt32(Dt.Rows[i]["IDENTIFIER"]);
                            fListObject.KEY = Dt.Rows[i]["KEY"].ToString();
                            fListObject.TRANSACTION_ID = Dt.Rows[i]["TRANSACTION_ID"].ToString();
                            fListObject.MES_ID = Dt.Rows[i]["MES_ID"].ToString();
                            fListObject.TRANSACTION_IN_TIME = Dt.Rows[i]["TRANSACTION_IN_TIME"].ToString();
                            //fListObject.TRANSACTION_OUT_TIME = Dt.Rows[i]["TRANSACTION_OUT_TIME"].ToString();
                            //fListObject.REQUEST_PAYLOAD = Dt.Rows[i]["REQUEST_PAYLOAD"].ToString();
                            //fListObject.RESPONSE_PAYLOAD = Dt.Rows[i]["RESPONSE_PAYLOAD"].ToString();
                            //fListObject.STATUS = Dt.Rows[i]["STATUS"].ToString();
                            //fListObject.FLAG = Dt.Rows[i]["FLAG"].ToString();
                            //fListObject.REPROCESS_CONTEXTS = Dt.Rows[i]["REPROCESS_CONTEXTS"].ToString();
                            //fListObject.EXCEPTION_CODE = Dt.Rows[i]["EXCEPTION_CODE"].ToString();
                            //fListObject.EXCEPTION_NAME = Dt.Rows[i]["EXCEPTION_NAME"].ToString();
                            //fListObject.EXCEPTION_DESCRIPTION = Dt.Rows[i]["EXCEPTION_DESCRIPTION"].ToString();
                            //fListObject.REPROCESS_JMS_DESTINATION = Dt.Rows[i]["REPROCESS_JMS_DESTINATION"].ToString();
                            //fListObject.MSG_SELECTOR_TARGET_VALUE = Dt.Rows[i]["MSG_SELECTOR_TARGET_VALUE"].ToString();
                            fListObject.MES_PAYLOAD = Dt.Rows[i]["MES_PAYLOAD"].ToString();

                            lstTrialNo.Add(fListObject);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstTrialNo;
        }

        public string returnwhereclause(string identifier)
        {
            string whereclause = "";
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    OracleCommand cmd1 = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";
                   


                    sSQLQuery = "select chr(39) || '%' || replace(substr(MES_PAYLOAD,INSTR(MES_PAYLOAD,'|',1,3)+1,LENGTH(MES_PAYLOAD)),',','%' || chr(39) || ' OR ' || ' MES_PAYLOAD ' || ' like ' || chr(39) || '%') || '%' || chr(39)as a1  from EAICMSF01.MES_REQ_RES_DATA_BOOMI_BKP where identifier = " + identifier + "";
                    
                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    DataTable Dt = myDS.Tables[0];
                    whereclause = Dt.Rows[0]["a1"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return whereclause;
        }
    }
}
