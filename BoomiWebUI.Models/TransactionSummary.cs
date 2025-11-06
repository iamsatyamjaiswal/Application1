using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Models
{
   public class TransactionSummary
    {
    }
    public class TransactionDetails
    {
        public int Rcount { get; set; }
        public string PROJECT { get; set; }
        public string INTERFACE_ID { get; set; }
        public string SOURCE_SYSTEM { get; set; }
        public string SOURCE_APPLICATION { get; set; }
        public string TARGET_SYSTEM { get; set; }
        public string IDENTIFIER { get; set; }
        public string LOGWARN { get; set; }
        public string PROCESS_START_TIME { get; set; }
        public string PROCESS_END_TIME { get; set; }
        public string ELAPSED_TIME { get; set; }
        public string LOG_INFO { get; set; }
        public string WARN_INFO { get; set; }
    }
    public class TransactionAlertInfo
    {
        public int Rcount { get; set; }
        public string PROJECT { get; set; }
        public string INTERFACE_ID { get; set; }
        public string SOURCE_SYSTEM { get; set; }
        public string SOURCE_APPLICATION { get; set; }
        public string TARGET_SYSTEM { get; set; }
        public string EXCEPTION_CODE { get; set; }
        public string EXCEPTION_NAME { get; set; }
        public string EXCEPTION_DESCRIPTION { get; set; }
        public string EXCEPTION_MESSAGE { get; set; }
        public string CMSFAPI_CREATE_DATE_TIME { get; set; }
        public string IDENTIFIER { get; set; }
    }
    public class TransactionReprocessInfo
    {
        public int Rcount { get; set; }
        public string PROJECT { get; set; }
        public string INTERFACE_ID { get; set; }        
        public string IDENTIFIER { get; set; }
        public string CREATED_DATE_TIME { get; set; }
        public string COMPONENT_NAME { get; set; }
        public string REPROCESS_CONTEXT { get; set; }
        public string REPROCESS_CONTEXT_DESC { get; set; }
    }
}
