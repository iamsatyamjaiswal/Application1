using BoomiWebUI.BusinessLogics;
using BoomiWebUI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Services
{
    public interface ITransactionSummaryService
    {
        List<string> GetTransactionSummary(string sFromDate, string sToDate);
        List<TransactionDetails> GetTransactionDetails(Boolean bInitFlag, String sProjectName, String sInterfaceId, String sRequiredAction, string sFromDate, string sToDate,int fromRecord,int toRecord,string Orderby);
        List<TransactionAlertInfo> GetTransactionAlertInfo(String sProjectName, String sInterfaceId, String sExceptionCode, String sExceptionName, String sExceptionDescription, string sFromDate, string sToDate, int fromRecord, int toRecord, string Orderby);
        List<TransactionReprocessInfo> GetTransactionReprocessInfo(string sProjectName, string sInterfaceId, string sRequiredAction, string sFromDate, string sToDate, int fromRecord, int toRecord, string Orderby);
        List<CMSFRUN_EAI_REPROCESS_LOG> GetProjectKey(string fromdate, string todate, int info);
        List<CMSFRUN_EAI_REPROCESS_LOG> GetInterface(string fromdate, string todate, int info);
        Dictionary<string, string> LoadDropdowns(string sFromDate, string sToDate);
    }
    public class TransactionSummaryService : ITransactionSummaryService
    {
        private readonly ITransactionSummaryBusinessLogic transactionSummaryBusinessLogic;

        public TransactionSummaryService(ITransactionSummaryBusinessLogic transactionSummaryBusinessLogic)
        {
            this.transactionSummaryBusinessLogic = transactionSummaryBusinessLogic;
        }

        public List<CMSFRUN_EAI_REPROCESS_LOG> GetInterface(string fromdate, string todate, int info)
        {
            return transactionSummaryBusinessLogic.GetInterface(fromdate,todate,info);
        }

        public List<CMSFRUN_EAI_REPROCESS_LOG> GetProjectKey(string fromdate, string todate, int info)
        {
            return transactionSummaryBusinessLogic.GetProjectKey(fromdate, todate,info);
        }

        public List<TransactionAlertInfo> GetTransactionAlertInfo(String sProjectName, String sInterfaceId, String sExceptionCode, String sExceptionName, String sExceptionDescription, string sFromDate, string sToDate, int fromRecord, int toRecord, string Orderby)
        {
            return transactionSummaryBusinessLogic.GetTransactionAlertInfo(sProjectName, sInterfaceId, sExceptionCode, sExceptionName, sExceptionDescription, sFromDate, sToDate,fromRecord,toRecord,Orderby);
        }

        public List<TransactionDetails> GetTransactionDetails(Boolean bInitFlag, String sProjectName, String sInterfaceId, String sRequiredAction, string sFromDate, string sToDate, int fromRecord, int toRecord, string Orderby)
        {
            return transactionSummaryBusinessLogic.GetTransactionDetails(bInitFlag, sProjectName, sInterfaceId, sRequiredAction, sFromDate, sToDate, fromRecord, toRecord, Orderby);
        }

        public List<TransactionReprocessInfo> GetTransactionReprocessInfo(string sProjectName, string sInterfaceId, string sRequiredAction, string sFromDate, string sToDate, int fromRecord, int toRecord, string Orderby)
        {
            return transactionSummaryBusinessLogic.GetTransactionReprocessInfo(sProjectName, sInterfaceId, sRequiredAction, sFromDate, sToDate, fromRecord, toRecord, Orderby);
        }

        public List<string> GetTransactionSummary(string sFromDate, string sToDate)
        {
            return transactionSummaryBusinessLogic.GetTransactionSummary(sFromDate,sToDate);
        }

        public Dictionary<string, string> LoadDropdowns(string sFromDate, string sToDate)
        {
            return transactionSummaryBusinessLogic.LoadDropdowns(sFromDate, sToDate);
        }
    }
}
