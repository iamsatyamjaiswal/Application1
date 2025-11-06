using BoomiWebUI.Models.MesReporting.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BoomiWebUI.Models.MesReporting.DTOs
{
    public class Reprocess_Log_CockpitBackflush_DTO
    {
        public int Identifier { get; set; }
        public string Key { get; set; }
        public string TransactionId { get; set; }
        public string CreateDateTime { get; set; }
        public string ReprocessContextDescription { get; set; }
        public string RequiredAction { get; set; }
        public string TakenActionStatus { get; set; }
        public XML_CockpitBackflush_DTO Payload { get; set; }
        public string Error_Type { get; set; }
    }
}