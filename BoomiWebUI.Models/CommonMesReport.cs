using System.Collections.Generic;
using BoomiWebUI.Models.MesReporting.Payloads;
using BoomiWebUI.Models.MesReporting.DTOs;
using BoomiWebUI.Models.MesReporting.Payloads.BackflushScrap;
using BoomiWebUI.Models.MesReporting.Payloads.CockpitBackflush;
using BoomiWebUI.Models.MesReporting.Reports;

namespace BoomiWebUI.Models
{
    public static class CommonMesReport
    {
        public static string DetermineErrorType(string errorDesc, string key)
        {
            string Description = errorDesc;
            string Interface_key = key;

            string Error1 = "Item not defined on this production line";
            string Error2 = "Unable to issue or receive for item";
            string Error3 = "Item does not exist on this bill of material";
            string Error4 = "You cannot have multiple items for same site/loc/lot-serial/ref";
            string Error5 = "Cum order is closed";
            string Error6 = "Quantity available in site location for lot/serial";
            string Error7 = "Restricted transaction for status code";
            string Error8 = "Error while processing QDoc. Full transaction roll back";
            string Error9 = "Location does not exist";
            string Error10 = "Site production line does not exist";
            string Error11 = "Item number does not exist";
            string Error12 = "Routing does not exist";
            string Error13 = "Restricted procedure for item status code";
            string Error14 = "Period has been closed for entity";
            string Error15 = "Operation does not exist";
            string Error16 = "Employee number does not exist";
            string Error17 = "Location/Item/Lot/Serial does not exist";
            string Error18 = "User is not allowed to access this function";
            string Error19 = "Reason code does not exist";
            string Error20 = "Unexploded schedules within consumption period";
            string Error21 = "Error while processing QDoc";
            string Error22 = "Error processing data";

            string key1 = "CockpitBackflush_VTL_IPG";
            string key3 = "Material_RTL_IPG";

            string errType = "";

            if (Description.Contains(Error1) || Description.Contains(Error2) || Description.Contains(Error3) || Description.Contains(Error4) || Description.Contains(Error5) || Description.Contains(Error6) || Description.Contains(Error7) || Description.Contains(Error8) || Description.Contains(Error9) || Description.Contains(Error10) || Description.Contains(Error11) || Description.Contains(Error12) || Description.Contains(Error13) || Description.Contains(Error14) || Description.Contains(Error15) || Description.Contains(Error16) || Description.Contains(Error17) || Description.Contains(Error18) || Description.Contains(Error19) || Description.Contains(Error20) || Description.Contains(Error21))
            {
                errType = "Business";
            }

            else if ((Description.Contains(Error21) || Description.Contains(Error22)) && (Interface_key.Contains(key1) || Interface_key.Contains(key3)
                || Interface_key.Contains(key3)))
            {
                errType = "Business";
            }
            else
            {
                errType = "Technical";
            }
            return errType;
        }

        public static List<MES_Report_CockpitBackflush> GetFinalReportCockpitBackflush1(List<Reprocess_Log_CockpitBackflush> repLogData)
        {
            var deserialList = new List<Reprocess_Log_CockpitBackflush_DTO>();

            foreach (var list in repLogData)
            {
                deserialList.Add(new Reprocess_Log_CockpitBackflush_DTO
                {
                    Identifier = list.Identifier,
                    Key = list.Key,
                    TransactionId = list.TransactionId,
                    CreateDateTime = list.CreateDateTime,
                    ReprocessContextDescription = list.ReprocessContextDescription,
                    RequiredAction = list.RequiredAction,
                    TakenActionStatus = list.TakenActionStatus,
                    Payload = list.Payload,
                    Error_Type = list.Error_Type
                });
            }

            List<MES_Report_CockpitBackflush> backflushReport = new List<MES_Report_CockpitBackflush>();
            foreach (var list in deserialList)
            {
                backflushReport.Add(new MES_Report_CockpitBackflush
                {
                    MES_ID = list.Payload.MES_ID,
                    INTERFACE_KEY = list.Key,
                    BOOMI_ID = list.Identifier,
                    DOMAIN = list.Payload.DOMAIN,
                    SITE = list.Payload.SITE,
                    PART_NO = list.Payload.PART_NO,
                    REPORTDATE = list.CreateDateTime,
                    SHIFT = list.Payload.SHIFT,
                    QTY = list.Payload.QTY,
                    LINE = list.Payload.LINE,
                    ERROR_DESCRIPTION = list.ReprocessContextDescription,
                    BOOMI_TIMESTAMP = list.CreateDateTime,
                    PLANT_LOCAL_TIMESTAMP = list.CreateDateTime,
                    ACTION_REQUESTED = list.RequiredAction,
                    ACTION_TAKEN = list.RequiredAction,
                    ACTION_STATUS = list.TakenActionStatus,
                    QAD_REFERENCE = list.TransactionId,
                    ERROR_TYPE = list.Error_Type
                });
            }

            return backflushReport;

        }

        public static dynamic GetFinalReportCockpitBackflush(List<Reprocess_Log> repLogData)
        {
            if (repLogData[0].Key.Contains("CockpitBackflush"))
            {
                List<MES_Report_CockpitBackflush> report = new List<MES_Report_CockpitBackflush>();
                foreach (var list in repLogData)
                {
                    var deserializedPayload = list.Payload as XML_CockpitBackflush;
                    report.Add(new MES_Report_CockpitBackflush
                    {
                        INTERFACE_KEY = list.Key,
                        BOOMI_ID = list.Identifier,
                        REPORTDATE = list.CreateDateTime,
                        ERROR_DESCRIPTION = list.ReprocessContextDescription,
                        BOOMI_TIMESTAMP = list.CreateDateTime,
                        PLANT_LOCAL_TIMESTAMP = list.CreateDateTime,
                        ACTION_REQUESTED = list.RequiredAction,
                        ACTION_TAKEN = list.RequiredAction,
                        ACTION_STATUS = list.TakenActionStatus,
                        QAD_REFERENCE = list.TransactionId,
                        ERROR_TYPE = list.Error_Type,
                        MES_ID = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].LMesid,
                        DOMAIN = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsSessionContext.TtContext[0].PropertyValue,
                        SITE = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.Site,
                        PART_NO = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].Part,
                        SHIFT = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.Shift,
                        QTY = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].QtyProc,
                        LINE = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].Line
                    });
                }

//New Logic for Fetch Data from Payload

                //foreach (var list in repLogData)
                //{
                //    var deserializedPayload = list.Payload as XML_CockpitBackflush;
                //    report.Add(new MES_Report_CockpitBackflush
                //    {
                //        INTERFACE_KEY = list.Key,
                //        BOOMI_ID = list.Identifier,
                //        REPORTDATE = list.CreateDateTime,
                //        ERROR_DESCRIPTION = list.ReprocessContextDescription,
                //        BOOMI_TIMESTAMP = list.CreateDateTime,
                //        PLANT_LOCAL_TIMESTAMP = list.CreateDateTime,
                //        ACTION_REQUESTED = list.RequiredAction,
                //        ACTION_TAKEN = list.RequiredAction,
                //        ACTION_STATUS = list.TakenActionStatus,
                //        QAD_REFERENCE = list.TransactionId,
                //        ERROR_TYPE = list.Error_Type,
                //        MES_ID = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].LMesid,
                //        DOMAIN = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsSessionContext.TtContext[0].PropertyValue,
                //        SITE = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.Site,
                //        PART_NO = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].Part,
                //        SHIFT = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.Shift,
                //        QTY = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].QtyProc,
                //        LINE = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush[0].Line
                //    });
                //}
                return report;
            }

            else if (repLogData[0].Key.Contains("BackflushScrap"))
            {
                List<MES_Report_CockpitBackflush> report = new List<MES_Report_CockpitBackflush>();
                foreach (var list in repLogData)
                {
                    var deserializedPayload = list.Payload as XML_BackflushScrap;
                    report.Add(new MES_Report_CockpitBackflush
                    {
                        INTERFACE_KEY = list.Key,
                        BOOMI_ID = list.Identifier,
                        REPORTDATE = list.CreateDateTime,
                        ERROR_DESCRIPTION = list.ReprocessContextDescription,
                        BOOMI_TIMESTAMP = list.CreateDateTime,
                        PLANT_LOCAL_TIMESTAMP = list.CreateDateTime,
                        ACTION_REQUESTED = list.RequiredAction,
                        ACTION_TAKEN = list.RequiredAction,
                        ACTION_STATUS = list.TakenActionStatus,
                        QAD_REFERENCE = list.TransactionId,
                        ERROR_TYPE = list.Error_Type,
                        MES_ID = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush.LMesid,
                        DOMAIN = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsSessionContext.TtContext[0].PropertyValue,
                        SITE = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.Site,
                        PART_NO = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush.Part,
                        SHIFT = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.Shift,
                        QTY = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush.QtyProc,
                        LINE = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush.Line
                    });
                }
                return report;
            }

            else if (repLogData[0].Key.Contains("SerialLabel"))
            {
                List<MES_Report_CockpitBackflush> report = new List<MES_Report_CockpitBackflush>();
                foreach (var list in repLogData)
                {
                    var deserializedPayload = list.Payload as XML_BackflushScrap;
                    report.Add(new MES_Report_CockpitBackflush
                    {
                        INTERFACE_KEY = list.Key,
                        BOOMI_ID = list.Identifier,
                        REPORTDATE = list.CreateDateTime,
                        ERROR_DESCRIPTION = list.ReprocessContextDescription,
                        BOOMI_TIMESTAMP = list.CreateDateTime,
                        PLANT_LOCAL_TIMESTAMP = list.CreateDateTime,
                        ACTION_REQUESTED = list.RequiredAction,
                        ACTION_TAKEN = list.RequiredAction,
                        ACTION_STATUS = list.TakenActionStatus,
                        QAD_REFERENCE = list.TransactionId,
                        ERROR_TYPE = list.Error_Type,
                        MES_ID = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush.LMesid,
                        DOMAIN = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsSessionContext.TtContext[0].PropertyValue,
                        SITE = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.Site,
                        PART_NO = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush.Part,
                        SHIFT = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.Shift,
                        QTY = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush.QtyProc,
                        LINE = deserializedPayload.Payload.Envelope.Body.RecordBackflush.DsBackflush.Backflush.ItemBackflush.Line
                    });
                }
                return report;
            }
            else
            {
                return "sss";
            }
        }
    }
}
