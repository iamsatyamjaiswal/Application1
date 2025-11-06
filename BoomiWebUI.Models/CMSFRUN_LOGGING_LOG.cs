using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Models
{
    public class CMSFRUN_LOGGING_LOG
    {
        public int IDENTIFIER { get; set; }
        public string TRANSACTIONID { get; set; }
        public string KEY { get; set; }
        public string LOG_WARN { get; set; }
        public string FRONTEND_DELIVERY_CHANNEL_NAME { get; set; }
        public string TRANSACTION_IN_TIME { get; set; }
        public string TRANSACTION_OUT_TIME { get; set; }
        public string TRANSACTION_ELAPSED_TIME1 { get; set; }
        public string TRANSACTION_ELAPSED_TIME2 { get; set; }
        public string TRANSACTION_PATTERN { get; set; }
        public string SYNC_TYPE { get; set; }
        public string LOG_INFORMATION { get; set; }
        public string WARN_INFORMATION { get; set; }
        public string EMAIL_ATTACHMENTS_INFORMATION { get; set; }
        public string TIME_TRACKINGS_HEADER { get; set; }
        public string PAYLOAD { get; set; }
    }
}
