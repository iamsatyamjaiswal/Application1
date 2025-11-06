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
    public interface IMESReportingAccessBussinessLogic
    {
        List<MesReportingAccess> GetInterfaceList(string cdsid);
        List<MesReportingAccess> GetInterfaceListfornocds();
        int SaveInterfaceList(string cdsid, string interfaceIds);
        bool GetUserRole(string cdsid);
    }
    public class MESReportingAccessBussinessLogic : IMESReportingAccessBussinessLogic
    {
        static string sDomain = ConfigurationManager.AppSettings["sDomain"];  //AD IP replacement 136.18.20.109 
        static string sDefaultRootOU = ConfigurationManager.AppSettings["sDefaultRootOU"];
        static string sServiceUser = ConfigurationManager.AppSettings["AdUserName"];
        static string sServicePassword = CommonFunction.DecryptString(ConfigurationManager.AppSettings["AdUserPassword"]);

        //public List<CDSFields> GetAdData(string cdsid)
        //{

        //    List<CDSFields> lstFields = new List<CDSFields>();
        //    try
        //    {
        //        string sPath = "LDAP://" + sDomain + "/" + sDefaultRootOU;
        //        DirectoryEntry de = new DirectoryEntry(sPath, sServiceUser, sServicePassword, AuthenticationTypes.Secure);
        //        DirectorySearcher ds = new DirectorySearcher(de);

        //        string qry = string.Format("(&(objectCategory=person)(sAMAccountName={0}))", cdsid);
        //        ds.Filter = qry;
        //        ds.Sort.PropertyName = "CN";
        //        SearchResult sr = ds.FindOne();
        //        if (sr != null)
        //        {
        //            lstFields.Add(new CDSFields { FieldText = "name", FieldValue = "SKUMAR37" });
        //        }

        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //    return lstFields;
        //}
        public List<MesReportingAccess> GetInterfaceList(string cdsid)
        {
            List<CDSFields> lstFields = new List<CDSFields>();
            List<MesReportingAccess> lstInterface = null;
            try
            {
                //Check a AD account 

                //string sPath = "LDAP://" + sDomain + "/" + sDefaultRootOU;
                //DirectoryEntry de = new DirectoryEntry(sPath, sServiceUser, sServicePassword, AuthenticationTypes.Secure);
                //DirectorySearcher ds = new DirectorySearcher(de);

                //string qry = string.Format("(&(objectCategory=person)(sAMAccountName={0}))", cdsid);
                //ds.Filter = qry;
                //ds.Sort.PropertyName = "CN";
                //SearchResult sr = ds.FindOne();
                string sPath = "LDAP://" + sDomain + "/" + sDefaultRootOU;
                DirectoryEntry de = new DirectoryEntry(sPath, sServiceUser, sServicePassword, AuthenticationTypes.Secure);
                //  DirectorySearcher ds = new DirectorySearcher(de); string qry = string.Format("(&(objectCategory=person)(sAMAccountName={0}))", CDSID);
                System.DirectoryServices.DirectorySearcher mySearcher1 = new System.DirectoryServices.DirectorySearcher(de);
                mySearcher1 = new System.DirectoryServices.DirectorySearcher(de);

                mySearcher1.Filter = "(samaccountname=" + cdsid + ")";

                mySearcher1.Sort.PropertyName = "CN";
                SearchResult sr = mySearcher1.FindOne();
                if (sr != null)
                {
                    lstInterface = new List<MesReportingAccess>();
                    //when you want to check any perticlur interface key just comment line no from 27 to 62 and uncomment line no 26
                    //lstInterface.Add(new MesReprting { InterfaceKey = "Morocco_Tetouan_Backflush_IPG" });

                    string ConnectionString = CommonFunction.GetOracleConnectionString();
                    using (OracleConnection conn = new OracleConnection(ConnectionString))
                    {
                        conn.Open();
                        OracleCommand cmd = new OracleCommand();
                        cmd.Connection = conn;

                        string sSQLQuery = "";


                        sSQLQuery = "select * from EAICMSF01.user_interface Infr ,EAICMSF01.InterfaceMaster  Infm where LOWER(Infr.CDSID)='" + cdsid.ToLower() + "' and  Infr.Interfaceid = Infm.ID(+)";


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
                                lstInterface.Add(new MesReportingAccess
                                {
                                    InterfaceKey = Dt.Rows[i]["INTERFACE"].ToString(),
                                    ID = Convert.ToInt32(Dt.Rows[i]["INTERFACEID"]),
                                });
                            }
                        }
                        //    else
                        //    {
                        //        //conn.Open();
                        //        OracleCommand cmd1 = new OracleCommand();
                        //        cmd1.Connection = conn;

                        //       string sSQLQuery1 = "";

                        //       sSQLQuery1 = "select * from EAICMSF01.InterfaceMaster";

                        //        cmd1.CommandText = sSQLQuery1;
                        //        OracleDataAdapter da1 = new OracleDataAdapter(cmd1);
                        //        DataSet myDS1 = new DataSet();
                        //        da1.Fill(myDS1);
                        //        string cnt1 = myDS1.Tables.Count.ToString();
                        //        DataTable Dt1 = myDS1.Tables[0];
                        //        for (int i = 0; i < Dt1.Rows.Count; i++)
                        //        {
                        //            lstInterface.Add(new MesReportingAccess
                        //            {
                        //                InterfaceKey = Dt1.Rows[i]["INTERFACE"].ToString(),

                        //            });
                        //        }
                        //}
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstInterface;
        }

        public List<MesReportingAccess> GetInterfaceListfornocds()
        {
            List<CDSFields> lstFields = new List<CDSFields>();
            List<MesReportingAccess> MasterlstInterface = new List<MesReportingAccess>();
            try
            {

                string ConnectionString = CommonFunction.GetOracleConnectionString();
                using (OracleConnection conn = new OracleConnection(ConnectionString))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";

                    sSQLQuery = "select * from EAICMSF01.InterfaceMaster";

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
                            MasterlstInterface.Add(new MesReportingAccess
                            {
                                InterfaceKey = Dt.Rows[i]["INTERFACE"].ToString(),
                                ID= Convert.ToInt32(Dt.Rows[i]["ID"]),

                            });
                        }
                    }
                }



            }
            catch (Exception ex)
            {

                throw ex;
            }
            return MasterlstInterface;
        }

        public int SaveInterfaceList(string cdsid, string interfaceIds)
        {

            try
            {
                //Check a AD account 
                string sPath = "LDAP://" + sDomain + "/" + sDefaultRootOU;
                DirectoryEntry de = new DirectoryEntry(sPath, sServiceUser, sServicePassword, AuthenticationTypes.Secure);
                DirectorySearcher ds = new DirectorySearcher(de);

                string qry = string.Format("(&(objectCategory=person)(sAMAccountName={0}))", cdsid);
                ds.Filter = qry;
                ds.Sort.PropertyName = "CN";
                SearchResult sr = ds.FindOne();
                if (sr != null)
                {
                    string ConnectionString = CommonFunction.GetOracleConnectionString();
                    using (OracleConnection conn = new OracleConnection(ConnectionString))
                    {
                        conn.Open();
                        OracleCommand cmd = new OracleCommand();
                        cmd.Connection = conn;

                        string sSQLQuery = "";


                        sSQLQuery = "SELECT COUNT(1) FROM EAICMSF01.user_interface where CDSID='" + cdsid + "'";

                        cmd.CommandText = sSQLQuery;

                        int rowCount = Convert.ToInt32(cmd.ExecuteScalar());
                        if (rowCount == 0 && string.IsNullOrEmpty(interfaceIds))
                            return -102;

                        sSQLQuery = "DELETE FROM EAICMSF01.user_interface where CDSID='" + cdsid + "'";

                        cmd.CommandText = sSQLQuery;

                        int deletedIdsCount = cmd.ExecuteNonQuery();

                        if (!string.IsNullOrEmpty(interfaceIds))
                        {

                            cmd.CommandText = "INSERT INTO EAICMSF01.user_interface(INTERFACEID,CDSID) SELECT ID,'" + cdsid + "' FROM EAICMSF01.InterfaceMaster WHERE ID IN(" + interfaceIds + ")";
                            return cmd.ExecuteNonQuery();
                        }
                        else
                            return deletedIdsCount;
                    }
                }
                else
                    return -101;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool GetUserRole(string cdsid)
        {
            bool role = false;
            try
            {
                    string ConnectionString = CommonFunction.GetOracleConnectionString();
                    using (OracleConnection conn = new OracleConnection(ConnectionString))
                    {
                        conn.Open();
                        OracleCommand cmd = new OracleCommand();
                        cmd.Connection = conn;
                        string sSQLQuery = "";
            
                        sSQLQuery = "select * from EAICMSF01.Silas_UserMaster_BOOMI where CDSID = '" + cdsid + "'";
                        cmd.CommandText = sSQLQuery;
                        OracleDataAdapter da = new OracleDataAdapter(cmd);
                        DataSet myDS = new DataSet();
                        da.Fill(myDS);
                        string cnt = myDS.Tables.Count.ToString();
                        DataTable Dt = myDS.Tables[0];
                        if (Dt.Rows.Count > 0)
                        {
                            role = true;
                        }
                    }
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return role;
        }
    }
}
