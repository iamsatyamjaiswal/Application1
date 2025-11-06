using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BoomiWebUI.Models.MesReporting.DTOs
{
    public class XML_CockpitBackflush_DTO
    {
        public string MES_ID { get; set; }
        public string DOMAIN { get; set; }
        public string SITE { get; set; }
        public string PART_NO { get; set; }
        public string SHIFT { get; set; }
        public string QTY { get; set; }
        public string LINE { get; set; }
    }
}