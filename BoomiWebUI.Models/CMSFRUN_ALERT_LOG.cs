using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Models
{
    public class CMSFRUN_ALERT_LOG
    {
        public int IDENTIFIER { get; set; }
        public string TRANSACTIONID { get; set; }
        public string KEY { get; set; }
        public string EMAIL_ATTACHMENTS_INFORMATION { get; set; }
        public string EXCEPTION_CODE { get; set; }
        public string EXCEPTION_NAME { get; set; }
        public string EXCEPTION_DESCRIPTION { get; set; }
        public string EXCEPTION_ATTRIBUTES_PAIRS { get; set; }
        public string EXCEPTION_MESSAGE { get; set; }
        public string EXCEPTION_STACKTRACE { get; set; }
        public string PAYLOAD { get; set; }
    }
}
