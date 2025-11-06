 using BoomiWebUI.DataObject;
using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Infrastructure.FrameworkWrappers;
using BoomiWebUI.Models;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;


namespace BoomiWebUI.Infrastructure.Filters
{
    public class SessionTimeOutFilter : ActionFilterAttribute
    {
        //public bool Disable { get; set; }
        //[SessionTimeOutFilter(Disable = true)]
        //Disable = true;
        //  if (Disable) return;
    
        public override void OnActionExecuting(ActionExecutingContext filterContext)

        {
            //bool skipImportantTaskFilter = filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(SessionTimeOutFilter), true) ||
            //    filterContext.ActionDescriptor.IsDefined(typeof(SessionTimeOutFilter), true);

            /*--skip any action method if required---*/
            if (filterContext.ActionDescriptor.GetCustomAttributes(typeof(SessionTimeOutFilter), false).Any())
            {
                return;
            }
            string strRequestedUrl = "";
            var wslCookies = filterContext.HttpContext.Request.Cookies["WSL"];
            var cdsid = System.Convert.ToString(filterContext.HttpContext.Session["CDSID"]);
            string strController = Convert.ToString(((System.Web.Mvc.Controller)filterContext.Controller).Url.RequestContext.RouteData.Values["controller"]);
            string strAction = Convert.ToString(((System.Web.Mvc.Controller)filterContext.Controller).Url.RequestContext.RouteData.Values["action"]).ToLower();
            var RequestedUrl = filterContext.HttpContext.Request.ServerVariables["HTTP_REFERER"];
            var loginURL = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["LoginURL"]).ToLower();
            /*--If request url is not null---*/
            if (RequestedUrl != null)
            {
                strRequestedUrl = RequestedUrl.ToString().ToLower();
            }
            /*--if controller is password management and cdsid is blank and request from wsl---*/
            if (strController.ToLower() == "pwdchange" && string.IsNullOrEmpty(cdsid) && strRequestedUrl == loginURL)
            {
                return;
            }
            else if (string.IsNullOrEmpty(Convert.ToString(wslCookies)))/*--if wsl cookies is blank or not---*/
            {
                filterContext.Result = new RedirectResult("~/Default/UnauthorizedAccess?url=" + filterContext.HttpContext.Request.Url);
                return;
            }
            else if (string.IsNullOrEmpty(cdsid))/*--if set cdsid session---*/
            {
              HttpContext.Current.Session["CDSID"] = GetCDSID(wslCookies);
              

            }

            /*----Get Fullname From AD---*/
            if (HttpContext.Current.Session["Full_Name"] == null || HttpContext.Current.Session["Full_Name"] == "")
            {
                HttpContext.Current.Session["Full_Name"] = getFullName(Convert.ToString(HttpContext.Current.Session["CDSID"]));
            }
            /*----Get User Role Right---*/
            if (HttpContext.Current.Session["role_id"] == null || HttpContext.Current.Session["role_id"] == "")
            {
                UserRights objUserRights = GetUserRoleRights(Convert.ToString(HttpContext.Current.Session["CDSID"]));
                HttpContext.Current.Session["role_id"] = objUserRights.role_id;
            }
            base.OnActionExecuting(filterContext);
        }



        string connectionString = CommonFunction.GetConnectionString();

        /*--Get cdsid---*/
        protected string GetCDSID(HttpCookie wslCookies)
        {
            HttpCookie encodedcookie;
            string decodedString;
            byte[] decodedCookieArray;
            int cookielen;
            string[] parms;
            string CDSID;
            string substr;
            encodedcookie = wslCookies;
            var cookiesvalue = encodedcookie.Value.ToString().Split('_');
            decodedCookieArray = System.Convert.FromBase64String(cookiesvalue[1]);
            cookielen = decodedCookieArray.Length - 72;
            decodedString = System.Text.ASCIIEncoding.ASCII.GetString(decodedCookieArray);
            substr = (decodedString.Substring(9, cookielen));
            parms = substr.Split('\0');
            CDSID = parms[1].ToUpper();
            return CDSID;
        }

        /*----Get Fullname From AD---*/
        protected string getFullName(string CDSID)
        {
            string FullName = "";
            try
            {
                string sDomain = ConfigurationManager.AppSettings["sDomain"];
                string sDefaultRootOU = ConfigurationManager.AppSettings["sDefaultRootOU"];
                string sServiceUser = ConfigurationManager.AppSettings["AdUserName"];
                string sServicePassword = CommonFunction.DecryptString(ConfigurationManager.AppSettings["AdUserPassword"]) ;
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
                
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return FullName;
        }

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
                 
                    sSQLQuery = "Select Ums.CDSID ,Rbl.ROLE_Name,Rbl.Role_Id,Ums.ID from EAICMSF01.Silas_RoleMaster_Boomi Rbl, EAICMSF01.Silas_UserMaster_BOOMI Ums Where Rbl.Role_Id = Ums.Role_Id and Ums.CDSID='"+cdsid+"' ";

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
    }


}
