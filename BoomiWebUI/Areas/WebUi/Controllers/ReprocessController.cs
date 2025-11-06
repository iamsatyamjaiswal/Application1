using BoomiWebUI.Infrastructure.Common;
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

namespace BoomiWebUI.Areas.WebUi.Controllers
{
    public class ReprocessController : Controller
    {
        // GET: WebUi/Reprocess
        #region Variable
        IReprocessUtilityService reprocessUtilityService;
        #endregion

        #region Constructor
        public ReprocessController(IReprocessUtilityService reprocessUtilityService)
        {
            this.reprocessUtilityService = reprocessUtilityService;
        }
        #endregion

        #region Action
        // GET: SILASAdmin/SilasTransactions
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
        public ActionResult GetInterface(string fromdate, string todate , string Reqaction)
        {

            List<CMSFRUN_EAI_REPROCESS_LOG> lstProject = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            try
            {
                string LoginCDSID = Convert.ToString(HttpContext.Session["CDSID"]);
                lstProject = reprocessUtilityService.GetInterface(fromdate, todate, LoginCDSID , Reqaction);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(lstProject, JsonRequestBehavior.AllowGet);

        }
        public ActionResult GetProjectKey(string fromdate, string todate)
        {
            List<CMSFRUN_EAI_REPROCESS_LOG> lstprojectkey = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            try
            {
                lstprojectkey = reprocessUtilityService.GetProjectKey(fromdate, todate);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(lstprojectkey, JsonRequestBehavior.AllowGet);

        }
        public JsonResult GetProject(DataTablesParam param, string identifier, string reprocess_context, string reprocess_context_Desc, string reprocess_Req_Msg, string fromdate, string todate, string Reqaction, string interfacekey, string project)
        {
            string LoginCDSID = Convert.ToString(HttpContext.Session["CDSID"]);
            List<CMSFRUN_EAI_REPROCESS_LOG> List = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            int pageNo = 1;
            if (param.iDisplayStart >= param.iDisplayLength)
                pageNo = (param.iDisplayStart / param.iDisplayLength) + 1;

            long totalCount = 0;
            if (param.sSearch != null)
            {
                // List = reprocessUtilityService.GetProject("", "D901", "", "");
                totalCount = List.Where(x => x.REPROCESSED_BY.Contains(param.sSearch) || x.KEY.Contains(param.sSearch)).Count();

                List = List.Where(x => x.REPROCESS_CONTEXTS.Contains(param.sSearch) || x.REPROCESS_JMS_DESTINATION.Contains(param.sSearch) || x.REPROCESS_CONTEXT_DESCRIPTIONS.Contains(param.sSearch))

                    .OrderBy(x => x.IDENTIFIER)
                    .Skip((pageNo - 1) * param.iDisplayLength)
                    .Take(param.iDisplayLength)

                    .Select(x => new CMSFRUN_EAI_REPROCESS_LOG
                    {
                        IDENTIFIER = x.IDENTIFIER,
                        REPROCESSED_BY = x.REPROCESSED_BY,
                        KEY = x.KEY,
                        CREATE_DATE_TIME = x.CREATE_DATE_TIME,
                    }).ToList();
            }
            else
            {
                int fromRecord = ((pageNo - 1) * param.iDisplayLength) + 1;
                int toRecord = pageNo * param.iDisplayLength;

                // Sorting
                string Orderby = "  ORDER BY A.IDENTIFIER ASC";
                var sortColumnIndex = Convert.ToInt32(Request["iSortCol_0"]);
                var sortDirection = Request["sSortDir_0"]; // asc or desc
                if (sortColumnIndex == 1 && sortDirection == "asc")
                {
                    Orderby = " ORDER BY B.PROJECT ASC";
                }
                if (sortColumnIndex == 1 && sortDirection == "desc")
                {
                    Orderby = "  ORDER BY B.PROJECT DESC";
                }
                if (sortColumnIndex == 2 && sortDirection == "asc")
                {
                    Orderby = "  ORDER BY A.KEY ASC";
                }
                if (sortColumnIndex == 2 && sortDirection == "desc")
                {
                    Orderby = "  ORDER BY A.KEY DESC";
                }
                if (sortColumnIndex == 3 && sortDirection == "asc")
                {
                    Orderby = "  ORDER BY A.IDENTIFIER ASC";
                }
                if (sortColumnIndex == 3 && sortDirection == "desc")
                {
                    Orderby = "  ORDER BY A.IDENTIFIER DESC";
                }

                if (sortColumnIndex == 6 && sortDirection == "asc")
                {
                    Orderby = "  ORDER BY A.CREATE_DATE_TIME ASC";
                }
                if (sortColumnIndex == 6 && sortDirection == "desc")
                {
                    Orderby = "  ORDER BY A.CREATE_DATE_TIME DESC";
                }

                List = reprocessUtilityService.GetProject(identifier, reprocess_context, reprocess_context_Desc, reprocess_Req_Msg, fromdate, todate, Reqaction, interfacekey, project, fromRecord, toRecord, Orderby, LoginCDSID);
                if (List.Count > 0)
                {
                    totalCount = List.ElementAt(0).Rcount;
                }
                else
                {
                    totalCount = 0;
                }

               
            }



         
            return Json(new
            {
                aaData = List,
                sEcho = param.sEcho,
                iTotalDisplayRecords = totalCount,
                iTotalRecords = totalCount
            }
                , JsonRequestBehavior.AllowGet);

        }

        public ActionResult Reprocess_identifier(string Identifiers)
        {
            string msg = "";
            try
            {
                bool status = reprocessUtilityService.Reprocess_identifier(Identifiers);
                msg = status.ToString();
            }
            catch(Exception ex)
            {
                //throw ex;
                msg = ex.Message;
            }
            if (msg=="True")
            {
                return Json(new { success = true, responseText = "Reprocess data updated successfully." }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, responseText = "Error ! " + msg }, JsonRequestBehavior.AllowGet);
            }
            //return Json(msg, JsonRequestBehavior.AllowGet);

        }
        public ActionResult Ignore_identifier(string Identifiers)
        {
            string msg = "";
            try
            {
                bool status = reprocessUtilityService.Ignore_identifier(Identifiers);
                msg = status.ToString();
            }
            catch (Exception ex)
            {
                //throw ex;
                msg = ex.Message;
            }
            if (msg == "True")
            {
                return Json(new { success = true, responseText = "Ignore data updated successfully." }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, responseText = "Error ! " + msg }, JsonRequestBehavior.AllowGet);
            }
            //return Json(msg, JsonRequestBehavior.AllowGet);

        }

        /*----Get All Role Master---*/
        public ActionResult ShowMesDetails(string mesid)
        {
            List<MesDetails> lstMesDetails = null;
            try
            {
                lstMesDetails = reprocessUtilityService.GetMesDetails(mesid);
            }
            catch (Exception ex)
            {
                throw;
            }
            return Json(lstMesDetails, JsonRequestBehavior.AllowGet);
        }

       
        #endregion
    }
}