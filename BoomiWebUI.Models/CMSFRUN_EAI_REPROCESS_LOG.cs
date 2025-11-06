using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Models
{
   public class CMSFRUN_EAI_REPROCESS_LOG
    {
        public int IDENTIFIER { get; set; }
        public string TRANSACTIONID { get; set; }
        public string KEY { get; set; }
        public string CREATE_DATE_TIME { get; set; }
        public string COMPONENT_NAME { get; set; }
        public string REPROCESS_CONTEXTS { get; set; }
        public string REPROCESS_CONTEXT_DESCRIPTIONS { get; set; }
        public string REREFENCE_TIME_TRACK_NUMBER { get; set; }
        public string REPROCESS_JMS_DESTINATION { get; set; }
        public string MSG_SELECTOR_TARGET_VALUE { get; set; }
        public string MSG_SELECTOR_INTERFACE_VALUE { get; set; }
        public string REQUIRED_ACTION { get; set; }
        public string TAKEN_ACTION_STATUS { get; set; }
        public string TAKEN_ACTION_DATE_TIME { get; set; }
        public string REPROCESS_REFERENCE_MESSAGE { get; set; }
        public string REPROCESS_REQUEST_MESSAGE { get; set; }
        public string REPROCESSED_BY { get; set; }
        public string Project { get; set; }
        public List<CMSFRUN_EAI_REPROCESS_LOG> lstproject { get; set; }
        public string MES_ID { get; set; }
        public int Rcount { get; set; }
    }
}
