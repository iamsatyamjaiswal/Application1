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
    public interface IMESReportingServices
    {
        List<MesReprting> GetInterfaceList(string cdsid);
        List<MesReprting> GetSiteList(string interfaceval);
        DataTable GetMESRecords(string Query, string key);
    }
    public class MESReportingServices : IMESReportingServices
    {
        IMESReportingBussinessLogic mESReportingBussinessLogic;
        #region Constructor
        public MESReportingServices(IMESReportingBussinessLogic mESReportingBussinessLogic)
        {
            this.mESReportingBussinessLogic = mESReportingBussinessLogic;
        }
        #endregion
        public List<MesReprting> GetInterfaceList(string cdsid)
        {
            List<MesReprting> lstInterface = new List<MesReprting>();
            lstInterface = mESReportingBussinessLogic.GetInterfaceList(cdsid);
            return lstInterface;
        }

        public DataTable GetMESRecords(string Query, string key)
        {
            DataTable dt = new DataTable();

            dt = mESReportingBussinessLogic.GetMESRecords(Query,key);
            return dt;
           
        }


        public List<MesReprting> GetSiteList(string interfaceval)
        {
            List<MesReprting> lstSite = new List<MesReprting>();
            lstSite = mESReportingBussinessLogic.GetSiteList(interfaceval);
            return lstSite;
        }

    }
}
