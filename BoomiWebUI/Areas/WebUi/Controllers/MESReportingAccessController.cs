using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Models;
using BoomiWebUI.Services;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace BoomiWebUI.Areas.WebUi.Controllers
{
    public class MESReportingAccessController : Controller
    {
        #region Variable
        private IMESReportingAccessServices MESReportingAccessServices;
        private static TimeZoneInfo Eastern_Standard_Time = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        public string Identifier { get; set; }
        #endregion
        #region Constructor
        public MESReportingAccessController(IMESReportingAccessServices MESReportingAccessServices)
        {
            this.MESReportingAccessServices = MESReportingAccessServices;
        }
        #endregion
        #region Action
        // GET: WebUi/MESReportingAccess
        public ActionResult Index()
        {
            int roleID = (int)CommonFunction.AdminRoles.WebUI_Administrators;
            int role = Convert.ToInt32(Session["role_id"]);

            if (role == roleID)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Default", new { area = "" });
            }
        }
        public ActionResult GetInterfaceKey(string cdsid)
        {
            List<MesReportingAccess> lstinterface = null;
            try
            {

                //string LoginCDSID = Convert.ToString(HttpContext.Session["CDSID"]);
                lstinterface = MESReportingAccessServices.GetInterfaceList(cdsid);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(lstinterface, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetMasterInterfaceKey()
        {
            List<MesReportingAccess> MasterlstInterface = null;
            try
            {
                //string LoginCDSID = Convert.ToString(HttpContext.Session["CDSID"]);
                MasterlstInterface = MESReportingAccessServices.GetInterfaceListfornocds();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(MasterlstInterface, JsonRequestBehavior.AllowGet);
        }
        public ActionResult BindConfigCheckbox(string cdsid)
        {
            List<MesReportingAccess> lstinterface = null;
            string fields = "";
            try
            {
                lstinterface = MESReportingAccessServices.GetInterfaceList(cdsid);
                if(lstinterface==null)
                    return Json(new { statusCode=404,data="Invalid CDSID"});
               

                foreach (MesReportingAccess item in lstinterface)
                {
                    fields += item.ID + ",";
                    
                }
         
                if (fields.Length > 1)
                {
                    fields = fields.Remove(fields.Length - 1);
                }
                else
                {
                    fields = "";
                }
                if (MESReportingAccessServices.GetUserRole(cdsid) == false && fields == "")
                    return Json(new { statusCode = 404, data = "Please assign the appropriate role" });
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(new { statusCode = 200, data = fields });
        }
        public ActionResult UpdateConfigField(string cdsid, string interfaceIds)
        {
            try
            {
                
                    int statusCode = MESReportingAccessServices.SaveInterfaceList(cdsid, interfaceIds);
                    if (statusCode > 0)
                        return Json(new { statusCode = 1,statusMessage="Data has been  saved successfully." });
                    else if (statusCode == -101)
                        return Json(new { statusCode = -101, statusMessage = "Please enter valid CSID." });
                    else if (statusCode == -102)
                        return Json(new { statusCode = -102, statusMessage = "Please select at least one check box." });
            }
            catch (Exception ex)
            {
                return Json(new { statusCode = -1,statusMessage=ex.Message });
            }
            return Json(new { statusCode = -1, statusMessage = "Error in saving" });
        }
        #endregion
    }

}