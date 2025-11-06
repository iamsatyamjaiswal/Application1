
using BoomiWebUI.Models;
using BoomiWebUI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BoomiWebUI.Areas.WebUi.Controllers
{
    public class PassThroughController : Controller
    {
        #region Variable
        IPassThroughService iPassThroughService;
        #endregion


        #region Constructor
        public PassThroughController(IPassThroughService iPassThroughService)
        {
            this.iPassThroughService = iPassThroughService;
        }
        #endregion
        // GET: WebUi/PassThrough
        public ActionResult Index()
        {
           
             return View();
        }
        public ActionResult GetDetails(string interfacename)
        {
            PassThrough model = new PassThrough();
            if (!string.IsNullOrEmpty(interfacename))
            {
                model = iPassThroughService.GetDetailsByKey(interfacename);
                //model.InterfaceName = "Test Interface";
                //model.TransferPattern = "queCommonRouting#queToMFTSourcePattern#queToMFTSource#queToMFTDestination";
                //model.SchedulerEnabled = "Y";
                //model.JCAPSServerEnabled = "N";
            }
            return Json(model, JsonRequestBehavior.AllowGet);
        }

        // POST: Friend/AddFriend
        [HttpPost]
        public ActionResult SaveData(PassThrough ps)
        {
            dynamic showMessageString = string.Empty;
            try
            {
                //Write your database insert code / activities

                //  DateTime dt = Convert.ToDateTime(userDate);
                showMessageString = new
                {
                   Message="Saved Successfully"
                };
                return Json(showMessageString, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public ActionResult EnableDisableData(string key ,string actionflag)
        {
            dynamic showMessageString = string.Empty;
            try
            {
              string msg=  iPassThroughService.EnableDisableData(key, actionflag);
             
                return Json(msg, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}