/*-----------------------------------------------------------------
File Name       :  CommonFunction.cs
Created By      :  Navin Kumar  
Created on      :  Sep-2017
Revision History:  
------------------------------------------------------------------*/
using BoomiWebUI.Infrastructure.Framework;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using BoomiWebUI.DataObject;
using BoomiWebUI.Models;
using Newtonsoft.Json;
using System.Net.Mail;
using System.DirectoryServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Text.RegularExpressions;

namespace BoomiWebUI.Infrastructure.Common
{
    /// <summary>
    /// used for common function functionality.
    /// </summary>
    public class CommonFunction
    {/// <summary>
     /// return height
     /// </summary>
     /// <param name="noOfHeaderRows"></param>
     /// <param name="addjustmentFactor"></param>
     /// <returns></returns>
     /// 

        private static string conString = GetConnectionString();

        public static string GetConnectionString()
        {//ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString
            string strCon = ConfigurationManager.ConnectionStrings["SecuirtyDB"].ConnectionString;
            //strCon = Cryptography.Decrypt(strCon, "Pas5pr@se", "s@1tValue", "MD5", 2, "@1B2c3D4e5F6g7H8", 256);
            return strCon;
        }
        public static string GetOracleConnectionString()
        {
            string stroracleCon = ConfigurationManager.ConnectionStrings["JcapsDB"].ConnectionString;
   
            return stroracleCon;
        }
        public static string GetOracleConnectionStringSap()
        {
            string stroracleCon = ConfigurationManager.ConnectionStrings["BoomiSAPDB"].ConnectionString;

            return stroracleCon;
        }

        /*enum for role master*/
        public enum AdminRoles
        {
            WebUI_Administrators = 1, Mes_Reporting_User = 2, Business_user = 3 ,Boomi_Support=4
        }

        /*To log the SSRT Transactions*/
        public static void logTransaction(string Trans_type, string CDSID, string SA, string status)
        {
            try
            {
                using (SqlHelper con = new SqlHelper(GetConnectionString()))
                {

                    SqlParameter[] oParams = new SqlParameter[4];
                    oParams[0] = new SqlParameter("@CDSID", CDSID);
                    oParams[1] = new SqlParameter("@TRANSACTION_TYPE", Trans_type);
                    oParams[2] = new SqlParameter("@SUBMITTER", SA);
                    oParams[3] = new SqlParameter("@STATUS", status);
                    con.ExecuteNonQuery("SPR_ssrtTransactionLog", ref oParams);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /*To log the SILAS Transactions*/
     

        /*To Send mail for the transactions */
        public static void Mail_Send(Mail_Send mailInfo)
        {
            string strEmailAddressTo;
            if (string.Equals(mailInfo.MAIL_ADDRESS, mailInfo.ALTERNATE_EMAIL, StringComparison.OrdinalIgnoreCase))
            {
                strEmailAddressTo = mailInfo.MAIL_ADDRESS;
            }
            else
            {
                strEmailAddressTo = mailInfo.MAIL_ADDRESS + "," + mailInfo.ALTERNATE_EMAIL;
            }


            string strEmailAddressFrom = mailInfo.FROM_ADDRESS;

            SmtpClient Client = default(SmtpClient);

            //1) Create the mail message instance 
            MailMessage mm = new MailMessage();

            mm.From = new MailAddress(strEmailAddressFrom);

            string[] Multi = strEmailAddressTo.Split(',');

            foreach (string multiEmailId in Multi)
            {
                if (!string.IsNullOrEmpty(multiEmailId))
                {
                    mm.To.Add(new MailAddress(multiEmailId));
                }

            }

            //2) Assign the Mail Message's Properties
            // Subject
            mm.Subject = mailInfo.Subject;

            //3) Body
            mm.Body = "<br>" + mailInfo.Message_Body;
            mm.IsBodyHtml = true;

            //4) Create the SMTP Client Object 
            //Client = new SmtpClient("reydelsmtp.reydel.com");


            Client = new SmtpClient(ConfigurationManager.AppSettings["SmtpClient"]);
            Client.DeliveryMethod = SmtpDeliveryMethod.Network;



            //5) Send the mail message (will use the web.config settings) 
            Client.Send(mm);


        }

        /*TO check user is european with Btype*/
        public static RegisterData isEuropean(string CDSID)
        {

            try
            {
                using (SqlHelper con = new SqlHelper(GetConnectionString()))
                {
                    RegisterData rgstr = new RegisterData();
                    string HOMECC = "";
                    SqlParameter[] oParams = new SqlParameter[1];
                    oParams[0] = new SqlParameter("@CDSID", CDSID);
                    DataTable dt = con.ExecuteDataTable("SPR_checkUser", ref oParams);
                    if (dt.Rows.Count > 0)
                    {
                        HOMECC = Convert.ToString(dt.Rows[0]["HOMECC"]);
                        rgstr.EMPTYPE = Convert.ToString(dt.Rows[0]["EMPTYPE"]);

                        if (HOMECC == "GBR" || HOMECC == "DEU" || HOMECC == "PRT" || HOMECC == "ESP" || HOMECC == "BEL" ||
                              HOMECC == "HUN" || HOMECC == "POL" || HOMECC == "SVK" || HOMECC == "CZE" || HOMECC == "SWE" || HOMECC == "RUS" || HOMECC == "ZAF")
                        {
                            rgstr.isEurpean_user = true;
                            if (rgstr.EMPTYPE == "B") { rgstr.isEurpean_user_BType = true; }
                        }
                    }
                    return rgstr;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /*To Check CDSID is active or not*/
        public static bool isCdsidActive(string CDSID)
        {
            bool status = false;

            try
            {
                if (!string.IsNullOrEmpty(CDSID))
                {
                    using (SqlHelper con = new SqlHelper(GetConnectionString()))
                    {

                        SqlParameter[] oParams = new SqlParameter[2];
                        oParams[0] = new SqlParameter("@P_Option", 1);
                        oParams[1] = new SqlParameter("@CDSID", CDSID);
                        DataTable dt = con.ExecuteDataTable("SPR_ValidateCDSID", ref oParams);
                        if (dt.Rows.Count > 0)
                        {
                            string dbCDSID = Convert.ToString(dt.Rows[0]["CDSID"]);
                            if (string.Equals(CDSID, dbCDSID, StringComparison.OrdinalIgnoreCase))
                            {
                                status = true;
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return status;
        }

        /*To Check CDSID is active or not for AD account*/
        public static bool CheckAdAccount(string CDSID)
        {
            bool status = false;

            try
            {
                if (!string.IsNullOrEmpty(CDSID))
                {
                    using (SqlHelper con = new SqlHelper(GetConnectionString()))
                    {

                        SqlParameter[] oParams = new SqlParameter[2];
                        oParams[0] = new SqlParameter("@P_Option", 5);
                        oParams[1] = new SqlParameter("@CDSID", CDSID);
                        DataTable dt = con.ExecuteDataTable("SPR_ValidateCDSID", ref oParams);
                        if (dt.Rows.Count > 0)
                        {
                            string dbCDSID = Convert.ToString(dt.Rows[0]["CDSID"]);
                            if (string.Equals(CDSID, dbCDSID, StringComparison.OrdinalIgnoreCase))
                            {
                                status = true;
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return status;
        }

        /*To Check CDSID is active or not for exchange account*/
        public static bool CheckExchangeAccount(string CDSID)
        {
            bool status = false;

            try
            {
                if (!string.IsNullOrEmpty(CDSID))
                {
                    using (SqlHelper con = new SqlHelper(GetConnectionString()))
                    {

                        SqlParameter[] oParams = new SqlParameter[2];
                        oParams[0] = new SqlParameter("@P_Option", 2);
                        oParams[1] = new SqlParameter("@CDSID", CDSID);
                        DataTable dt = con.ExecuteDataTable("SPR_ValidateCDSID", ref oParams);
                        if (dt.Rows.Count > 0)
                        {
                            string dbCDSID = Convert.ToString(dt.Rows[0]["CDSID"]);
                            if (string.Equals(CDSID, dbCDSID, StringComparison.OrdinalIgnoreCase))
                            {
                                status = true;
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return status;
        }

        /*To Check sponsor CDSID is active or not*/
        public static bool isCDSID_SponsorActive(string CDSID)
        {
            bool status = false;
            try
            {
                if (!string.IsNullOrEmpty(CDSID))
                {
                    using (SqlHelper con = new SqlHelper(GetConnectionString()))
                    {
                        SqlParameter[] oParams = new SqlParameter[2];
                        oParams[0] = new SqlParameter("@P_Option", 4);
                        oParams[1] = new SqlParameter("@CDSID", CDSID);
                        DataTable dt = con.ExecuteDataTable("SPR_ValidateCDSID", ref oParams);
                        if (dt.Rows.Count > 0)
                        {
                            string dbSponsor = Convert.ToString(dt.Rows[0]["CDSID"]);
                            if (string.Equals(CDSID, dbSponsor, StringComparison.OrdinalIgnoreCase))
                            {
                                if (Convert.ToString(dt.Rows[0]["EMPTYPE"]) == "S")
                                {
                                    status = true;
                                }

                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return status;
        }

        /*To Check sponsor CDSID is active or not*/
        public static string getEmpType(string CDSID)
        {
            string EMPTYPE = "";
            try
            {
                if (!string.IsNullOrEmpty(CDSID))
                {
                    using (SqlHelper con = new SqlHelper(GetConnectionString()))
                    {
                        SqlParameter[] oParams = new SqlParameter[2];
                        oParams[0] = new SqlParameter("@P_Option", 4);
                        oParams[1] = new SqlParameter("@CDSID", CDSID);
                        DataTable dt = con.ExecuteDataTable("SPR_ValidateCDSID", ref oParams);
                        if (dt.Rows.Count > 0)
                        {
                            string dbCdsid = Convert.ToString(dt.Rows[0]["CDSID"]);
                            if (string.Equals(CDSID, dbCdsid, StringComparison.OrdinalIgnoreCase))
                            {
                                EMPTYPE = Convert.ToString(dt.Rows[0]["EMPTYPE"]);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return EMPTYPE;
        }

        /*To Check Building code is active or not*/
        public static bool isBldgActive(string bldg_code)
        {
            bool status = false;
            try
            {
                if (!string.IsNullOrEmpty(bldg_code))
                {
                    using (SqlHelper con = new SqlHelper(GetConnectionString()))
                    {
                        SqlParameter[] oParams = new SqlParameter[1];
                        oParams[0] = new SqlParameter("@search", bldg_code);
                        DataTable dt = con.ExecuteDataTable("SPR_SelectAllBuildingByName", ref oParams);
                        if (dt.Rows.Count > 0)
                        {
                            if (bldg_code == Convert.ToString(dt.Rows[0]["BLDG_CODE"]))
                            {
                                status = true;
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return status;
        }

        /*To Check company name is active or not*/
        public static bool isCompanyActive(string company)
        {
            bool status = false;
            try
            {
                if (!string.IsNullOrEmpty(company))
                {
                    using (SqlHelper con = new SqlHelper(GetConnectionString()))
                    {
                        SqlParameter[] oParams = new SqlParameter[2];
                        oParams[0] = new SqlParameter("@option", 2);
                        oParams[1] = new SqlParameter("@name", company);
                        DataTable dt = con.ExecuteDataTable("SPR_Admin_SelectCompanyByName", ref oParams);
                        if (dt.Rows.Count > 0)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                string dbCompany = Convert.ToString(row["COMPANY_NAME"]);
                                if (string.Equals(dbCompany, company, StringComparison.OrdinalIgnoreCase))
                                {
                                    status = true;
                                    return status;

                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return status;
        }

        /*To Check division abbrv. is active or not*/
        public static bool isDivisionActive(string division)
        {
            bool status = false;
            try
            {
                if (!string.IsNullOrEmpty(division))
                {
                    using (SqlHelper con = new SqlHelper(GetConnectionString()))
                    {
                        SqlParameter[] oParams = new SqlParameter[1];
                        oParams[0] = new SqlParameter("@Search", division);
                        DataTable dt = con.ExecuteDataTable("SPR_Admin_SelectDivisionByName", ref oParams);
                        if (dt.Rows.Count > 0)
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                string dbDivision = Convert.ToString(row["DIVABBR"]);
                                if (string.Equals(dbDivision, division, StringComparison.OrdinalIgnoreCase))
                                {
                                    status = true;
                                    return status;

                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return status;
        }

        ///*To update the fields in AD*/


        /*---AD file creation as per condition---*/
       

        // Create .upd file for update record in Active directory
    


        //To list the user details(for ad file creation)
    

        //TO list the buliding details
     

        // Create .Vist.. file for update exchange record in Active directory
    

        public static string getHheight(int noOfHeaderRows, int addjustmentFactor)
        {
            //var dappTtlHt = 38;
            //var dPrgTtlHt = 29;
            //var dappftrHt = 29;
            //var dStdFactor = 152 + 70 + 32;
            //var droHt = 24;
            //var Getheight = "768";

            var dappTtlHt = 40;
            var dPrgTtlHt = 30;
            var dappftrHt = 20;
            var daPrgFooter = 30;
            var dStdFactor = 27;
            var droHt = 25;
            var Getheight = "768";

            if (noOfHeaderRows == 0)
            {
                dStdFactor = 50;

            }

            try
            {
                Getheight = HttpContext.Current.Request.Cookies["sheight"].Value;
            }
            catch
            {

            }
            var gridHeight = (Convert.ToInt32(Getheight) - dappTtlHt - daPrgFooter - dPrgTtlHt - dappftrHt - dStdFactor - (noOfHeaderRows * droHt) - addjustmentFactor);
            return Convert.ToString(gridHeight) + "px";
        }
        /// <summary>
        /// Exports to excel.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="outPutFileName">Name of the out put file.</param>
        /// <param name="sheetName">Name of the sheet.</param>
        /// <param name="gridData">The grid data.</param>
        /// <param name="property">The property.</param>
        /// <param name="header">The header.</param>
        /// <returns></returns>

        public static Dictionary<string, string> CanProfileDetail(string Domain, string Win_user_id)
        {
            Dictionary<string, string> profile = new Dictionary<string, string>();

            //  return profile;
            string NCSServiceUrl = "https://one.motherson.com/M_ONE_SERVICES/mone_services.svc/GetUserProfileData";
            int oprtype = 3;
            string txtEmp = Domain.Trim() + "\\\\" + Win_user_id.Trim();
            WebRequest req = WebRequest.Create(NCSServiceUrl);
            req.ContentType = "application/json; charset=utf-8";
            req.Method = "POST";
            string da = "{\"userid\":\"" + txtEmp + "\",\"oprtype\":" + oprtype + "}";
            using (var streamWriter = new StreamWriter(req.GetRequestStream()))
            {
                streamWriter.Write(da);
                streamWriter.Flush();
            }
            var httpResponse = (HttpWebResponse)req.GetResponse();
            if (httpResponse.StatusCode == HttpStatusCode.OK)
            {
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {

                    var responseText = streamReader.ReadToEnd();
                    string[] res = responseText.Split(':');
                    if (res.Length > 3)
                    {
                        int key = 1;
                        int val = 3;
                        for (int i = 1; i < 40; i++)
                        {
                            var strKey = responseText.Split('[')[1].Split('\\')[key].Replace('\"', ' ').Trim();
                            var strKeyVal = responseText.Split('[')[1].Split('\\')[val].Replace('\"', ' ').Trim();
                            if (strKey != "," && strKey != ":")
                            {
                                profile.Add(strKey, strKeyVal);
                            }



                            key = val + 2;
                            val = key + 2;

                        }
                    }
                }
            }
            return profile;
        }

        /// <summary>
        /// Convert list to datatable
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        /// <summary>
        /// Get type of item 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dr"></param>
        /// <returns></returns>
        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                    {
                        pro.SetValue(obj, (dr[column.ColumnName] == DBNull.Value ? null : dr[column.ColumnName]), null);
                    }
                    else
                        continue;
                }
            }
            return obj;
        }

        /// <summary>
        /// Convert file stream to byte array
        /// </summary>
        /// <param name="input">input stream of file</param>
        /// <returns>byt array</returns>
        public static byte[] ReadFully(Stream input)
        {
            byte[] buffer = new byte[16 * 1024];
            using (MemoryStream ms = new MemoryStream())
            {
                int read;
                while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, read);
                }
                return ms.ToArray();
            }
        }

        /// <summary>
        /// Read key value from web.config
        /// </summary>
        /// <param name="key">key name</param>
        /// <returns>value of key</returns>
        public static string ReadConfigValue(string key)
        {
            string configValue;

            configValue = ConfigurationManager.AppSettings[key];
            if (configValue == null)
                throw new Exception(key + " not found in web.config");

            return configValue;
        }

        /// <summary>
        /// convert object to byte array
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static byte[] ObjectToByteArray(object obj)
        {
            if (obj == null)
                return null;
            BinaryFormatter bf = new BinaryFormatter();
            using (MemoryStream ms = new MemoryStream())
            {
                bf.Serialize(ms, obj);
                return ms.ToArray();
            }
        }

        //To create 8 character random password
        public static string randomPassword(int PasswordLenght)
        {
            try
            {
                string numbers = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ23456789";
                string smallAlpha = "abcdefghijklmnopqrstuvwxyz";
                string capsAlpha = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                string numeric = "23456789";

                Random objrandom = new Random();
                string passwordString = "";
                string strrandom = string.Empty;

                //for first letter as small alpha
                for (int i = 0; i < 1; i++)
                {
                    int temp = objrandom.Next(0, smallAlpha.Length);
                    passwordString = smallAlpha.ToCharArray()[temp].ToString();
                    strrandom += passwordString;
                }
                //for second letter as numeric
                for (int i = 0; i < 1; i++)
                {
                    int temp = objrandom.Next(0, numeric.Length);
                    passwordString = numeric.ToCharArray()[temp].ToString();
                    strrandom += passwordString;
                }
                //for third letter as alpha upper case
                for (int i = 0; i < 1; i++)
                {
                    int temp = objrandom.Next(0, capsAlpha.Length);
                    passwordString = capsAlpha.ToCharArray()[temp].ToString();
                    strrandom += passwordString;
                }
                int PasswordCount = 5;

                if (PasswordLenght == 15)
                {
                    PasswordCount = 12;
                }
                for (int i = 0; i < PasswordCount; i++)
                {
                    int temp = objrandom.Next(0, numbers.Length);
                    passwordString = numbers.ToCharArray()[temp].ToString();
                    strrandom += passwordString;
                }
                return strrandom;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static bool validpassword(string password)
        {
            bool valid = true;
            String str = password;
            int upper = 0, lower = 0;
            int number = 0;

            for (int i = 0; i < str.Length; i++)
            {
                char ch = str[i];
                if (ch >= 'A' && ch <= 'Z')
                    upper++;
                else if (ch >= 'a' && ch <= 'z')
                    lower++;
                else
                    number++;

                //special++;
            }
            if (upper == 0 || lower == 0 || number == 0)
            {
                valid = false;
            }
            return valid;

        }

        //To display the name's in ISO Format      
        public static string displayNameISOFormat(string name)
        {
            string asciiStr = "";
            if (!string.IsNullOrEmpty(name))
            {
                byte[] tempBytes;
                tempBytes = System.Text.Encoding.GetEncoding("ISO-8859-8").GetBytes(name);
                asciiStr = System.Text.Encoding.UTF8.GetString(tempBytes);

            }
            return asciiStr.Trim();
        }

        // Copying file window server to other
        public static void copyfiles(string filename, string from)
        {
            try
            {
                string username = ConfigurationManager.AppSettings["AdUserName"];
                string password = CommonFunction.DecryptString(ConfigurationManager.AppSettings["AdUserPassword"]);
                string To = ConfigurationManager.AppSettings["FileCopyPath"];

                DisconnectFromShare(@"" + To + "", true);

                ConnectToShare(@"" + To + "", username, password); //Connect with the new credentials

                System.IO.File.Copy(@"" + from + "" + filename + "", @"" + To + "" + filename + "");

                DisconnectFromShare(@"" + To + "", false);
                //Disconnect from the server.

            }
            catch (Exception objError)
            {
                File.AppendAllText(HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["SilasAdminSuccessLogs"]), "Error:" + objError.Message);
                Console.Write(objError.Message);
            }
        }
        public static string ConnectToShare(string uri, string username, string password)
        {
            //Create netresource and point it at the share
            NETRESOURCE nr = new NETRESOURCE();
            nr.dwType = RESOURCETYPE_DISK;
            nr.lpRemoteName = uri;
            //Create the share
            int ret = WNetUseConnection(IntPtr.Zero, nr, password, username, 0, null, null, null);

            //Check for errors
            if (ret == NO_ERROR)
            {
                return null;
            }
            else
            {
                return GetError(ret);
            }
        }
        public static string DisconnectFromShare(string uri, bool force)
        {
            //remove the share
            int ret = WNetCancelConnection(uri, force);

            //Check for errors
            if (ret == NO_ERROR)
            {
                return null;
            }
            else
            {
                return GetError(ret);
            }
        }

        #region P/Invoke Stuff
        [DllImport("Mpr.dll")]
        private static extern int WNetUseConnection(
            IntPtr hwndOwner,
            NETRESOURCE lpNetResource,
            string lpPassword,
            string lpUserID,
            int dwFlags,
            string lpAccessName,
            string lpBufferSize,
            string lpResult
            );

        [DllImport("Mpr.dll")]
        private static extern int WNetCancelConnection(
            string lpName,
            bool fForce
            );

        [StructLayout(LayoutKind.Sequential)]
        private class NETRESOURCE
        {
            public int dwScope = 0;
            public int dwType = 0;
            public int dwDisplayType = 0;
            public int dwUsage = 0;
            public string lpLocalName = "";
            public string lpRemoteName = "";
            public string lpComment = "";
            public string lpProvider = "";
        }

        #region Consts
        const int RESOURCETYPE_DISK = 0x00000001;
        const int CONNECT_UPDATE_PROFILE = 0x00000001;
        #endregion

        #region Errors
        const int NO_ERROR = 0;

        const int ERROR_ACCESS_DENIED = 5;
        const int ERROR_ALREADY_ASSIGNED = 85;
        const int ERROR_BAD_DEVICE = 1200;
        const int ERROR_BAD_NET_NAME = 67;
        const int ERROR_BAD_PROVIDER = 1204;
        const int ERROR_CANCELLED = 1223;
        const int ERROR_EXTENDED_ERROR = 1208;
        const int ERROR_INVALID_ADDRESS = 487;
        const int ERROR_INVALID_PARAMETER = 87;
        const int ERROR_INVALID_PASSWORD = 1216;
        const int ERROR_MORE_DATA = 234;
        const int ERROR_NO_MORE_ITEMS = 259;
        const int ERROR_NO_NET_OR_BAD_PATH = 1203;
        const int ERROR_NO_NETWORK = 1222;
        const int ERROR_SESSION_CREDENTIAL_CONFLICT = 1219;

        const int ERROR_BAD_PROFILE = 1206;
        const int ERROR_CANNOT_OPEN_PROFILE = 1205;
        const int ERROR_DEVICE_IN_USE = 2404;
        const int ERROR_NOT_CONNECTED = 2250;
        const int ERROR_OPEN_FILES = 2401;

        private struct ErrorClass
        {
            public int num;
            public string message;
            public ErrorClass(int num, string message)
            {
                this.num = num;
                this.message = message;
            }
        }

        private static ErrorClass[] ERROR_LIST = new ErrorClass[] {
    new ErrorClass(ERROR_ACCESS_DENIED, "Error: Access Denied"),
    new ErrorClass(ERROR_ALREADY_ASSIGNED, "Error: Already Assigned"),
    new ErrorClass(ERROR_BAD_DEVICE, "Error: Bad Device"),
    new ErrorClass(ERROR_BAD_NET_NAME, "Error: Bad Net Name"),
    new ErrorClass(ERROR_BAD_PROVIDER, "Error: Bad Provider"),
    new ErrorClass(ERROR_CANCELLED, "Error: Cancelled"),
    new ErrorClass(ERROR_EXTENDED_ERROR, "Error: Extended Error"),
    new ErrorClass(ERROR_INVALID_ADDRESS, "Error: Invalid Address"),
    new ErrorClass(ERROR_INVALID_PARAMETER, "Error: Invalid Parameter"),
    new ErrorClass(ERROR_INVALID_PASSWORD, "Error: Invalid Password"),
    new ErrorClass(ERROR_MORE_DATA, "Error: More Data"),
    new ErrorClass(ERROR_NO_MORE_ITEMS, "Error: No More Items"),
    new ErrorClass(ERROR_NO_NET_OR_BAD_PATH, "Error: No Net Or Bad Path"),
    new ErrorClass(ERROR_NO_NETWORK, "Error: No Network"),
    new ErrorClass(ERROR_BAD_PROFILE, "Error: Bad Profile"),
    new ErrorClass(ERROR_CANNOT_OPEN_PROFILE, "Error: Cannot Open Profile"),
    new ErrorClass(ERROR_DEVICE_IN_USE, "Error: Device In Use"),
    new ErrorClass(ERROR_EXTENDED_ERROR, "Error: Extended Error"),
    new ErrorClass(ERROR_NOT_CONNECTED, "Error: Not Connected"),
    new ErrorClass(ERROR_OPEN_FILES, "Error: Open Files"),
    new ErrorClass(ERROR_SESSION_CREDENTIAL_CONFLICT, "Error: Credential Conflict"),
};
        private static string GetError(int errNum)
        {
            foreach (ErrorClass er in ERROR_LIST)
            {
                if (er.num == errNum)
                {
                    return er.message;
                }
            }
            return "Error: Unknown, " + errNum;
        }
        #endregion
        #endregion
        public static string EncryptString(string strInputString)
        {
            string strOutputString = "";
            try
            {
                string EncryptionKey = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                byte[] clearBytes = Encoding.Unicode.GetBytes(strInputString);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes rfc = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        });
                    encryptor.Key = rfc.GetBytes(32);
                    encryptor.IV = rfc.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(clearBytes, 0, clearBytes.Length);
                            cs.Close();
                        }
                        strOutputString = Convert.ToBase64String(ms.ToArray());
                    }
                }
                return strOutputString;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static string DecryptString(string strInputString)
        {
            string strOutputString = "";
            try
            {
                string EncryptionKey = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                strInputString = strInputString.Replace(" ", "+");
                byte[] cipherBytes = Convert.FromBase64String(strInputString);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes rfc = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        });
                    encryptor.Key = rfc.GetBytes(32);
                    encryptor.IV = rfc.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        strOutputString = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
                return strOutputString;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public static string Full_NameAD(string full_name)
        {
            full_name = full_name.Trim();
            string[] splitted = full_name.Split(new char[] { ',', '(' }, StringSplitOptions.RemoveEmptyEntries);
            string lname = splitted[0];
            string middle = splitted[1].Replace(" ", string.Empty); ;
            string fname = splitted[2].TrimEnd(')');
            string displayAD = lname + ", " + fname + " (" + middle + ")";

            return displayAD;
        }
        public static string Update_Full_Xml()
        {
            string xmlMessage = "";
            try
            {
                XmlDocument doc = new XmlDocument();
                string Payload_Path = AppDomain.CurrentDomain.BaseDirectory + ConfigurationManager.AppSettings["PayloadFilePath"];
                doc.Load(Payload_Path);
                xmlMessage = doc.InnerXml;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return xmlMessage;
        }
        public static string Between_Tag_Value(string STR, string FirstString, string LastString)
        {
            string FinalString;
            int Pos1 = STR.IndexOf(FirstString) + FirstString.Length;
            int Pos2 = STR.IndexOf(LastString);
            FinalString = STR.Substring(Pos1, Pos2 - Pos1);
            return FinalString;
        }
        public static List<string> ExtractMultipleValueFromBody(string body, string start, string end)
        {
            List<string> matched = new List<string>();

            int indexStart = 0;
            int indexEnd = 0;

            bool exit = false;
            while (!exit)
            {
                indexStart = body.IndexOf(start);

                if (indexStart != -1)
                {
                    indexEnd = indexStart + body.Substring(indexStart).IndexOf(end);

                    matched.Add(body.Substring(indexStart + start.Length, indexEnd - indexStart - start.Length));

                    body = body.Substring(indexEnd + end.Length);
                }
                else
                {
                    exit = true;
                }
            }

            return matched;
        }
        public static int diff_milisecond(string requsettime, string responsetime)
        {
            DateTime d1 = Convert.ToDateTime(requsettime);
            DateTime d2 = Convert.ToDateTime(responsetime);
            TimeSpan diff = d2 - d1;
            int mil = (int)diff.TotalMilliseconds;
            return mil;
        }
        public static string diff_normal(string requsettime, string responsetime)
        {
            DateTime d1 = Convert.ToDateTime(requsettime);
            DateTime d2 = Convert.ToDateTime(responsetime);
            TimeSpan diff = d2 - d1;

            string normal = diff.Hours.ToString("00") + ":" + diff.Minutes.ToString("00") + ":" + diff.Seconds.ToString("00") + ":" + diff.Milliseconds.ToString("000");
            return normal;
        }
    }
}
