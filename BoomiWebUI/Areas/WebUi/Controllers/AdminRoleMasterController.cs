using ClosedXML.Excel;
using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Models;
using BoomiWebUI.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BoomiWebUI.Areas.WebUi.Controllers
{
    public class AdminRoleMasterController : Controller
    {
        IWebUiAdminUserRoleMasterService _IWebUiAdminUserRoleMasterService;
        public AdminRoleMasterController(IWebUiAdminUserRoleMasterService objIWebUiAdminUserRoleMasterService)
        {
            this._IWebUiAdminUserRoleMasterService = objIWebUiAdminUserRoleMasterService;
        }

        // GET: WebUiAdmin/AdminRoleMaster
        public ActionResult Index()
        {

            int roleID=(int)CommonFunction.AdminRoles.WebUI_Administrators;
            int role = Convert.ToInt32(Session["role_id"]);

            if (role == roleID)
            {
                return View(_IWebUiAdminUserRoleMasterService.GetAllAdminUserRoles());
            }
            else
            {
                return RedirectToAction("Index", "Default", new { area = "" });
            }


        }


        /*----Get All Role Master---*/
        public ActionResult ShowRoleMaster()
        {
            List<RoleMaster> lstRoleMaster = null;
            try
            {
                lstRoleMaster = _IWebUiAdminUserRoleMasterService.GetRoleMaster();
            }
            catch (Exception ex)
            {
                throw;
            }
            return Json(lstRoleMaster, JsonRequestBehavior.AllowGet);
        }
        /*----Validate User---*/
        public ActionResult ValidateUser(string cdsid)
        {
            ResultSet objActionResult = null;
            try
            {
                objActionResult = _IWebUiAdminUserRoleMasterService.ValidateUser(cdsid);
            }
            catch (Exception ex)
            {
                objActionResult.Result = "EX";
                throw;
            }
            return Json(objActionResult, JsonRequestBehavior.AllowGet);
        }

        /*----Add/Update User---*/
        public ActionResult AddUser(string cdsid, string role_id,string opt, int ID)
        {
            ResultSet objActionResult = null;
            string submitterCDSID = Convert.ToString(HttpContext.Session["CDSID"]);
            try
            {
                objActionResult = _IWebUiAdminUserRoleMasterService.AddUser(cdsid, role_id, submitterCDSID, opt, ID);
            }
            catch (Exception ex)
            {
                objActionResult.Result = "EX";
                throw;
            }
            return Json(objActionResult, JsonRequestBehavior.AllowGet);
        }

        /*----Add User---*/
        public ActionResult DeleteUser(string cdsid)
        {
            ResultSet objActionResult = null;
            try
            {
                objActionResult = _IWebUiAdminUserRoleMasterService.DeleteUser(cdsid);
            }
            catch (Exception ex)
            {
                objActionResult.Result = "EX";
                throw;
            }
            return Json(objActionResult, JsonRequestBehavior.AllowGet);
        }

        public FileResult ExportMasterToExcel()
        {
            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    DataTable dt = _IWebUiAdminUserRoleMasterService.DB_GetMasterReport();
                    wb.Worksheets.Add(dt, "Mims_Report");
                    using (MemoryStream stream = new MemoryStream())
                    {
                        wb.SaveAs(stream);
                        string name = "RoleMaster_Report_" + DateTime.Now.ToString("ddMMyyy") + ".xlsx";
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
    }
}