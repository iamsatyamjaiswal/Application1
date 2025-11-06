using BoomiWebUI.Infrastructure.Contracts.Helpers;
using BoomiWebUI.Infrastructure.Filters;
using BoomiWebUI.Models;
using BoomiWebUI.Services;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BoomiWebUI.Controllers
{
    public class DefaultController : Controller
    {
        IDefaultService _IDefaultService;
        IWebUiAdminUserRoleMasterService _WebUiAdminService;
        private UserRights objUserRights;

        public DefaultController(IDefaultService objIDefaultService)
        {
            this._IDefaultService = objIDefaultService;
        }

        public ActionResult Index()
        {
            var cdsid = Convert.ToString(Session["CDSID"]);

            if (!string.IsNullOrEmpty(cdsid))
            {
                /*----Get Fullname From AD---*/
                if (Session["Full_Name"] == null || Session["Full_Name"] == "")
                {
                    Session["Full_Name"] = _IDefaultService.getFullName(cdsid);
                }
                /*----Get User Role Right---*/
                if (Session["role_id"] == null || Session["role_id"] == "")
                {
                    objUserRights = _WebUiAdminService.GetUserRoleRights(cdsid);
                    Session["role_id"] = objUserRights.role_id;
                }
            }
          
            return View();
        }
        
        [SessionTimeOutFilter]
        public ActionResult UnauthorizedAccess()
        {
            var loginURL = System.Configuration.ConfigurationManager.AppSettings["LoginURL"];
            // var ipadd = (Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? Request.ServerVariables["REMOTE_ADDR"]).Split(',')[0].Trim();
            // var applicationURL = System.Configuration.ConfigurationManager.AppSettings["ApplicationURL"];
            var ipadd = "";
            var applicationURL = HttpContext.Request.Url.Query.Split('=');
            var redirecturl = loginURL + "??WslIP=" + Convert.ToString(ipadd) + "&back=" + applicationURL[1];

            return Redirect(redirecturl);
        }

        public ActionResult Error()
        {
            var code = TempData["ErrorMessage"];
            TempData.Keep();
            return View();
        }

        protected string GetCDSID()
        {
            HttpCookie encodedcookie;
            string decodedString;
            byte[] decodedCookieArray;
            int cookielen;
            string[] parms;
            string CDSID;
            string substr;
            encodedcookie = HttpContext.Request.Cookies["WSL"];
            decodedCookieArray = System.Convert.FromBase64String(encodedcookie.Value);
            cookielen = decodedCookieArray.Length - 72;
            decodedString = System.Text.ASCIIEncoding.ASCII.GetString(decodedCookieArray);
            substr = (decodedString.Substring(9, cookielen));
            parms = substr.Split('\0');
            CDSID = parms[1].ToUpper();
            return CDSID;
        }

        /*----LogOut From BoomiWebUI Application---*/
        public ActionResult LogOut()
        {
            string domain = Convert.ToString(ConfigurationManager.AppSettings["appDomain"]);
            var ipadd = (Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? Request.ServerVariables["REMOTE_ADDR"]).Split(',')[0].Trim();
            Session.Abandon();
            Session.Clear();
            Session.RemoveAll();
            HttpContext.Response.Cookies.Clear();
            HttpContext.Response.Cookies.Remove("WSL");
            var c = new HttpCookie("WSL");         
            c.Expires = DateTime.Now.AddDays(-1);
            c.Domain = domain;
            Response.Cookies.Add(c);
            var applicationURL = System.Configuration.ConfigurationManager.AppSettings["ApplicationURL"];
            var loginURL = System.Configuration.ConfigurationManager.AppSettings["LoginURL"];
            // var redirecturl = loginURL + "??WslIP=" + Convert.ToString(ipadd) + "&back=" + applicationURL;
            var redirecturl = loginURL;
            return Redirect(redirecturl);
        }

        public ActionResult Reprocess()
        {

            string ConnectionString = "Password=Huuchi#2020;User ID=EAIWS01;Data Source=JcapsDev;Persist Security Info=True";
            OracleConnection conn = new OracleConnection(ConnectionString);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "select identifier ,REPROCESSED_BY from eaicmsf01.CMSFRUN_EAI_REPROCESS_LOG where key='GBCToQADBOM'";
            OracleDataAdapter da = new OracleDataAdapter(cmd);
            DataSet myDS = new DataSet();
            da.Fill(myDS);
            string cnt = myDS.Tables.Count.ToString();
            DataTable Dt = myDS.Tables[0];
            List<CDSFields> lstCDS = new List<CDSFields>();
            for (int i = 0; i < Dt.Rows.Count; i++)
            {
                lstCDS.Add(new CDSFields { FieldText = Dt.Rows[i][0].ToString() ,FieldValue= Dt.Rows[i][1].ToString() });
            }
           // ViewBag.Result = lstCDS;
            return View(lstCDS);
        }
    }
}