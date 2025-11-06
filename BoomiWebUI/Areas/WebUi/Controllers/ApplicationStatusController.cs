using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Models;
using BoomiWebUI.Services;
using Oracle.DataAccess.Client;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Configuration;

namespace BoomiWebUI.Areas.WebUi.Controllers
{
    public class ApplicationStatusController : Controller
    {
        private readonly ITransactionSummaryService transactionSummaryService;

        public ApplicationStatusController(ITransactionSummaryService transactionSummaryService)
        {
            this.transactionSummaryService = transactionSummaryService;
        }
        // GET: WebUi/ApplicationStatus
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
        public ActionResult GetTransactionSummary(string sFromDate, string sToDate)
        {
            try
            {
                var summaryList = transactionSummaryService.GetTransactionSummary(sFromDate, sToDate);
                return Json(new { statusCode = 1, summaryList = summaryList });
            }
            catch (Exception ex)
            {
                return Json(new { statusCode = -101, summaryList = "" });
            }
        }
    }
}