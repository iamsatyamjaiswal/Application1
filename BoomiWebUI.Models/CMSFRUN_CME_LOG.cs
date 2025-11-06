using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Models
{
    public class CMSFRUN_CME_LOG
    {
        public int IDENTIFIER { get; set; }
        public string TRANSACTIONID { get; set; }
        public string KEY { get; set; }
        public string LOG_WARN_ALERT { get; set; }
        public string IS_FINANCIAL_AUDIT { get; set; }
        public string IS_EAI_REPROCESS { get; set; }
        public string HAS_EMAIL_ATTACHMENTS { get; set; }
        public string NUMBER_OF_EAI_REPROCESSES { get; set; }
        public string EAI_REPROCESSES_ID_REFERENCES { get; set; }
        public string RETURN_CODE { get; set; }
        public string CMSFAPI_CREATE_DATE_TIME { get; set; }
        public string CREATE_DATE_TIME { get; set; }
        public string SOURCE_SYSTEM { get; set; }
        public string SOURCE_APPLICATION { get; set; }
        public string DESTINATION_SYSTEM { get; set; }
        public string PROJECT_PATH { get; set; }
        public string CONNECTIVITYMAP_NAME { get; set; }
        public string DEPLOYMENT_PROFILE_NAME { get; set; }
        public string COMPONENT_NAME { get; set; }
    }
}
