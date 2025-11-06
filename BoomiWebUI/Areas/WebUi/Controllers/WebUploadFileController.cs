
using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Services;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace BoomiWebUI.Areas.WebUi.Controllers
{
    public class WebUploadFileController : Controller
    {
        // GET: WebUi/WebUploadFile
        
        #region Variable
        IReprocessUtilityService reprocessUtilityService;
        #endregion

        #region Constructor
        public WebUploadFileController(IReprocessUtilityService reprocessUtilityService)
        {
            this.reprocessUtilityService = reprocessUtilityService;
        }
        #endregion
        public ActionResult FileUpload()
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
        public ActionResult PostFileUpload()
        {
            try
            {
                string updatedIdentifiers = string.Empty;
                HttpPostedFileBase httpPostedFile = Request.Files[0];
                JsonResult jsonResult = new JsonResult();
                string[] fileNameArray = httpPostedFile.FileName.Split('.');
                string fileName = fileNameArray[0] + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + "." + fileNameArray[1];
                string destination = Request.Form["destination"];
                if (httpPostedFile != null)
                {
                    string folder = Server.MapPath("/Content/UploadFiles");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);
                    string filePath = Path.Combine(folder, fileName);
                    httpPostedFile.SaveAs(filePath);
                    string fileContent = string.Empty;
                    using(StreamReader sr=new StreamReader(httpPostedFile.InputStream))
                    {
                        fileContent = sr.ReadToEnd();
                        if (destination.ToUpper() == "IGNORE")

                            updatedIdentifiers = reprocessUtilityService.ValidIdentifier(fileContent.Replace(@"\r\n", ""));
                       
                        if (!string.IsNullOrEmpty(updatedIdentifiers))
                        {
                          //  reprocessUtilityService.Ignore_identifier(fileContent.Replace(@"\r\n", ""));
                           
                            reprocessUtilityService.Ignore_identifier(updatedIdentifiers);

                        }
                        if (destination.ToUpper() == "REPROCESS")
                        {
                            updatedIdentifiers = reprocessUtilityService.ValidIdentifier(fileContent.Replace(Environment.NewLine, ""));

                            if (!string.IsNullOrEmpty(updatedIdentifiers))
                            {
                                // reprocessUtilityService.Reprocess_identifier(fileContent.Replace(Environment.NewLine, ""));
                                reprocessUtilityService.Reprocess_identifier(updatedIdentifiers);

                            }
                        }

                        //else

                        //updatedIdentifiers =reprocessUtilityService.ValidIdentifier(fileContent.Replace(Environment.NewLine, ""));

                        //if (!string.IsNullOrEmpty(updatedIdentifiers))
                        //{
                        //   // reprocessUtilityService.Reprocess_identifier(fileContent.Replace(Environment.NewLine, ""));
                        //    reprocessUtilityService.Reprocess_identifier(updatedIdentifiers);

                        //}
                    }
                    return Json(new { statusCode = 1, statusMessage = "File Uploaded Successfully...!" });
                }
                else
                    return Json(new { statusCode = -101, statusMessage = "Error in file uploading" });
            }
            catch(Exception ex)
            {
                return Json(new { statusCode = -102, statusMessage = "Please upload valid text file" });
            }           
        }

        [HttpGet]
        public ActionResult ViewData()
        {
            return View();
        }

        [HttpPost]
        public ActionResult GetExcelDownload(int SiteId)
        {
            using(var stream=new MemoryStream())
            {
                string EmptyDataSetHeader = "BackflushScrap_SALCEDA_IPG Report";
                string DataSetHeader = "CockpitBackflush_RCHN_IPG Report";
                DataTable dataTable = reprocessUtilityService.GetDataSetToExport(SiteId);
                var workbook = new XLWorkbook();
           
                var worksheet = workbook.Worksheets.Add("Sheet1");
                if(dataTable.Rows.Count>0)
                {
                    worksheet.Cell("A1").Value = DataSetHeader;
                    DataRow emptyRow = dataTable.NewRow();
                    emptyRow[0] = "";
                    dataTable.Rows.Add(emptyRow);
                    DataRow dr1 = dataTable.NewRow();
                    dr1[0] = "Report Filters : ";
                    dataTable.Rows.Add(dr1);
                    DataRow dr2 = dataTable.NewRow();
                    dr2[0] = "INTERFACE :  CockpitBackflush_RCHN_IPG";
                    dataTable.Rows.Add(dr2);
                    DataRow dr3 = dataTable.NewRow();
                    dr3[0] = "SITE : " + SiteId;
                    dataTable.Rows.Add(dr3);
                    DataRow dr4 = dataTable.NewRow();
                    dr4[0] = "STATUS : ALL";
                    dataTable.Rows.Add(dr4);
                    DataRow dr5 = dataTable.NewRow();
                    dr5[0] = "DATE : " + DateTime.Now;
                    dataTable.Rows.Add(dr5);
                    DataRow dr6 = dataTable.NewRow();
                    dr6[0] = "";
                    dataTable.Rows.Add(dr6);
                    DataRow dr7 = dataTable.NewRow();
                    dr7[0] = "SMRC Confidential";
                    dataTable.Rows.Add(dr7);
                }
                    
                else
                {
                    worksheet.Cell("A1").Value = EmptyDataSetHeader;
                    DataRow emptyRow = dataTable.NewRow();
                    emptyRow[0] = "";
                    dataTable.Rows.Add(emptyRow);
                    DataRow dr1 = dataTable.NewRow();
                    dr1[0] = "Report Filters : ";
                    dataTable.Rows.Add(dr1);
                    DataRow dr2 = dataTable.NewRow();
                    dr2[0] = "INTERFACE : BackflushScrap_SALCEDA_IPG";
                    dataTable.Rows.Add(dr2);
                    DataRow dr3 = dataTable.NewRow();
                    dr3[0] = "SITE : "+SiteId;
                    dataTable.Rows.Add(dr3);
                    DataRow dr4 = dataTable.NewRow();
                    dr4[0] = "STATUS : ALL";
                    dataTable.Rows.Add(dr4);
                    DataRow dr5 = dataTable.NewRow();
                    dr5[0] = "DATE : "+DateTime.Now;
                    dataTable.Rows.Add(dr5);
                    DataRow dr6 = dataTable.NewRow();
                    dr6[0] = "";
                    dataTable.Rows.Add(dr6);
                    DataRow dr7 = dataTable.NewRow();
                    dr7[0] = "SMRC Confidential";
                    dataTable.Rows.Add(dr7);
                }
                worksheet.Cell("A1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                worksheet.Cell("A1").Style.Fill.SetBackgroundColor(XLColor.LightBlue);
                worksheet.Range("A1:R1").Row(1).Merge();
                worksheet.Cell("A2").Value = "";
                worksheet.Range("A2:R2").Row(1).Merge();


                IXLCell cellForNewData = worksheet.Cell(worksheet.LastRowUsed().RowNumber() + 2, 1);
                cellForNewData.InsertTable(dataTable);             

                workbook.SaveAs(stream);
                return File(stream.ToArray(), "application/vnd-openxmlformats-officedocument.spreadsheet.sheet", "ExportData.xlsx");
            }
        }

        
    }
}