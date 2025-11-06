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
    public interface IMESReportingAccessServices
    {
        List<MesReportingAccess> GetInterfaceListfornocds();
        List<MesReportingAccess> GetInterfaceList(string cdsid);
        int SaveInterfaceList(string cdsid,string interfaceIds);
        bool GetUserRole(string cdsid);
    }
    public class MESReportingAccessServices : IMESReportingAccessServices
    {
        IMESReportingAccessBussinessLogic MESReportingAccessBussinessLogic;
        #region Constructor
        public MESReportingAccessServices(IMESReportingAccessBussinessLogic MESReportingAccessBussinessLogic)
        {
            this.MESReportingAccessBussinessLogic = MESReportingAccessBussinessLogic;
        }
        #endregion
        public List<MesReportingAccess> GetInterfaceList(string cdsid)
        {
            List<MesReportingAccess> lstInterface = new List<MesReportingAccess>();
            lstInterface = MESReportingAccessBussinessLogic.GetInterfaceList(cdsid);
            return lstInterface;
        }
        public List<MesReportingAccess> GetInterfaceListfornocds()
        {
            List<MesReportingAccess> MasterlstInterface = new List<MesReportingAccess>();
            MasterlstInterface = MESReportingAccessBussinessLogic.GetInterfaceListfornocds();
            return MasterlstInterface;
        }

        public bool GetUserRole(string cdsid)
        {
            return MESReportingAccessBussinessLogic.GetUserRole(cdsid);
        }

        public int SaveInterfaceList(string cdsid, string interfaceIds)
        {
            return MESReportingAccessBussinessLogic.SaveInterfaceList(cdsid, interfaceIds);
        }
    }
}
