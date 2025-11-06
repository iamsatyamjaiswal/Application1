using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Models;
using BoomiWebUI.Models.MesReporting;
using BoomiWebUI.Models.MesReporting.DTOs;
using BoomiWebUI.Models.MesReporting.Payloads;
using BoomiWebUI.Models.MesReporting.Reports;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;

namespace BoomiWebUI.BusinessLogics
{
    public interface IMESReportingBussinessLogic
    {
        List<MesReprting> GetInterfaceList(string cdsid);
        List<MesReprting> GetSiteList(string interfaceval);
        DataTable GetMESRecords(string Query, string key);
    }
    public class MESReportingBussinessLogic : IMESReportingBussinessLogic
    {
        public List<MesReprting> GetInterfaceList(string cdsid)
        {
            List<MesReprting> lstInterface = new List<MesReprting>();
            //when you want to check any perticlur interface key just comment line no from 27 to 62 and uncomment line no 26
            //lstInterface.Add(new MesReprting { InterfaceKey = "SerialLabel_SALCEDA_IPG" });
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";


                    sSQLQuery = "select * from EAICMSF01.user_interface Infr ,EAICMSF01.InterfaceMaster  Infm where Infr.CDSID='" + cdsid + "' and  Infr.Interfaceid = Infm.ID(+)";


                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    DataTable Dt = myDS.Tables[0];
                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {
                        lstInterface.Add(new MesReprting
                        {
                            InterfaceKey = Dt.Rows[i]["INTERFACE"].ToString(),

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

        public List<MesReprting> GetSiteList(string interfaceval)
        {
            List<MesReprting> lstSite = new List<MesReprting>();
            try
            {
                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";


                    sSQLQuery = "SELECT SITE_LIST from EAIDATA01.MES_ETL_REPORT_REF WHERE INTERFACE_KEY='"+interfaceval+"'";


                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    DataTable Dt = myDS.Tables[0];
                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {
                        lstSite.Add(new MesReprting
                        {
                            PlanName = Dt.Rows[i]["SITE_LIST"].ToString(),

                        });
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return lstSite;
        }

        public DataTable GetMESRecords(string Query, string key)
        {

            string ConnectionString = CommonFunction.GetOracleConnectionString();
            string ConnectionStringSAP = CommonFunction.GetOracleConnectionStringSap();

            List<Reprocess_Log> dataModels = GetDBData(ConnectionString, Query);
            List<Reprocess_Log> dataModelsSAP = GetDBData(ConnectionStringSAP, Query);

            DataTable DT_EAIPD = new DataTable();
            DataTable DT_SAPPD = new DataTable();
            if (key.Contains("CockpitBackflush"))
            {
                if (dataModels.Count>0)
                {
                    List<MES_Report_CockpitBackflush> finalData = CommonMesReport.GetFinalReportCockpitBackflush(dataModels);
                    DT_EAIPD = finalData.ToDataTable();
                }
                if(dataModelsSAP.Count > 0)
                {
                    List<MES_Report_CockpitBackflush> finalDataSAP = CommonMesReport.GetFinalReportCockpitBackflush(dataModelsSAP);
                    DT_SAPPD = finalDataSAP.ToDataTable();
                }
            }
            else if (key.Contains("BackflushScrap"))
            {
                if (dataModels.Count > 0)
                {
                    List<MES_Report_CockpitBackflush> finalData = CommonMesReport.GetFinalReportCockpitBackflush(dataModels);
                    DT_EAIPD = finalData.ToDataTable();
                }
                if (dataModelsSAP.Count > 0)
                {
                    List<MES_Report_CockpitBackflush> finalDataSAP = CommonMesReport.GetFinalReportCockpitBackflush(dataModelsSAP);
                    DT_SAPPD = finalDataSAP.ToDataTable();
                }
            }

            else if (key.Contains("SerialLabel"))
            {
                if (dataModels.Count > 0)
                {
                    List<MES_Report_CockpitBackflush> finalData = CommonMesReport.GetFinalReportCockpitBackflush(dataModels);
                    DT_EAIPD = finalData.ToDataTable();
                }
                if (dataModelsSAP.Count > 0)
                {
                    List<MES_Report_CockpitBackflush> finalDataSAP = CommonMesReport.GetFinalReportCockpitBackflush(dataModelsSAP);
                    DT_SAPPD = finalDataSAP.ToDataTable();
                }
            }

            DataTable dt = new DataTable();
            dt.Merge(DT_EAIPD);
            dt.Merge(DT_SAPPD);
            return dt;
        }

        public static List<Reprocess_Log> GetDBData(string connectionString, string query)
        {
            string ConnectionString = CommonFunction.GetOracleConnectionString();
            List<Reprocess_Log> dataModels = new List<Reprocess_Log>();

            using (OracleConnection connection = new OracleConnection(connectionString))
            {
                OracleCommand command = new OracleCommand(query, connection);
                connection.Open();
                using (OracleDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Read only the specific columns that map to your model
                        Reprocess_Log model = new Reprocess_Log
                        {
                            Identifier = reader.IsDBNull(reader.GetOrdinal("IDENTIFIER"))
                            ? 0 : reader.GetInt32(reader.GetOrdinal("IDENTIFIER")), // Use default 0 or handle appropriately

                            Key = reader.IsDBNull(reader.GetOrdinal("KEY"))
                            ? string.Empty : reader.GetString(reader.GetOrdinal("KEY")),

                            TransactionId = reader.IsDBNull(reader.GetOrdinal("TRANSACTIONID"))
                            ? string.Empty : reader.GetString(reader.GetOrdinal("TRANSACTIONID")),

                            CreateDateTime = reader.IsDBNull(reader.GetOrdinal("CREATE_DATE_TIME"))
                            ? string.Empty : reader.GetString(reader.GetOrdinal("CREATE_DATE_TIME")),

                            ReprocessContextDescription = reader.IsDBNull(reader.GetOrdinal("REPROCESS_CONTEXT_DESCRIPTIONS"))
                            ? string.Empty : reader.GetString(reader.GetOrdinal("REPROCESS_CONTEXT_DESCRIPTIONS")),

                            RequiredAction = reader.IsDBNull(reader.GetOrdinal("REQUIRED_ACTION"))
                            ? string.Empty : reader.GetString(reader.GetOrdinal("REQUIRED_ACTION")),

                            TakenActionStatus = reader.IsDBNull(reader.GetOrdinal("TAKEN_ACTION_STATUS"))
                            ? string.Empty : reader.GetString(reader.GetOrdinal("TAKEN_ACTION_STATUS")),

                            REPROCESS_REQUEST_MESSAGE = reader.IsDBNull(reader.GetOrdinal("REPROCESS_REQUEST_MESSAGE"))
                            ? string.Empty : reader.GetString(reader.GetOrdinal("REPROCESS_REQUEST_MESSAGE")) // Handle XML

                            
                        };
                        model.DeserializePayload();
                        dataModels.Add(model);
                    }
                }
            }
            return dataModels;
        }


        //public DataTable GetMESRecord1(string Query)
        //{

        //    string ConnectionString = CommonFunction.GetOracleConnectionString();
        //    string ConnectionStringSAP = CommonFunction.GetOracleConnectionStringSap();

        //    var dataModels = GetDBData(ConnectionString, Query);
        //    var dataModelsSAP = GetDBData(ConnectionStringSAP, Query);

        //    List<MES_Report_CockpitBackflush> finalData = CommonMesReport.GetFinalReportCockpitBackflush(dataModels);
        //    List<MES_Report_CockpitBackflush> finalDataSAP = CommonMesReport.GetFinalReportCockpitBackflush(dataModelsSAP);

        //    DataTable dt = new DataTable();

        //    DataTable DT_EAIPD = finalData.ToDataTable();
        //    DataTable DT_SAPPD = finalDataSAP.ToDataTable();

        //    dt.Merge(DT_EAIPD);
        //    dt.Merge(DT_SAPPD);
        //    return dt;
        //}


        //public static List<Reprocess_Log_CockpitBackflush> GetDBData(string connectionString, string query)
        //{
        //    string ConnectionString = CommonFunction.GetOracleConnectionString();
        //    List<Reprocess_Log_CockpitBackflush> dataModels = new List<Reprocess_Log_CockpitBackflush>();

        //    using (OracleConnection connection = new OracleConnection(connectionString))
        //    {
        //        OracleCommand command = new OracleCommand(query, connection);
        //        connection.Open();
        //        using (OracleDataReader reader = command.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                // Read only the specific columns that map to your model
        //                Reprocess_Log_CockpitBackflush model = new Reprocess_Log_CockpitBackflush
        //                {
        //                    Identifier = reader.IsDBNull(reader.GetOrdinal("IDENTIFIER"))
        //                    ? 0 : reader.GetInt32(reader.GetOrdinal("IDENTIFIER")), // Use default 0 or handle appropriately

        //                    Key = reader.IsDBNull(reader.GetOrdinal("KEY"))
        //                    ? string.Empty : reader.GetString(reader.GetOrdinal("KEY")),

        //                    TransactionId = reader.IsDBNull(reader.GetOrdinal("TRANSACTIONID"))
        //                    ? string.Empty : reader.GetString(reader.GetOrdinal("TRANSACTIONID")),

        //                    CreateDateTime = reader.IsDBNull(reader.GetOrdinal("CREATE_DATE_TIME"))
        //                    ? string.Empty : reader.GetString(reader.GetOrdinal("CREATE_DATE_TIME")),

        //                    ReprocessContextDescription = reader.IsDBNull(reader.GetOrdinal("REPROCESS_CONTEXT_DESCRIPTIONS"))
        //                    ? string.Empty : reader.GetString(reader.GetOrdinal("REPROCESS_CONTEXT_DESCRIPTIONS")),

        //                    RequiredAction = reader.IsDBNull(reader.GetOrdinal("REQUIRED_ACTION"))
        //                    ? string.Empty : reader.GetString(reader.GetOrdinal("REQUIRED_ACTION")),

        //                    TakenActionStatus = reader.IsDBNull(reader.GetOrdinal("TAKEN_ACTION_STATUS"))
        //                    ? string.Empty : reader.GetString(reader.GetOrdinal("TAKEN_ACTION_STATUS")),

        //                    REPROCESS_REQUEST_MESSAGE = reader.IsDBNull(reader.GetOrdinal("REPROCESS_REQUEST_MESSAGE"))
        //                    ? string.Empty : reader.GetString(reader.GetOrdinal("REPROCESS_REQUEST_MESSAGE")) // Handle XML

        //                };

        //                // Deserialize the XML to the Payload object
        //                XML_CockpitBackflush completePayload = Reprocess_Log_CockpitBackflush.DeserializeXml<XML_CockpitBackflush>(model.REPROCESS_REQUEST_MESSAGE);


        //                model.Payload = new XML_CockpitBackflush_DTO
        //                {
        //                    MES_ID = completePayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].LMesid,
        //                    DOMAIN = completePayload.Payload.Envelope.Body.RecordBackflush.DsSessionContext.TtContext[0].PropertyValue,
        //                    SITE = completePayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.Site,
        //                    PART_NO = completePayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].Part,
        //                    SHIFT = completePayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.Shift,
        //                    QTY = completePayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].QtyProc,
        //                    LINE = completePayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].Line // Deserialize the XML
        //                };

        //                // Add the model to the list
        //                dataModels.Add(model);
        //            }
        //        }
        //    }

        //    return dataModels;
        //}



        //public DataTable GetMESRecords(string Query)
        //{

        //    string ConnectionString = CommonFunction.GetOracleConnectionString();

        //    DataTable dt = new DataTable();

        //    DataTable DT_EAIPD=   GetMesReportEAIPD(Query);
        //    DataTable DT_SAPPD = GetMESReportSAPPD(Query);

        //    dt.Merge(DT_EAIPD);
        //    dt.Merge(DT_SAPPD);
        //    return dt;
        //}


        public DataTable GetMesReportEAIPD(string Query)
        {
            string ConnectionString = CommonFunction.GetOracleConnectionString();
            DataTable dt = new DataTable();
            try
            {
                //string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection con = new OracleConnection(ConnectionString))
                {
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = con;
                    //con.Open();
                    cmd.CommandText = Query;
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
        public DataTable GetMESReportSAPPD(string Query)
        {
            string ConnectionString = CommonFunction.GetOracleConnectionStringSap();
            DataTable dt = new DataTable();
            try
            {
                //string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection con = new OracleConnection(ConnectionString))
                {
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = con;
                    //con.Open();
                    cmd.CommandText = Query;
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

    }
}
