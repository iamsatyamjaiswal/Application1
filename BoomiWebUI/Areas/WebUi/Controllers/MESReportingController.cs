using BoomiWebUI.Models;
using BoomiWebUI.Services;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BoomiWebUI.Areas.WebUi.Controllers
{
    public class MESReportingController : Controller
    {
        #region Variable
        private IMESReportingServices mESReportingServices;
        private static TimeZoneInfo Eastern_Standard_Time = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        public string Identifier { get; set; }
        #endregion
        #region Constructor
        public MESReportingController(IMESReportingServices mESReportingServices)
        {
            this.mESReportingServices = mESReportingServices;
        }
        #endregion

        #region Action
        // GET: WebUi/MESReporting
        public ActionResult Index()
        {
            return View();
        }

        /*----Get All Interface Key---*/
        public ActionResult FillInterfaceKey()
        {
            List<MesReprting> lstinterface = null;
            try
            {
                string LoginCDSID = Convert.ToString(HttpContext.Session["CDSID"]);
                lstinterface = mESReportingServices.GetInterfaceList(LoginCDSID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(lstinterface, JsonRequestBehavior.AllowGet);
        }
        public ActionResult FillSiteName(string interfacekey)
        {
            List<MesReprting> istsite = null;
            try
            {

                istsite = mESReportingServices.GetSiteList(interfacekey);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Json(istsite, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadMesReport(string fromdate, string Todate, string errortype, string actionstatus, string Key, string site)
        {
            try
            {
                DateTime dateTime_Eastern = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Eastern_Standard_Time);
                string Request_in_time = dateTime_Eastern.ToString("yyyy-MM-dd_HH_mm_ss_fff");

                string viewName = "";
                string SearchValues = "";
                if (!string.IsNullOrEmpty(Key))
                {
                    if (Key.ToString().StartsWith("Backflush") || Key.ToString().StartsWith("CockpitBackflush") || Key.ToString().StartsWith("ItemBackflushContainer") || Key.ToString().StartsWith("Morocco_Tetouan"))
                    {
                        viewName = "JCAPS_ERR_RPT_BACKFLUSH_VW";
                    }
                    else if (Key.ToString().StartsWith("Material"))
                    {
                        viewName = "JCAPS_ERR_RPT_MATERIAL_VW";
                    }
                    else if (Key.ToString().StartsWith("SerialLabel"))
                    {
                        viewName = "JCAPS_ERR_RPT_SERIALLABEL_VW";
                    }
                    else if (Key.ToString().StartsWith("ProdPlanning"))
                    {
                        viewName = "JCAPS_ERR_RPT_PRODPLANNING_VW";
                    }
                    else if (Key.ToString().StartsWith("CNTTRF"))
                    {
                        viewName = "JCAPS_ERR_RPT_CNTTRF_VW";
                    }
                    //else if (Key.ToString().StartsWith("IssuesUnplannedScrap"))
                    //{
                    //   // viewName = "JCAPS_ERR_RPT_CNTTRF_VW";
                    //}
                    if (!string.IsNullOrEmpty(fromdate) && !string.IsNullOrEmpty(Todate))
                    {
                        Dictionary<string, string> myDictionary = new Dictionary<string, string>();

                        if (!string.IsNullOrEmpty(actionstatus) && actionstatus != "ALL")
                        {
                            //myDictionary.Add("ACTION_STATUS", actionstatus);
                            myDictionary.Add("TAKEN_ACTION_STATUS", actionstatus);
                        }
                        if (!string.IsNullOrEmpty(errortype) && errortype != "ALL")
                        {
                            myDictionary.Add("ERROR_TYPE", errortype);
                        }
                        //if (!string.IsNullOrEmpty(site))
                        //{
                        //    myDictionary.Add("SITE", site);
                        //}
                        if (!string.IsNullOrEmpty(Key))
                        {
                            //myDictionary.Add("INTERFACE_KEY", Key);
                            myDictionary.Add("KEY", Key);
                        }

                        foreach (var entry in myDictionary)
                        {
                            SearchValues += entry.Key + " = '" + entry.Value + "' AND ";
                        }
                        SearchValues = SearchValues.Substring(0, SearchValues.LastIndexOf("AND"));
                        //SearchValues = SearchValues.Replace("AND SITE = '4905'", "");
                        string FinalQuery = "";
                        //FinalQuery = "SELECT * FROM EAIDATA01." + viewName + " A WHERE SUBSTR(JCAPS_TIMESTAMP,0,10) BETWEEN '" + fromdate + "' AND '" + Todate + "' AND  " + SearchValues + " order by JCAPS_TIMESTAMP";
                        FinalQuery = "SELECT * FROM EAICMSF01.CMSFRUN_EAI_REPROCESS_LOG WHERE SUBSTR(CREATE_DATE_TIME,0,10) BETWEEN '" + fromdate + "' AND '" + Todate + "' AND  " + SearchValues + " order by CREATE_DATE_TIME";
                        DataTable dataTable = new DataTable();
                        dataTable = mESReportingServices.GetMESRecords(FinalQuery,Key);

                        string EmptyDataSetHeader = Key + "_" + "Report";
                        string DataSetHeader = Key;
                        var workbook = new XLWorkbook();

                        var worksheet = workbook.Worksheets.Add("Sheet1");
                        using (var stream = new MemoryStream())
                        {
                            if (dataTable.Rows.Count > 0)
                            {
                                worksheet.Cell("A1").Value = EmptyDataSetHeader;
                                DataRow emptyRow = dataTable.NewRow();
                                emptyRow[0] = "";
                                dataTable.Rows.Add(emptyRow);
                                DataRow dr1 = dataTable.NewRow();
                                dr1[0] = "Report Filters : ";
                                dataTable.Rows.Add(dr1);
                                DataRow dr2 = dataTable.NewRow();
                                dr2[0] = "INTERFACE :  " + Key + " ";
                                dataTable.Rows.Add(dr2);
                                DataRow dr3 = dataTable.NewRow();
                                dr3[0] = "DATE : " + fromdate + " To " + Todate;
                                dataTable.Rows.Add(dr3);
                                DataRow dr4 = dataTable.NewRow();
                                dr4[0] = "";
                                dataTable.Rows.Add(dr4);
                                DataRow dr5 = dataTable.NewRow();
                                dr5[0] = "SMRC Confidential";
                                dataTable.Rows.Add(dr5);

                                worksheet.Cell("A1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                worksheet.Cell("A1").Style.Fill.SetBackgroundColor(XLColor.FromArgb(0x4472C4));
                                worksheet.Cell("A1").Style.Font.SetFontColor(XLColor.White);
                                worksheet.Range("A1:R1").Row(1).Merge();
                                worksheet.Cell("A2").Value = "";
                                worksheet.Range("A2:R2").Row(1).Merge();

                                IXLCell cellForNewData = worksheet.Cell(worksheet.LastRowUsed().RowNumber() + 2, 1);
                                cellForNewData.InsertTable(dataTable);
                                worksheet.Tables.FirstOrDefault().ShowAutoFilter = false;
                                worksheet.Columns().AdjustToContents();
                            }

                            else
                            {
                                dataTable.Columns.Add("No Data", typeof(string));
                                worksheet.Cell("A1").Value = EmptyDataSetHeader;
                                DataRow emptyRow = dataTable.NewRow();
                                emptyRow[0] = "";
                                dataTable.Rows.Add(emptyRow);
                                DataRow dr1 = dataTable.NewRow();
                                dr1[0] = "Report Filters : ";
                                dataTable.Rows.Add(dr1);
                                DataRow dr2 = dataTable.NewRow();
                                dr2[0] = "INTERFACE : " + Key + " ";
                                dataTable.Rows.Add(dr2);
                                DataRow dr3 = dataTable.NewRow();
                                dr3[0] = "DATE : " + fromdate + " To " + Todate;
                                dataTable.Rows.Add(dr3);
                                DataRow dr4 = dataTable.NewRow();
                                dr4[0] = "";
                                dataTable.Rows.Add(dr4);
                                DataRow dr5 = dataTable.NewRow();
                                dr5[0] = "SMRC Confidential";
                                dataTable.Rows.Add(dr5);

                                worksheet.Rows().AdjustToContents();
                                worksheet.Columns().AdjustToContents();
                                worksheet.Cell("A1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                                worksheet.Cell("A1").Style.Fill.SetBackgroundColor(XLColor.FromArgb(0x4472C4));
                                worksheet.Cell("A1").Style.Font.SetFontColor(XLColor.White);
                                worksheet.Range("A1:R1").Row(1).Merge();
                                worksheet.Cell("A2").Value = "";
                                worksheet.Range("A2:R2").Row(1).Merge();
                                worksheet.Range("A4:R4").Style.Fill.SetBackgroundColor(XLColor.White);

                                worksheet.Range("A5:R5").Style.Fill.SetBackgroundColor(XLColor.FromArgb(0x4472C4));
                                worksheet.Range("A6:R7").Style.Fill.SetBackgroundColor(XLColor.FromArgb(0x4472C4));
                                worksheet.Range("A8:R8").Style.Fill.SetBackgroundColor(XLColor.FromArgb(0x4472C4));
                                worksheet.Range("A9:R9").Style.Fill.SetBackgroundColor(XLColor.FromArgb(0x4472C4));
                                worksheet.Range("A10:R10").Style.Fill.SetBackgroundColor(XLColor.FromArgb(0x4472C4));
                                worksheet.Range("A11:R11").Style.Fill.SetBackgroundColor(XLColor.FromArgb(0x4472C4));

                                worksheet.Range("A5:R5").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                                worksheet.Range("A5:R5").Style.Border.TopBorderColor = XLColor.FromArgb(0x4472C4);
                                worksheet.Cell("A5").Style.Font.SetFontColor(XLColor.White);

                                worksheet.Range("A6:R6").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                                worksheet.Range("A6:R6").Style.Border.TopBorderColor = XLColor.FromArgb(0x4472C4);
                                worksheet.Cell("A6").Style.Font.SetFontColor(XLColor.White);


                                worksheet.Range("A7:R7").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                                worksheet.Range("A7:R7").Style.Border.TopBorderColor = XLColor.FromArgb(0x4472C4);
                                worksheet.Cell("A7").Style.Font.SetFontColor(XLColor.White);


                                worksheet.Range("A8:R8").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                                worksheet.Range("A8:R8").Style.Border.TopBorderColor = XLColor.FromArgb(0x4472C4);
                                worksheet.Cell("A8").Style.Font.SetFontColor(XLColor.White);


                                worksheet.Range("A9:R9").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                                worksheet.Range("A9:R9").Style.Border.TopBorderColor = XLColor.FromArgb(0x4472C4);
                                worksheet.Cell("A9").Style.Font.SetFontColor(XLColor.White);


                                worksheet.Range("A10:R10").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                                worksheet.Range("A10:R10").Style.Border.TopBorderColor = XLColor.FromArgb(0x4472C4);
                                worksheet.Cell("A10").Style.Font.SetFontColor(XLColor.White);


                                worksheet.Range("A11:R11").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                                worksheet.Range("A11:R11").Style.Border.TopBorderColor = XLColor.FromArgb(0x4472C4);
                                worksheet.Cell("A11").Style.Font.SetFontColor(XLColor.White);



                                IXLCell cellForNewData = worksheet.Cell(worksheet.LastRowUsed().RowNumber() + 2, 1);
                                cellForNewData.InsertTable(dataTable);
                                worksheet.Tables.FirstOrDefault().ShowAutoFilter = false;
                                worksheet.Columns().AdjustToContents();
                            }


                            workbook.SaveAs(stream);
                            return File(stream.ToArray(), "application/vnd-openxmlformats-officedocument.spreadsheet.sheet", "" + Convert.ToString(HttpContext.Session["CDSID"]) + "_" + Request_in_time + ".xlsx");
                        }
                    }

                    //  return null;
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
        #endregion
    }
}