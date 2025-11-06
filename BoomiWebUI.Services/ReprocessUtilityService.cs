using BoomiWebUI.BusinessLogics;
using BoomiWebUI.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Services
{
    public interface IReprocessUtilityService
    {
        List<CMSFRUN_EAI_REPROCESS_LOG> GetProject(string identifier ,string reprocess_context , string reprocess_context_Desc, string reprocess_Req_Msg , string fromdate, string todate , string action, string interfacekey, string project, int fromRecord, int toRecord, string orderby,string LoginCDSID);
        List<CMSFRUN_EAI_REPROCESS_LOG> GetInterface(string fromdate, string todate,string CDSID, string Reqaction);
        List<CMSFRUN_EAI_REPROCESS_LOG> GetProjectKey(string fromdate, string todate);
        bool Reprocess_identifier(string identifiers);
        bool Ignore_identifier(string identifiers);
        DataTable GetDataSetToExport(int SiteId);
        string ValidIdentifier(string Identifiers);
        List<MesDetails> GetMesDetails(string mesid);
    }
    public class ReprocessUtilityService : IReprocessUtilityService
    {
        IReprocessUtilityBusinessLogic reprocessUtilityBusinessLogic;
        #region Constructor
        public ReprocessUtilityService(IReprocessUtilityBusinessLogic reprocessUtilityBusinessLogic)
        {
            this.reprocessUtilityBusinessLogic = reprocessUtilityBusinessLogic;
        }
        #endregion

        public List<CMSFRUN_EAI_REPROCESS_LOG> GetProject(string identifier, string reprocess_context , string reprocess_context_Desc, string reprocess_Req_Msg , string fromdate, string todate, string action, string interfacekey, string project, int fromRecord, int toRecord, string orderby, string LoginCDSID)
        {
            List<CMSFRUN_EAI_REPROCESS_LOG> lstProject = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            lstProject = reprocessUtilityBusinessLogic.GetProject(identifier , reprocess_context,  reprocess_context_Desc, reprocess_Req_Msg ,  fromdate,  todate,  action, interfacekey, project,  fromRecord,  toRecord,  orderby,  LoginCDSID);
            return lstProject;
        }

      

        List<CMSFRUN_EAI_REPROCESS_LOG> IReprocessUtilityService.GetInterface(string fromdate, string todate,string CDSID, string Reqaction)
        {
            List<CMSFRUN_EAI_REPROCESS_LOG> lstInterface = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            lstInterface = reprocessUtilityBusinessLogic.GetInterface( fromdate, todate, CDSID, Reqaction);
            return lstInterface;
        }

        List<CMSFRUN_EAI_REPROCESS_LOG> IReprocessUtilityService.GetProjectKey(string fromdate, string todate)
        {
            List<CMSFRUN_EAI_REPROCESS_LOG> lstprojectkey = new List<CMSFRUN_EAI_REPROCESS_LOG>();
            lstprojectkey = reprocessUtilityBusinessLogic.GetProjectKey(fromdate, todate);
            return lstprojectkey;
        }
        public bool Reprocess_identifier(string Identifiers)
        {
            
            bool ReprocessStatus = reprocessUtilityBusinessLogic.Reprocess_identifier(Identifiers);
            return ReprocessStatus;
        }
        public bool Ignore_identifier(string Identifiers)
        {

            bool IgnoreStatus = reprocessUtilityBusinessLogic.Ignore_identifier(Identifiers);
            return IgnoreStatus;
        }
        public DataTable GetDataSetToExport(int SiteId)
        {
            return reprocessUtilityBusinessLogic.GetDataSetToExport(SiteId);
        }

        public string ValidIdentifier(string Identifiers)
        {
            return reprocessUtilityBusinessLogic.ValidIdentifier(Identifiers);
            
        }

        public List<MesDetails> GetMesDetails(string mesid)
        {
            return reprocessUtilityBusinessLogic.GetMesDetails(mesid);           
        }
    }
}
