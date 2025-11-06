using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Models
{
    public class TrialNo
    {
        public int IDENTIFIER { get; set; }
        public string TRANSACTION_ID { get; set; }
        public string KEY { get; set; }
        public string MES_ID { get; set; }
        public string TRANSACTION_IN_TIME { get; set; }
        public string TRANSACTION_OUT_TIME { get; set; }
        public string REQUEST_PAYLOAD { get; set; }
        public string RESPONSE_PAYLOAD { get; set; }
        public string STATUS { get; set; }
        public string FLAG { get; set; }
        public string REPROCESS_CONTEXTS { get; set; }
        public string REPROCESS_CONTEXT_DESCRIPTIONS { get; set; }
        public string EXCEPTION_CODE { get; set; }
        public string EXCEPTION_NAME { get; set; }
        public string EXCEPTION_DESCRIPTION { get; set; }
        public string REPROCESS_JMS_DESTINATION { get; set; }
        public string MSG_SELECTOR_TARGET_VALUE { get; set; }
        public string MES_PAYLOAD { get; set; }
        public List<TrialNo> lstTrialNo { get; set; }
        
    }
}
