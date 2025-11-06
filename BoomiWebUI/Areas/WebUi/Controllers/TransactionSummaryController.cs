
using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Models;
using BoomiWebUI.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BoomiWebUI.Areas.WebUi.Controllers
{
    public class TransactionSummaryController : Controller
    {
        private readonly ITransactionSummaryService transactionSummaryService;

        public TransactionSummaryController(ITransactionSummaryService transactionSummaryService)
        {
            this.transactionSummaryService = transactionSummaryService;
        }
        // GET: WebUi/TransactionSummary
        public ActionResult ViewTransaction()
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

        public ActionResult TransactionDetails(int info)
        {
            if (info == 1)
                return View("LogWarnInfo");
            else if (info == 2)
                return View("AlertInfo");
            else if (info == 3)
                return View("ReprocessInfo");
            else
                return View();
        }
        [HttpPost]
        public ActionResult GetTransactionSummary(string sFromDate,string sToDate)
        {
            try
            {
                var summaryList = transactionSummaryService.GetTransactionSummary(sFromDate, sToDate);
                return Json(new {statusCode=1, summaryList = summaryList });
            }
            catch(Exception ex)
            {
                return Json(new { statusCode = -101, summaryList = "" });
            }
        }
        [HttpGet]
        public ActionResult GetTransactionDetails(DataTablesParam param,Boolean bInitFlag, String sProjectName, String sInterfaceId, String sRequiredAction, string sFromDate, string sToDate)
        {
            try
            {
                List<TransactionDetails> transactionDetails = new List<TransactionDetails>();
                int pageNo = 1;
                if (param.iDisplayStart >= param.iDisplayLength)
                    pageNo = (param.iDisplayStart / param.iDisplayLength) + 1;

                long totalCount = 0;                
               
                int fromRecord = ((pageNo - 1) * param.iDisplayLength) + 1;
                int toRecord = pageNo * param.iDisplayLength;

                    // Sorting
                    string Orderby = "  ORDER BY A.IDENTIFIER ASC";
                    var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);
                    var sortDirection = Request["sSortDir_0"]; // asc or desc
                    if (sortColumnIndex == 0)
                        Orderby = " ORDER BY NVL(C.PROJECT,'UNKNOWN') " + sortDirection?.ToUpper();
                if (sortColumnIndex == 1)
                    Orderby = " ORDER BY a.key " + sortDirection?.ToUpper();
                if (sortColumnIndex == 2)
                    Orderby = " ORDER BY a.source_system " + sortDirection?.ToUpper();
                if (sortColumnIndex == 3)
                    Orderby = " ORDER BY a.source_application " + sortDirection?.ToUpper();
                if (sortColumnIndex == 4)
                    Orderby = " ORDER BY a.destination_system " + sortDirection?.ToUpper();
                if (sortColumnIndex == 5)
                    Orderby = " ORDER BY a.identifier " + sortDirection?.ToUpper();
                if (sortColumnIndex == 6)
                    Orderby = " ORDER a.log_warn_alert " + sortDirection?.ToUpper();
                
                if (sortColumnIndex == 7)
                    Orderby = " ORDER BY b.transaction_in_time " + sortDirection?.ToUpper();
                if (sortColumnIndex == 8)
                    Orderby = " ORDER BY b.transaction_out_time " + sortDirection?.ToUpper();
                if (sortColumnIndex == 9)
                    Orderby = " ORDER BY b.transaction_elapsed_time2 " + sortDirection?.ToUpper();

                if (sortColumnIndex == 10)
                    Orderby = " ORDER BY SUBSTR(b.log_information,0,30) " + sortDirection?.ToUpper();
                if (sortColumnIndex == 11)
                    Orderby = " ORDER BY SUBSTR(b.warn_information,0,30) " + sortDirection?.ToUpper();


                transactionDetails = transactionSummaryService.GetTransactionDetails(bInitFlag, sProjectName, sInterfaceId, sRequiredAction, sFromDate, sToDate, fromRecord, toRecord, Orderby);
                    if (transactionDetails.Count > 0)
                        totalCount = transactionDetails.ElementAt(0).Rcount;
                    else
                        totalCount = 0;
                return Json(new
                {
                    aaData = transactionDetails,
                    sEcho = param.sEcho,
                    iTotalDisplayRecords = totalCount,
                    iTotalRecords = totalCount
                }
                    , JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { statusCode = -101, transactionDetails = "" });
            }
        }
        public ActionResult GetTransactionAlertInfo(DataTablesParam param, String sProjectName, String sInterfaceId, String sExceptionCode, String sExceptionName, String sExceptionDescription, string sFromDate, string sToDate)
        {
            try
            {
                List<TransactionAlertInfo> transactionAlertInfos = new List<TransactionAlertInfo>();
                int pageNo = 1;
                if (param.iDisplayStart >= param.iDisplayLength)
                    pageNo = (param.iDisplayStart / param.iDisplayLength) + 1;

                long totalCount = 0;

                int fromRecord = ((pageNo - 1) * param.iDisplayLength) + 1;
                int toRecord = pageNo * param.iDisplayLength;

                // Sorting
                string Orderby = "  ORDER BY A.IDENTIFIER ASC";
                var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);
                var sortDirection = Request["sSortDir_0"]; // asc or desc
                if (sortColumnIndex == 0)
                    Orderby = " ORDER BY NVL(C.PROJECT,'UNKNOWN') " + sortDirection?.ToUpper();
                if (sortColumnIndex == 1)
                    Orderby = " ORDER BY a.key " + sortDirection?.ToUpper();
                if (sortColumnIndex == 2)
                    Orderby = " ORDER BY a.cmsfapi_create_date_time " + sortDirection?.ToUpper();
                if (sortColumnIndex == 3)
                    Orderby = " ORDER BY a.source_system " + sortDirection?.ToUpper();
                if (sortColumnIndex == 4)
                    Orderby = " ORDER BY a.source_application " + sortDirection?.ToUpper();
                if (sortColumnIndex == 5)
                    Orderby = " ORDER BY a.destination_system " + sortDirection?.ToUpper();
                if (sortColumnIndex == 6)
                    Orderby = " ORDER BY a.identifier " + sortDirection?.ToUpper();
                if (sortColumnIndex == 7)
                    Orderby = " ORDER BY b.exception_code " + sortDirection?.ToUpper();
                if (sortColumnIndex == 8)
                    Orderby = " ORDER BY b.exception_name " + sortDirection?.ToUpper();
                if (sortColumnIndex == 9)
                    Orderby = " ORDER BY b.exception_description " + sortDirection?.ToUpper();
                if (sortColumnIndex == 10)
                    Orderby = " ORDER BY SUBSTR(b.exception_message,0,150) " + sortDirection?.ToUpper();
               


                transactionAlertInfos = transactionSummaryService.GetTransactionAlertInfo(sProjectName, sInterfaceId, sExceptionCode, sExceptionName, sExceptionDescription, sFromDate, sToDate, fromRecord, toRecord, Orderby);
                if (transactionAlertInfos.Count > 0)
                    totalCount = transactionAlertInfos.ElementAt(0).Rcount;
                else
                    totalCount = 0;
                return Json(new
                {
                    aaData = transactionAlertInfos,
                    sEcho = param.sEcho,
                    iTotalDisplayRecords = totalCount,
                    iTotalRecords = totalCount
                }
                    , JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { statusCode = -101, transactionDetails = "" });
            }
        }
        public ActionResult GetTransactionReprocessInfo(DataTablesParam param, String sProjectName, String sInterfaceId, String sRequiredAction, string sFromDate, string sToDate)
        {
            try
            {
                List<TransactionReprocessInfo> transactionReprocessInfos = new List<TransactionReprocessInfo>();
                int pageNo = 1;
                if (param.iDisplayStart >= param.iDisplayLength)
                    pageNo = (param.iDisplayStart / param.iDisplayLength) + 1;

                long totalCount = 0;

                int fromRecord = ((pageNo - 1) * param.iDisplayLength) + 1;
                int toRecord = pageNo * param.iDisplayLength;

                // Sorting
                string Orderby = "  ORDER BY A.IDENTIFIER ASC";
                var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);
                var sortDirection = Request["sSortDir_0"]; // asc or desc
                if (sortColumnIndex == 0)
                    Orderby = " ORDER BY NVL(B.PROJECT,'UNKNOWN') " + sortDirection?.ToUpper();
                if (sortColumnIndex == 1)
                    Orderby = " ORDER BY KEY " + sortDirection?.ToUpper();
                if (sortColumnIndex == 2)
                    Orderby = " ORDER BY IDENTIFIER " + sortDirection?.ToUpper();
                if (sortColumnIndex == 3)
                    Orderby = " ORDER BY CREATE_DATE_TIME " + sortDirection?.ToUpper();
                if (sortColumnIndex == 4)
                    Orderby = " ORDER BY COMPONENT_NAME " + sortDirection?.ToUpper();
                if (sortColumnIndex == 5)
                    Orderby = " ORDER BY SUBSTR(REPROCESS_CONTEXTS,0,100) " + sortDirection?.ToUpper();                
                if (sortColumnIndex == 6)
                    Orderby = " ORDER BY SUBSTR(REPROCESS_CONTEXT_DESCRIPTIONS,0,100) " + sortDirection?.ToUpper();
               

                transactionReprocessInfos = transactionSummaryService.GetTransactionReprocessInfo(sProjectName, sInterfaceId, sRequiredAction, sFromDate, sToDate, fromRecord, toRecord, Orderby);
                if (transactionReprocessInfos.Count > 0)
                    totalCount = transactionReprocessInfos.ElementAt(0).Rcount;
                else
                    totalCount = 0;
                return Json(new
                {
                    aaData = transactionReprocessInfos,
                    sEcho = param.sEcho,
                    iTotalDisplayRecords = totalCount,
                    iTotalRecords = totalCount
                }
                    , JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { statusCode = -101, transactionDetails = "" });
            }
        }
        public ActionResult GetInterface(string fromdate, string todate, int info)
        {
            List<CMSFRUN_EAI_REPROCESS_LOG> lstProject = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            try
            {
                lstProject = transactionSummaryService.GetInterface(fromdate, todate,info);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(lstProject, JsonRequestBehavior.AllowGet);

        }
        public ActionResult GetProjectKey(string fromdate, string todate, int info)
        {
            List<CMSFRUN_EAI_REPROCESS_LOG> lstprojectkey = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            try
            {
                lstprojectkey = transactionSummaryService.GetProjectKey(fromdate, todate,info);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(lstprojectkey, JsonRequestBehavior.AllowGet);

        }

        public ActionResult GetDropdowns(string fromdate, string todate)
        {
            try
            {
                return Json(transactionSummaryService.LoadDropdowns(fromdate, todate));
            }
            catch(Exception ex)
            {
                return Json("");
            }
        }
    }
}