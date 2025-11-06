using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Services;
//u/*sing Microsoft.AspNetCore.Mvc;*/
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace BoomiWebUI.Areas.WebUi.Controllers
{
    public class DownloadPayloadController : Controller
    {
        private IDownloadPayloadService downloadPayloadService;
        public string Identifier { get; set; }
        public DownloadPayloadController(IDownloadPayloadService downloadPayloadService)
        {
            this.downloadPayloadService = downloadPayloadService;
        }
        // GET: WebUi/DownloadPayload
        public ActionResult Index()
        {

            int AdminroleID = (int)CommonFunction.AdminRoles.WebUI_Administrators;
            int bussroleID = (int)CommonFunction.AdminRoles.Business_user;
            int boomiroleID = (int)CommonFunction.AdminRoles.Boomi_Support;
            int role = Convert.ToInt32(Session["role_id"]);
            if ((AdminroleID == role) || (bussroleID == role) || (boomiroleID == role))

            {
                return View();
            }

            else
            {
                return RedirectToAction("Index", "Default", new { area = "" });
            }
        }
        [HttpPost]
        public ActionResult GetPayload(string identifier)
        {
            try
            {
                string payload = downloadPayloadService.GetPayload(identifier);
                if (payload != null)
                    return Json(new { statusCode = 1, statusMessage = "Success", payload = payload });
            }
            catch (Exception ex)
            {
            }
            return Json(new { statusCode = -101, statusMessage = "Invalid Identifier" });
        }
        public ActionResult DownloadPayloadFile(string identifier)
        {
            try
            {
                string payload = downloadPayloadService.GetPayload(identifier);
                if (payload != null)
                {
                    var byteArray = Encoding.ASCII.GetBytes(payload);
                    var stream = new MemoryStream(byteArray);

                    return File(stream, "text/plain", identifier + ".txt");
                }
                else
                    TempData["ErrorMessage"] = "Invalid Identifier";

                return View("Index");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}