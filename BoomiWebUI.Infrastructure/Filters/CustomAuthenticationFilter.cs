/*-----------------------------------------------------------------
File Name       :  CustomAuthenticationFilter.cs
Created By      :  Navin 
Created on      :  2017-April-18
Revision History:  
------------------------------------------------------------------*/
using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Filters;
using System.Web.Security;
using System.Web.Configuration;
using Ninject;
//using BoomiWebUI.Infrastructure.Contracts.Services;
using BoomiWebUI.Infrastructure.Contracts.Helpers;
//using BoomiWebUI.Infrastructure.Enums.Services;
using BoomiWebUI.Infrastructure.Common;
//using BoomiWebUI.Infrastructure.Contracts.Helpers;
using BoomiWebUI.Infrastructure.Contracts.Logger;
using BoomiWebUI.Infrastructure.Security;
using System.Data;
using BoomiWebUI.Infrastructure.Framework;
using System.Web.UI;
using BoomiWebUI.DataObject;
using System.Web.Routing;
using BoomiWebUI.Infrastructure.Helpers;
//using BoomiWebUI.Infrastructure.Common;

namespace BoomiWebUI.Infrastructure.Filter
{
    public class CustomAuthenticationFilter : ActionFilterAttribute/*,IAuthenticationFilter*/
    {
        #region  Variable

        Boolean isAuthfail = false;
        string authMode = "Windows";
        string strName = "";
        Boolean accessDeny = false;
        ILogger logger;
        /// IAuthenticationServiceController authenticationService;
        //IGlobalSettingsManager globalSettingsManager;
        ISessionHelper sessionHelper;

        #endregion


        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomAuthenticationFilter"/> class.
        /// </summary>
        /// <param name="kernel">The kernel.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="globalSettingsManager">The global settings manager.</param>
        /// <param name="sessionHelper">The session helper.</param>
        //public CustomAuthenticationFilter(ILogger logger, ISessionHelper sessionHelper)
        //{
        //    this.logger = logger;
        //    // this.globalSettingsManager = globalSettingsManager;
        //    this.sessionHelper = sessionHelper;

        //}

        #endregion

        #region Methods

        /// <summary>
        /// Checks the allow anonymous.
        /// </summary>
        /// <param name="filterContext">The filter context.</param>
        /// <returns></returns>
        //private bool CheckAllowAnonymous(AuthenticationContext filterContext)
        //{
        //    bool isAuthenticAttribute =
        //        (filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true) ||
        //        filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true));



        //    return isAuthenticAttribute;
        //    /* if (!IsAuthenticAttribute)
        //     {
        //         base.OnAuthorization(filterContext);
        //     }*/
        //}


        /// <summary>
        /// Created By : Sandeep kumar (2680)
        /// Modified History: 
        /// Objective:-
        /// In this We check that 
        /// 1)Is user accept privacyPolicy 
        /// 2)Check SSO 
        /// 3)Is user is new or Already registered(Authenticates the request.)
        /// </summary>
        /// <param name="filterContext">The context to use for authentication.</param>
        //public void OnAuthentication(AuthenticationContext filterContext)
        //{
        //    logger.LogInfo("Module: WebFW " + "CustomAutheticationFilter.OnAuthentication" + "Clent IP : " + System.Web.HttpContext.Current.Request.UserHostAddress + "Method: " + " CustomAutheticationFilter.OnAuthentication execution is Started.", Enums.Logger.LogType.Information);

          
        //    logger.LogInfo("Module: WebFW " + " CustomAutheticationFilter.OnAuthentication" + "Clent IP : " + System.Web.HttpContext.Current.Request.UserHostAddress + "Method: " + " CustomAutheticationFilter.OnAuthentication execution is finished.", Enums.Logger.LogType.Information);
           
        //}

        /// <summary>
        /// Sets the session.
        /// </summary>
        /// <param name="cUsr">The c usr.</param>
        //private void SetSession(CustomPrincipal cUsr, string sessionId)
        //{
        //    DataTable dt = new DataTable();
        //    Boolean IsReaquireSession = false;

        //    if (sessionHelper.Get<String>("AuthKey") == "" || sessionHelper.Get<String>("AuthKey") == null)
        //    {
        //        sessionHelper.Set("AuthKey", sessionId);
        //        IsReaquireSession = true;
        //        sessionHelper.Set("Group", "");


        //    }
        //    else if (sessionHelper.Get<String>("AuthKey").ToLower() != sessionId.ToLower())
        //    {

        //        sessionHelper.Set("AuthKey", sessionId);
        //        IsReaquireSession = true;
        //    }
        //    else if (Convert.ToBoolean(sessionHelper.Get<String>("IsMultipleGroup")) == true)
        //    {
        //        IsReaquireSession = true;
        //    }
        //    else
        //    { IsReaquireSession = false; }

        //    if (IsReaquireSession)
        //    {

        //        dt = CustomBoomiWebUI.GetUserInfo(sessionId, sessionHelper.Get<String>("Group"));
        //        if (dt.Rows.Count > 0)
        //        {
        //            if (dt.Columns.Count == 4)
        //            {
        //                if (dt.Rows[0][2].ToString() == "InvalidKey")
        //                {
        //                    throw new Exception(ResourceHelper.GetAppResource("msg10038"));

        //                }

        //            }

        //            sessionHelper.Set("WinUserId", (dt.Rows[0]["WIN_User_id"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["WIN_User_id"])));
        //            sessionHelper.Set("Domain", (dt.Rows[0]["Domain_name"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["Domain_name"])));
        //            sessionHelper.Set("UserRole", (dt.Rows[0]["SROLE_id"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["SROLE_id"])));
        //            sessionHelper.Set("UserIdNumeric", (dt.Rows[0]["User_info_Id"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["User_info_Id"])));
        //            sessionHelper.Set("DefaultSiteId", (dt.Rows[0]["PR_Site_id"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["PR_Site_id"])));
        //            sessionHelper.Set("Group", (dt.Rows[0]["Group_cd"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["Group_cd"])));
        //            sessionHelper.Set("DefaultLocation", (dt.Rows[0]["Location"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["Location"])));
        //            sessionHelper.Set("UserName", (dt.Rows[0]["name"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["name"])));
        //            sessionHelper.Set("Department", (dt.Rows[0]["pr_Dept_id"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["pr_Dept_id"])));
        //            sessionHelper.Set("Designation", (dt.Rows[0]["pr_desig_id"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["pr_desig_id"])));
        //            sessionHelper.Set("Sitename", (dt.Rows[0]["Site_name"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["Site_name"])));
        //            //sessionHelper.Set("OrgDomain", (dt.Rows[0]["OrgDomain"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["OrgDomain"])));
        //            //sessionHelper.Set("LastViewed", (dt.Rows[0]["LastViewed"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["LastViewed"])));// + WebApplication.GetAppResource("lbl10144"));
        //            //sessionHelper.Set("AgreeFlag", (dt.Rows[0]["AGREE_FLAG"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["AGREE_FLAG"])));
        //            //sessionHelper.Set("AgreeDisagreeDate", (dt.Rows[0]["AGREEDISAGREE_DATE"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["AGREEDISAGREE_DATE"])));

        //            if (Convert.ToInt16(dt.Rows[0]["CNT"]) > 1)
        //            {
        //                sessionHelper.Set("IsMultipleGroup", "true");

        //            }
        //            else
        //            {
        //                sessionHelper.Set("IsMultipleGroup", "false");
        //            }




        //            // sessionHelper.Set("IsMultipleGroup", (dt.Rows[0]["Group_cd"] is DBNull ? default(string) : Convert.ToString(dt.Rows[0]["Group_cd"])));
        //            //if ((dt.Rows[0]["LastViewed"] is DBNull ? default(int) : Convert.ToInt32(dt.Rows[0]["LastViewed"])) == 24)
        //            //{
        //            //    if (Convert.ToInt32(dt.Rows[0]["LastViewed"]) >= 1)
        //            //    {
        //            //        sessionHelper.Set("LastViewed", (dt.Rows[0]["LastViewed"] is DBNull ? default(int) : Convert.ToInt32(dt.Rows[0]["LastViewed"])) + WebApplication.GetAppResource("lbl10144"));
        //            //    }
        //            //    else
        //            //    {
        //            //        sessionHelper.Set("LastViewed", (dt.Rows[0]["LastViewed"] is DBNull ? default(int) : Convert.ToInt32(dt.Rows[0]["LastViewed"])) + WebApplication.GetAppResource("lbl10143"));
        //            //    }
        //            //}
        //            //else if((dt.Rows[0]["LastViewed"] is DBNull ? default(int) : Convert.ToInt32(dt.Rows[0]["LastViewed"])) > 24)
        //            //{
        //            //    var lastview = Convert.ToInt32(dt.Rows[0]["LastViewed"]) / 24 ;
        //            //    if (lastview > 1)
        //            //    {
        //            //        sessionHelper.Set("LastViewed", lastview + WebApplication.GetAppResource("lbl10142"));
        //            //    }
        //            //    else
        //            //    {
        //            //        sessionHelper.Set("LastViewed", lastview + WebApplication.GetAppResource("lbl10141"));
        //            //    }
        //            //}

        //        }
        //        //else
        //        //{
        //        //    sessionHelper.Set("WinUserId", "");
        //        //    sessionHelper.Set("Domain", "");
        //        //    sessionHelper.Set("UserRole", "");
        //        //    sessionHelper.Set("UserName", "");
        //        //    sessionHelper.Set("UserIdNumeric", "");
        //        //    sessionHelper.Set("DefaultSiteId", "");
        //        //    sessionHelper.Set("Group", "");
        //        //    sessionHelper.Set("DefaultLocation", "");
        //        //    sessionHelper.Set("Department", "");
        //        //    sessionHelper.Set("Designation", "");
        //        //    sessionHelper.Set("Sitename", "");
        //        //    sessionHelper.Set("UserName", "");
        //        //}
        //        //if (HttpContext.Current.User.Identity.IsAuthenticated)
        //        //{
        //        //    string str = HttpContext.Current.User.Identity.Name.ToString();
        //        //    string domain = str.Split('\\')[0];
        //        //    string user = str.Split('\\')[1];

        //        //    sessionHelper.Set("WinUserId", user);
        //        //    sessionHelper.Set("Domain", domain);
        //        //    sessionHelper.Set("UserRole", "1");
        //        //    sessionHelper.Set("UserIdNumeric", 475);
        //        //    sessionHelper.Set("DefaultSiteId", 39);
        //        //    sessionHelper.Set("Group", "SMR");
        //        //    sessionHelper.Set("DefaultLocation", "India");
        //        //    sessionHelper.Set("UserName", "Navin Kumar");
        //        //}
        //        //else
        //        //{
        //        //    sessionHelper.Set("WinUserId", "");
        //        //    sessionHelper.Set("Domain", "");
        //        //    sessionHelper.Set("UserRole", "");
        //        //    sessionHelper.Set("UserIdNumeric", "");
        //        //    sessionHelper.Set("DefaultSiteId", "");
        //        //    sessionHelper.Set("Group", "");
        //        //    sessionHelper.Set("DefaultLocation", "");
        //        //    sessionHelper.Set("UserName", "");

        //        //}



        //        //sessionHelper.Set("ThemeName", cUsr.UserInfo.ThemeName);
        //        //sessionHelper.Set("Language", cUsr.UserInfo.Language);
        //        //sessionHelper.Set("DateFormat", cUsr.UserInfo.DateFormat);
        //        //sessionHelper.Set("ColumnEditingFormat", cUsr.UserInfo.ColumnEditingFormat);
        //    }
        //    else
        //    {
        //        throw new Exception(ResourceHelper.GetAppResource("msg10039"));
        //    }
        //}

        /// <summary>
        /// Checks the and set form authentication.
        /// </summary>
        /// <param name="filterContext">The filter context.</param>
        //private void CheckAndSetFormAuthentication(AuthenticationContext filterContext)
        //{
        //    bool isBypassBoomiWebUI = Convert.ToBoolean(WebConfigurationManager.AppSettings["IsBypassBoomiWebUI"]);


        //    // SqlHelper sql = new SqlHelper(SiteConfig.GetConnectionString());
        //    string strUserName = "";
        //    HttpCookie authCookie = filterContext.RequestContext.HttpContext.Request.Cookies[FormsAuthentication.FormsCookieName];
        //    isAuthfail = false;
        //    String strUrl = filterContext.RequestContext.HttpContext.Request.RawUrl.ToString();
        //    if (authCookie != null)
        //    {

        //        FormsAuthenticationTicket authTicket = FormsAuthentication.Decrypt(authCookie.Value);
        //        if (authTicket.Name.ToString().Length > 0)
        //        {
        //            strName = authTicket.Name.ToString();
        //            strUserName = strName;
        //            isAuthfail = true;
        //        }

        //        CustomPrincipal cUsr;
        //        CustomBoomiWebUI cs = new CustomBoomiWebUI();
        //        var oUser = new CustomAuthentication(strName);
        //        if (!isBypassBoomiWebUI)
        //        {
        //            //    if (oUser.IsValidUser(ref sql, "N") == false)
        //            //    {
        //            //        var helper1 = new UrlHelper(filterContext.RequestContext);
        //            //        var url1 = helper1.Action("AccessDeny", "Home");
        //            //        filterContext.Result = new RedirectResult(url1 + "/" + oUser.LogErrorMessage.ToString());
        //            //    }
        //            //    else
        //            //    {
        //            //        cUsr = new CustomPrincipal(strName, filterContext.RequestContext.RouteData.Values["controller"].ToString(), "", filterContext.RequestContext.HttpContext.Request.UserHostName, filterContext.RequestContext.HttpContext.Request.UserHostAddress);
        //            //        cUsr.UserInfo.UserID = cs.GetUserID(ref sql, cUsr.UserInfo.LoginID, cUsr.UserInfo.Domain);
        //            //        cUsr.UserInfo.UserIDNumeric = (int)(cs.GetUserIDNumeric(ref sql, cUsr.UserInfo.UserID, cUsr.UserInfo.Domain));
        //            //        cUsr.UserInfo.Role = cs.GetAccessType(ref sql, cUsr.UserInfo.UserID, oUser.Domain.ToString(), filterContext.RequestContext.RouteData.Values["controller"].ToString());
        //            //        //Jay
        //            //      //  cUsr.UserInfo.GetUserPreferences(cs.GetUserPreferences(ref sql, cUsr.UserInfo.UserIDNumeric, "ALL_HEADER"));
        //            //        filterContext.RequestContext.HttpContext.User = cUsr;

        //            //        SetSession(cUsr);

        //            //        //if (HttpContext.Current.Session["ThemeName"] == null)
        //            //        //    HttpContext.Current.Session.Add("ThemeName", cUsr.UserInfo.ThemeName);
        //            //        //else
        //            //        //    HttpContext.Current.Session["ThemeName"] = cUsr.UserInfo.ThemeName;

        //            //        //if (HttpContext.Current.Session["Language"] == null)
        //            //        //    HttpContext.Current.Session.Add("Language", cUsr.UserInfo.Language);
        //            //        //else
        //            //        //    HttpContext.Current.Session["Language"] = cUsr.UserInfo.Language;

        //            //        //if (HttpContext.Current.Session["DateFormat"] == null)
        //            //        //    HttpContext.Current.Session.Add("DateFormat", cUsr.UserInfo.DateFormat);
        //            //        //else
        //            //        //    HttpContext.Current.Session["DateFormat"] = cUsr.UserInfo.DateFormat;

        //            //        //if (HttpContext.Current.Session["ColumnEditingFormat"] == null)
        //            //        //    HttpContext.Current.Session.Add("ColumnEditingFormat", cUsr.UserInfo.ColumnEditingFormat);
        //            //        //else
        //            //        //    HttpContext.Current.Session["ColumnEditingFormat"] = cUsr.UserInfo.ColumnEditingFormat;
        //            //        //if (HttpContext.Current.Session["Section"] == null)
        //            //        //    HttpContext.Current.Session.Add("Section", cUsr.UserInfo.Attribute1);
        //            //        //else
        //            //        //    HttpContext.Current.Session["Section"] = cUsr.UserInfo.Attribute1;

        //            //    }
        //        }
        //        else
        //        {
        //            cUsr = new CustomPrincipal(strName, filterContext.RequestContext.RouteData.Values["controller"].ToString(), "", filterContext.RequestContext.HttpContext.Request.UserHostName, filterContext.RequestContext.HttpContext.Request.UserHostAddress);
        //            // cUsr.UserInfo.UserID = cs.GetUserID(ref sql, cUsr.UserInfo.LoginID, cUsr.UserInfo.Domain);

        //            //cUsr.UserInfo.UserID = authenticationService.GetUserID(cUsr.UserInfo.LoginID, cUsr.UserInfo.Domain);
        //            cUsr.UserInfo.WindowsUserID = cUsr.UserInfo.LoginID;
        //            // cUsr.UserInfo.UserIDNumeric = (int)(cs.GetUserIDNumeric(ref sql, cUsr.UserInfo.UserID, cUsr.UserInfo.Domain));
        //            //cUsr.UserInfo.UserIDNumeric = authenticationService.GetUserIDNumeric(cUsr.UserInfo.UserID, cUsr.UserInfo.Domain);
        //            cUsr.UserInfo.UserIDNumeric = 0;


        //            // cUsr.UserInfo.Role = cs.GetAccessType(ref sql, cUsr.UserInfo.UserID, oUser.Domain.ToString(), filterContext.RequestContext.RouteData.Values["controller"].ToString());
        //            //cUsr.UserInfo.Role = authenticationService.GetAccessType( cUsr.UserInfo.UserID, oUser.Domain.ToString(), filterContext.RequestContext.RouteData.Values["controller"].ToString());

        //            //cUsr.UserInfo.GetUserPreferences(authenticationService.GetUserPreferences( cUsr.UserInfo.UserIDNumeric, "ALL_HEADER"));

        //            //  cUsr.UserInfo.GetUserPreferences(cs.GetUserPreferences(ref sql, cUsr.UserInfo.UserIDNumeric, "ALL_HEADER"));
        //            filterContext.RequestContext.HttpContext.User = cUsr;

        //        }

        //    }


        //    else
        //    {
        //        if (strUrl != "/Account/Login")
        //        {
        //            strUserName = "Form User";
        //            var helper = new UrlHelper(filterContext.RequestContext);
        //            var url = helper.Action("Login", "Account");
        //            filterContext.Result = new RedirectResult(url);
        //        }
        //    }




        //}

        /// <summary>
        /// Adds an authentication challenge to the current <see cref="T:System.Web.Mvc.ActionResult" />.
        /// </summary>
        /// <param name="filterContext">The context to use for the authentication challenge.</param>
        //public void OnAuthenticationChallenge(AuthenticationChallengeContext filterContext)
        //{
        //    // redirect the user to some form of log in
        //    //if (IsAuthfail )
        //    //{   var helper = new UrlHelper(filterContext.RequestContext);
        //    //    var url = helper.Action("Login", "Account");
        //    //    filterContext.Result = new RedirectResult(url);
        //    //}

        //    //Logger.CreateLogEntry("WebFW", "CustomAutheticationFilter.OnAuthenticationChallenge", strName, "", System.Web.HttpContext.Current.Request.UserHostAddress, LogType.LogInfo, "CustomAutheticationFilter.OnAuthenticationChallenge filter executed successfully.", "");
        //}

        #endregion
    }
}
