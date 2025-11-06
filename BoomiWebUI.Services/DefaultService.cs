using BoomiWebUI.BusinessLogics;
using BoomiWebUI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Services
{
    public interface IDefaultService
    {
        UserRights GetUserRoleRights(string cdsid);

        string getFullName(string CDSID);
    }
    public class DefaultService : IDefaultService
    {
        IDefaultBusiness _IDefaultBusiness;
        public DefaultService(IDefaultBusiness ObjIDefaultBusiness)
        {
            this._IDefaultBusiness = ObjIDefaultBusiness;
        }

        public UserRights GetUserRoleRights(string cdsid)
        {
            return _IDefaultBusiness.GetUserRoleRights(cdsid);
        }

        public string getFullName(string CDSID)
        {
            return _IDefaultBusiness.getFullName(CDSID);
        }
    }
}
