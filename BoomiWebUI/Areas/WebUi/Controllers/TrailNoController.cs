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
    public class TrailNoController : Controller
    {
        // GET: WebUi/TrailNo

        #region Variable
        private ITrailNoService TrailNoService;
        //private static TimeZoneInfo Eastern_Standard_Time = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        //public string Identifier { get; set; }
        #endregion
        #region Constructor
        public TrailNoController(ITrailNoService TrailNoService)
        {
            this.TrailNoService = TrailNoService;
        }
        #endregion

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

        public ActionResult GetTrialNoDetail(string identifier)
        {
            try
            {
               var data = TrailNoService.GetTrailNoData(identifier); 
                if (data != null)

                    return Json(data, JsonRequestBehavior.AllowGet);
                //return Json(new { statusCode = 1, statusMessage = "Success", data = a });
            }
            catch (Exception ex)
            {
            }
            return Json(new { statusCode = -101, statusMessage = "Invalid Identifier" });
        }
    }
}