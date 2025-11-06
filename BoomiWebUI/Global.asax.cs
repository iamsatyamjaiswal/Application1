using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace BoomiWebUI
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            log4net.Config.XmlConfigurator.Configure();
        }

        protected void Session_Start()
        {
            Session["ipadd"] = (Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? Request.ServerVariables["REMOTE_ADDR"]).Split(',')[0].Trim();
            //HttpCookie encodedcookie;
            //encodedcookie = HttpContext.Current.Request.Cookies["WSL"];
            //if (encodedcookie == null)
            //{
            //    var applicationURL = System.Configuration.ConfigurationManager.AppSettings["ApplicationURL"];
            //    var loginURL = System.Configuration.ConfigurationManager.AppSettings["LoginURL"];
            //    Response.Redirect(loginURL + "??WslIP=" + Convert.ToString(Session["ipadd"]) + "&back=" + applicationURL);
            //    return;
            //}
           //Session["CDSID"] = GetCDSID();

            //Session["CDSID"] = "MSUPPERD"; // "MSUPPERD";// "jleone";//tahmed1//dalagars
        }

        protected void Session_End(object sender, EventArgs e)
        {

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
            encodedcookie = HttpContext.Current.Request.Cookies["WSL"];
            decodedCookieArray = System.Convert.FromBase64String(encodedcookie.Value);
            cookielen = decodedCookieArray.Length - 72;
            decodedString = System.Text.ASCIIEncoding.ASCII.GetString(decodedCookieArray);
            substr = (decodedString.Substring(9, cookielen));
            parms = substr.Split('\0');
            CDSID = parms[1].ToUpper();
            return CDSID;
        }

    }
}
